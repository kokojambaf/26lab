using System.Net;
using System.Net.Sockets;
using System.Text;

const int Port = 11000;
IPAddress localAddr = IPAddress.Loopback;

TcpListener server = new TcpListener(localAddr, Port);
try
{
    server.Start();
    Console.WriteLine($"Сервер запущен на {localAddr}:{Port}");

    TcpClient client = await server.AcceptTcpClientAsync();
    Console.WriteLine("Клиент подключён");

    using NetworkStream stream = client.GetStream();
    int counter = 1;

    while (true)
    {
        string message = $"Сообщение #{counter++} от {DateTime.Now:T}";
        byte[] data = Encoding.UTF8.GetBytes(message);
        await stream.WriteAsync(data, 0, data.Length);
        Console.WriteLine($"Отправлено: {message}");
        await Task.Delay(5000);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
finally
{
    server.Stop();
}