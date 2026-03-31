namespace IplMerchStore.Application.Interfaces;

public interface ISearchService
{
    Task<IEnumerable<string>> GetSuggestionsAsync(string query);
}
