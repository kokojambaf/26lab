using System.Net.Sockets;
using System.Text;

Console.Write("Введите ваше имя: ");
string userName = Console.ReadLine()!;

const string ServerAddress = "127.0.0.1";
const int ServerPort = 11001;

using TcpClient client = new TcpClient();
await client.ConnectAsync(ServerAddress, ServerPort);
Console.WriteLine("Подключено к серверу чата. Введите сообщения (exit - выход)");

using NetworkStream stream = client.GetStream();

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (string.IsNullOrEmpty(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    string packet = $"{userName}|{input}";
    byte[] data = Encoding.UTF8.GetBytes(packet);
    await stream.WriteAsync(data, 0, data.Length);
}