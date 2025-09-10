namespace SMTP_Server.SmtpStateMachine
{ 
    public interface ISmtpState
    {
        void Handle(string data);
    }
}