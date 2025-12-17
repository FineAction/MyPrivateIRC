using System.Net;
using System.Net.Sockets;

namespace IRCServer
{
    class Tcp
    {
        public static void TcpSocket()
        {

            TcpListener server = new TcpListener(IPAddress.Any, 6667);

            server.Start(); 
            Console.WriteLine("IRC Server is running on port 6667...");
            while (true)
            {
                Console.WriteLine("debug: New client connected.");
                TcpClient client = server.AcceptTcpClient();
            }
        }
    }
}