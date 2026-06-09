using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Net;
using System.Net.Sockets;

const int Port = 11002;
TcpListener server = new TcpListener(IPAddress.Loopback, Port);
server.Start();
Console.WriteLine($"Сервер сжатия изображений запущен на порту {Port}");

while (true)
{
    TcpClient client = await server.AcceptTcpClientAsync();
    _ = Task.Run(() => ProcessClientAsync(client));
}

static async Task ProcessClientAsync(TcpClient client)
{
    using (client)  // правильный блок using
    {
        NetworkStream stream = client.GetStream();

        // 1. Читаем 8 байт – размер файла (long)
        byte[] sizeBuffer = new byte[8];
        if (await ReadExactAsync(stream, sizeBuffer, 8) != 8)
        {
            Console.WriteLine("Не удалось прочитать размер файла");
            return;
        }
        long fileSize = BitConverter.ToInt64(sizeBuffer, 0);
        Console.WriteLine($"Заявленный размер: {fileSize} байт");

        // Проверка на допустимый размер (например, не более 100 МБ)
        const long MAX_SIZE = 100_000_000; // 100 МБ
        if (fileSize <= 0 || fileSize > MAX_SIZE)
        {
            Console.WriteLine($"Недопустимый размер файла: {fileSize}. Отмена.");
            return;
        }

        // 2. Читаем байты изображения
        byte[] imageBuffer = new byte[fileSize];
        if (await ReadExactAsync(stream, imageBuffer, (int)fileSize) != fileSize)
        {
            Console.WriteLine("Не удалось прочитать изображение целиком");
            return;
        }

        Console.WriteLine($"Получено изображение размером {fileSize} байт");

        // 3. Сжатие изображения (уменьшение ширины/высоты в 2 раза)
        byte[] resizedBytes;
        using (var inputStream = new MemoryStream(imageBuffer))
        using (var originalImage = new Bitmap(inputStream))
        {
            int newWidth = originalImage.Width / 2;
            int newHeight = originalImage.Height / 2;

            using (var resizedImage = new Bitmap(newWidth, newHeight))
            using (var graphics = Graphics.FromImage(resizedImage))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);

                // Сохраняем сжатое изображение в MemoryStream
                using var outputStream = new MemoryStream();
                resizedImage.Save(outputStream, ImageFormat.Jpeg);
                resizedBytes = outputStream.ToArray();
            }
        }

        Console.WriteLine($"Сжато до {resizedBytes.Length} байт");

        // 4. Отправляем ответ: 8 байт размера + сами байты
        byte[] responseSize = BitConverter.GetBytes((long)resizedBytes.Length);
        await stream.WriteAsync(responseSize, 0, 8);
        await stream.WriteAsync(resizedBytes, 0, resizedBytes.Length);
        Console.WriteLine("Ответ отправлен клиенту");
    }
}

static async Task<int> ReadExactAsync(NetworkStream stream, byte[] buffer, int count)
{
    if (count < 0 || count > buffer.Length)
        throw new ArgumentOutOfRangeException(nameof(count));

    int totalRead = 0;
    while (totalRead < count)
    {
        int remaining = count - totalRead;
        int read = await stream.ReadAsync(buffer, totalRead, remaining);
        if (read == 0) break;
        totalRead += read;
    }
    return totalRead;
}