namespace TaskTracker
{
    // An interface is a promise: "any class that uses me MUST have these methods".
    // It has no code of its own, only the method names.
    //
    // Real-life example: a power socket. The socket does not care if you plug in
    // a phone charger, a lamp or a kettle - it only cares that the plug has the
    // right shape. IReportable is the "plug shape" for our report:
    // ReportWriter does not care if it gets a TaskItem or a BugTask,
    // it only needs something that can give it a report line.
    public interface IReportable
    {
        string GetReportLine();
    }
}
