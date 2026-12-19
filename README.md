<p><img src="brand/pitwall-logo-dark.svg" alt="Pit Wall" width="380"></p>

# Pit Wall · Motorsport Calendar

**Every series. Every weekend. Every session.**

**Live app:** https://pitwall.pixelpeaktools.com/

Pit Wall is a free motorsport schedule tracker for fans who follow more than one series. It keeps every race weekend in one place: dates, circuits and sessions in your own time zone, where to watch, and one-tap adding to your phone or computer calendar. It covers the full 2027 season, with a recap of 2026.

It runs in any modern browser on phones, tablets and desktop PCs, and you can install it to your home screen or desktop like an app. There's no sign-up, no ads and no tracking.

![Pit Wall home screen on desktop, showing a live race weekend and the timing tower](screenshots/1-desktop-home-live.png)

---

## Why Pit Wall?

Following motorsport means juggling a dozen official websites, each with its own time zone, its own app and its own TV deal. Pit Wall puts them side by side so you can answer the questions that matter in seconds:

- **What's on this weekend, and when in *my* time?**
- **Where can I watch practice, qualifying and the race?**
- **What's next for each series I follow?**
- **How do I get the whole season into my calendar without typing it in?**

## Series covered

| Cars | Two wheels |
|---|---|
| Formula 1 | MotoGP |
| FIA World Endurance Championship (WEC) | MotoAmerica Superbike |
| IMSA WeatherTech SportsCar Championship | Isle of Man TT |
| IMSA Michelin Pilot Challenge | Tour de France *(cycling, included by request)* |
| IMSA VP Racing SportsCar Challenge | |
| NTT IndyCar Series | |
| INDY NXT by Firestone | |
| Lamborghini Super Trofeo North America | |
| NASCAR Cup Series | |
| GT World Challenge America, Europe, Asia and Australia | |
| GT America | |
| Super GT | |
| FIA GT World Cup (Macau) | |
| Supercars Championship | |

## Features

### Race schedule with full weekends
Every event opens into its weekend: free practice, Sprint qualifying, Sprints, qualifying and the race. Published session times are converted to your time zone. For 2027 rounds without official times yet, Pit Wall shows **expected times (marked ≈)** based on the 2026 official timetable at the same track, and replaces them as each series publishes its schedule.

### Where to watch, session by session
Each session row shows where it streams: Apple TV for F1, Peacock and YouTube for IMSA, FOX for IndyCar, FS1 and FS2 for Indy NXT, the network for each part of the NASCAR season, GT World on YouTube, TT+ for the Isle of Man TT and more. The **Watch** tab lists TV, free options and official live-timing apps for every series.

![Phone view of the British Grand Prix weekend, with expected session times and streaming services](screenshots/2-phone-weekend-sessions.png)

### Timing Tower and live state
The home screen shows an animated aerial race track: cars lap clockwise and peel into the pit lane for stops, around an infield lake with campers and a tailgate row outside the fence. It also has a countdown scoreboard for the next event and a **Timing Tower** with quick presets: *Next 5 races, This week, My Garage, USA, Europe, Middle East* and *Asia/Pacific*. When a weekend is underway, a red **LIVE NOW** light appears.

### Countdowns
A live countdown to the next green flag for every series you follow.

![Tablet view of the Countdowns tab](screenshots/3-tablet-countdowns.png)

### Add to your calendar
- **+ Cal** on any timed session adds just that session.
- **Add weekend (.ics)** adds the whole event.
- **Subscribe** adds a full season for one series, or every series you follow, in one file.
- **Google Calendar** links on every event.

The .ics files work with Apple Calendar (iPhone, iPad, Mac), Google Calendar (Android and web) and Outlook (Windows). Sessions whose times are still TBA are left out, so your calendar never holds made-up times.

![Desktop view of the Subscribe tab with season calendar downloads for each series](screenshots/5-desktop-subscribe.png)

### More tabs
| Tab | What it does |
|---|---|
| **Circuits** | Every venue, with the series that race there |
| **Race Weeks** | A season heatmap of the busiest weekends |
| **Countdowns** | A live countdown to the next green flag for every series |
| **Head-2-Head** | Compare two series' calendars and next races |
| **Standings** | Live F1 standings, plus links to every series' official tables |
| **2026 Recap** | Champions and season summaries |
| **My Drivers** | Search 840+ drivers and riders from the F1, MotoGP, Supercars and NASCAR Cup grids, the IndyCar line-up and the 2026 Indy NXT, IMSA WeatherTech, Michelin Pilot Challenge, VP Racing SportsCar Challenge, Lamborghini Super Trofeo North America, WEC and GT World Challenge America entry lists. Each profile shows the driver's current team and team website, their co-drivers and teammates (tap one to open their profile), a Wikipedia bio when one exists, and links to DriverDB, 51GT3, LapRaptor and Racing Sports Cars. ★ Follow a driver to keep their latest results (live for F1), next race and news in one place |
| **Watch** | TV, streaming and official live timing for every series |
| **News** | Official news pages for every series |
| **Picks** | Call the winner before each race |
| **Subscribe** | Add whole seasons to your calendar |
| **Contact** | Send feedback, report a wrong date or ask for a new series, and find the GitHub repository |
| **Glossary** | 30 racing terms, from apex to undercut |
| **Flags 101** | Race flags explained, with a quick quiz |

A **Menu** button beside the time-zone picker lists every section in alphabetical order, the tab bar and Timing Tower presets scroll sideways with arrow buttons, and a **TOP** button appears once you scroll down so you can jump back to the top.

![Phone view with the section menu open](screenshots/4-phone-menu.png)

### Built for every screen
Pit Wall adapts to phones, tablets and desktop monitors. Pick any time zone from the **Time Zone** selector in the top right, and every published time follows it.

---

## Install it like an app

Pit Wall is an installable web app, with its own home-screen icon and a full-screen view.

| Device | How to install |
|---|---|
| **iPhone / iPad** (Safari) | Tap **Share** → **Add to Home Screen** |
| **Android** (Chrome) | Tap **⋮** → **Install app** (or **Add to Home screen**) |
| **Windows / Mac** (Chrome or Edge) | Click the **install** icon in the address bar, or **⋮** → **Install Pit Wall** |

### Icons and thumbnails

All the icons are in the `icons/` folder:

| File | Used for |
|---|---|
| `apple-touch-icon.png` (180), `-167`, `-152`, `-120` | iPhone and iPad home screen |
| `ios-appstore-1024.png` | Master icon for App Store listings |
| `android-48` … `android-512.png` | Android launcher and install prompt |
| `android-maskable-192/512.png` | Android adaptive (round or squircle) icons |
| `favicon.ico`, `favicon-16/32/48.png` | Browser tabs and bookmarks |
| `desktop-256.png`, `windows-tile-310.png` | Desktop shortcuts and Windows tiles |
| `og-image.jpg` (1200×630) | Link-preview thumbnail when the site is shared |

Every icon uses the Pit Wall flag mark: a red flag on a dark slate tile.

### Brand and photos

| Folder | What's in it |
|---|---|
| `brand/` | The Pit Wall logo for dark and light backgrounds (`pitwall-logo-dark.svg`, `pitwall-logo-light.svg`), the flag mark on its own (`pitwall-mark.svg`) and the app icon source (`pitwall-app-icon.svg`) |
| `img/` | Race photos for the site: `hero.webp` (1600 px), `background.webp` (960 px, picked by smaller screens) and `hero-mobile.webp` (square, for phones) for the "Built for race weekends" section and the Contact tab photo, and `feature.webp` for the season strip under the track, the Circuits kerb banner and the Subscribe tab banner |

---

## Deploy on GitHub Pages

1. Copy these files to the root of your GitHub repository, keeping the folders:
   ```
   index.html
   manifest.webmanifest
   README.md
   brand/
   icons/
   img/
   screenshots/
   ```
2. In the repository, go to **Settings → Pages**, set the source to **Deploy from a branch**, then choose `main` and `/ (root)`.
3. After a minute the site is live at `https://<your-username>.github.io/<repository-name>/`.
4. If you move the site to a new address, update the `og:url` and `og:image` tags in `index.html` so link previews keep working.

Pit Wall is a single HTML file with no build step, no server and no database. Your settings (followed series, My Garage, picks, drivers) are saved only in your own browser.

## Data and accuracy

- Calendars come from the official series announcements: Formula 1/FIA, FIA WEC, IMSA, SRO Motorsports Group, INDYCAR, NASCAR, Supercars, the GT Association, Dorna/FIM, MotoAmerica, Isle of Man TT Races and A.S.O.
- Rounds marked **Provisional** can still move. Times marked **≈** are estimates until each series publishes its official timetable.
- Streaming and TV information is for the United States unless stated, and broadcast deals change. Always check the series' official site, linked on every event, before race day.
- Live F1 standings load from the public Jolpica (Ergast) API when the site is hosted online.
- To double-check a session time, use the series' official site or app, or [RACER's What's On](https://racer.com/watch/whats-on), a weekly guide to every series with start times (Eastern Time) and where to watch. Pit Wall links to both from the **Watch** tab.

- Every Monday a small C# program, the [schedule check](tools/ScheduleCheck/README.md), compares F1 race dates with the Jolpica API and watches each series' 2027 Wikipedia season article for date changes. When it finds something, it opens a GitHub issue to review. It never changes the app by itself.

Found a mistake? Open a [schedule correction](https://github.com/KabobSaget/pit-wall/issues/new?template=schedule-correction.yml) or use the **Contact** tab in the app. Every message is read. To help in other ways, see the [Contributing guide](CONTRIBUTING.md). The source code lives at [github.com/KabobSaget/pit-wall](https://github.com/KabobSaget/pit-wall).

## License

Pit Wall is open source under the [Apache License 2.0](LICENSE). You can use, copy, change and share it, including commercially, as long as you keep the copyright and license notices and the [NOTICE](NOTICE) file, and mark any files you change. The license doesn't grant rights to the Pit Wall or Pixel Peak Tools names or logos.

---

*Pit Wall is a fan-made tool and is not affiliated with, endorsed by or connected to any racing series, team, broadcaster or governing body. All series names and trademarks belong to their owners.*
