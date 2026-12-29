# 11 · Give a bot direction

## Start with the task
Your research bot keeps missing the weekly price check.

## Write standing instructions
Open Bots, choose Scout, then choose Set up.
Choose Profile and find Standing instructions (Markdown).
Enter: Compare public prices every Friday. Cite each source.
Choose Save. The saved text guides Scout on later wake-ups.

## Keep goals exact
Choose Goals, then Add goal.
Set Title to Renew the insurance.
Set Description to Compare three public quotes by Friday.
Keep Status as Active, then choose Save goal.
The goal appears in Scout’s list with its exact text.

## Follow the save
The profile form sends PUT /api/bots/{id} to the host.
BotService checks the fields, then updates the bot store.
The host publishes a bots change so views can refresh.
Goals uses POST /api/bots/{id}/goals.
SqliteGoalStore saves the exact bot-owned goal.
A restart keeps it. Vector memory search is not involved.

## Build the next prompt
When Scout wakes, ContextBuilder gathers the owner’s instructions.
GoalsSection adds every active goal and recent progress notes.
Paused and done goals stay out of the prompt.
The model sees direction; it does not own these records.

## Check the active count
The Goals page shows active, paused and done totals.
Move a goal to Paused when it is not current.
Done goals remain stored but leave the prompt.

## Recover a refused goal
A title can be at most one hundred characters.
A description can be at most five hundred characters.
Only ten active goals are allowed for one bot.
If the eleventh is refused, pause or finish a goal first.
Your current goal remains saved; then add the new one as paused.

## Keep model changes reviewable
A proposed goal change can wait for owner approval.
Until you approve, the current goal stays unchanged.
A progress action adds a dated note without changing goal fields.
If the host is offline, Save is disabled; reconnect and retry.
A failed save keeps your text so you can try again.

## Check the result
Return to Goals and confirm Renew the insurance is Active.
After restart, the saved goal still appears in this local test.
Only owners edit them; the limit is eight thousand characters.
Use short, specific direction and review the result after a wake-up.
