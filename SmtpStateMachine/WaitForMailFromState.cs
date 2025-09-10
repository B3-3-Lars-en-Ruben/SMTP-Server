namespace SMTP_Server.SmtpStateMachine
{
    public class WaitForMailFromState : ISmtpState
    {
        private readonly SmtpContext context;

        public WaitForMailFromState(SmtpContext context)
        {
            this.context = context;
        }

        public void Handle(string data)
        {
            // Handle "MAIL FROM: <user@domain.nl>" Command & transition to next state
            // Handle "QUIT" Command
            // Generate "503 Error on invalid input"

            // TODO: Implement command parsing
            // Example idea:
            if (data.ToUpper().StartsWith("MAIL FROM:"))
            {
                string mailFrom = data.Substring(10).Trim('<', '>', ' ');
                context.SetMailFrom(mailFrom);
                context.SendData("250 OK");
                context.SetNewState(new WaitForRcptToState(context));
            }
            else if (data.ToUpper() == "QUIT")
            {
                context.SendData("221 Bye");
                context.DisconnectSocket();
            }
            else
            {
                context.SendData("503 Bad sequence of commands");
            }
        }
    }
}