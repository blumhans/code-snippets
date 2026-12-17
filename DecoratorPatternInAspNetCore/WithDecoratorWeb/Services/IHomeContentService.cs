namespace WithDecoratorWeb.Services;

public interface IHomeContentService
{
    Task<string> GetContentAsync();
}