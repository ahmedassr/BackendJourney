namespace BackendJourney.Queues;

public class JobQueue<T>
{
    private readonly List<T> _items = new();

    public void Enqueue(T item)
    {
        _items.Add(item);
    }

    public T Dequeue()
    {
        var item = _items[0];
        _items.RemoveAt(0);

        return item;
    }
}