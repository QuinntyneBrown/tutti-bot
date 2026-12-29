# 61 · Where the fifteen minutes went

## Two clocks
Two videos landed twenty seconds apart.
Another took almost fifteen minutes.
Did Tutti spend that time waiting?
Let's follow one film from the first command to the final push.

## The sample
Open the timing report and choose the handoff view.
Each bar represents one successful job.
The median is just under twelve minutes.
The gaps between ordinary jobs are measured in milliseconds.

## Handoffs
Select episode sixteen.
The previous job finished at forty three minutes past four.
Forty seven milliseconds later, this one was running.
That gap includes the handoff. It cannot explain fifteen minutes.

## The first cut
Follow the timeline down to the first render.
The agent checked the code and ran a browser test.
It fixed a directory problem, built slides and reviewed frames.
The first cut was ready more than five minutes before the end.

## A second pass
A detail mattered. Which approval did the owner choose first?
The agent corrected the explanation and verified the new cut.
Now open seventeen. A screenshot revealed the outcome too early.
The agent moved it, then had to reconcile a competing push.

## Timing the reveal
Here is the actual test screen. The request has expired.
Show this only after explaining the deadline check.

## Different films
Choose the comparison tab. Look at the length of each film.
The first group has three times as many narration cues.
The shorter films arrived in a burst, in reverse order.
The spacing between commits tells us when work landed.
It cannot tell us when writing or rendering began.

## Controlled replay
To isolate the renderer, I replayed sixteen on this machine.
Same script, same slides, same encoder, fresh speech cache.
The first run took two minutes and thirty nine seconds.
With speech cached, the next took forty one seconds.
Other work overlapped, so treat these as samples.

## Dependency graph
Open the dependency code. Follow the word after.
Our template made each film depend on the previous one.
Tutti turned those links into job prerequisites.
Even a worker with eight slots could take only one ready film.

## Worker
Look at the worker loop. It asks for another eligible job.
When there is none, it returns.
For each ready film, the worker prepares a workspace.
It then launches a new agent process with its own instructions.

## Workspace
Read these two instructions together.
The worker says to stay inside its workspace.
Our prompt says to use a different checkout.
Three jobs reported that conflict.
The monitor retried them, but the instructions still disagreed.

## Batch design
Give each job its own checkout and a small source packet.
Have the agent draft several scripts in one pass.
Approve the story and screenshot order before encoding.
Then let the renderer handle the batch.

## Publishing
Start with two isolated workers and measure memory pressure.
Give each its own temporary files and speech cache.
One publisher should verify the outputs and push in order.
That keeps a separate commit for every finished film.

## Measure the change
Run the same inputs both directly and through Tutti.
Keep the cache state and worker count equal.
Record each stage, including retries and publication.
Compare verified films per hour, then check the narration.

## Takeaway
The longest wait was inside the work we assigned.
Shorten the repeated work. Keep the checks that caught mistakes.
