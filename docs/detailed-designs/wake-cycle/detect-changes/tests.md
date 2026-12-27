# Test scenarios: Detect changes and research times

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-004: Heartbeat checks

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-004-1 | 1 | I | Three active bots with default settings; advance the clock 5 minutes | Each bot's checks run once |
| TS-004-2 | 2 | I | No change since the markers; advance ten heartbeats | No wake-up and no job call in the Tutti double |
| TS-004-3 | 3 | I | One finished job; run checks with a crash before commit, then again | One wake-up; the marker advances only with it |
| TS-004-4 | 4 | I | Make one check throw while another has a change | The change is reported, the thrower's marker is unchanged and the failure is logged |

## L2-005: What the checks detect

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-005-1 | 1 | I | End action jobs as Succeeded, Failed and Cancelled, and a think job; run the check twice and ten heartbeats | One change for each action job, once; none for the think job and no further model call |
| TS-005-2 | 2 | I | Hold one job Running and silent for 30 min, one Running and printing, and one Queued and waiting for 10 min | One stalled change for the silent and the waiting job, with Tutti's message; none for the printing one |
| TS-005-3 | 3 | I | Write a file in two parts 1 s apart | One change after size and time stop moving |
| TS-005-4 | 4 | I | Let a follow-up date and a recheck time pass; run checks three times; reschedule | Reported once, then again only after rescheduling |

## L2-006: Event watchers

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-006-1 | 1 | I | Add a file to a watched folder and time it | A wake-up is saved within 2 s of settling |
| TS-006-2 | 2 | I | Report one job end by stream and by callback | One wake-up |
| TS-006-3 | 3 | I | Disable the watcher, add files, run a heartbeat | The files are found |
| TS-006-4 | 4 | I | Add a symbolic link pointing outside the folder | No wake-up; a log entry names the reason |

## L2-008: Scheduled research times

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-008-1 | 1 | I | Research time 08:00, no change; set the clock to 08:00 local | One wake-up |
| TS-008-2 | 2 | I | Stop the host across three research times; start | One wake-up |
| TS-008-3 | 3 | I | Use a time zone with a clock change; set times inside the skipped and the repeated hour | Each runs exactly once that day |
| TS-008-4 | 4 | I | No research times; advance 24 h | No wake-up |
| TS-008-5 | 5 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Limits | No sideways scroll at 360, 576, 768, 992 and 1200 px; the research time list, add control and watched folders are visible, unclipped and operable |
