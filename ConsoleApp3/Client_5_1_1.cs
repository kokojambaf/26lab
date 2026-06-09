using System.Net.Sockets;
using System.Text;

const string ServerAddress = "127.0.0.1";
const int ServerPort = 11000;

try
{
    using TcpClient client = new TcpClient();
    await client.ConnectAsync(ServerAddress, ServerPort);
    Console.WriteLine("Подключено к серверу");

    using NetworkStream stream = client.GetStream();
    byte[] buffer = new byte[1024];

    while (true)
    {
        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        if (bytesRead == 0) break;

        string received = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Console.WriteLine($"Получено: {received}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}