using System.Net.Sockets;
using System.Text;
using SMTP_Server.SmtpStateMachine;

namespace SMTP_Server
{
    public class SmtpContext
    {
        // statemachine attributen
        private ISmtpState statemachine;
        private ISmtpState setNewState;

        // socket attributen
        private TcpClient socket;
        private StreamWriter outWriter;

        // mail attributen
        private string hostname;
        private string mailFrom;
        private List<string> rcptTo = new List<string>();
        private StringBuilder body = new StringBuilder();

        private Thread thread;

        public SmtpContext(TcpClient socket)
        {
            this.socket = socket;
            try
            {
                NetworkStream stream = socket.GetStream();
                outWriter = new StreamWriter(stream) { AutoFlush = true };
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            statemachine = new WelcomeState(this);

            // start de thread
            thread = new Thread(Run);
        }

        public void Start()
        {
            thread.Start();
        }

        /*
            STATE MANIPULATION
            ==================
        */
        public void SetNewState(ISmtpState state)
        {
            setNewState = state;
        }

        private void ApplyNewState()
        {
            if (setNewState != null)
            {
                statemachine = setNewState;
                setNewState = null;
            }
        }

        /*
            THREADED INPUT PROCESSING
            =========================
        */
        public void Run()
        {
            try
            {
                using (StreamReader inReader = new StreamReader(socket.GetStream()))
                {
                    string inputLine;
                    while ((inputLine = inReader.ReadLine()) != null)
                    {
                        statemachine.Handle(inputLine);
                        Console.WriteLine("C: " + inputLine);

                        if (inputLine.ToUpper().Equals("QUIT"))
                            break;

                        ApplyNewState();
                    }
                }
            }
            catch (IOException e)
            {
                Console.WriteLine(e);
            }
        }

        /*
            SOCKETSTREAM MANIPULATION
            =========================
        */
        public void SendData(string data)
        {
            outWriter.WriteLine(data);
            Console.WriteLine("S: " + data);
        }

        public void DisconnectSocket()
        {
            try
            {
                socket.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        /*
            GETTERS EN SETTERS
            ==================
        */
        public void SetHost(string hostname)
        {
            this.hostname = hostname;
        }

        public string GetHost()
        {
            return hostname;
        }

        public void SetMailFrom(string mailFrom)
        {
            this.mailFrom = mailFrom;
        }

        public string GetMailFrom()
        {
            return mailFrom;
        }

        public void AddRecipient(string recipient)
        {
            rcptTo.Add(recipient);
        }

        public void AddTextToBody(string text)
        {
            body.Append(text);
        }
    }
    
    // Voorbeeld van een eerste state (moet je verder zelf invullen)
    public class WelcomeState : ISmtpState
    {
        private readonly SmtpContext context;

        public WelcomeState(SmtpContext context)
        {
            this.context = context;
            context.SendData("220 Welcome to Simple SMTP Server");
        }

        public void Handle(string input)
        {
            // Hier zou de logica voor HELO/EHLO etc. komen
            if (input.StartsWith("HELO", StringComparison.OrdinalIgnoreCase))
            {
                context.SendData("250 Hello " + input.Substring(5));
            }
        }
    }
}
