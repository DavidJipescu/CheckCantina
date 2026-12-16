using System.Collections;

namespace ExampleConsoleApp.Lists;

public class ArrayList<T> : IEnumerable<T>
{
    private T[] _buffer = new T[1];
    public int Length { get; private set; }
    public int Capacity => _buffer.Length;

    public void Add(T value)
    {
        if (Capacity <= Length)
        {
            var newBuffer = new T[2 * Capacity];
            _buffer.CopyTo(newBuffer);
            _buffer = newBuffer;
        }
        
        _buffer[Length++] = value;
    }
    
    public T Get(int index) => _buffer[index];
    public T this[int index] => _buffer[index];
    public IEnumerator<T> GetEnumerator() => new ArrayListEnumerator<T>(this);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}