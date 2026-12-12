using PersonalFinanceManager.Interfaces;

namespace PersonalFinanceManager.Tests;

public class InMemoryStorage<T> : IDataStorage<T> where T : new()
{
    private T _data;

    public InMemoryStorage()
    {
        _data = new T();
    }

    public InMemoryStorage(T initialData)
    {
        _data = initialData;
    }

    public int SaveCount { get; private set; }

    public T Load()
    {
        return _data;
    }

    public void Save(T data)
    {
        _data = data;
        SaveCount++;
    }
}
