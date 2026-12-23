using LAB_16_SMT;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Dependency Injection Design Pattern");

        // First, inject the Email sender.
        MessageService emailService = new MessageService(new EmailSender());
        emailService.Notify("Welcome to Home Decor Store, Zahid!");

        // The same service works with SMS. No change inside MessageService.
        MessageService smsService = new MessageService(new SmsSender());
        smsService.Notify("Welcome to Home Decor Store, Zahid!");
    }
}
