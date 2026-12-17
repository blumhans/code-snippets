using Data;

namespace WithDecoratorUsingScrutorWeb.Services;

public class HomeContentService : IHomeContentService
{
    private readonly IDataProvider _dataProvider;

    public HomeContentService(IDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    public async Task<string> GetContentAsync()
    {
        string content = await _dataProvider.GetDataAsync();
        return content;
    }
}
