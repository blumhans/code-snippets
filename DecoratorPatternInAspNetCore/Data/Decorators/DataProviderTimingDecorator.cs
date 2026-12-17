using System.Diagnostics;

namespace Data.Decorators;

public class DataProviderTimingDecorator : IDataProvider
{
    private readonly IDataProvider _decoratee;

    public DataProviderTimingDecorator(IDataProvider decoratee)
    {
        _decoratee = decoratee;
    }


    public async Task<string> GetDataAsync()
    {
        Stopwatch stopWatch = new Stopwatch();
        stopWatch.Start();
        string content = await _decoratee.GetDataAsync();
        stopWatch.Stop();

        TimeSpan ts = stopWatch.Elapsed;

        string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                                            ts.Hours, ts.Minutes, ts.Seconds,
                                            ts.Milliseconds / 10);
        Console.WriteLine("GetData costs: " + elapsedTime);

        return content;
    }

}
