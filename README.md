# Iron Legacy

Iron Legacy is a standalone Windows x64 game in development. Two developers and their AI assistants share this repository. The game director sets the creative direction and approves major technical choices.

## Suit combat

Equip the MK3 and aim with the centre reticle. Hold the left or right mouse button for that palm, or both for twin beams. U and O also work. Hold X until the chest cannon fires, hold N for the wrist microguns, and tap M or the middle mouse button for a missile. A **LOCK** marker means the missile will track the other pilot. The three short bars show cannon charge or recovery, remaining gun capacity and missile readiness. Change keyboard shortcuts in **Settings → Combat**.

For free combat between players, the host opens **Esc → Settings → Combat → Player vs player** during the session. Both pilots see the PvP indicator and shield values. PvP starts off in each new session. Defeat returns you to spawn with three seconds of protection and keeps your equipment. Both players need the same update.

## Graphics

In **Settings → Display**, switch **Motion blur** and **Volumetric fog** independently. Each PC remembers its own choices. For a sharper view when turning, turn off motion blur. For a lighter GPU load, turn off volumetric fog. Weather and distance haze remain visible.

## Helmet calls

Equip a suit. **L** or **LB + D-pad up** invites a second suited player, answers an invite or hangs up. In solo play it starts a test call using your own pilot. **Backspace** or **LB + D-pad down** declines. Lower your visor to see the invite. See [playtesting](PLAYTESTING.md) for mask and audio checks.

## Settings and the Mark III

Open **Settings** at the title or from **Esc** during play. Switch categories with Tab or the controller bumpers. **Display** includes resolution, fullscreen, VSync and updates. **Audio** separates music, effects and voice chat. **Key bindings** saves keyboard changes. Select an action and press its new key. Esc cancels capture. **Restore keys** returns to the defaults below. **Jarvis** has its own page.

While flying, move and press Shift or click the left stick to burst in that direction. Keep moving to accelerate. The faceplate shuts underwater and stays locked until the helmet clears the surface. Press F for powered ascent. In rain, try looking up through the sealed first-person visor, looking down and boosting. The battery beside the armour diagram shows charge. The ordinary health heart appears on foot without armour.

## Jarvis

Use **Settings → Jarvis → Test voice** with Fish Audio on to hear the selected voice without opening the microphone. In the city, hold K, wait for Listening, say “Jarvis, voice check” and release K. The blue meter shows input level. Text appears first while the voice loads.

Press **J** in The City, type a question or command and press Enter. In **Settings → Jarvis**, choose Off, hold **K** or **Wake word**. Say “Jarvis” and wait for Listening, then speak one command or question within six seconds. You can also say “Jarvis” and a supported command together. Standby uses the local mic during play to detect that word. It disables free dictation and hides the meter. Try “Jarvis, fly me to the nearest player”, “mark here”, “fly to my waypoint”, “land” or “stop”. Movement controls take over. Finish a suit call before flying.

English speech recognition runs on Windows. Commands work without the optional 1.15 GB local download. For spoken replies, set your own Windows user environment variable `FISH_API_KEY`, restart the game and enable Fish Audio. This sends reply text to Fish Audio and may use credits. Leave it off for text only. Keep keys private. See [setup](Tools/README.md#copilot).

## Voice in solo and multiplayer

In **Settings → Audio**, choose **Your mic → Hold Z / R3** or **Open mic**. The first time you play, the mic and **Hear myself** are off. Iron Legacy remembers all three chat choices on this PC, including **Hear friend**. Set them once after upgrading from v0.1.24. Open mic resumes when you enter gameplay, including multiplayer. The title screen and pause menu keep the mic closed. In third person with your face visible, your lips follow your voice even offline or while waiting for a friend. Turn on **Hear myself** with headphones to hear your voice as you play. Lower the visor to hear the helmet speaker. Turning this setting off leaves your lips and outgoing voice active.

In multiplayer, voice goes directly to the other player within 32 metres over the same trusted network. The game does not encrypt this link or save recordings. Anyone in the second slot could hear you. Use a headset. An open mic can pick up anything you say, including the wake word. Pause or switch windows to stop sending. **Hear friend** mutes incoming voice independently. Jarvis uses separate controls.

Walk to a completed gantry and press **E** or **X / Square**. Only one player can start a fitting at a time.

## Current state

Iron Legacy is a **Unity 6 / C# survival sandbox** for Windows 10 and 11 x64. Start in a mountain hideout. Walk through the lit chambers into the Desert. Follow the dirt tracks to open land for a base, cross the bridge to the City or climb into the Highlands. Your character starts in street clothes. The MK3 is the first suit you can build.

## Play on Windows

**Play together** on the same trusted Wi-Fi, LAN or Radmin VPN network. Use the same build. One person selects **Multiplayer → Host game**. The other selects **Multiplayer → Join** on the game that appears. **Play** still works offline. See [playtesting](PLAYTESTING.md) and [networking notes](NETWORKING.md).

**[Download the 3D Windows prototype](https://github.com/Bin2hellnbak/Iron-Legacy/releases/latest)**. Under Assets, download the ZIP starting with `IronLegacy-Win64-`. Right-click the ZIP, choose **Extract All** and open **IronLegacy.exe** in the extracted folder. Keep all the files together. You can play without a GitHub account, Unity or Git.

If the latest release predates the rename, use the ZIP and EXE listed in its release notes. [Playtesting](PLAYTESTING.md#update-without-losing-your-record) covers updating an existing copy and importing your settings.

Select **Play**. Move with **WASD** or the left stick. Look with the mouse or right stick. **V** or **Y / Triangle** changes the camera. Use **I** to open inventory. **B** or D-pad down without armour opens blueprints. Pick the gantry, aim at flat ground, hold **Q / E** to rotate and click to place. Approach the projection and press **E** twice to supply the two stacks. Step up to the pad and press **E** to use it. **Space** skips the fitting. **E** cancels or removes the suit. After your first successful fit, **Q** then **Enter** calls the armour.

With the suit on, **H** or **RB / R1** moves the faceplate. Tap **F** or **B / Circle** to lift off, hold **Space** or **A / Cross** to climb and left Ctrl or **LT / L2** to descend. Hold forward and **Shift** or **RT / R2** to accelerate. Swim in street clothes. Armour sinks and walks on the bottom. Use **F** to surface.

**F11** toggles fullscreen. The title and pause menus share **Settings**. Compare the title screen build ID with the first line of `VERSION.txt`. See [Playtesting](PLAYTESTING.md) for controls, updates and bug reports.

On v0.1.5 or later, choose **Update & restart** on the main menu. On v0.1.2 through v0.1.4, pause and choose **Update & restart** when a newer release is available. Older builds need [one last manual update](PLAYTESTING.md#update-without-losing-your-record).

## Live devlog

**The connected world** — Find your own site for a gantry. North Quay’s old workshop is closed. The cave, desert, city and highlands share a continuous map.

**31 December 2026 · v0.1.10** — Bank left and right over North Quay. Hold forward and sprint to pull in the arms and legs, then drive the jets back. A pressure wave follows the suit as it picks up speed. [Share flight feedback](https://github.com/Bin2hellnbak/Iron-Legacy/issues/50)

**31 December 2026 · v0.1.9** — Watch the sun set over North Quay. The suit lights glow at night and the dock lamps light your landing. The gloves open as you lift off. The palms and soles face down together, then tilt back as you accelerate. Look for the blue glow on the armour and the changing shape of each flame as you bank. [Share flight feedback](https://github.com/Bin2hellnbak/Iron-Legacy/issues/45)

**31 December 2026 · v0.1.8** — Lift off, accelerate and steer through a turn. The suit leans forward as it picks up speed and the hand and boot jets bank with it. [Share flight feedback](https://github.com/Bin2hellnbak/Iron-Legacy/issues/31)

**31 December 2026 · v0.1.7** — The character looks around while standing still, looks into turns and blinks at irregular intervals. In third person, raise the faceplate and pause for a close look. [Read the devlog](CHANGELOG.md#live-devlog) · [Share feedback](https://github.com/Bin2hellnbak/Iron-Legacy/issues/32)

## Start here

Tell your assistant what you want to change or what went wrong while playing. For example, “The timer kept running when I paused. Can you reproduce it and fix it?” The assistant handles the issue, branch, tests, pull request and [routine merge](AGENTS.md#routine-merges). For a playtest, ask for the latest verified ZIP and its build ID.

- **Directing the game?** Answer the opening question in [Game design](GAME_DESIGN.md). An assistant can record your decisions and break them into tasks.
- **Joining development?** Read the [shared rules](AGENTS.md), [handover](HANDOVER.md) and [task board](TASKS.md) before claiming work. [Claude instructions](CLAUDE.md) point to the same rules.
- **Reviewing progress?** See the [roadmap](ROADMAP.md), [changelog](CHANGELOG.md) and [open pull requests](https://github.com/Bin2hellnbak/Iron-Legacy/pulls).

## Get a local source copy

Install [Git](https://git-scm.com/downloads). A GitHub account with write access is needed to publish a branch to this repository. No engine or additional tools are required to read or edit the documents.

```sh
git clone https://github.com/Bin2hellnbak/Iron-Legacy.git
cd Iron-Legacy
git status --short --branch
```

For an existing checkout, check for local edits and fetch the latest work before starting a task.

```sh
git status --short --branch
git fetch origin
git log -5 --oneline origin/main
git branch --remotes
```

Read the shared files at the latest `origin/main` and check open work on GitHub. A fetch updates your view of GitHub without changing the files in front of you. For example, `git show origin/main:TASKS.md` shows the shared board.

Once the task is clear and the working tree is clean, follow the [branch and claim process](AGENTS.md#claim-a-task). The assistant handles the branch, tests and pull request. Use [GitHub Issues](https://github.com/Bin2hellnbak/Iron-Legacy/issues) for assignments and bug reports.

## Open the project or build locally

For editor work, use Unity Hub to open `Game/` with Unity **6000.7.1f1** and Windows x64 Mono support. Open `Assets/Scenes/SampleScene.unity` and press Play. The [map and character](Game/Assets/Harbor/README.md) load at runtime. Use the [Windows build runbook](Tools/README.md) for command-line builds, package checks, Unity Personal setup and release promotion.

## Check a documentation change

Preview the changed Markdown, verify its links, and confirm that task ownership and decisions match the handover. Run `git diff --cached --check` after staging the intended files. Include the checks and any gaps in the pull request.
