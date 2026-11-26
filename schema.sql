-- Run in the Supabase SQL Editor (test project only while recording).
-- Then expose the `transactions` table through the Data API in the
-- Supabase dashboard so the C# client can reach it.

create table if not exists public.transactions (
  id            bigint generated always as identity primary key,
  plaid_transaction_id text unique,
  transaction_date date not null,
  merchant_name text,
  amount        numeric(12, 2) not null,
  ai_category   text,
  user_category text,
  reviewed      boolean not null default false,
  created_at    timestamptz not null default now()
);

-- One test row so Part 1 has something to review on camera.
-- Delete it before connecting real (Sandbox) data.
insert into public.transactions
  (plaid_transaction_id, transaction_date, merchant_name, amount, ai_category)
values
  ('sandbox-test-001', current_date, 'Walmart', 42.17, 'Groceries')
on conflict (plaid_transaction_id) do nothing;
