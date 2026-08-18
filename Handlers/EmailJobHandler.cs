namespace BackendJourney.Handlers;

public sealed class EmailJobHandler : IJobHandler
{
    public void Execute()
    {
        Console.WriteLine("Sending email...");
    }
}