public class NotificationContext
{
    private ISendingStrategy strategy;

    public NotificationContext(ISendingStrategy strategy)
    {
        this.strategy = strategy;
    }

    public void ExecuteStrategy(string target, string message)
    {
        strategy.Send(target, message);
    }
}