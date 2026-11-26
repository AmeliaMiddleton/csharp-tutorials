namespace GeekAmu.Transactions;

/// <summary>The console implementation of <see cref="IReviewView"/>.</summary>
public sealed class ConsoleReviewView : IReviewView
{
    public void ShowTransaction(Transaction transaction, string? suggestedCategory)
    {
        Console.WriteLine();
        Console.WriteLine($"{transaction.TransactionDate:yyyy-MM-dd}  {transaction.MerchantName}  ${transaction.Amount:F2}");
        Console.WriteLine($"AI suggests: {suggestedCategory ?? "(none yet)"}");
    }

    public string? PromptForCategory()
    {
        Console.Write("Accept? Enter = yes, or type a category, or 's' to skip: ");
        return Console.ReadLine()?.Trim();
    }

    public void ShowSavedAs(string category)
    {
        Console.WriteLine($"Saved as: {category}");
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }
}
