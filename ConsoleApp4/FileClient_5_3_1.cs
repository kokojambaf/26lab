using System.Net.Sockets;

Console.Write("Введите путь к файлу изображения: ");
string filePath = Console.ReadLine()!;

if (!File.Exists(filePath))
{
    Console.WriteLine("Файл не найден");
    return;
}

byte[] imageBytes = File.ReadAllBytes(filePath);
Console.WriteLine($"Исходный размер: {imageBytes.Length} байт");

const string ServerAddress = "127.0.0.1";
const int ServerPort = 11002;

using TcpClient client = new TcpClient();
await client.ConnectAsync(ServerAddress, ServerPort);
Console.WriteLine("Подключено к серверу");

using NetworkStream stream = client.GetStream();

// 1. Отправляем размер файла (8 байт, long)
byte[] sizeBytes = BitConverter.GetBytes((long)imageBytes.Length);
await stream.WriteAsync(sizeBytes, 0, 8);

// 2. Отправляем байты изображения
await stream.WriteAsync(imageBytes, 0, imageBytes.Length);
Console.WriteLine("Изображение отправлено");

// 3. Получаем размер ответа (8 байт)
byte[] responseSizeBuf = new byte[8];
if (await ReadExactAsync(stream, responseSizeBuf, 8) != 8)
{
    Console.WriteLine("Не получен размер ответа");
    return;
}
long newSize = BitConverter.ToInt64(responseSizeBuf, 0);
Console.WriteLine($"Размер сжатого изображения: {newSize} байт");

// 4. Получаем сжатое изображение
byte[] resizedImage = new byte[newSize];
if (await ReadExactAsync(stream, resizedImage, (int)newSize) != newSize)
{
    Console.WriteLine("Не получены данные сжатого изображения");
    return;
}

// 5. Сохраняем на клиенте
string outputPath = Path.Combine(
    Path.GetDirectoryName(filePath)!,
    Path.GetFileNameWithoutExtension(filePath) + "_resized.jpg"
);
File.WriteAllBytes(outputPath, resizedImage);
Console.WriteLine($"Сжатое изображение сохранено: {outputPath} ({newSize} байт)");

Console.ReadKey();

static async Task<int> ReadExactAsync(NetworkStream stream, byte[] buffer, int count)
{
    if (count < 0 || count > buffer.Length)
        throw new ArgumentOutOfRangeException(nameof(count));

    int total = 0;
    while (total < count)
    {
        int bytes = await stream.ReadAsync(buffer, total, count - total);
        if (bytes == 0) break;
        total += bytes;
    }
    return total;
}