using System.Net;
using System.Net.Sockets;
using System.Text;

const int Port = 11001;
TcpListener server = new TcpListener(IPAddress.Loopback, Port);
server.Start();
Console.WriteLine($"Сервер чата запущен на порту {Port}");

while (true)
{
    TcpClient client = await server.AcceptTcpClientAsync();
    _ = Task.Run(() => HandleClientAsync(client));
}

static async Task HandleClientAsync(TcpClient client)
{
    using (client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[4096];

        while (true)
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (bytesRead == 0) break;

            string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            string[] parts = data.Split('|');
            if (parts.Length != 2) continue;

            string userName = parts[0];
            string message = parts[1];
            string timestamp = DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy");

            Console.WriteLine($"{userName} [{timestamp}]: {message}");
        }
    }
}