namespace GeekAmu.Transactions;

/// <summary>
/// The Controller: owns the review flow and nothing else.
/// It talks to the Model only through <see cref="ITransactionRepository"/>,
/// to the user only through <see cref="IReviewView"/>, and to the AI only
/// through <see cref="ICategorySuggester"/>. Swap any of the three and this
/// class does not change (Dependency Inversion — the D in SOLID).
/// </summary>
public sealed class ReviewController : IReviewController
{
    private readonly ITransactionRepository _repository;
    private readonly IReviewView _view;
    private readonly ICategorySuggester _suggester;

    public ReviewController(
        ITransactionRepository repository,
        IReviewView view,
        ICategorySuggester suggester)
    {
        _repository = repository;
        _view = view;
        _suggester = suggester;
    }

    public async Task RunAsync()
    {
        var pending = await _repository.GetUnreviewedAsync();

        if (pending.Count == 0)
        {
            _view.ShowMessage("Nothing to review — every transaction is already reviewed.");
            return;
        }

        foreach (var tx in pending)
        {
            var suggested = tx.AiCategory ?? await _suggester.SuggestAsync(tx);
            _view.ShowTransaction(tx, suggested);

            var answer = _view.PromptForCategory();

            if (string.Equals(answer, "s", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            tx.UserCategory = string.IsNullOrWhiteSpace(answer) ? suggested : answer;

            if (tx.UserCategory is null)
            {
                _view.ShowMessage("No category to save — skipped.");
                continue;
            }

            tx.AiCategory = suggested;
            tx.Reviewed = true;

            await _repository.UpsertAsync(tx);
            _view.ShowSavedAs(tx.UserCategory);
        }

        _view.ShowMessage("Done — all listed transactions reviewed.");
    }
}
