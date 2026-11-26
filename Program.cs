// Part 1: C# console app + Supabase — review loop only.
// Plaid fetch and the AI categorization call are later parts; see README.md.
// Keys come from environment variables, never from code. Do not show them
// on screen while recording.
//
// Draft scaffold — not compiled here (no .NET SDK in this workspace).
// If the installed `supabase` package version changes an API name,
// fix it against that version's docs before recording.

using Supabase;

var url = Environment.GetEnvironmentVariable("SUPABASE_URL");
var key = Environment.GetEnvironmentVariable("SUPABASE_KEY");

if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(key))
{
    Console.WriteLine("Set SUPABASE_URL and SUPABASE_KEY first (see README.md).");
    return;
}

var client = new Client(url, key, new SupabaseOptions { AutoConnectRealtime = false });
await client.InitializeAsync();

var pending = await client
    .From<GeekAmu.Transactions.Transaction>()
    .Where(t => t.Reviewed == false)
    .Get();

if (pending.Models.Count == 0)
{
    Console.WriteLine("Nothing to review — every transaction is already reviewed.");
    return;
}

foreach (var tx in pending.Models)
{
    // TODO (Part 4): replace this stub with the real AI call.
    // Your C# code sends the merchant/amount to the OpenAI API and
    // writes the returned category into tx.AiCategory.
    var suggested = tx.AiCategory ?? await SuggestCategoryAsync(tx);

    Console.WriteLine();
    Console.WriteLine($"{tx.TransactionDate:yyyy-MM-dd}  {tx.MerchantName}  ${tx.Amount:F2}");
    Console.WriteLine($"AI suggests: {suggested ?? "(none yet)"}");
    Console.Write("Accept? Enter = yes, or type a category, or 's' to skip: ");
    var answer = Console.ReadLine()?.Trim();

    if (string.Equals(answer, "s", StringComparison.OrdinalIgnoreCase))
    {
        continue;
    }

    tx.UserCategory = string.IsNullOrWhiteSpace(answer) ? suggested : answer;
    tx.AiCategory = suggested;
    tx.Reviewed = true;

    await client.From<GeekAmu.Transactions.Transaction>().Upsert(tx);
    Console.WriteLine($"Saved as: {tx.UserCategory}");
}

Console.WriteLine();
Console.WriteLine("Done — all listed transactions reviewed.");

static Task<string?> SuggestCategoryAsync(GeekAmu.Transactions.Transaction tx)
{
    // TODO (Part 4): call the OpenAI API here and return the category.
    // Keep it out of Part 1 so the first video is just console + Supabase.
    return Task.FromResult<string?>(null);
}
