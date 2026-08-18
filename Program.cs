using BackendJourney.Handlers;
using BackendJourney.Jobs;
using BackendJourney.Queues;

var emailHandler = new EmailJobHandler();
var reportHandler = new ReportJobHandler();

var emailJob = new Job(emailHandler);
var reportJob = new Job(reportHandler);

emailJob.Execute();
reportJob.Execute();

IJobHandler handler = emailHandler;

Console.WriteLine(handler.GetType().Name);

var queue = new JobQueue<Job>();

queue.Enqueue(emailJob);
queue.Enqueue(reportJob);

var queuedJob = queue.Dequeue();

queuedJob.Execute();

IEnumerable<EmailJobHandler> emailHandlers =
    new List<EmailJobHandler>();

IEnumerable<IJobHandler> handlers = emailHandlers;