// Composition root: this file only wires things together.
// It knows the concrete classes; everything else only knows interfaces.
// To swap a piece (real AI suggester, a different view, a different
// store), change these few lines and nothing else.
//
// Draft scaffold — not compiled here (no .NET SDK in this workspace).
// If the installed `supabase` package version changes an API name,
// fix it against that version's docs before recording.

using Supabase;
using GeekAmu.Transactions;

var url = Environment.GetEnvironmentVariable("SUPABASE_URL");
var key = Environment.GetEnvironmentVariable("SUPABASE_KEY");

if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(key))
{
    Console.WriteLine("Set SUPABASE_URL and SUPABASE_KEY first (see README.md).");
    return;
}

var client = new Supabase.Client(url, key, new SupabaseOptions { AutoConnectRealtime = false });
await client.InitializeAsync();

ITransactionRepository repository = new SupabaseTransactionRepository(client);
IReviewView view = new ConsoleReviewView();
ICategorySuggester suggester = new StubCategorySuggester();
IReviewController controller = new ReviewController(repository, view, suggester);

await controller.RunAsync();
