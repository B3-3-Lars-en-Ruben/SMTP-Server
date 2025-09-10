namespace SMTP_Server.SmtpStateMachine
{

    public class WelcomeState : ISmtpState
    {
        private readonly SmtpContext context;

        public WelcomeState(SmtpContext smtpContext)
        {
            context = smtpContext;
            context.SendData("220 smtp.example.com Welcome at this amazing smtp server!");
        }

        public void Handle(string data)
        {
            if (data.ToUpper().StartsWith("HELO "))
            {
                string host = data.Substring(5);
                context.SetHost(host);
                context.SendData("250 Hello " + context.GetHost() + ", I am glad to meet you");
                context.SetNewState(new WaitForMailFromState(context));
                return;
            }

            if (data.ToUpper().StartsWith("QUIT"))
            {
                context.SendData("221 Bye");
                context.DisconnectSocket();
                return;
            }

            context.SendData("503 Error...");
        }
    }
}