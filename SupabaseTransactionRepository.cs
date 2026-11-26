using Supabase;

namespace GeekAmu.Transactions;

/// <summary>
/// The Supabase implementation of <see cref="ITransactionRepository"/>.
/// This is the only file that knows about Supabase.
/// </summary>
public sealed class SupabaseTransactionRepository : ITransactionRepository
{
    private readonly Supabase.Client _client;

    public SupabaseTransactionRepository(Supabase.Client client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<Transaction>> GetUnreviewedAsync()
    {
        var response = await _client
            .From<Transaction>()
            .Where(t => t.Reviewed == false)
            .Get();

        return response.Models;
    }

    public async Task UpsertAsync(Transaction transaction)
    {
        await _client.From<Transaction>().Upsert(transaction);
    }
}
