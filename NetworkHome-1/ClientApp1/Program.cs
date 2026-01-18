﻿using System.Net;
using System.Net.Sockets;
using System.Text;

var connection = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
var hostIp = IPAddress.Parse("172.20.28.184");
var remoteEndpoint = new IPEndPoint(hostIp, 3003);

try
{
    connection.Connect(remoteEndpoint);
    Console.WriteLine("Connected to server...");
    
    while (true)
    {
        Console.Write("Message > ");
        var text = Console.ReadLine();
        if (string.IsNullOrEmpty(text)) continue;

        var data = Encoding.UTF8.GetBytes(text);
        connection.Send(data);
        Console.WriteLine($"[You]: {text}");
        
        var buffer = new byte[2048];
        int received = connection.Receive(buffer);
        var reply = Encoding.UTF8.GetString(buffer, 0, received);
        Console.WriteLine($"[Server]: {reply}");

        if (text.Equals("quit", StringComparison.OrdinalIgnoreCase))
        {
            connection.Shutdown(SocketShutdown.Both);
            connection.Close();
            break;
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
    
    
    