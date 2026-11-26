namespace GeekAmu.Transactions;

/// <summary>
/// The reusable "brain" function: given a transaction, suggest a category.
/// Part 1 uses the stub. Part 4 swaps in an OpenAI-backed suggester and
/// nothing else changes, because every caller only knows this interface.
/// </summary>
public interface ICategorySuggester
{
    Task<string?> SuggestAsync(Transaction transaction);
}
