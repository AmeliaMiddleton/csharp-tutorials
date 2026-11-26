namespace GeekAmu.Transactions;

/// <summary>
/// The View: everything the user sees and types. It does no logic —
/// it only shows things and reads answers. A different View (a web page,
/// a test double) can replace the console without touching the Controller.
/// </summary>
public interface IReviewView
{
    void ShowTransaction(Transaction transaction, string? suggestedCategory);
    string? PromptForCategory();
    void ShowSavedAs(string category);
    void ShowMessage(string message);
}
