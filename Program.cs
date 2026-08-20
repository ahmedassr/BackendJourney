try
{
    Console.WriteLine("Try: before");

    throw new InvalidOperationException("Something failed.");

    Console.WriteLine("Try: after");
}
finally
{
    Console.WriteLine("Finally");
}

// Console.WriteLine("Main: before");

// try
// {
//     ProcessJob();
// }
// catch (Exception ex)
// {
//     Console.WriteLine("Main: logging...");
//     // throw;
//     throw ex;
// }

// Console.WriteLine("Main: after");

// static void ProcessJob()
// {
//     Console.WriteLine("ProcessJob: before");

//     ValidateJob();

//     Console.WriteLine("ProcessJob: after");
// }

// static void ValidateJob()
// {
//     Console.WriteLine("ValidateJob: before");

//     throw new InvalidOperationException("Job is invalid.");
// }

// Console.WriteLine("Main: before");

// try
// {
//     ProcessJob();
// }
// catch (InvalidOperationException)
// {
//     Console.WriteLine("Main: caught exception");
// }

// Console.WriteLine("Main: after");

// static void ProcessJob()
// {
//     Console.WriteLine("ProcessJob: before");

//     ValidateJob();

//     Console.WriteLine("ProcessJob: after");
// }

// static void ValidateJob()
// {
//     Console.WriteLine("ValidateJob: before");

//     throw new InvalidOperationException("Job is invalid.");

//     // Console.WriteLine("ValidateJob: after");
// }

// Console.WriteLine("Main: before");

// ProcessJob();

// Console.WriteLine("Main: after");

// static void ProcessJob()
// {
//     Console.WriteLine("ProcessJob: before");

//     ValidateJob();

//     Console.WriteLine("ProcessJob: after");
// }

// static void ValidateJob()
// {
//     Console.WriteLine("ValidateJob: before");

//     throw new InvalidOperationException("Job is invalid.");

//     // Console.WriteLine("ValidateJob: after");
// }

// using BackendJourney.Handlers;
// using BackendJourney.Jobs;
// using BackendJourney.Queues;

// var emailHandler = new EmailJobHandler();
// var reportHandler = new ReportJobHandler();

// var emailJob = new Job(emailHandler);
// var reportJob = new Job(reportHandler);

// emailJob.Execute();
// reportJob.Execute();

// IJobHandler handler = emailHandler;

// Console.WriteLine(handler.GetType().Name);

// var queue = new JobQueue<Job>();

// queue.Enqueue(emailJob);
// queue.Enqueue(reportJob);

// var queuedJob = queue.Dequeue();

// queuedJob.Execute();

// IEnumerable<EmailJobHandler> emailHandlers =
//     new List<EmailJobHandler>();

// IEnumerable<IJobHandler> handlers = emailHandlers;

