create table if not exists public.wellness_state (
 user_id uuid primary key references auth.users(id) on delete cascade,
 payload jsonb not null default '{}'::jsonb
);
alter table public.wellness_state enable row level security;
create policy "owner read" on public.wellness_state for select to authenticated using (auth.uid()=user_id);
create policy "owner insert" on public.wellness_state for insert to authenticated with check (auth.uid()=user_id);
create policy "owner update" on public.wellness_state for update to authenticated using (auth.uid()=user_id) with check (auth.uid()=user_id);
create policy "owner delete" on public.wellness_state for delete to authenticated using (auth.uid()=user_id);
