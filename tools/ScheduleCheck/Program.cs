// Pit Wall schedule checker
// Copyright 2026 Pixel Peak Tools · SPDX-License-Identifier: Apache-2.0
// ---------------------------------------------------------------------------
// Runs weekly in GitHub Actions (.github/workflows/schedule-check.yml).
// It never edits index.html. It only reports what may need a human look:
//
//   1. F1: compares Pit Wall's F1 race dates with the Jolpica F1 API
//      (the free, open successor to the Ergast API).
//   2. Every series in sources.json: reads the 2027 season article on
//      Wikipedia, collects the dates in its tables and compares them with
//      last week's list. Added or removed dates usually mean a calendar change.
//
// Output: a Markdown report (for the GitHub issue), an updated state file
// (so next week's run has something to compare with) and "changes=true|false"
// for the workflow.
//
// Usage:
//   dotnet run --project tools/ScheduleCheck -- \
//     --site index.html --sources tools/ScheduleCheck/sources.json \
//     --state .github/schedule-check/state.json --report schedule-report.md
// ---------------------------------------------------------------------------

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

var opt = Options.Parse(args);
var report = new Report();
using var http = Http.Create();

// ---- 1. Read Pit Wall's own events ------------------------------------------
var site = File.ReadAllText(opt.Site);
var rows = SiteRows.Read(site);
report.Line($"Read **{rows.Count}** events from `{Path.GetFileName(opt.Site)}` " +
            $"({rows.Select(r => r.Series).Distinct().Count()} series in the standard row format).");

// ---- 2. Load last run's state ------------------------------------------------
var state = State.Load(opt.State);
var sources = Sources.Load(opt.Sources);

// ---- 3. F1 against the Jolpica API ------------------------------------------
await F1Check.RunAsync(http, rows, sources.Season, report);

// ---- 4. Wikipedia season articles -------------------------------------------
foreach (var page in sources.Pages)
    await PageCheck.RunAsync(http, page, rows, sources.Season, state, report);

// ---- 5. Write outputs ------------------------------------------------------
state.Save(opt.State);
File.WriteAllText(opt.Report, report.Render(sources.Season));
Console.WriteLine(report.Render(sources.Season));

var outFile = Environment.GetEnvironmentVariable("GITHUB_OUTPUT");
if (!string.IsNullOrEmpty(outFile))
    File.AppendAllText(outFile, $"changes={(report.HasChanges ? "true" : "false")}\n");

return 0;

// ===========================================================================

sealed record Options(string Site, string Sources, string State, string Report)
{
    public static Options Parse(string[] a)
    {
        string Get(string name, string fallback)
        {
            var i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : fallback;
        }
        return new Options(
            Get("--site", "index.html"),
            Get("--sources", "tools/ScheduleCheck/sources.json"),
            Get("--state", ".github/schedule-check/state.json"),
            Get("--report", "schedule-report.md"));
    }
}

/// <summary>One event row from index.html: ["ser", rd, "name", "circuit", "city", "country", "start", "end", "flags"].</summary>
sealed record Row(string Series, string Round, string Name, string Circuit, string Start, string End);

static class SiteRows
{
    // Matches the standard 9-field rows. Series stored in compact form inside
    // index.html (MotoGP, Supercars, GT World Challenge America/GT America)
    // are not matched; the Wikipedia check still covers them.
    static readonly Regex RowRx = new(
        "\\[\\s*\"([a-z0-9]+)\"\\s*,\\s*\"?([^\",\\]]*)\"?\\s*,\\s*\"([^\"]*)\"\\s*,\\s*\"([^\"]*)\"\\s*,\\s*\"[^\"]*\"\\s*,\\s*\"[^\"]*\"\\s*,\\s*\"(\\d{4}-\\d\\d-\\d\\d)\"\\s*,\\s*\"(\\d{4}-\\d\\d-\\d\\d)\"",
        RegexOptions.Compiled);

    public static List<Row> Read(string html) =>
        RowRx.Matches(html)
             .Select(m => new Row(m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value,
                                  m.Groups[4].Value, m.Groups[5].Value, m.Groups[6].Value))
             .ToList();
}

static class Http
{
    public static HttpClient Create()
    {
        var h = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All })
        { Timeout = TimeSpan.FromSeconds(30) };
        // Wikipedia and Jolpica ask automated clients to identify themselves.
        h.DefaultRequestHeaders.UserAgent.ParseAdd(
            "PitWallScheduleCheck/1.0 (+https://pitwall.pixelpeaktools.com; pitwall@pixelpeaktools.com)");
        return h;
    }

    /// <summary>GET with one retry. Returns (status, body); body is null on failure.</summary>
    public static async Task<(HttpStatusCode? Status, string? Body)> GetAsync(HttpClient h, string url)
    {
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            try
            {
                using var res = await h.GetAsync(url);
                if (res.StatusCode == HttpStatusCode.NotFound) return (res.StatusCode, null);
                if (res.IsSuccessStatusCode) return (res.StatusCode, await res.Content.ReadAsStringAsync());
                if (attempt == 2) return (res.StatusCode, null);
            }
            catch (Exception) when (attempt == 1) { }
            catch (Exception) { return (null, null); }
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
        return (null, null);
    }
}

static class F1Check
{
    public static async Task RunAsync(HttpClient http, List<Row> rows, int season, Report report)
    {
        var ours = rows.Where(r => r.Series == "f1" && int.TryParse(r.Round, out _) && r.End.StartsWith($"{season}-"))
                       .ToDictionary(r => int.Parse(r.Round));
        var url = $"https://api.jolpi.ca/ergast/f1/{season}.json?limit=100";
        var (status, body) = await Http.GetAsync(http, url);
        if (body is null)
        {
            report.Problem($"F1: couldn't read the Jolpica API ({(status is null ? "no response" : $"HTTP {(int)status.Value}")}). F1 dates weren't compared this week.");
            return;
        }

        var races = JsonNode.Parse(body)?["MRData"]?["RaceTable"]?["Races"]?.AsArray();
        if (races is null || races.Count == 0)
        {
            report.Info($"F1: Jolpica has no {season} races yet.");
            return;
        }

        var lines = new List<string>();
        foreach (var race in races)
        {
            if (race is null) continue;
            var round = int.Parse(race["round"]!.GetValue<string>());
            var name = race["raceName"]?.GetValue<string>() ?? "?";
            var date = race["date"]?.GetValue<string>() ?? "";
            if (!ours.TryGetValue(round, out var mine))
                lines.Add($"- Round {round} **{name}** ({date}) is in the official data but not in Pit Wall.");
            else if (mine.End != date)
                lines.Add($"- Round {round} **{name}**: official race date **{date}**, Pit Wall has **{mine.End}** ({mine.Name}).");
        }
        foreach (var r in ours.Keys.Where(k => races.All(x => x?["round"]?.GetValue<string>() != k.ToString())))
            lines.Add($"- Round {r} **{ours[r].Name}** is in Pit Wall but not in the official data.");

        if (lines.Count == 0)
            report.Info($"F1: all {races.Count} race dates match the official data.");
        else
            report.Change($"F1 race dates ({lines.Count} to check)", lines,
                          "Source: [Jolpica F1 API](https://api.jolpi.ca/ergast/f1/" + season + ".json)");
    }
}

static class PageCheck
{
    static readonly string Months = "January|February|March|April|May|June|July|August|September|October|November|December";
    // "7 March", "5–7 March", "March 7", "March 5–7", "2027-03-07"
    static readonly Regex DateRx = new(
        $@"\b(\d{{1,2}}(?:\s*[–-]\s*\d{{1,2}})?\s+(?:{Months}))\b|\b((?:{Months})\s+\d{{1,2}}(?:\s*[–-]\s*\d{{1,2}})?)\b|\b(\d{{4}}-\d\d-\d\d)\b",
        RegexOptions.Compiled);
    static readonly Regex TableRx = new(@"<table[^>]*wikitable[^>]*>.*?</table>", RegexOptions.Compiled | RegexOptions.Singleline);
    static readonly Regex CellEndRx = new(@"</t[dh]>|<br\s*/?>", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    static readonly Regex StripRx = new(@"<(script|style|sup)[^>]*>.*?</\1>|<[^>]+>", RegexOptions.Compiled | RegexOptions.Singleline);
    static readonly Regex FirstRowRx = new(@"<tr[^>]*>.*?</tr>", RegexOptions.Compiled | RegexOptions.Singleline);
    // A race calendar's header row names a date column and a place or race column. Other tables
    // (driver changes, results, media deals) are skipped, so a date in them can't raise a false alarm.
    static readonly Regex DateHeadRx = new(@"\bDates?\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    static readonly Regex PlaceHeadRx = new(@"\b(Track|Circuit|Venue|Location|Race|Round|Rnd|Event)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    static bool IsCalendar(string table)
    {
        var head = FirstRowRx.Match(table);
        if (!head.Success) return false;
        var text = WebUtility.HtmlDecode(StripRx.Replace(head.Value, " "));
        return DateHeadRx.IsMatch(text) && PlaceHeadRx.IsMatch(text);
    }

    /// <summary>"7 March", "5–7 March", "March 5–7" or "2027-03-07" as a date in the season (the last day of a range).</summary>
    static DateOnly? ToDate(string d, int season)
    {
        if (DateOnly.TryParseExact(d, "yyyy-MM-dd", out var iso)) return iso;
        var names = Months.Split('|');
        var month = Array.FindIndex(names, n => d.Contains(n, StringComparison.Ordinal)) + 1;
        var day = Regex.Matches(d, @"\d{1,2}").Select(m => int.Parse(m.Value)).LastOrDefault();
        if (month == 0 || day == 0) return null;
        try { return new DateOnly(season, month, day); } catch (ArgumentOutOfRangeException) { return null; }
    }

    public static async Task RunAsync(HttpClient http, PageSource page, List<Row> rows, int season, State state, Report report)
    {
        var url = "https://en.wikipedia.org/api/rest_v1/page/html/" + Uri.EscapeDataString(page.Title.Replace(' ', '_'));
        var link = "https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(page.Title.Replace(' ', '_'));
        var (status, html) = await Http.GetAsync(http, url);
        if (status == HttpStatusCode.NotFound) { report.Info($"{page.Series}: Wikipedia has no “{page.Title}” article yet."); return; }
        if (html is null) { report.Problem($"{page.Series}: couldn't read [{page.Title}]({link}) ({(status is null ? "no response" : $"HTTP {(int)status.Value}")})."); return; }

        // Only the tables (calendar and results); this skips "Retrieved 5 March" lines in the references.
        // Cell ends become " | " so a round number in one cell can't join the month in the next ("1 | March 7" is not "1 March").
        var tables = TableRx.Matches(html).Select(m => m.Value).ToList();
        var calendars = tables.Where(IsCalendar).ToList();
        if (calendars.Count > 0) tables = calendars;  // fall back to every table if no header looks like a calendar
        var text = string.Join("\n", tables.Select(t =>
            WebUtility.HtmlDecode(StripRx.Replace(CellEndRx.Replace(t, " | "), " "))));
        var dates = DateRx.Matches(text)
                          // ISO dates (group 3) stay as they are; ranges like "5 - 7 June" become "5–7 June"
                          .Select(m => m.Groups[3].Success ? m.Value : Regex.Replace(m.Value, @"\s*[–-]\s*", "–"))
                          .Select(d => Regex.Replace(d, @"\s+", " ").Trim())
                          .Distinct().OrderBy(d => d, StringComparer.Ordinal).ToList();
        if (dates.Count == 0) { report.Info($"{page.Series}: [{page.Title}]({link}) has no dated tables yet."); return; }

        var before = state.Get(page.Series);
        state.Set(page.Series, page.Title, dates);
        if (before is null) { report.Info($"{page.Series}: first run, saved {dates.Count} dates from [{page.Title}]({link}) to compare next week."); return; }

        var added = dates.Except(before).ToList();
        var removed = before.Except(dates).ToList();
        if (added.Count == 0 && removed.Count == 0) { report.Info($"{page.Series}: no date changes on [{page.Title}]({link})."); return; }

        // A new date that already falls inside one of Pit Wall's race weekends needs no action.
        var mine = rows.Where(r => r.Series == page.Series && r.Start.StartsWith($"{season}-")).ToList();
        bool Covered(string d) => ToDate(d, season) is { } x && mine.Any(r =>
            DateOnly.Parse(r.Start) <= x && x <= DateOnly.Parse(r.End));
        var covered = added.Where(Covered).ToList();
        added = added.Except(covered).ToList();
        if (added.Count == 0 && removed.Count == 0)
        {
            report.Info($"{page.Series}: new dates on [{page.Title}]({link}) ({string.Join(", ", covered)}) already fall inside Pit Wall's race weekends.");
            return;
        }

        var lines = new List<string>();
        if (added.Count > 0) lines.Add("- New dates: " + string.Join(", ", added));
        if (covered.Count > 0) lines.Add("- Also new, but already inside Pit Wall's race weekends: " + string.Join(", ", covered));
        if (removed.Count > 0) lines.Add("- Dates no longer listed: " + string.Join(", ", removed));
        if (mine.Count > 0)
            lines.Add("- Pit Wall currently has: " + string.Join("; ", mine.Select(r => $"{r.Round} {r.Name} {r.Start} to {r.End}")));
        report.Change($"{page.Series}: dates changed on Wikipedia", lines, $"Source: [{page.Title}]({link})");
    }
}

sealed record PageSource(string Series, string Title);
sealed record Sources(int Season, List<PageSource> Pages)
{
    public static Sources Load(string path)
    {
        var j = JsonNode.Parse(File.ReadAllText(path))!;
        var pages = j["pages"]!.AsArray()
                      .Select(p => new PageSource(p!["series"]!.GetValue<string>(), p["title"]!.GetValue<string>()))
                      .ToList();
        return new Sources(j["season"]!.GetValue<int>(), pages);
    }
}

sealed class State
{
    readonly JsonObject root;
    State(JsonObject r) => root = r;

    public static State Load(string path) =>
        new(File.Exists(path) ? (JsonNode.Parse(File.ReadAllText(path)) as JsonObject ?? new JsonObject()) : new JsonObject());

    // Bump when the way dates are read changes, so saved lists from the old method aren't compared.
    const int Format = 2;

    public List<string>? Get(string series) =>
        root["pages"]?[series]?["format"]?.GetValue<int>() == Format
            ? root["pages"]?[series]?["dates"]?.AsArray().Select(d => d!.GetValue<string>()).ToList()
            : null;

    public void Set(string series, string title, List<string> dates)
    {
        var pages = root["pages"] as JsonObject ?? new JsonObject();
        root["pages"] = pages;
        pages[series] = new JsonObject
        {
            ["title"] = title,
            ["checked"] = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            ["format"] = Format,
            ["dates"] = new JsonArray(dates.Select(d => (JsonNode)JsonValue.Create(d)!).ToArray())
        };
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
}

sealed class Report
{
    readonly List<string> intro = [], changes = [], info = [], problems = [];
    public bool HasChanges => changes.Count > 0;

    public void Line(string s) => intro.Add(s);
    public void Info(string s) => info.Add("- " + s);
    public void Problem(string s) => problems.Add("- " + s);
    public void Change(string title, List<string> lines, string source) =>
        changes.Add($"### {title}\n\n{string.Join("\n", lines)}\n\n{source}");

    public string Render(int season)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"## Pit Wall schedule check: {season} season");
        sb.AppendLine();
        sb.AppendLine($"_Run {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC. Nothing was changed in the app: review each item and update `index.html` by hand._");
        sb.AppendLine();
        intro.ForEach(l => sb.AppendLine(l));
        sb.AppendLine();
        sb.AppendLine(HasChanges ? $"**{changes.Count} item(s) to review.**" : "**No schedule changes found.**");
        sb.AppendLine();
        changes.ForEach(c => { sb.AppendLine(c); sb.AppendLine(); });
        if (problems.Count > 0) { sb.AppendLine("### Couldn't check"); sb.AppendLine(); problems.ForEach(p => sb.AppendLine(p)); sb.AppendLine(); }
        if (info.Count > 0) { sb.AppendLine("<details><summary>Everything else</summary>"); sb.AppendLine(); info.ForEach(i => sb.AppendLine(i)); sb.AppendLine(); sb.AppendLine("</details>"); }
        return sb.ToString();
    }
}
