namespace LAB_16_SMT
{
    internal class MessageService
    {
        private readonly IMessageSender sender;

        // Dependency Injection: the sender is given from outside.
        // MessageService does not create it with 'new'.
        public MessageService(IMessageSender sender)
        {
            this.sender = sender;
        }

        public void Notify(string message)
        {
            sender.SendMessage(message);
        }
    }
}
