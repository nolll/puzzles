namespace Pzl.Tools.Queues;

public class Dequeue<T>(IEnumerable<T>? collection = null)
{
    private readonly LinkedList<T> _list = new(collection ?? []);
    public T First => _list.First!.Value;
    public T Last => _list.Last!.Value;

    public T PopLeft()
    {
        var v = _list.First!.Value;
        _list.RemoveFirst();
        return v;
    }

    public T Pop()
    {
        var v = _list.Last!.Value;
        _list.RemoveLast();
        return v;
    }

    public void AppendLeft(T value) => _list.AddFirst(value);
    public void AppendRight(T value) => _list.AddLast(value);

    public int Count => _list.Count;

    public IEnumerable<T> Items()
    {
        LinkedListNode<T>? current = _list.First;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    public bool IsEmpty => _list.Count == 0;
}