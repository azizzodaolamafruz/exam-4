
public class Stack<T>
{
    private List<T> _list = new List<T>();

    public int Count
    {
        get { return _list.Count; }
    }

    public void Push(T item)
    {
        _list.Add(item);
    }

    public T Pop()
    {
        if (_list.Count == 0)
        {
            return default(T);
        }

        T item = _list[_list.Count - 1];

        _list.RemoveAt(_list.Count - 1);

        return item;
    }

    public T Peek()
    {
        if (_list.Count == 0)
        {
            return default(T);
        }

        return _list[_list.Count - 1];
    }
}