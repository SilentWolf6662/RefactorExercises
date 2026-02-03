namespace RefactorExercise1.Email
{
    public class SmtpEmailService : IEmailService
    {
        private readonly string SmtpServer;
        private readonly string FromAddress;

        public SmtpEmailService(string smtpServer, string fromAddress)
        {
            SmtpServer = smtpServer ?? throw new ArgumentNullException(nameof(smtpServer));
            FromAddress = fromAddress ?? throw new ArgumentNullException(nameof(fromAddress));
        }

        public void SendConfirmation(Order order)
        {
            if (order is null) throw new ArgumentNullException(nameof(order));

            // Udkommenteret (For at undgå build fejl), men ellers korrekt SMTP email sendings kode
            /*using SmtpClient smtp = new SmtpClient(SmtpServer);
            smtp.Send(FromAddress, order.CustomerEmail, "Order Confirmation", "Thanks for your order!");*/
        }
    }
}