using BackendJourney.Handlers;

namespace BackendJourney.Jobs;

public class Job
{
    private readonly IJobHandler _handler;

    public Job(IJobHandler handler)
    {
        _handler = handler;
    }

    public void Execute()
    {
        _handler.Execute();
    }
}