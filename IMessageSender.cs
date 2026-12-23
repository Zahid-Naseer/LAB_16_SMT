namespace LAB_16_SMT
{
    // The service depends on this interface, not on a fixed class.
    internal interface IMessageSender
    {
        void SendMessage(string message);
    }
}
