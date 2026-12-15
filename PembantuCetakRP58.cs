using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

internal static class PembantuCetakRP58
{
    private const int MaxBodyBytes = 131072;
    private const string PrinterName = "RP58 Printer";
    private const string AllowedOrigin = "https://tokotigasekawan.github.io";

    private static int Main(string[] args)
    {
        string token = CreateToken();
        using (HttpListener listener = new HttpListener())
        {
            listener.Prefixes.Add("http://127.0.0.1:17458/");
            try
            {
                listener.Start();
                Console.WriteLine("Pembantu Cetak RP58 siap untuk printer: " + PrinterName);
                Console.WriteLine("Kode cetak: " + token);
                Console.WriteLine("Jangan bagikan kode ini. Biarkan jendela ini terbuka saat mencetak.");
                Console.WriteLine("Tutup jendela ini untuk menghentikan pembantu cetak.");
                while (true)
                {
                    HttpListenerContext context = listener.GetContext();
                    HandleRequest(context, token, PrinterName);
                }
            }
            catch (Exception error)
            {
                Console.Error.WriteLine("Pembantu cetak tidak dapat berjalan: " + error.Message);
                return 1;
            }
        }
    }

    private static string CreateToken()
    {
        byte[] bytes = new byte[16];
        using (RandomNumberGenerator random = RandomNumberGenerator.Create())
        {
            random.GetBytes(bytes);
        }
        return BitConverter.ToString(bytes).Replace("-", "");
    }

    private static void HandleRequest(HttpListenerContext context, string token, string printerName)
    {
        HttpListenerRequest request = context.Request;
        HttpListenerResponse response = context.Response;
        try
        {
            if (request.Headers["Origin"] != AllowedOrigin)
            {
                Reply(response, 403, "Situs ini tidak diizinkan menggunakan pembantu cetak.");
                return;
            }

            response.Headers["Access-Control-Allow-Origin"] = AllowedOrigin;
            response.Headers["Access-Control-Allow-Methods"] = "POST, OPTIONS";
            response.Headers["Access-Control-Allow-Headers"] = "Content-Type, X-Print-Token";
            response.Headers["Access-Control-Allow-Private-Network"] = "true";
            response.Headers["Cache-Control"] = "no-store";

            if (request.Url.AbsolutePath != "/print")
            {
                Reply(response, 404, "Alamat tidak ditemukan.");
                return;
            }
            if (request.HttpMethod == "OPTIONS")
            {
                response.StatusCode = 204;
                return;
            }
            if (request.HttpMethod != "POST")
            {
                Reply(response, 405, "Metode tidak diizinkan.");
                return;
            }
            if (request.Headers["X-Print-Token"] != token)
            {
                Reply(response, 401, "Kode cetak salah. Masukkan kode terbaru dari jendela pembantu cetak.");
                return;
            }
            if (request.ContentLength64 < 1 || request.ContentLength64 > MaxBodyBytes ||
                request.ContentType == null ||
                !request.ContentType.Split(';')[0].Trim().Equals("application/json", StringComparison.OrdinalIgnoreCase))
            {
                Reply(response, 400, "Data pesanan tidak valid atau terlalu panjang.");
                return;
            }

            string json;
            using (StreamReader reader = new StreamReader(request.InputStream, new UTF8Encoding(false, true)))
            {
                json = reader.ReadToEnd();
            }
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = MaxBodyBytes;
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(json);
            object value;
            if (data == null || !data.TryGetValue("text", out value) || !(value is string))
            {
                Reply(response, 400, "Teks pesanan tidak ditemukan.");
                return;
            }
            string text = ((string)value).Replace("\r\n", "\n").Replace('\r', '\n');
            if (String.IsNullOrWhiteSpace(text))
            {
                Reply(response, 400, "Pesanan kosong.");
                return;
            }
            foreach (char character in text)
            {
                if (Char.IsControl(character) && character != '\n')
                {
                    Reply(response, 400, "Pesanan mengandung karakter kontrol yang tidak dapat dicetak.");
                    return;
                }
            }

            Encoding encoding = Encoding.GetEncoding(437, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
            byte[] content = encoding.GetBytes(text.TrimEnd('\n') + "\n");
            byte[] header = Encoding.ASCII.GetBytes("Toko Tiga Sekawan\n");
            using (MemoryStream bytes = new MemoryStream())
            {
                bytes.Write(new byte[] { 0x1b, 0x40, 0x1b, 0x74, 0x00, 0x1b, 0x61, 0x01 }, 0, 8);
                bytes.Write(header, 0, header.Length);
                bytes.Write(new byte[] { 0x1b, 0x61, 0x00 }, 0, 3);
                bytes.Write(content, 0, content.Length);
                RawPrinter.Send(printerName, bytes.ToArray());
            }
            Reply(response, 200, null);
            Console.WriteLine("Pesanan dikirim ke antrean printer.");
        }
        catch (EncoderFallbackException)
        {
            Reply(response, 400, "Pesanan mengandung karakter yang tidak didukung printer RP58.");
        }
        catch (ArgumentException)
        {
            Reply(response, 400, "Data pesanan tidak valid.");
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("Gagal mencetak: " + error.Message);
            Reply(response, 500, "Gagal mengirim ke printer: " + error.Message);
        }
        finally
        {
            response.Close();
        }
    }

    private static void Reply(HttpListenerResponse response, int status, string error)
    {
        response.StatusCode = status;
        response.ContentType = "application/json; charset=utf-8";
        string json = new JavaScriptSerializer().Serialize(error == null
            ? new Dictionary<string, object> { { "ok", true } }
            : new Dictionary<string, object> { { "error", error } });
        byte[] body = Encoding.UTF8.GetBytes(json);
        response.ContentLength64 = body.Length;
        response.OutputStream.Write(body, 0, body.Length);
    }
}

internal static class RawPrinter
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DocInfo
    {
        public string Name;
        public string OutputFile;
        public string DataType;
    }

    [DllImport("winspool.drv", EntryPoint = "OpenPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool OpenPrinter(string name, out IntPtr printer, IntPtr defaults);
    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr printer);
    [DllImport("winspool.drv", EntryPoint = "StartDocPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern int StartDocPrinter(IntPtr printer, int level, ref DocInfo info);
    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr printer);
    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool AbortPrinter(IntPtr printer);
    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr printer);
    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr printer);
    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr printer, byte[] bytes, int length, out int written);

    public static void Send(string name, byte[] bytes)
    {
        IntPtr printer;
        if (!OpenPrinter(name, out printer, IntPtr.Zero))
            throw new Win32Exception(Marshal.GetLastWin32Error());

        bool documentStarted = false;
        try
        {
            DocInfo info = new DocInfo { Name = "Pesanan", DataType = "RAW" };
            if (StartDocPrinter(printer, 1, ref info) == 0)
                throw new Win32Exception(Marshal.GetLastWin32Error());
            documentStarted = true;
            if (!StartPagePrinter(printer))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            int written;
            if (!WritePrinter(printer, bytes, bytes.Length, out written))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            if (written != bytes.Length)
                throw new IOException("Data yang dikirim ke printer tidak lengkap.");
            if (!EndPagePrinter(printer))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            if (!EndDocPrinter(printer))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            documentStarted = false;
        }
        finally
        {
            if (documentStarted && !AbortPrinter(printer))
                Console.Error.WriteLine("Gagal membatalkan antrean cetak: " + new Win32Exception(Marshal.GetLastWin32Error()).Message);
            if (!ClosePrinter(printer))
                Console.Error.WriteLine("Gagal menutup printer: " + new Win32Exception(Marshal.GetLastWin32Error()).Message);
        }
    }
}
