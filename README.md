# GeekAmu Transactions — C# console + Supabase (Part 1 starter)

A starter for Amelia's project: a C# console app that reads transactions
from Supabase, shows the AI-suggested category, and lets her accept or
correct it in the console. This is Part 1 only — console talking straight
to Supabase. Plaid, the AI call, and the ASP.NET Core API are later videos.

**Status: draft scaffold, not built or run here.** There is no .NET SDK in
this workspace, so this code has not been compiled. Treat it as a starting
point to open in Visual Studio / VS Code with the .NET SDK and fix any
API differences against the installed `supabase` package version.

## MVC with an interface for every piece

The app is built as Model–View–Controller, and every piece hides behind
an interface, so each part can be swapped or reused without touching the
others. That is the point: write each function once, then reuse it in the
later videos (the API, Plaid, the real AI call) instead of rewriting it.

| Piece | Interface | Implementation | Job |
|---|---|---|---|
| Model | — | `Transaction.cs` | One row in the `transactions` table. Data only, no logic. |
| Model access | `ITransactionRepository` | `SupabaseTransactionRepository.cs` | Reads/writes transactions. The only file that knows Supabase. |
| View | `IReviewView` | `ConsoleReviewView.cs` | Everything shown and typed. No logic, only input/output. |
| Controller | `IReviewController` | `ReviewController.cs` | The review flow: fetch, suggest, ask, save. Talks to the other pieces only through their interfaces. |
| Reusable function | `ICategorySuggester` | `StubCategorySuggester.cs` | Suggests a category for a transaction. A stub for now; Part 4 swaps in the real AI call. |
| Wiring | — | `Program.cs` | Composition root: builds the concrete classes and hands them to the Controller. The only file that knows which implementations are in use. |

## SOLID, in this codebase

- **S — Single Responsibility:** each class does one job. The View never
  touches the database; the Controller never prints; the repository never
  decides a category.
- **O — Open/Closed:** add a new suggester (OpenAI in Part 4) or a new
  View without changing the Controller — it depends on interfaces, not
  on the classes.
- **L — Liskov Substitution:** any class that implements
  `ITransactionRepository`, `IReviewView`, or `ICategorySuggester` can
  stand in for any other, and the Controller still works.
- **I — Interface Segregation:** small, focused interfaces. The View
  interface has only show/prompt methods; the repository only
  read/write methods. Nothing is forced to depend on methods it does
  not use.
- **D — Dependency Inversion:** the Controller takes interfaces in its
  constructor. `Program.cs` supplies the concrete classes. High-level
  flow never depends on low-level details.

## What gets reused later

- `ITransactionRepository` + `SupabaseTransactionRepository` — Part 2
  (your own ASP.NET Core API) calls the same repository instead of
  talking to Supabase from the console.
- `ICategorySuggester` — Part 4 replaces the stub with the OpenAI call.
  The Controller and View do not change.
- `IReviewView` — a future web or API front end implements the same
  interface; the Controller still runs the same flow.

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

Then copy all the `.cs` files from this folder into the new project,
replacing the generated `Program.cs`.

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

## What is NOT in this starter yet

- **Plaid fetch** — Part 3. Use Plaid Sandbox (`/transactions/sync`)
  and the community `Going.Plaid` package; no official .NET Plaid SDK.
  It will feed the same `ITransactionRepository`, so the review loop
  does not change.
- **AI categorization** — Part 4. The stub `StubCategorySuggester` is
  where the OpenAI API call goes (cheap model, e.g. gpt-4o-mini, is
  plenty for "Walmart → Groceries"). Your C# code calls the API;
  ChatGPT never touches Plaid or Supabase directly.
- **Your own ASP.NET Core API** in front of Supabase — Part 2, so the
  console talks to your API instead of Supabase directly and keys stay
  server-side. The API reuses `ITransactionRepository` and
  `ICategorySuggester`.

## Video outline for Part 1

1. Create the `transactions` table (show `schema.sql`)
2. `dotnet new console`, add the `supabase` package
3. The MVC map: Model, View, Controller — and why every piece gets
   an interface (SOLID in one minute)
4. Connect with URL + key from environment variables
5. Insert one test transaction, read it back
6. The review loop: accept / correct a category, write it back
