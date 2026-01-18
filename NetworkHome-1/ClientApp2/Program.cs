using System.Net;
using System.Net.Sockets;
using System.Text;

var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
var ip = IPAddress.Parse("172.20.28.184");
var endpoint = new IPEndPoint(ip, 3003);

try
{
    socket.Connect(endpoint);
    Console.WriteLine("Connection established.");
    
    while (true)
    {
        Console.Write("Enter Command: ");
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) continue;

        var bytes = Encoding.UTF8.GetBytes(input);
        socket.Send(bytes);
        
        var buffer = new byte[4096];
        int read = socket.Receive(buffer);
        var msg = Encoding.UTF8.GetString(buffer, 0, read);
        Console.WriteLine($"Response: {msg}");

        if (input.Equals("quit", StringComparison.OrdinalIgnoreCase))
        {
            socket.Shutdown(SocketShutdown.Both);
            socket.Close();
            break;
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Connection Error: {ex.Message}");
}