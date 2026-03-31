namespace OutboxPOC.Interface
{
    public interface IEventPublisher
    {
        Task Publish(string type, string payload);
    }

    public class EventPublisher : IEventPublisher
    {
        public Task Publish(string type, string payload)
        {
            Console.WriteLine($"[EVENT PUBLISHED] {type} -> {payload}");
            return Task.CompletedTask;
        }
    }
}