# Changelog

Record changes that matter to players or collaborators. Keep pending entries under Unreleased and group them by version and date when a release ships.

## Unreleased

- Added independent MK3 palm beams, a charged chest cannon, twin wrist microguns and guided missiles. Hosts can enable free PvP in Settings → Combat. Both players need this update to join the same session.

- Updated suit, terrain and tower materials, moving clouds, longer soft shadows and weather-driven colour grading. Added coastal volumetric fog and motion blur, each with a separate Display setting.

- Calls use the pilot model, existing voice preferences and mirrored visor instruments. Both players must opt in. Solo players can preview the link. Open faceplates interrupt video. Incoming callers ring quietly when the mask is up.
- Takeoff clears sprint, the terrain survey fires once per fitting, and powered low passes stay in the flight pose. Contrails retain their original path and drift after cutoff.
- Glancing contact lowers the armour to the surface and adds local abrasion, debris and a grinding sound. Speed dislodges sand. Water gradually washes sand and mud away while the gantry repairs physical damage.
- Added moon phases, deepened the bank beneath the desert bridge and anchored the construction readout to the blueprint across mask states.

- [TM-051 · Settings and Mark III OS](https://github.com/Bin2hellnbak/Iron-Legacy/issues/103) adds four settings categories, saved keyboard controls, separate music and effects levels and a suit-specific startup and battery meter.
- Weather changes between clear, rain and storms. World-space rain, drops on sealed glass, forked lightning, directional thunder delayed by distance and close rain on plating follow local conditions. The flight burst begins immediately. Nearby strikes briefly soften the rain beneath a stronger thunderclap. Water wash responds to speed and height. Motor pitch is lower. Harbour water has uneven wind chop and a muted tint. The visor starts once per fitting and shows plate condition by colour alone. Water entry animates the seal and the underwater view loses its repeating bands. Exposed flight now blurs weather, exhaust and holograms with the rest of the world.
- [TM-052 · Flight trails](https://github.com/Bin2hellnbak/Iron-Legacy/issues/104) and [TM-053 · Underwater flight](https://github.com/Bin2hellnbak/Iron-Legacy/issues/105) add curving jet histories, an automatic underwater seal, separate submerged outlets and a helmet-mounted breathing sound.

## v0.1.27

- [TM-050 · Underwater detail](https://github.com/Bin2hellnbak/Iron-Legacy/issues/101) adds solid outcrops, smaller cobbles, moving kelp, seagrass and moving light across the seabed.
- Fast water entry produces a splash and a wave. Low flight trails spray. Shallow scrapes leave marks and part damage until servicing at a completed gantry. Cut thrust at altitude to enter a dive. Airflow and camera motion follow speed even without armour.
- Open-mask flight progressively blurs the world. The visor projects its survey across the connected terrain and keeps its timing when changing views. External audio transitions more gently.

- [TM-048 · Connected world](https://github.com/Bin2hellnbak/Iron-Legacy/issues/98) starts Play deep in a lit cave. Follow desert tracks into snowy highlands or across the bridge into the City. Added regional labels, factory clearings, pines and revised water, roads, bridge and city detailing.
- Use I to manage starter supplies and B to place the gantry. Rotate with Q / E, supply materials and use the pad with E. The warehouse is closed. Host and guest share construction. Jarvis push to talk moved to K. Camera switching stays on V and Y / Triangle.
- Revised shoulder fitting, downhill recovery and visor transitions. Added surface swimming, armoured descent and walking on the seabed. Flight builds to 81 m/s, with a timed pressure wave. Revised jet loops, joint motors and outside audio behind the visor.
- Added the Unity source check and shared visual and performance review rules.


- [TM-047 · Arc](https://github.com/Bin2hellnbak/Iron-Legacy/issues/96) adds the MK3 holographic title, illuminated buttons across menus and an original instrumental rock loop. The in-suit HUD stays the same.

- [TM-046 · Remember voice settings](https://github.com/Bin2hellnbak/Iron-Legacy/issues/94) keeps **Your mic**, **Hear myself** and **Hear friend** on this PC across restarts, updates and multiplayer sessions. Choose them once after upgrading. The chat mic stays off in menus.

- [TM-045 · Local speech and Hear myself](https://github.com/Bin2hellnbak/Iron-Legacy/issues/92) fixes silent lips in solo play and while waiting for a second pilot. **Hear myself** plays your own voice through headphones, including the closed visor effect. Both options start off.

- [TM-044 · Proximity voice and walk-up fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/89) adds E at the bay, optional spatial voice, a closed-mask speaker effect and speech-driven lips and jaw. Hands-free Jarvis now waits for the wake word before opening a command prompt. Automated players run silently without changing the normal game volume.

- Fixed a held B cancelling a spoken reply. Test the selected voice in Settings, watch the mic meter in play and say “Jarvis, voice check” without the optional AI download (TM-042).

- [TM-043 · Multiplayer motion and sound](https://github.com/Bin2hellnbak/Iron-Legacy/issues/87) stops walking and footsteps at rest, shares the actual tumble and recovery, and plays suit, footfall and landing sounds at the other pilot. Nearby players hear the existing fitting music from the west bay.

- Added Jarvis in The City. Type with J, hold B or choose hands-free listening. Mark locations, fly to a friend or rooftop, land and ask questions with an optional local model. Spoken replies use an optional per-PC Fish Audio key (TM-042).

- [TM-041 · Two pilots](https://github.com/Bin2hellnbak/Iron-Legacy/issues/83) adds optional LAN play, automatic discovery, a copied-IP fallback, shared city time and a single gantry reservation. Both players can fly and wear the MK3.

- [TM-040 · The City](https://github.com/Bin2hellnbak/Iron-Legacy/issues/81) adds reflective windows and individually lit rooms, shopfronts, planted streets, bridge fittings, detailed roofs, rigged sailboats and a reworked ferry landing. The City is the map name. Local signs still point to each neighbourhood.

- [TM-036 · Arm repair](https://github.com/Bin2hellnbak/Iron-Legacy/issues/70) keeps both upper arms full width as the MK3 chest closes and the pilot raises his hands in both suit-up sequences.

- [TM-036 · Gantry fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/70) keeps the trousers full width while the armour closes. Storage slides feed the tools, the boot stops rise after the shoes seat and each open hand receives separate palm, knuckle and thumb pieces. The flying plates still arrive individually through the Q menu.

- [TM-039 · MK3 call](https://github.com/Bin2hellnbak/Iron-Legacy/issues/78) adds the Q fitting menu and a flying plate sequence, steers fire trails with the four outlets, eases out of freefall and keeps mouse look inside the active game window.

- [TM-030 · Coastal city](https://github.com/Bin2hellnbak/Iron-Legacy/issues/60) adds Meridian and Tideway, three bridges and four rooftop landing pads. The pilot and MK3 now walk with different strides and arm swings.

- [TM-038 · Armholes](https://github.com/Bin2hellnbak/Iron-Legacy/issues/75) lets the jacket sleeves and armour move independently of the ribs when the arms lift. The underarms have matching cloth or dark flexible seals.

- [Iron Legacy on Windows](https://github.com/Bin2hellnbak/Iron-Legacy/issues/73) changes the app, launcher, ZIPs and update channel to match the project name. The game imports existing records, colours, voice files and display preferences on first launch.

- [Fast forward flight](https://github.com/Bin2hellnbak/Iron-Legacy/issues/67) follows the direction you look up or down. Hover and cruise still allow free look.
- Refined the [MK3 fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/64) at the thighs and shoulders and smoothed the metal edges behind the paint.
- [Direct Windows start](https://github.com/Bin2hellnbak/Iron-Legacy/issues/66) gives fixed-path installations an optional launcher that checks the selected update before opening a game window.
- [MK3 fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/64) now brings in full-size boot cups, leg shells, torso panels, gauntlets and helmet halves with solid edges and lined backs. The clamps close on matched sections.

- [Ground launch](https://github.com/Bin2hellnbak/Iron-Legacy/issues/62) lifts the suit about a metre into a steady hover with one tap of F or B / Circle. Hold climb to keep rising or descend to land.

- [MK3 fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/57) now takes 40 seconds on the pad. Eleven shots follow the armour to an original guitar and drum score. The pilot relaxes his shoulders, the jacket tucks into the plates and the full head stays visible until the helmet closes. Skip with Space or A / Cross.
- Windows starts without the Unity splash screen.

- [Iron Legacy](https://github.com/Bin2hellnbak/Iron-Legacy/issues/58) is the new title in the menus and bay. The MK3 fitting adds boot clamps, sliding catches, rotary locks and a separate arm lift after the torso closes.

- [MK3 gantry](https://github.com/Bin2hellnbak/Iron-Legacy/issues/55) opens the warehouse and adds a guided walk to a service platform. Two arms and a crown press fit 72 moving sections in eight stages.

### Changed

- [Display and flight](https://github.com/Bin2hellnbak/Iron-Legacy/issues/53) adds Settings to the title and pause menus. Fullscreen, resolution and VSync are saved on this PC. VSync starts on and Auto uses the monitor resolution in fullscreen.
- Both hand and boot jets now have white cores, orange glow and warm reflected light. The update check retries slow connections and can be run from Settings.
- [Flight boost](https://github.com/Bin2hellnbak/Iron-Legacy/issues/50) adds a tuck and thrust stroke, stronger turns, a brief camera kick and a wake at speed. Hold forward and sprint in the air to accelerate to 26 m/s.
- [Flight balance](https://github.com/Bin2hellnbak/Iron-Legacy/issues/47) adds small corrections at the shoulders, elbows, wrists and knees in hover. The suit rolls into curved flight and braces as it slows. The jets follow the flat outlets on the open palms and soles.
- [Ember jet audio](https://github.com/Bin2hellnbak/Iron-Legacy/issues/49) follows both palms and boots. A short ignition leads into a quiet hover, builds in volume with flight speed and ends with a pressure release on shutdown or touchdown.

### Added

- Windows packaging checks and a [playtest guide](PLAYTESTING.md) for downloading, reporting bugs and retesting fixes.
- GitHub task and bug forms plus a pull request checklist.
- Windows build and release workflows with file patches for compatible stable releases. Hosted Windows export and verification passed on [run 52882745174](https://github.com/Bin2hellnbak/Iron-Legacy/actions/runs/52882745174).
- Shared development rules for Codex and Claude, with a task board and handover to coordinate ownership across branches (TM-001).
- A project setup guide, game design questions and a roadmap for the first decisions (TM-001).
- Git exclusions for common local environment files and private keys.

## v0.1.9 · 31 December 2026

- Each day lasts eight minutes of active play. Sunset brings out the stars, moonlight and quay lamps. The eye lenses, chest ring, palm lights and boot ports brighten at night with soft blue bloom.

- [Powered flight](https://github.com/Bin2hellnbak/Iron-Legacy/issues/45) opens the hands and aligns the palms with the boot soles. Four blue exhaust plumes brighten under thrust and light the nearby armour. The suit keeps its existing controls and momentum.

## v0.1.8 · 31 December 2026

- Powered flight transitions from upright lift to forward cruise. The suit banks through turns, the view widens with speed, and jets follow the palms and boots (TM-015).

- [Helmet exterior](https://github.com/Bin2hellnbak/Iron-Legacy/issues/43) restores the earlier eye light, gold reflections, temple and chin finish. The raised liner and projection remain inside the plate.

- [Quieter joint drives and visor scan](https://github.com/Bin2hellnbak/Iron-Legacy/issues/41) replace the noisy servo layer with deeper motors. A body thump accompanies a hard unprotected fall. The refined faceplate and visor include periodic terrain sweeps. The left silhouette shows the weakest area inside the powered mask. Both views use the same physically detailed plate lining. The on-foot health gauge follows the supplied HUD icon and fills from its flat tip to its upper edges.
- [Movement and damage](https://github.com/Bin2hellnbak/Iron-Legacy/issues/39) widen the stride, add spatial motors to moving joints and carry speed into the ragdoll. The heart fills vertically. Every damaging fall plays a reaction. Hard suit landings rumble the camera, sound heavier and damage specific parts on the integrity display.
- [High falls](https://github.com/Bin2hellnbak/Iron-Legacy/issues/37) blend into freefall. Armour braces for impact with a low metallic strike and dust. Without armour, hard landings cost health and trigger a physical collapse. The player can supply local voice reactions.
- First-person suit preview ([TM-017](https://github.com/Bin2hellnbak/Iron-Legacy/issues/35)). The faceplate drops over the view, light spreads from the eye slots and the display moves into place. A power gauge joins heading, speed, height above the quay and movement mode. Opening the mask or switching the HUD off with F2 or D-pad down breaks the image into static and reveals the rigged lining.

## v0.1.7 · 31 December 2026

### Live devlog

**A more expressive face**

The eyes now glance around, settle on a direction and look into turns. The irises rotate over curved eye surfaces. The lids close quickly, pause briefly and reopen more slowly. Most blinks take about a quarter of a second. There’s usually a two to six second gap, with an occasional double blink.

![The character looking around and blinking in street clothes and with the faceplate raised](Docs/Devlog/v0.1.7-eyes.png)

*Windows preview from the harbour. Each row shows three poses from the new eye animation.*

Try it in street clothes or equip the suit with **T** or **X / Square**, raise the faceplate with **H** or **RB / R1** and pause in third person. The eyes keep moving in the portrait. [Windows download](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.7) · [Feedback](https://github.com/Bin2hellnbak/Iron-Legacy/issues/32)

## v0.1.6 · 30 December 2026

- Centred the chin, shortened faceplate travel and detailed the lining, eye surrounds, side discs and chest light. Refined the mesh at bending joints.
- Reduced sliding during stops, sharp turns and reversals in both outfits.
- Included [suit flight](https://github.com/Bin2hellnbak/Iron-Legacy/pull/27) and the [clickable title update banner](https://github.com/Bin2hellnbak/Iron-Legacy/pull/28). Hold climb as you engage flight.

## v0.1.5 · 30 December 2026

- Added a live title screen, controls reference and a way to continue from the main menu without losing your place.
- Kept the face at its original size, fitted the helmet around it and removed the external pistons. Only the large gold faceplate rises. The jaw and brow stay in place.

## v0.1.4 · 30 December 2026

- Raise the faceplate with **H** or **RB / R1** to reveal the character. The latch and servo sounds follow the mechanism.
- Added weight to armoured turns and steps. Each metallic impact keeps the underlying ground sound.
- Both outfits now bend before takeoff, tuck the legs in flight and absorb the landing.
- Added sharper 4K armour maps, coloured metal reflections and **F11** for native fullscreen.

## v0.1.3 · 30 December 2026

- Press **T** or **X / Square** to equip or remove the new metallic armour, even while moving.
- Choose from eight shell and trim colours in the pause menu. Your choice is saved locally for the next time you equip the suit.

## v0.1.2 · 30 December 2026

- Repaired the stretched triangles under both hands and rebuilt the wrists and shirt cuffs.
- Added braking before a reversal, independent body turning, revised walk and sprint cycles and slope-aware foot placement.
- Lowered footstep gain by half and placed each 3D sound at the shoe impact point.
- Added **Update & restart** for future stable releases. Older builds need one manual upgrade.

## v0.1.1 · 30 December 2026

- Reconstructed both jacket side panels and remapped the pinstripes at the hips to remove fragments of the original fused hands.
- Matched hard-soled shoe impacts to the animation, concrete paving, steel ramp and timber lookout. Landings have their own samples.

## v0.1.0 · 30 December 2026

- North Quay is the default 3D movement prototype. Walk, run and jump in first or third person with keyboard and mouse or gamepad. The original trial remains available with `-tmTrial`.
- Added a skinned character, procedural movement and a pause menu. Separated the sleeves from the jacket after a playtester spotted stretching.

## [Windows Playtest 1](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.0-playtest.1) · 30 December 2026

- Published the standalone Windows x64 checkpoint trial as a prerelease. Build `local-2e8c2c4f4934` includes keyboard and mouse controls, a timer, restart and a persistent local best time.
- The game checks for newer stable releases at launch. Offline play remains available.
