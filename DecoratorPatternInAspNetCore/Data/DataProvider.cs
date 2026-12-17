namespace Data;

public class DataProvider : IDataProvider
{
    public async Task<string> GetDataAsync()
    {           
        await Task.Delay(5000);   // Simulate this is a timeconsuming operation.

        return await Task.FromResult("This is the requested data.");
    }
}