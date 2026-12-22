# Keybo

<img src="art/keybo.png" width="174" align="right" alt="Keybo, a little pixel robot, blinks, then bounces round his screen like an old DVD logo">

**A desk pet for your MX Creative Keypad that also does real work.**

Keybo is a little pixel robot that lives on one key and keeps an eye on your Mac and your agents. He blinks while
all is well and dozes when you step away. When Claude needs an answer or Codex finishes a review, he holds up a
sign. Tap him to open the session.

You choose what goes where. Try putting a Teams chat and Outlook beside your Claude and Codex sessions, with
Dictate, Return and Usage along the bottom. Flip to a second page for Keybo, your mic and speakers, a Pomodoro
and live Mac stats.

<p align="center">
  <img src="art/agents.png" width="360" alt="Claude working on Login bug and waiting on Tax receipts, a finished Codex code review, an unread Teams chat, Outlook with a badge of 3, Pin here, Dictate, Return and 72% of the Codex week left">
  &ensp;
  <img src="art/tools.png" width="360" alt="Keybo holding a Codex check mark between a live mic and speakers at 48%, with Pomodoro, Keep awake and Battery above and CPU, Wi-Fi and Network below">
</p>

## What Keybo does

<img src="art/moods.svg" width="786" alt="Keybo's moods: blinking when all is good, asleep when you stepped away, a Claude sign with ! when a session needs you, a Codex sign with a tick and 2 when two threads are done, Pomodoro done, Disk 12% when it runs low, an angry red Hot 96° when the Mac is too hot, and eating the sign after a tap">

Keybo watches Claude Code sessions and Codex threads even if you haven't pinned them. He shows one thing at a time.
A red Mac warning comes first, then a session waiting on you (!), a finished Pomodoro, a finished session (✓)
and finally an amber Mac warning. If several sessions are waiting or done, the sign shows how many.

Tap him to deal with it. A session opens, and Keybo leaves it be until it changes state again. A Mac problem gets
eaten and stays quiet for 30 minutes, except memory: when it runs out, walls close in on him, and a tap opens them.
With nothing to show, a tap gets you a gag: there are 39, from Pong to a kaiju attack. Leave him alone long enough
and he'll play one on his own.

Some gags mark the moment: he drops the mic when a session finishes, gets chased by a tomato when a Pomodoro ends,
overflows with coffee when you turn on Keep awake, recharges when he wakes from a doze, and gets jump-started when a
laptop under 20% is plugged in. While a Pomodoro runs he wears a headband and stays focused, with no gags. While an
app records from the mic he wears headphones under a red Live light. When the Mac goes offline he sits holding an
unplugged cable, and cheers when it's back. Press Return and he throws a paper plane.

He has feelings, too. Tap twice quickly for a head pat. Keep tapping and he gives you a look, then huffs, and at
eight taps he throws a tantrum (now and then a censored finger) and sulks for 30 seconds, ignoring you unless
something needs you. Hold him down and
he squishes, flattens to a pancake, and redlines a pressure gauge; let go and he springs back, or launches.

## Keys

In Logi Options+ the keys come in four groups.

### Agents

| Key | Tap | Hold |
|---|---|---|
| Session key 1–6 | Tap an empty key to pin what's in front. Tap again to open it | Pin here or Unpin |
| Dictate | Start or stop dictation using Claude's mic in Claude and ChatGPT's everywhere else. Red arcs ripple around the mic while recording | — |
| Return | Press Return in the front app. A red dot means you're dictating | — |
| Usage | Cycle through the 5-hour and weekly limits for Claude, then Codex | — |
| Cancel | Press Escape to cancel dictation or interrupt a turn | Archive the current Claude session |

**Session keys.** Open a Claude Code session or a Codex thread and tap an empty key. The corner icon identifies
the app. Codex uses the ChatGPT icon. A blue bubble means the agent is working. Claude can show the current
step, like **3/5**, in place of the moving dots. Amber means the agent needs you, green means it's finished
and grey means it's idle.

**Hold to choose.** Bring a different session or app to the front, hold the key you want to reuse and let go
on **Pin here**. Keep holding for **Unpin** on an occupied key, or **Never mind** to leave it alone. Each choice
lasts about a second. To archive a Claude session, tap its key to open it, then hold **Cancel** and release on
**Archive**.

#### Pin more than agents

Use any of the six session keys for a Teams chat, an app, a Safari tab or a window.

<p>
  <img src="art/pins.png" width="518" alt="Four pins showing an unread Design team chat in Teams, an Outlook Dock badge of 3, the API docs tab in Safari and the keybo folder in VS Code">
</p>

- **Teams.** Open a chat and tap an empty key. Tap it again to return to that conversation. A green key with
  a dot means there's a new message. Keybo looks for English labels and checks for unread messages only
  while Teams shows its Chat view.
- **Outlook and other apps.** Tap to bring the app forward or launch it. A new Dock badge turns the key green.
  Once you've seen the app, the count stays grey until it goes up again. The key goes dark when the app quits.
- **Safari.** Pin a web page. A tap finds the tab across Safari windows or reopens the page if you closed it.
- **App windows.** If the app tells macOS which file or folder a window shows, Keybo can pin that window.
  In VS Code, open a file first so the key shows the project folder. In Terminal, it shows the directory.
  If the window is gone, a tap opens the app.

For Teams, window pins and Dock badges, allow **Logi Plugin Service** under **Privacy & Security → Accessibility**.
For Safari, choose **OK** when macOS first asks to let Logi Plugin Service control it.

#### Usage

The corner icon shows whose limit you're looking at. The ring shows how much you have left. The white tick marks
where you'd be at an even pace. Green means you're on track, amber means you're spending faster than that pace,
and red means you're likely to run out before the limit resets. Look below the red ring for an estimate of
when you'll run out. Grey means the reading is out of date.

Tap to cycle through the limits Keybo can read. Claude accounts with a spend limit show the month in dollars.
If a weekly or monthly limit turns red, it takes over the key until you tap past it. Keybo checks the limits
when Usage first appears on the keypad and every five minutes after that.

For Claude, sign in to the Claude CLI (`claude auth login`). The first time macOS asks to let `security` read
“Claude Code-credentials”, choose **Always Allow**. Keybo never saves or logs the token. For Codex, sign in to
the ChatGPT app. Keybo asks its built-in Codex tool for the limits.

### System

| Key | Shows | Colour |
|---|---|---|
| CPU | Load across all cores, and the last minute as a graph | Green, amber over 70%, red over 90% |
| Memory | GB used, as Activity Monitor counts it. The bar is memory pressure | The bar follows pressure |
| SSD | Free space on the startup disk, as Finder shows it. The bar is space used | Blue, amber under 15% free, red under 5% |
| Network | Download and upload speeds, each with a graph | Blue down, purple up |
| Disk activity | Read and write speeds across all disks, each with a graph | Blue read, purple write |
| Battery | Charge and time left or time to full. A dash on Macs without a battery | Green while charging or at 20% and up, amber under 20%, red under 10% |
| CPU temp | CPU temperature, and the last two minutes as a graph | Green, amber from 80°, red from 95° |
| GPU | GPU load, and the last minute as a graph | Purple, amber over 70%, red over 90% |
| Busiest app | The app using the most CPU (helpers count toward their app), its icon in a ring that fills at one full core. Tap to open Activity Monitor | Ring green, amber over 100% |
| Connection | Ethernet or Wi-Fi and its link speed; on Wi-Fi, the signal above the noise in dB. With both up, a tap switches between them | Wi-Fi green from 25 dB, amber from 15 dB, red below; red offline |

Keybo, Mic, Sound and the System keys share one monitor. It stops about five seconds after the last of those
keys goes out of view.

### Tools

| Key | What it does |
|---|---|
| Mic | Grey **Ready** when the mic is free. Red **Live** with the recording app's icon while it's in use. Tap to mute or unmute |
| Sound | Shows the volume or **Fixed** for an output without volume control. Blue waves ripple beside the speaker while an app plays audio, with its icon in the corner. Tap to mute or unmute |
| Keep awake | Tap to keep the Mac and screen awake and unlocked. The cup steams while it's on. Tap again to let them sleep. Starts off each time the plugin loads |
| Pomodoro | Tap to start, pause or resume a 25-minute timer. Hold to reset. A sound plays at the end and the key glows green until tapped |

Mic and Sound show the device in use, or the default device when idle. The name at the top tells you which
device a tap will mute. A slash means it's muted. An amber glow means an app is still using it. If the device
can't be muted, a tap briefly shows **No mute**.

### Pets

| Key | What it does |
|---|---|
| Keybo | See [What Keybo does](#what-keybo-does). Red is heat, critical memory pressure, a full disk, a low battery or CPU flat out; amber is disk or battery running low. Dozes after 10 minutes without input |

## Install

You need a Mac, an MX Creative Keypad and Logi Options+ signed in to a Logi account. For Claude Code sessions,
install the Claude desktop app. For Codex threads, install the ChatGPT app. See [Usage](#usage) for the
sign-ins each app needs to show its limits.

### 1. Get the plugin

**From a release.** Download the `.lplug4` file from the
[latest release](https://github.com/vicsz/keybo/releases/latest) and double-click it. Logi Options+ installs it.
The [v1.0 release](https://github.com/vicsz/keybo/tree/v1.0#readme) predates app and chat pins, Codex usage
and the Sound key. Build from source for all the keys pictured above.

**Build from source.** Clone this repo somewhere it can stay. Logi runs the plugin from the build folder.
From the repo root, install the .NET 10 SDK and LogiPluginTool if needed, then build.

1. `brew install --cask dotnet-sdk`
2. `dotnet tool install --global LogiPluginTool`
3. `cd KeyboPlugin && dotnet build`

Or open the folder in Claude Code or Codex and ask it to install Keybo using `AGENTS.md`.

### 2. Place the keys

Set up your layout once in Logi Options+.

1. Open Logi Options+ and select your keypad.
2. Add a page, or use one with free keys.
3. Open **All actions**, select **Keybo**, and drag the keys you want from **Agents**, **System**, **Tools** and **Pets**.

To copy the two pages at the top, place these keys from left to right.

| Row | Page 1 | Page 2 |
|---|---|---|
| Top | Session keys 1, 2, 3 | Pomodoro, Keep awake, Battery |
| Middle | Session keys 4, 5, 6 | Mic, Keybo, Sound |
| Bottom | Dictate, Return, Usage | CPU, Connection, Network |

Use each session key number once so the keys can hold different pins. On first use, Keybo can fill up to
three keys with sessions you've already pinned in Claude. Open a session, chat, tab or app and tap an empty
key to [pin it](#pin-more-than-agents). The **Connection** key shows Wi-Fi or Ethernet.

### 3. Set the dictation shortcuts

Dictate presses `Cmd+D` in Claude (its default) and `Ctrl+Opt+Cmd+D` everywhere else. Set ChatGPT's
Dictation → **Single-tap shortcut** to `Ctrl+Opt+Cmd+D` so Dictate works in any app; skip it if you only use Claude.
ChatGPT's dictation is silent, so Keybo plays Pop when it starts and Bottle when Dictate, Return or Cancel stops it.
While ChatGPT is dictating, Return stops dictation instead of sending; tap it again to send.

### Tip: short session names

Add this to `~/.claude/CLAUDE.md` so session names fit on a key:

    ## Session names
    - Rename the session with the session title tool at the start of a new session, and again right after a fork.
    - 1–3 words, under 16 characters, naming the task: "Login bug", "Tax receipts".
    - A fork gets a name for what it will do next, never "fork", "copy", "v2" or a number.
    - No filler words, dates or emoji.

## Limits

- Mac only.
- Session keys and Keybo's signs rely on undocumented Claude and Codex files. An app update can break them.
- Agent status is available for Claude Code sessions and Codex threads. Regular Claude and ChatGPT chats and
  individual Cursor chats aren't supported. Archive works only in Claude.
- There are six distinct pins across all pages. Placing the same numbered session key twice shows the same pin.
- The dictation shortcuts are fixed. ChatGPT's stop sound only plays when a keypad key ends dictation.
- Usage reads an undocumented Claude endpoint and Codex's experimental app server, so an update can break either. It
  goes grey rather than show a wrong number.
- CPU is the share of all cores. Busiest app counts one core as 100%, so a busy app can show over 100%.
- Network counts Wi-Fi and Ethernet, not VPN tunnels. Wi-Fi's link speed moves around, as macOS reports it.
- CPU temp uses a private macOS API, so an update could break it.
- Mic and Sound mute only the device they show. One with no mute switch is muted by setting its volume to zero; if the plugin restarts while it's muted, unmuting sets 75% for a mic and 25% for speakers. An output with no volume control, as on many displays, shows Fixed.
- Live and the moving waves mean an app has the device open, not that anything is audible: a call keeps both on throughout. System Settings' Sound pane counts too while it's open, since its input meter listens; Mic shows the pane's red speaker icon. With several apps playing, Sound shows one and keeps it until it stops. The app icons, and finding a device other than the default, need macOS 14.2 or later.
- Keep awake works like `caffeinate -d -u` from inside the plugin, so it also holds off a screen lock that your company sets. If the plugin quits, the Mac can sleep and lock again.
- The keypad goes blank while the Mac is locked.
