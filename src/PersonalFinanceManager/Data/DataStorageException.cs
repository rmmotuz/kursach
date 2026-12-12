namespace PersonalFinanceManager.Data;

public class DataStorageException : Exception
{
    public DataStorageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
