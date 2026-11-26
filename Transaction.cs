using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace GeekAmu.Transactions;

/// <summary>A row in the Supabase <c>transactions</c> table.</summary>
[Table("transactions")]
public class Transaction : BaseModel
{
    [PrimaryKey("id", false)]
    public long Id { get; set; }

    [Column("plaid_transaction_id")]
    public string? PlaidTransactionId { get; set; }

    [Column("transaction_date")]
    public DateOnly TransactionDate { get; set; }

    [Column("merchant_name")]
    public string? MerchantName { get; set; }

    [Column("amount")]
    public decimal Amount { get; set; }

    [Column("ai_category")]
    public string? AiCategory { get; set; }

    [Column("user_category")]
    public string? UserCategory { get; set; }

    [Column("reviewed")]
    public bool Reviewed { get; set; }
}
