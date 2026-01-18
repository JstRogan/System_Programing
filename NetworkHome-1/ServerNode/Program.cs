using System.Net;
using System.Net.Sockets;
using System.Text;

var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
var ip = IPAddress.Parse("172.20.28.184");
var localEndpoint = new IPEndPoint(ip, 3003);

try
{
    listener.Bind(localEndpoint);
    listener.Listen(10);
    Console.WriteLine($"Server active at {localEndpoint}");
    
    while (true)
    {
        var client = listener.Accept();
        Console.WriteLine($"New Connection: {client.RemoteEndPoint}");
        
        ThreadPool.QueueUserWorkItem(state =>
        {
            var handler = (Socket)state;
            var buffer = new byte[2048];
            try {
                while (true)
                {
                    int bytes = handler.Receive(buffer);
                    if (bytes == 0) break;

                    var incoming = Encoding.UTF8.GetString(buffer, 0, bytes);
                    Console.WriteLine($"[{handler.RemoteEndPoint}]: {incoming}");
            
                    string response = $"Echo: {incoming}";
                    var data = Encoding.UTF8.GetBytes(response);
                    handler.Send(data);
            
                    if (incoming.Trim().ToLower() == "quit")
                    {
                        Console.WriteLine($"Closing connection for {handler.RemoteEndPoint}");
                        break;
                    }
                }
            } catch { }
            finally {
                handler.Shutdown(SocketShutdown.Both);
                handler.Close();
            }
            
        }, client);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Server Error: {ex.Message}");
}