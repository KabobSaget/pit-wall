# Schedule check (C#)

A small .NET 10 console app that GitHub Actions runs every Monday to spot race-calendar changes Pit Wall may need. It **never edits the app**: it writes a report, and a person decides what to change in `index.html`.

## What it checks

| Check | Source | What it reports |
|---|---|---|
| F1 race dates | [Jolpica F1 API](https://github.com/jolpica/jolpica-f1), the open successor to the Ergast API | Any round whose race date differs from Pit Wall, or that is missing on either side |
| Every series in `sources.json` | That series' 2027 season article on Wikipedia | Dates added to or removed from the article's race-calendar tables since last week, next to Pit Wall's current dates |

Only calendar tables are read: tables whose header row has a **Date** column plus a race, round, track, circuit, venue, location or event column. Results, driver-change and other tables are skipped, so a date in one of them can't raise a false alarm. If a page has no table like that, every table is read.

A new date that already falls inside one of Pit Wall's race weekends for that series is listed as "already inside Pit Wall's race weekends" and doesn't open an issue on its own.

The first run saves a baseline, so the first week only reports "first run, saved N dates". Changes show up from the second run on. When the way dates are read changes, the saved dates are marked with a new format number and the next run starts a fresh baseline.

## Where results go

- **Run summary:** every run's report is on the workflow run page (Actions tab → Schedule check).
- **Issue:** when something needs a look, the workflow opens an issue labeled `schedule-check`, or comments on the open one. Close the issue once you've updated the app.
- **Saved dates:** `.github/schedule-check/state.json`, committed by the workflow.

## Run it yourself

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), then from the repository root:

```bash
dotnet run --project tools/ScheduleCheck -- --site index.html --report schedule-report.md
```

You can also start it any time from GitHub: **Actions → Schedule check → Run workflow**.

## Adding or removing a series

Edit `sources.json`. `series` is the series key used in `index.html` (for example `nxt` for Indy NXT) and `title` is the exact Wikipedia article title. When the 2028 season comes around, change `season` and the titles.

## Limits

- Wikipedia articles change for reasons other than the calendar. A new date usually means a calendar change, but always check the official series site before editing Pit Wall.
- Only F1 has a free official-data API, so it's the only series compared date by date.
- Session times aren't checked, only event dates.
