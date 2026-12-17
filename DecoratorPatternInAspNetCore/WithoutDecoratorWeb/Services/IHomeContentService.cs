namespace WithoutDecoratorWeb.Services;

public interface IHomeContentService
{
    Task<string> GetContentAsync();
}