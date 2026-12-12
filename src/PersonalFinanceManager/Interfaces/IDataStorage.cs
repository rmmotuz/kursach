namespace PersonalFinanceManager.Interfaces;

public interface IDataStorage<T>
{
    T Load();

    void Save(T data);
}
