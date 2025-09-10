namespace SMTP_Server.SmtpStateMachine
{

    public class ReceivingDataState : ISmtpState
    {
        private readonly SmtpContext context;
        private bool crReceived;
        private bool dotReceived;

        public ReceivingDataState(SmtpContext context)
        {
            this.context = context;
        }

        public void Handle(string data)
        {
            // Handle the receiving of the mail body
            // "\r\n.\r\n" should return to the WaitForMailFromState

            // TODO: implement body receiving logic
            // Example idea:
            if (data == ".")
            {
                context.SendData("250 OK");
                context.SetNewState(new WaitForMailFromState(context));
            }
            else
            {
                context.AddTextToBody(data + "\r\n");
            }
        }
    }
}