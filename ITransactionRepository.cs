namespace GeekAmu.Transactions;

/// <summary>
/// Data access for the Model. The Controller only knows this interface,
/// never Supabase directly — so the storage can change (a test list, a
/// different database, the future API) without touching the Controller.
/// </summary>
public interface ITransactionRepository
{
    Task<IReadOnlyList<Transaction>> GetUnreviewedAsync();
    Task UpsertAsync(Transaction transaction);
}
