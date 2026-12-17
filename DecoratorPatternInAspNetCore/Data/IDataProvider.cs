namespace Data;

public interface IDataProvider
{
    Task<string> GetDataAsync();
}