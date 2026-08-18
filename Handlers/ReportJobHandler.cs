namespace BackendJourney.Handlers
{
    public class ReportJobHandler : IJobHandler
    {
public void Execute()
        {
            Console.WriteLine("Generating report...");
        }
    }
}