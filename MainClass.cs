using System.Net;
using System.Net.Sockets;

namespace SMTP_Server
{

    public class MainClass
    {
        public static void Main(string[] args)
        {
            int portNumber = 25;
            bool listening = true;

            try
            {
                TcpListener serverSocket = new TcpListener(IPAddress.Any, portNumber);
                serverSocket.Start();

                while (listening)
                {
                    TcpClient client = serverSocket.AcceptTcpClient();
                    SmtpContext context = new SmtpContext(client);
                    Thread thread = new Thread(new ThreadStart(context.Start));
                    thread.Start();
                }
            }
            catch (SocketException e)
            {
                Console.Error.WriteLine($"Could not listen on port {portNumber}: {e.Message}");
                Environment.Exit(-1);
            }
        }
    }
}