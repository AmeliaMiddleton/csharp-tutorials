# GeekAmu Transactions — C# console + Supabase (Part 1 starter)

A starter for Amelia's project: a C# console app that reads transactions
from Supabase, shows the AI-suggested category, and lets her accept or
correct it in the console. This is Part 1 only — console talking straight
to Supabase. Plaid, the AI call, and the ASP.NET Core API are later videos.

**Status: draft scaffold, not built or run here.** There is no .NET SDK in
this workspace, so this code has not been compiled. Treat it as a starting
point to open in Visual Studio / VS Code with the .NET SDK and fix any
API differences against the installed `supabase` package version.

## 1. Create the table in Supabase

In the Supabase dashboard, open the SQL Editor and run `schema.sql`
in this folder. Then go to **Authentication / API / Data API** (the
dashboard location varies by version) and make sure the `transactions`
table is exposed through the Data API.

## 2. Create the console project

```bash
dotnet new console -n GeekAmu.Transactions
cd GeekAmu.Transactions
dotnet add package supabase
```

Then copy `Program.cs` and `Transaction.cs` from this folder into the
new project, replacing the generated `Program.cs`.

## 3. Keys — never in code, never on screen

Set these as environment variables (or `dotnet user-secrets`):

```bash
SUPABASE_URL=https://YOUR-PROJECT.supabase.co
SUPABASE_KEY=YOUR-KEY
```

- Use a **test Supabase project** and **Plaid Sandbox** data only while
  recording. No real bank data on camera.
- Do not commit keys, and do not show the terminal / environment
  variables on screen.

## 4. Run

```bash
dotnet run
```

The loop lists unreviewed transactions, shows merchant, amount, date
and the current `ai_category`, and asks: accept (Enter / `y`), type a
different category, or skip (`s`). Corrections are written back to
Supabase with `reviewed = true`.

## What is NOT in this starter yet (marked TODO in Program.cs)

- **Plaid fetch** — Part 3. Use Plaid Sandbox (`/transactions/sync`)
  and the community `Going.Plaid` package; no official .NET Plaid SDK.
- **AI categorization** — Part 4. The stub `SuggestCategoryAsync` is
  where the OpenAI API call goes (cheap model, e.g. gpt-4o-mini, is
  plenty for "Walmart → Groceries"). Your C# code calls the API;
  ChatGPT never touches Plaid or Supabase directly.
- **Your own ASP.NET Core API** in front of Supabase — Part 2, so the
  console talks to your API instead of Supabase directly and keys stay
  server-side.

## Video outline for Part 1

1. Create the `transactions` table (show `schema.sql`)
2. `dotnet new console`, add the `supabase` package
3. Connect with URL + key from environment variables
4. Insert one test transaction, read it back
5. The review loop: accept / correct a category, write it back
