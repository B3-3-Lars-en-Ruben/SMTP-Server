namespace SMTP_Server.SmtpStateMachine
{

    public class WaitForRcptToState : ISmtpState
    {
        private readonly SmtpContext context;

        public WaitForRcptToState(SmtpContext context)
        {
            this.context = context;
        }

        public void Handle(string data)
        {
            // Handle "RCPT TO: <user@domain.nl>" Command & transition to next state
            // Handle "QUIT" Command
            // Generate "503 Error on invalid input"

            // TODO: Implement command parsing
            // Example idea:
            if (data.ToUpper().StartsWith("RCPT TO:"))
            {
                string recipient = data.Substring(8).Trim('<', '>', ' ');
                context.AddRecipient(recipient);
                context.SendData("250 OK");
                context.SetNewState(new WaitForRcptToOrDataState(context));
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