namespace GeekAmu.Transactions;

/// <summary>
/// Placeholder suggester: suggests nothing yet, so the review loop still
/// works end to end. TODO (Part 4): replace with an OpenAI-backed
/// suggester that sends merchant + amount to the API and returns a category.
/// The Controller only knows <see cref="ICategorySuggester"/>, so swapping
/// this class changes nothing else.
/// </summary>
public sealed class StubCategorySuggester : ICategorySuggester
{
    public Task<string?> SuggestAsync(Transaction transaction)
    {
        return Task.FromResult<string?>(null);
    }
}
