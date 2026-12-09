# Contributing to Pit Wall

Thanks for helping make Pit Wall better. Most help comes as corrections to dates and session times, and those matter as much as code.

By taking part, you agree to follow the [Code of Conduct](CODE_OF_CONDUCT.md).

## Ways to help

| You want to… | Do this |
|---|---|
| Fix a wrong date, session time, circuit, TV channel or driver line-up | Open a [Schedule correction](https://github.com/KabobSaget/pit-wall/issues/new?template=schedule-correction.yml) issue with a link to the official source |
| Report something that doesn't work | Open a [Bug report](https://github.com/KabobSaget/pit-wall/issues/new?template=bug-report.yml) |
| Suggest a feature or a new series | Open a [Feature or series request](https://github.com/KabobSaget/pit-wall/issues/new?template=feature-request.yml) |
| Report a security problem | Report it privately, as described in the [Security Policy](SECURITY.md). Please don't open a public issue |
| Send a note without a GitHub account | Use the **Contact** tab in [Pit Wall](https://pitwall.pixelpeaktools.com/#contact) |

## Schedule corrections

Accuracy is Pit Wall's whole job, so every change to a date or time needs a source.

- **Use official sources:** the series, the circuit, the governing body or the broadcaster. News sites are fine as a pointer, but please link the official page too.
- **Enter times in the time zone the series publishes them in**, usually the track's local time or US Eastern. Pit Wall converts them for each visitor.
- **Times marked ≈ are expected times**, based on the previous year's timetable at the same track. Replace them as soon as the series publishes official times.
- **Provisional rounds** can still move. Say so in your issue or pull request if the series hasn't confirmed a date.

A weekly [schedule check](tools/ScheduleCheck/README.md) also flags calendar changes in a `schedule-check` issue. Help reviewing those is welcome.

## Changing the code

Pit Wall is a single self-contained file, `index.html`, with its HTML, CSS and JavaScript together. There's no build step and nothing to install.

1. Fork the repository and create a branch, for example `fix-barber-times`.
2. Open `index.html` in a browser and make your change.
3. Check your change:
   - Click through the tabs you touched, with the browser's developer console open. There should be no errors.
   - Check a phone-sized screen (about 390 px wide) as well as desktop. Nothing should scroll sideways.
   - Check that keyboard navigation and screen-reader labels still work for anything you added.
4. Keep each pull request to one fix or feature, and fill in the pull request checklist.

The C# schedule check in `tools/ScheduleCheck` needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). Its README explains how to run it.

## Style

- **Writing:** plain, friendly and short. Use sentence case for headings and buttons, and write dates and times the way each series announces them.
- **Code:** match the style around your change. Keep it dependency-free: no frameworks, build tools or trackers.
- **Data:** keep each series' events in the same format as the rows around them.

## License

Pit Wall is licensed under the [Apache License 2.0](LICENSE). Under section 5 of that license, anything you submit for inclusion is licensed under the same terms, unless you clearly say otherwise.
