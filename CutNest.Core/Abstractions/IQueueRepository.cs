namespace CutNest.Core.Abstractions
{
    public interface IQueueRepository
    {
        List<QueuedPart> GetQueue(string fabric, string color);
    }
}