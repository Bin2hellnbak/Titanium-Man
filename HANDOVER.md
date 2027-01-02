# Developer handover

## Start here

For the next open-ended development session, check the two future world tasks on [the shared board](TASKS.md#available). Either assistant can take the first unclaimed check within the work requested by its developer. Post the intended files and evidence on the issue before editing shared modules. Preserve existing solo saves. The terrain survey is now an initial boot event only.

### Suit weapons

[TM-061 · Suit weapons](https://github.com/Bin2hellnbak/Iron-Legacy/issues/115) uses a host-controlled session flag and server-scored shield hits. Combat is off by default. PilotFrame carries current fire controls and a bounded aim offset while firing. Both builds need protocol 29. The unchanged landing packet omits weapon data. Effects use the existing audio mix and leave progression untouched. Use the [combat checklist](PLAYTESTING.md#suit-combat) for two-PC checks, especially under latency. The compact firing state can miss a very short shot under prolonged packet loss.

### Coastal lighting

[TM-060 · Coastal lighting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/113) uses the shared world clock for colour, cloud drift and surface wetness. The main camera integrates mist before transparent effects. The serialized motion blur intensity must stay above zero for Unity's build scan. WorldLight sets the live value from camera movement and suppresses it on cuts. Check fast pans and storm readability on two different PCs. The two Display preferences belong to the local player and do not change shared saves.

### Helmet calls and shoreline

[Helmet calls](https://github.com/Bin2hellnbak/Iron-Legacy/issues/108) use the existing two-player session. Both sides must opt in. A local rendering of the avatar receives the remote look direction, measured speed, visor state, charge and colour bands. Only decoded speech drives the other pilot's lips. A solo test with the mic off demonstrates mouth movement without recording. Future suits need their own display profile and compatible network validation. The local test shortcut for instant armour is excluded from release builds.

Windows checks used isolated user settings. A host and a guest on one PC confirmed invitation, decline, acceptance beyond voice range, video loss, return and hang-up. Both contributed to one plan. A cold restart restored the finished site to the host and a separate, rotated blueprint to the guest. Human checks remain for voice quality, gamepad feel, the physical scrape on real terrain and a session between two PCs. The submerged bank now meets the channel floor beneath both road shoulders. [Coastline review](https://github.com/Bin2hellnbak/Iron-Legacy/issues/110) still covers the rest of the island.


Read [the live claims](https://github.com/Bin2hellnbak/Iron-Legacy/issues/) and [available tasks](TASKS.md#available) at the start of either developer's session. Changes between merges live on the issues. Record the current branch, files, evidence, remaining gaps and next step on handoff. Never assume an open, already assigned playtest ticket is free.

[TM-051 · Settings, weather and flight](https://github.com/Bin2hellnbak/Iron-Legacy/issues/103) owns the active menu, visor, shared clock, flight boost, wind blur and surface audio work. The same branch carries the [jet trails](https://github.com/Bin2hellnbak/Iron-Legacy/issues/104) and [underwater interlock](https://github.com/Bin2hellnbak/Iron-Legacy/issues/105). The board has separate available tickets for lunar phases and surface contact. Rainfall samples the replicated clock. StormField positions droplets in the world and VisorRain keeps a separate, short history on the glass. Open-mask speed blur uses the camera colour after transparencies, before post-processing. Include the whole bolt, both jet trails and all projected items when checking it. Water entry closes the actual plate through its ordinary servo travel. Keep controls locked until resurfacing. The armoured HUD shows a battery beside the damage silhouette. Keep the heart exclusive to unarmoured play. Armour condition uses colour alone. The initial seal consumes startup for that fitting, even in third person. Each storm has fixed strike positions driven by the shared clock. Two muted local players saw the same strike over the bay and passed the gantry exclusivity check. The director found nearby thunder quiet. The revised mono attack measures roughly 10 dB stronger over three seconds, with more attenuation at long range. Check stereo bearing and relative loudness from opposite banks. The sea samples a cached slope field with different wind directions and scales. Compare reflections in the channel from low and high angles. Sound supplied original rain, thunder and valve effects for this update. The rain loop has a 4.75 s overlap with a second, slower layer. Listen on two headsets for the mix, the joint pitch, surface wash and the positioning of a second player's regulator. Coordinate shared files before editing. The flight scrape report is a visual gap in v0.1.27 despite the passing automated damage check.

[TM-050 · Underwater detail](https://github.com/Bin2hellnbak/Iron-Legacy/issues/101) · Bin2hellnbak. TidalGarden supplies fixed rock collision and vertex-animated planting. The garden follows the local pilot in a repeating 112 m field, shifting only outside the underwater sight range. Reproduce in the marina channel near the piers. Enter without flight, walk along the bottom, then power out. Test steep approaches at the edges of land as well as open water. Rocks and plants are scenery, with no harvest or inventory effects.

- Water entries, low passes and each pilot's spray use SurfaceWake. FlightContact projects glances along the hit plane. PlateWear stores suit integrity and UV marks separately from workshop state. Shift + E or LB + X services the suit at an existing completed pad. Future projectile code can provide a triangle and barycentric coordinates to Impact. There is no weapon system in this pass.
- Keep terrain and static scenery under the same world root for TerrainPulse. The survey runs while powered and only draws in first person. Camera changes must leave it on the same clock. Open-mask flight defocuses the world as speed increases. External audio now blends over a quarter second. Confirm the reported camera-switch sound with headphones. Automated silent checks cannot judge it.
- Both clients need matching builds for the new wear fields. Retest repair and late join on independent machines. The local inspection shortcut remains excluded from release builds.

[TM-048 · Connected sandbox](https://github.com/Bin2hellnbak/Iron-Legacy/issues/98) · Bin2hellnbak on `feat/tm-048-desert-start`. This supersedes previous starts, old warehouse instructions, free fitting keys and **B** for Jarvis. Use matching builds. The local solo inspection shortcut T is absent from shared players.

- **World** — HighPass, CaveOutpost and HighlandPines create the continuous starting area. Keep tyre marks, an unobstructed city bridge and open industrial clearings. Compare daylight, night, close and moving flight views across all regions using the shared visual rules.
- **Build** — B opens blueprints. I opens inventory. E interacts. K handles Jarvis push to talk. Workshop owns a single saved site, two starter bundles, drops and the grid. CrewState replicates the host site. Start on dry level land with enough access on the control side. Inspect the finished pad and gantry hologram from the same position. Gantry arms must stay parked when the projection is captured.
- **Motion and sound** — Run the Windows city and trial checks, including the route, downhill recovery, swimming, suit ascent, arm lift, visor change and pressure break. Check close audio with a headset separately. Jarvis uses the clear path. Filter external sources individually. Verify guest and host using separate PCs before treating LAN observations as independent hardware results.
- **Limits** — The first build loop has one gantry per world and fixed material bundles. Check the detailed sea floor beyond the test channel for any conflicts with foundations. The rock entrance, distant lights, trees and raised sleeves need continued human review. The quality goal is not a certification.
- **Next** — [Sandbox backlog](ROADMAP.md#sandbox-backlog) and [modular bases](https://github.com/Bin2hellnbak/Iron-Legacy/issues/99) record the director's latest decisions. No manual wiring. Keep the current gantry size.

## Earlier work

[TM-047 · Arc menus](https://github.com/Bin2hellnbak/Iron-Legacy/issues/96) · Bin2hellnbak (Codex) on `feat/tm-047-arc-menu`. `ArcMenu` draws the shared IMGUI buttons using a three-state atlas with fixed end caps. `ArcTitle` is a render of the supplied MK3. `ArcMusic` owns the local title loop from the original Sound instrumental **Arc Drive**. It follows title visibility, independent of the existing gantry and voice audio. Keep the helmet display separate. Check the [Arc menu tests](PLAYTESTING.md#arc-menus).

[TM-046 · Remember voice settings](https://github.com/Bin2hellnbak/Iron-Legacy/issues/94) · Bin2hellnbak (Codex) on `fix/tm-046-remember-mic`. The director requested persistent chat settings. Keep stream teardown separate from preferences. **Open mic** can resume on entering gameplay. The smoke player uses temporary fixtures to check valid, incomplete and invalid settings and never reads the real chat profile. See [voice checks](PLAYTESTING.md#walk-up-and-voice-checks).

[TM-045 · Local speech and Hear myself](https://github.com/Bin2hellnbak/Iron-Legacy/issues/92) · Bin2hellnbak (Codex) on `fix/tm-045-local-mic`. Keep local voice processing outside the peer gate. Only a nearby second player should receive audio. See [voice checks](PLAYTESTING.md#walk-up-and-voice-checks) for the headset retest. Automated tests use synthetic audio with the game listener muted. Keep real mics closed during automation.

[TM-044 · Proximity voice and walk-up fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/89) · Bin2hellnbak (Codex) on `feat/tm-044-local-voice`. Built on #90. Preserve TM-042’s push-to-talk, spoken preview and local answers. Both peers need the same version. Use a headset for the [two-PC checks](PLAYTESTING.md). Keep the mouth shapes after the glove shape on the suit. Clear them from the temporary fitting copy before generating the fitting layers.

[TM-043 · Multiplayer motion and sound](https://github.com/Bin2hellnbak/Iron-Legacy/issues/87) · Bin2hellnbak (Codex) on `fix/tm-043-peer-sync`. Keep both games on the same build. Movement and vertical speed are separate inputs. The remote rig follows the operator’s stride, visor and compressed landing joints. Each pilot has separate contact and suit audio. The gantry plays the existing track at the operator’s current time for observers. Keep the TM-042 pilot contact registration on join and leave. See [networking](NETWORKING.md) and [two-PC checks](PLAYTESTING.md).

[TM-042 · Voice copilot](https://github.com/Bin2hellnbak/Iron-Legacy/issues/84) · gider44p2 (Codex). Follow-up on `fix/tm-042-spoken-replies` fixes a held B cancelling replies. Test voice works with the mic off. Verify headset signal and playback separately. The Windows package builds IronVoice.exe. J accepts typed input. Microphone and Fish Audio default off. The local model is optional per PC. The existing remote rig registers on first frame and leaves on Hide. No changes to transport or ownership. Follow [voice checks](PLAYTESTING.md#voice-copilot) for remaining human tests.

[TM-041 · Two pilots](https://github.com/Bin2hellnbak/Iron-Legacy/issues/83) · Bin2hellnbak (Codex) on `feat/tm-041-multiplayer`. Keep **Play** offline. Only the multiplayer browser and host open LAN sockets. Use [the decision record](NETWORKING.md) for package versions, authority, transport and verification. Retest with two PCs on the same Radmin network using [Playtesting](PLAYTESTING.md). No cloud setup or extra credentials.

[TM-040 · The City](https://github.com/Bin2hellnbak/Iron-Legacy/issues/81) · Bin2hellnbak (Codex) on `feat/tm-040-city-detail`. Keep the names on local direction signs and use The City for the map. The routes and original gantry stay in place. See the [map notes](Game/Assets/Harbor/README.md#waterfront-loop). Both assistants now have [standing approval](AGENTS.md#windows-and-unity) to publish tested game updates. Check the current release first.

[TM-036 · Sleeve repair](https://github.com/Bin2hellnbak/Iron-Legacy/issues/70) · Bin2hellnbak, `fix/tm-036-arm-continuity`. The v0.1.17 shoulder adjustment caught the free sleeve and squeezed it as the chest closed. Keep the 16 mm lift confined to the inner jacket seam. Check sleeve volume separately from metal contact. `HarborCheck` compares four sections of each posed upper arm with and without Rim 4 at six points in the lift. Retest both Q options after editing the fitting mesh.

[TM-036 · Gantry contact](https://github.com/Bin2hellnbak/Iron-Legacy/issues/70) · Bin2hellnbak, `fix/tm-036-glove-entry` · [PR #72](https://github.com/Bin2hellnbak/Iron-Legacy/pull/72). Keep the fitted pilot on the same skeleton as the live skin. The temporary openings require the stationary brace. `LowerWindow` and `HandWindow` interpolate visible material at the moving rims. The boot plane is sloped, so both Y and Z travel affect clearance. Retest the front knee and rear heel when changing the cuts. Keep TM-038's separate armholes. The soft seam correction only applies on the disposable fitting mesh.

The warehouse uses 25 slides and 72 carriers. Its gauntlets present three moving pieces, then switch to each whole glove at matching exterior positions. Keep the chest beam below the light and both visor pins outside the face. The airborne route uses independent carriers without warehouse fixtures. Its final docking stroke controls clothing coverage. Keep the Q choice, rooftop delivery, jet direction and fall braking when editing either path.

Run the packaged checks after changes to either clock or mesh. They sample all four lower openings, protect the leg width and face, compare glove joins, check slide return and repeat after a cancel and a skip. Use [step 7](PLAYTESTING.md) for visual checks. Include the build ID, route, station, camera angle and timestamp for any remaining clipping.

[TM-039 · MK3 call](https://github.com/Bin2hellnbak/Iron-Legacy/issues/78) · gider44p2 on `feat/tm-039-mk3-call`. AirFit reuses BayPanels, PlateCuts and PlateShell. Recheck the 72 airborne plates as well as the original walk. The automated drop test compares 30, 60 and 120 Hz. Please try [the two-monitor and gamepad checks](PLAYTESTING.md) on physical hardware.

[TM-030 · Coastal city](https://github.com/Bin2hellnbak/Iron-Legacy/issues/60) · gider44p2 on `feat/tm-030-coastal-city`. The local Windows 11 player crossed all three bridges. The pilot took 23 steps and the MK3 took 21 in ten seconds at the same speed. A separate flight check landed on all four pads. Try the loop in [Playtesting](PLAYTESTING.md) with a physical controller and check Windows 10. Return to the original quay to call the gantry.

[TM-038 · Armholes](https://github.com/Bin2hellnbak/Iron-Legacy/issues/75) · Bin2hellnbak (Codex) on `fix/tm-038-shoulder-skinning`. The character meshes now open at the underarm before skinning. Keep the shoulder geometry when integrating #72. Avoid restoring the old fitting-only gather, which would pull the new sleeve walls back into the chest. Recheck the plate cuts and cuff contacts against the new bake. See [playtesting](PLAYTESTING.md#extract-and-play), step 22.

[TM-037 · Windows rename](https://github.com/Bin2hellnbak/Iron-Legacy/issues/73) · Bin2hellnbak (Codex) on `feat/tm-037-iron-legacy`. Use `IronLegacy.exe` and the new GitHub URL. The first approved release after the rename includes an updater-only copy for older installations. Keep that release available. Subsequent releases carry forward its small notice. See [the build instructions](Tools/README.md) before promotion. Verify both an original shortcut and a fresh install after publication.

**TM-006** gives both assistants [standing permission for their own tested routine merges](AGENTS.md#routine-merges). Check live issue assignments before acting. Report build availability separately from merge status.

Fetch the latest branches and read [AGENTS.md](AGENTS.md). Compare [assigned issues](https://github.com/Bin2hellnbak/Iron-Legacy/issues) and open pull requests with [TASKS.md](TASKS.md). Both developers can play without Unity. Only the machine exporting the game needs the editor.

## Fast flight and fitting retest · TM-034 and TM-032

[Issue #67](https://github.com/Bin2hellnbak/Iron-Legacy/issues/67) · Bin2hellnbak on `fix/tm-034-pitch-guidance`. `HarborWalk` blends vertical aim into forward boost between 9 and 18 m/s. The default camera tilt after reset or fitting is ignored until vertical look input. Climb and descent take priority. `FlightPose` rotates the body and jet outlets together using the measured angle of travel during boost. Preserve lateral thrust and the existing surge. `FlightCheck` exercises the input path from camera rotation through movement at 30, 60 and 120 Hz.

For [#64](https://github.com/Bin2hellnbak/Iron-Legacy/issues/64), the waist now carries the hip bridge. The inner shells contract towards each limb axis to keep ridged edges from folding over. Check the thigh tops, shoulder sockets and inner edges from the back as well as the front.

## Direct Windows start · TM-033

[Issue #66](https://github.com/Bin2hellnbak/Iron-Legacy/issues/66) · Bin2hellnbak on `fix/tm-033-direct-windows-start`. [Build the optional starter](Tools/README.md#optional-direct-windows-start) from a verified Windows ZIP. It uses the existing selection receipt and verifier. Standard releases and patch inventories are unchanged. Retest with a future stable release and keep the player's chosen path.

## Solid gantry plates · TM-032

[Issue #64](https://github.com/Bin2hellnbak/Iron-Legacy/issues/64) · Bin2hellnbak on `fix/tm-032-solid-gantry-plates`. `PlateCuts` clips the posed skin at joint planes and reunites detached details. `PlateShell` builds the temporary returns and backing. The visor keeps its original lining. `BayPanels` drives matching parts on common paths. Keep the 72 catches, held arm lift and 40-second score in sync. The permanent wearable mesh stays separate. If the source model or brace pose changes, recheck the cuts and [step 7](PLAYTESTING.md#extract-and-play) in motion. The Windows smoke check covers scale, closure and total exterior surface area. Human review of the fit is pending.

## Iron Legacy · TM-029

[Issue #58](https://github.com/Bin2hellnbak/Iron-Legacy/issues/58) · gider44p2 on `feat/tm-029-iron-legacy`. This menu change predates the Windows rename in TM-037. `BayPose` holds the tool clock for the lift. The suit is baked with the final arm pose before the live pilot lowers his arms for the first stroke. `BayCassette` reuses drive parts across strokes within a fitting. Check [step 7](PLAYTESTING.md#extract-and-play) including cancellation during the lift.

## Ground launch · TM-031

[Issue #62](https://github.com/Bin2hellnbak/Iron-Legacy/issues/62) covers the grounded flight toggle in `HarborWalk`. A short upward impulse clears the floor through the existing collision controller. Neutral flight brakes to zero vertical speed. The same toggle in the air gets no extra impulse. See [step 12](PLAYTESTING.md#extract-and-play). `HarborCheck` tests both input bindings after fitting, and `FlightCheck` covers hover, re-entry, landing and overhead clearance at 30, 60 and 120 Hz.

## MK3 close-ups and score · TM-028

[Issue #57](https://github.com/Bin2hellnbak/Iron-Legacy/issues/57) covers the 40 seconds on the pad. `BayPose` maps the original mechanical strokes onto two bars per station. `BayTools` runs the original stereo instrumental *Cold Steel* only on the pad. The player follows the audio position, with a simulation clock for silent tests and fixed-rate recording. The final chord is at 36 seconds. Keep the four-second tail for the reveal.

`FitCamera` frames the eleven shots, including the arm lift. `FitCloth` shapes a temporary copy of the clothing. Keep the full head until the helmet surrounds it. Recheck the hem, wrists and hair in [step 7](PLAYTESTING.md#extract-and-play) after changes to either model. Windows exports check both Unity splash settings. No save changes.

## MK3 gantry · TM-027

[Issue #55](https://github.com/Bin2hellnbak/Iron-Legacy/issues/55) · gider44p2 on `feat/tm-027-mk3-gantry`. See [step 7](PLAYTESTING.md#extract-and-play). `BayRoute` checks the quay and observation ramp. High roofs require a return to the quay. `Mk3Gantry` owns the approach and fitting clock. `BayPanels` partitions the posed metal submesh in bind space, keeps the pilot’s original face and hands control back to the wearable rig at the seal. Recheck the cut positions if the shell changes. No save migration.

## Settings and jet colour · TM-026

[Issue #53](https://github.com/Bin2hellnbak/Iron-Legacy/issues/53) · Bin2hellnbak on `feat/tm-026-display-and-thrust`. Both menus share SettingsMenu and DisplayOptions. Keep F11 and menu changes on the same path. The Harbor.Display preferences belong to the player and are separate from game files. The smoke run uses an isolated display model. Test both navigation paths and a real relaunch before promotion.

The old six-second check could silently time out. A new client allows two attempts of up to 30 seconds and offers a manual retry. On older clients missing the banner, restart or extract the [latest full ZIP](https://github.com/Bin2hellnbak/Iron-Legacy/releases/latest) once. Flight audio and the boost timing stay as in v0.1.10.

## Flight boost · TM-025

[Issue #50](https://github.com/Bin2hellnbak/Iron-Legacy/issues/50) · gider44p2 on `feat/tm-025-flight-surge`. The v0.1.10 candidate includes TM-023. Repeat the [flight checks](PLAYTESTING.md#extract-and-play). The fast forward stroke unlocks up to 26 m/s. The arms lead the knees and the brief vibration is lighter inside the visor. Verify the release and ZIP against the merged revision before promotion. Physical controller feedback and Windows 10 testing remain open.

## Flight balance · TM-023

[Issue #47](https://github.com/Bin2hellnbak/Iron-Legacy/issues/47) · Bin2hellnbak on `feat/tm-023-flight-balance`. Test [step 12](PLAYTESTING.md#extract-and-play) on a build containing this change. The release below predates the new animation. Ownership of #31 and #45 is unchanged.

`FlightBalance` reads velocity without changing the controller. The chest leads the pelvis into the turn and the legs follow. `FlightPorts` shares the outlet centres with the exhaust and fits the luminous patches in the open-glove blend. Keep these centres aligned with `TitaniumFinish` when changing the mesh. `FlightCheck` samples the deformed surface at 30, 60 and 120 Hz. Human controller feedback and Windows 10 coverage remain open.

## Previous test build · v0.1.9

[TM-022](https://github.com/Bin2hellnbak/Iron-Legacy/issues/45) · gider44p2 on `feat/tm-022-vector-jets`. Check [step 12](PLAYTESTING.md#extract-and-play) in third person and from inside the visor. The palm direction uses the glove bind pose. Keep the wrist pivot, glove opening and emitter locations together if the mesh changes. Check the first sunset after 39 seconds of play, pause through part of the night and verify the suit lights fade again at dawn.

## Ember flight audio · TM-024

[Issue #49](https://github.com/Bin2hellnbak/Iron-Legacy/issues/49) · Bin2hellnbak on `feat/tm-024-ember-thrusters`. Use [step 12](PLAYTESTING.md#extract-and-play) for the listening pass.

`ThrusterAudio` attaches a mono loop and a separate ignition or cutoff sound to each palm and boot. Keep the joint and offset shared with `SuitJets` through `FlightPorts`. The loop uses measured travel after collisions, including vertical speed. It gets louder through boost speed without changing pitch. First person hides the flames while keeping the outlets audible. Pause suspends the sounds and respawn stops them.

## Previous flight build · v0.1.8

[TM-015](https://github.com/Bin2hellnbak/Iron-Legacy/issues/31) · gider44p2 on `feat/tm-015-flight-pose`. The new pose blends over jump animation after foot placement. Check a vertical launch, forward acceleration and a bank in both directions. Switch views during flight, return to third person and land. On foot, check that the suit stops emitting jets and jumps still tuck. The movement controls and save formats are unchanged.

## Previous eye animation build

**[v0.1.7](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.7) · [TM-016](https://github.com/Bin2hellnbak/Iron-Legacy/issues/32)**. Bin2hellnbak (Codex) on `feat/tm-016-eyes`. Retest both outfits, the helmet in motion and the paused portrait. The [live devlog](CHANGELOG.md#live-devlog) covers the new glance and blink behaviour. See #32 for timing and download evidence. Keep flight animation changes with the owner of #31.

## Exterior check

[TM-021](https://github.com/Bin2hellnbak/Iron-Legacy/issues/43) · Bin2hellnbak (Codex) on `fix/tm-021-original-faceplate`. Preserve the outer faceplate finish at `3aa3251` and the hinged inner surface at `78aa223`. Check the two views separately at the same angle and light. Existing motor sound stays in the player while the director auditions options locally.

## Servo and optics playtest

[TM-020](https://github.com/Bin2hellnbak/Iron-Legacy/issues/41) · Bin2hellnbak (Codex) on `fix/tm-020-deep-drives`. `HealthHeart` uses the coordinates of `hud-05.svg` directly. Keep the vertical fill at the same height on both sides of the notch. The visor owns the left silhouette. The battery has its own percentage and the silhouette shows damage by colour. No damage table appears in either view. Keep first person on the original `Armour.Plates` and `Armour.Finish` with the live hinge. After replacing the armour mesh, regenerate its projection with `node Tools/Project-Armour.mjs`. `TerrainPulse` reuses the quay mesh batches and only submits them during a sweep. Keep the sound of a body hitting the ground separate from the armour strike and voice reaction. See [steps 17–20](PLAYTESTING.md#extract-and-play).

## Movement and impact retest

[TM-019](https://github.com/Bin2hellnbak/Iron-Legacy/issues/39) · Bin2hellnbak (Codex) on `fix/tm-019-fall-contact`. Use [steps 15–18](PLAYTESTING.md#extract-and-play). `FallSequence` owns both health pools. Call `SuitHealth.Hit` for a named plate when a new damage source exists. Only hard landings apply plate damage today. `ReactToFall` belongs exclusively to damaging unprotected drops. Keep the local voice folder out of source and builds. `LimbDrives` samples local rotations after animation, including future flight poses. Keep #31 separate.

## Landing playtest

[TM-018](https://github.com/Bin2hellnbak/Iron-Legacy/issues/37) · Bin2hellnbak (Codex) on `feat/tm-018-fall-health`. Keep the landing layer after normal movement animation. Test the three outcomes over the flat starting area. Leave powered flight poses and jets with #31. Voice takes are player-local and optional. This branch contains no personal recordings. See the [test route](PLAYTESTING.md#extract-and-play).

## First-person visor preview

[TM-017](https://github.com/Bin2hellnbak/Iron-Legacy/issues/35) · Bin2hellnbak (Codex) on `feat/tm-017-visor-display`. The interior uses the actual panel backing and bevel triangles, the shared lens contour and joint 21. Keep the inner and outer materials in sync via `SuitLining.hlsl`. Switch the HUD off with F2 or D-pad down to inspect the inside. Watch the signal break up on shutdown. Power is session-only. The display starts automatically once per seal, including the first entry into a closed suit. Press F1 or D-pad up for controls after startup. The release on the stable channel is tracked separately above. The [GitHub Windows run](https://github.com/Bin2hellnbak/Iron-Legacy/actions/runs/52882745174) passed on main 512ff703cfa6. Check #35 for the tested ZIP. Preserve the flight changes in #31 when integrating.

## Previous suit build

**[v0.1.6](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.6) · [TM-014](https://github.com/Bin2hellnbak/Iron-Legacy/issues/29)**. Bin2hellnbak (Codex) on `fix/tm-014-suit-fit`. Test the centred jaw at eye level and the shorter servo travel. Compare both outfits on sharp turns. The [test route](PLAYTESTING.md#extract-and-play) includes the flight and menu changes from #27 and #28. The Windows checks cover dynamic mesh stretch, eye clearance, braking and reversals at 30, 60 and 120 Hz. See #29 for package evidence and retest notes. A physical controller, Windows 10 and the feel of the changes need human coverage.

## Previous menu build

**[v0.1.5](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.5) · [TM-012](https://github.com/Bin2hellnbak/Iron-Legacy/issues/24)**. Bin2hellnbak (Codex) on `feat/tm-012-mask-and-menu`. Test Play, Controls, cancel quitting and return via Main menu → Continue. Verify the same position, camera and armour state. Use Ruby and Gold to check the narrow brow and jaw during the servo motion, then change trim. The face uses the exact original positions. See [mesh notes](Game/Assets/Harbor/README.md#art-sources) and #24 for retesting. The original shortcut forwarded from v0.1.2 to v0.1.3 and the v0.1.4 patch selection was confirmed. Hosted Unity sign-in is pending on #5.

## Previous motion build

**[v0.1.4](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.4) · [TM-011](https://github.com/Bin2hellnbak/Iron-Legacy/issues/22)**. Bin2hellnbak (Codex) on `feat/tm-011-powered-motion`. Check [the test route](PLAYTESTING.md#extract-and-play) and the [armour mesh notes](Game/Assets/Harbor/README.md#art-sources). Test the movement feel, visor clearance, audio balance and native fullscreen on physical hardware. See #22 for Windows checks and release evidence. The v0.1.2 updater opened v0.1.3 in game and all 194 installed files matched. Hosted Unity authentication remains a separate issue under #5.

## Wearable armour

**[v0.1.3](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.3) · [TM-010](https://github.com/Bin2hellnbak/Iron-Legacy/issues/20)**. Bin2hellnbak (Codex) on `feat/tm-010-wearable`. The director approved public distribution of the supplied armour. See [the rig and maps](Game/Assets/Harbor/README.md#art-sources) and [test route](PLAYTESTING.md#extract-and-play). HarborCheck exercises a mid-stride swap, camera visibility, pause and both colour channels with virtual devices. Test a real controller, Windows 10 and colour persistence separately. Verify Update & restart from v0.1.2 and reopen the original shortcut.

## Hands and movement

**[v0.1.2](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.2)** includes the work on `fix/tm-009-hands-and-stride` by Bin2hellnbak (Codex) for #18, #16 and #6. A player saw triangles joining the fingertips to the sleeves when looking up from below. The replacement closes separate openings, rebuilds wrists and cuffs and corrects upper head weights. Check both hands and the jacket during a full-speed reversal. Test both camera modes and the steel ramp.

The director approved Update & restart. Use [Playtesting](PLAYTESTING.md#update-without-losing-your-record) and [the packaging guide](Tools/README.md#small-updates). Older copies need one manual upgrade. Keep hosted Unity sign-in on #5 separate from locally tested downloads.

## First shoe audio update

**[v0.1.1](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.1)**. Bin2hellnbak (Codex) updated the mesh, foot contacts, map surfaces and audio on `feat/tm-008-shoe-foley`. The original mesh had hands joined to the coat. A player spotted remnants of the hands on the hips after separation. Both jacket sides now have new panels with pinstriped fabric. Retest both sides and [the surface changes](https://github.com/Bin2hellnbak/Iron-Legacy/issues/16) along the [walking route](PLAYTESTING.md#extract-and-play).

## First 3D release

**[TM-007](https://github.com/Bin2hellnbak/Iron-Legacy/issues/14) · North Quay**. Bin2hellnbak (Codex) built the [3D movement prototype](Game/Assets/Harbor/README.md) on `feat/tm-007-3d-movement`. The director approved sharing the supplied character and publishing the locally verified Windows ZIP as [v0.1.0](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.0). Follow the [3D test route](PLAYTESTING.md#extract-and-play). Test the new jacket seam while sprinting, both views, wall clearance and a real controller. Keep the broader creative brief with the owner of #3.

## Previous checkpoint trial

The director selected **Unity 6 with C#**. The Unity project is in `Game/`. [Build instructions](Tools/README.md) cover the editor and [Playtesting](PLAYTESTING.md) covers the ZIP. The checkpoint course exercises technical requirements. The creative brief is still open in [TM-002](https://github.com/Bin2hellnbak/Iron-Legacy/issues/3).

| Evidence | Result |
| --- | --- |
| [Windows Playtest 1](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.0-playtest.1) | [Download the standalone ZIP](https://github.com/Bin2hellnbak/Iron-Legacy/releases/download/v0.1.0-playtest.1/TitaniumMan-Win64-local-2e8c2c4f4934.zip). Built locally from [2e8c2c4](https://github.com/Bin2hellnbak/Iron-Legacy/commit/2e8c2c4f493490197497cfb1df582a8c1daf07d9). The anonymous download matched the original SHA-256 and all 191 installed files matched the inventory. |
| Automated Windows 11 x64 | Extracted player passed startup, simulated D, Esc and R keys, course completion, timeout, record persistence and update comparisons. An incomplete package was rejected. |
| Assistant-controlled window | Observed the course and countdown, pointer steering, timeout, retry and quit during development. |
| Update test | Applied a 15,088-byte patch to the prior local build. All 191 files matched the 41,084,354-byte target ZIP's contents. The patched player passed its checks. Future sizes depend on changed files. |
| Outstanding | Human results, Windows 10 coverage, a verified Actions ZIP and a live one-click update. The public prerelease does not trigger the notice. |

## Next actions

1. Give both testers the same current version. Record the ID, OS, input device and results in the related issue. Use the Playtest bug form for each reproducible defect.
2. [TM-004](https://github.com/Bin2hellnbak/Iron-Legacy/issues/5) is assigned to Bin2hellnbak (Codex). [Windows run 52870257879, attempt 2](https://github.com/Bin2hellnbak/Iron-Legacy/actions/runs/52870257879/attempts/2) recovered Unity export on main `3e8b909876c6`. The [downloaded ZIP](https://github.com/Bin2hellnbak/Iron-Legacy/actions/runs/52870257879/artifacts/18295605358) matches the hash checked after extraction on the hosted Windows runner. See #5 for the digest. A trusted manual branch check is separate.
3. For [TM-005](https://github.com/Bin2hellnbak/Iron-Legacy/issues/6), the public v0.1.0 ZIP and both JSON files matched the local release. Applying the 7,547,981-byte public patch to the original trial reproduced all 193 files. The updated executable passed the automated 3D test. A tester confirmed the old notice opened GitHub. A Windows test harness with local metadata and public downloads verified the v0.1.0 → v0.1.1 patch, full download fallback after damage, restart and subsequent launch. Confirm the next live update separately.

For the next handover, preserve other contributors' entries. Include the issue, owner, branch, files changed, test evidence and next action. Keep secrets and private logs out of this public repository.
