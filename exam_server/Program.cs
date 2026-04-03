using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Server
{
    static Dictionary<string, TcpClient> clients = new Dictionary<string, TcpClient>();

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();
        Console.WriteLine("Server started...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Thread thread = new Thread(() => HandleClient(client));
            thread.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        int count = stream.Read(buffer, 0, buffer.Length);
        string login = Encoding.UTF8.GetString(buffer, 0, count);

        clients[login] = client;
        Console.WriteLine($"{login} connected");

        while (true)
        {
            try
            {
                count = stream.Read(buffer, 0, buffer.Length);
                string msg = Encoding.UTF8.GetString(buffer, 0, count);

                var parts = msg.Split('|');
                if (parts[0] == "TO")
                {
                    string toUser = parts[1];
                    string text = parts[2];

                    if (clients.ContainsKey(toUser))
                    {
                        string fullMsg = $"{login}|{text}";
                        byte[] data = Encoding.UTF8.GetBytes(fullMsg);

                        clients[toUser].GetStream().Write(data, 0, data.Length);
                    }
                }
            }
            catch
            {
                clients.Remove(login);
                break;
            }
        }
    }
}