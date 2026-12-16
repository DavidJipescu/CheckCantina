using System.Collections;

namespace ExampleConsoleApp.Lists;

public sealed class ArrayListEnumerator<T> : IEnumerator<T>
{
    private readonly ArrayList<T> _list;
    private int _index = -1;

    public ArrayListEnumerator(ArrayList<T> list)
    {
        _list = list;
    }

    public bool MoveNext()
    {
        _index++;
        
        return _index < _list.Length;
    }

    public void Reset()
    {
        _index = -1;
    }

    public T Current => _list[_index];

    object? IEnumerator.Current => Current;

    public void Dispose()
    {
    }
}