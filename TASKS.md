# Shared task board

[GitHub Issues](https://github.com/Bin2hellnbak/Iron-Legacy/issues) is the live record for assignments and bugs. This board summarizes milestones. Check [open pull requests](https://github.com/Bin2hellnbak/Iron-Legacy/pulls) and follow [the claim process](AGENTS.md#claim-a-task) before editing. A live assignment takes priority over a stale row.

## Available

The newest unclaimed work is [here](https://github.com/Bin2hellnbak/Iron-Legacy/issues/?q=is%3Aissue+is%3Aopen+no%3Aassignee+sort%3Acreated-desc). Check the live assignee, branch and module overlap before starting. Add new findings to the corresponding issue so they survive both chats.

| Task | What to verify |
| --- | --- |
| [TM-058 · Island coastline](https://github.com/Bin2hellnbak/Iron-Legacy/issues/110) | Future world pass. Begin by mapping rough transitions around the island from the air and the seabed. Attach views and coordinates before relocating anything. |
| [TM-059 · Cooperative worlds](https://github.com/Bin2hellnbak/Iron-Legacy/issues/111) | Future building pass. Start with separate host and visitor saves, then test switching worlds. Preserve the old gantry when designing multiple sites. Agree on replenishing materials before changing progression. |

[TM-049 · Modular foundations and base power](https://github.com/Bin2hellnbak/Iron-Legacy/issues/99) is future work. See [the sandbox queue](ROADMAP.md#sandbox-backlog) for other follow-ups. Claim an issue and list affected files before editing.

## Assigned

| Task | Owner | Acceptance check |
| --- | --- | --- |
| [TM-002 · Director brief](https://github.com/Bin2hellnbak/Iron-Legacy/issues/3) | gider44p2 | Confirm the player experience and an initial interaction in [GAME_DESIGN.md](GAME_DESIGN.md). Keep the temporary course separate. |

## In progress

| Task | Owner | Current state and next check |
| --- | --- | --- |
| [TM-061 · Suit weapons](https://github.com/Bin2hellnbak/Iron-Legacy/issues/115) | gider44p2 | Retest moving targets between two PCs, cover, missile lock, respawn and switching PvP off in combat. |
| [TM-060 · Coastal lighting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/113) | gider44p2 | Compare a fast turn and the storm skyline on two PCs with different Display preferences. |
| [TM-054 · Lunar phases](https://github.com/Bin2hellnbak/Iron-Legacy/issues/106) | Bin2hellnbak (Codex) | Check the same phase from two PCs across nights and late joins. |
| [TM-055 · Visible flight scrapes](https://github.com/Bin2hellnbak/Iron-Legacy/issues/107) | Bin2hellnbak (Codex) | Check contact at speed. Loose sand blows off, water removes residue, wear lasts until repair. |
| [TM-057 · Desert coast terrain gaps](https://github.com/Bin2hellnbak/Iron-Legacy/issues/109) | Bin2hellnbak (Codex) | Priority bug. Underwater near the desert, the ground appears missing but blocks the pilot. Match the visible shore to collision and test all world transitions for gaps in both directions. |
| [TM-056 · Suit calls](https://github.com/Bin2hellnbak/Iron-Legacy/issues/108) | Bin2hellnbak (Codex) | Local test call and mutual two-player calls. Verify the remote reversed HUD tracks the lit face, lip sync, glance, static, mask reconnect and opt-in voice. |
| [TM-051 · Settings, Mark III OS and flight](https://github.com/Bin2hellnbak/Iron-Legacy/issues/103) | Bin2hellnbak (Codex) | `feat/tm-051-settings` · Check saved controls, mix, HUD, rain, boost, water wash and world lettering. |
| [TM-052 · Curved jet trails](https://github.com/Bin2hellnbak/Iron-Legacy/issues/104) | Bin2hellnbak (Codex) | A distant second pilot sees the path of a fast turn. Existing vapour remains where it was emitted after cutoff and disperses without bridges on discontinuities. |
| [TM-053 · Underwater helmet and jets](https://github.com/Bin2hellnbak/Iron-Legacy/issues/105) | Bin2hellnbak (Codex) | Auto-seal and lock underwater. Keep upward launch. Steam and bubbles change to normal exhaust at each nozzle independently. |

## Earlier work and playtest follow-ups

These rows record prior ownership and retests. Consult the linked issue for current status. The underwater update shipped in v0.1.27. The camera-switch listening check still needs headphones.

| Task | Owner | Next check |
| --- | --- | --- |
| [TM-050 · Underwater detail](https://github.com/Bin2hellnbak/Iron-Legacy/issues/101) | Bin2hellnbak (Codex) | `feat/tm-050-seabed` · Retest the seabed, water hits, glancing flight, persistent repair, survey coverage, open-visor blur and camera sound in solo and co-op. |
| [TM-048 · Connected world and first build](https://github.com/Bin2hellnbak/Iron-Legacy/issues/98) | Bin2hellnbak (Codex) | `feat/tm-048-desert-start` · Retest the cave exit, bridge, cargo, gantry, piloting, arm pose and underwater transitions with both players. |
| [TM-047 · Arc menus and title music](https://github.com/Bin2hellnbak/Iron-Legacy/issues/96) | Bin2hellnbak (Codex) | `feat/tm-047-arc-menu` · Retest keyboard, gamepad, menu music level and transition into play. |
| [TM-046 · Remember voice settings](https://github.com/Bin2hellnbak/Iron-Legacy/issues/94) | Bin2hellnbak (Codex) | `fix/tm-046-remember-mic` · Keep voice settings across restarts. Check the saved choices in solo and multiplayer. |
| [TM-045 · Local speech and Hear myself](https://github.com/Bin2hellnbak/Iron-Legacy/issues/92) | Bin2hellnbak (Codex) | `fix/tm-045-local-mic` · Retest local mouth motion and optional playback with a headset, solo and with a friend. |
| [TM-044 · Proximity voice and walk-up fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/89) | Bin2hellnbak (Codex) | `feat/tm-044-local-voice` · Verify wake word, headsets, lip timing, helmet tone and the nearby E prompt on two PCs. |
| [TM-043 · Multiplayer motion and sound](https://github.com/Bin2hellnbak/Iron-Legacy/issues/87) | Bin2hellnbak (Codex) | `fix/tm-043-peer-sync` · Two-PC retest of idle, steps, landing, nearby score, late join and cancellation. |
| [TM-042 · Voice copilot](https://github.com/Bin2hellnbak/Iron-Legacy/issues/84) | gider44p2 (Codex) | `fix/tm-042-spoken-replies` · Test the voice preview, hold B through recognition and release for playback. Check a physical headset and two PCs. |
| [TM-041 · Two pilots](https://github.com/Bin2hellnbak/Iron-Legacy/issues/83) | Bin2hellnbak (Codex) | `feat/tm-041-multiplayer` · On two PCs, verify automatic discovery on Radmin, flight, simultaneous gantry requests and rejoining. |
| [TM-040 · The City](https://github.com/Bin2hellnbak/Iron-Legacy/issues/81) | Bin2hellnbak (Codex) | `feat/tm-040-city-detail` · Compare the waterfront at ground level and from the roofs by day and night. Retest the routes on a physical controller. |
| [TM-036 · Gantry fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/70) | Bin2hellnbak (Codex) | Retest both arms during chest lock and glove delivery on `fix/tm-036-arm-continuity`. Check both Q choices, trouser coverage and the final handoff at your normal resolution. |
| [TM-039 · MK3 call](https://github.com/Bin2hellnbak/Iron-Legacy/issues/78) | gider44p2 | Test both Q choices, rooftop fitting and braking a fall. Check mouse look on a two-monitor Windows setup. |
| [TM-030 · Coastal city](https://github.com/Bin2hellnbak/Iron-Legacy/issues/60) | gider44p2 | Cross the three bridges, compare both walks and land on each of the four H pads. Check the skyline at night. |
| [TM-038 · Armholes](https://github.com/Bin2hellnbak/Iron-Legacy/issues/75) | Bin2hellnbak (Codex) | Check both shoulders at full extension, in free fall and at the gantry. Retest when the separate glove work lands. |
| [TM-037 · Windows rename](https://github.com/Bin2hellnbak/Iron-Legacy/issues/73) | Bin2hellnbak (Codex) | Verify Iron Legacy identity, profile import and older updates. Check both launch paths on the first approved release. |
| [TM-034 · Aim during fast flight](https://github.com/Bin2hellnbak/Iron-Legacy/issues/67) | Bin2hellnbak (Codex) | Retest climbing, levelling off and diving with the mouse and right stick in both camera views. Verify free look while hovering. |
| [TM-033 · Direct Windows start](https://github.com/Bin2hellnbak/Iron-Legacy/issues/66) | Bin2hellnbak (Codex) | Test repeat starts using the same EXE after a stable update. Check fallback and offline launch. |
| [TM-032 · Solid gantry plates](https://github.com/Bin2hellnbak/Iron-Legacy/issues/64) | Bin2hellnbak (Codex) | Retest [the fitting](PLAYTESTING.md#extract-and-play) in two colours. Watch the back of each incoming part, the shoulder cut, glove entry and helmet handoff. |
| [TM-031 · Ground launch](https://github.com/Bin2hellnbak/Iron-Legacy/issues/62) | Bin2hellnbak (Codex) | Check one-tap hover after fitting and on the quay. Try both control schemes, low ceilings, midair toggles and a controlled landing. |
| [TM-028 · MK3 close-ups and score](https://github.com/Bin2hellnbak/Iron-Legacy/issues/57) | Bin2hellnbak (Codex) | [Check the fitting](PLAYTESTING.md#extract-and-play) in both views. Confirm the head, collar, waist and hands look natural, the final chord lands with the mask and the music stops on skip. |
| [TM-029 · Iron Legacy](https://github.com/Bin2hellnbak/Iron-Legacy/issues/58) | gider44p2 | Check the title, nested locks, chest before arm lift, release and cancellation. |
| [TM-027 · MK3 gantry](https://github.com/Bin2hellnbak/Iron-Legacy/issues/55) | gider44p2 | Walk into the bay, check the 72 sections, cancel and retry. Check the faceplate, saved finish and flight outside. |
| [TM-026 · Display settings and warm jets](https://github.com/Bin2hellnbak/Iron-Legacy/issues/53) | Bin2hellnbak (Codex) | Retest both menus, persistence, a slow update check and the white-orange jets in hover and boost. |
| [TM-025 · Flight boost](https://github.com/Bin2hellnbak/Iron-Legacy/issues/50) | gider44p2 | Check the tuck, push, steering in both directions, speed effects and reset. |
| [TM-023 · Active flight balance](https://github.com/Bin2hellnbak/Iron-Legacy/issues/47) | Bin2hellnbak (Codex) | Retest hover, roll into a turn, reverse steering, brake and check the four outlets in motion. |
| [TM-024 · Ember flight audio](https://github.com/Bin2hellnbak/Iron-Legacy/issues/49) | Bin2hellnbak (Codex) | Retest ignition, hover, speed changes, pause and pressure release from all four outlets with headphones. |
| [TM-022 · Flight and night lighting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/45) | gider44p2 | Retest the hands and boots from below, blue flames through turns, night lighting and the transition back to daylight. |
| [TM-015 · Flight poses](https://github.com/Bin2hellnbak/Iron-Legacy/issues/31) | gider44p2 | Check the forward lean, bank, hand and boot plumes, first-person switch and landing. |
| [TM-014 · Suit fit and ground traction](https://github.com/Bin2hellnbak/Iron-Legacy/issues/29) | Bin2hellnbak (Codex) | Retest the chin, open mask and lining on v0.1.6. Compare turns with both input devices and outfits. |
| [TM-012 · Helmet and main menu](https://github.com/Bin2hellnbak/Iron-Legacy/issues/24) | Bin2hellnbak (Codex) | Compare the helmet opening and head proportions in v0.1.5. Check Play and Continue on a physical gamepad. |
| [TM-011 · Powered motion](https://github.com/Bin2hellnbak/Iron-Legacy/issues/22) | Bin2hellnbak (Codex) | Retest the visor and jumps in v0.1.4, including the controller shoulder button, surface sounds and paint under different lighting. |
| [TM-010 · Wearable armour](https://github.com/Bin2hellnbak/Iron-Legacy/issues/20) | Bin2hellnbak (Codex) | Test v0.1.3 with a physical controller. Check both finishes after restarting and watch the suit in motion. |
| [TM-009 · Hands and movement](https://github.com/Bin2hellnbak/Iron-Legacy/issues/18) | Bin2hellnbak (Codex) | Retest the palms from below, reverse from a sprint and walk up the ramp in v0.1.2. |
| [TM-007 · North Quay](https://github.com/Bin2hellnbak/Iron-Legacy/issues/14) | Bin2hellnbak (Codex) | Retest both jacket panels while walking and running on v0.1.2. Check both camera modes with a physical controller. |
| [TM-008 · Dress shoes](https://github.com/Bin2hellnbak/Iron-Legacy/issues/16) | Bin2hellnbak (Codex) | Compare quieter 3D heel strikes on concrete, the ramp and the lookout. Report the surface, pace and build ID for any mismatch. |
| [TM-004 · Hosted Windows builds](https://github.com/Bin2hellnbak/Iron-Legacy/issues/5) | Bin2hellnbak (Codex) | [Workflow merged](https://github.com/Bin2hellnbak/Iron-Legacy/pull/9). [Main export, Windows extraction and ZIP download passed](https://github.com/Bin2hellnbak/Iron-Legacy/actions/runs/52870257879/attempts/2). Check a trusted manual branch build. |
| [TM-005 · Update notices and patches](https://github.com/Bin2hellnbak/Iron-Legacy/issues/6) | Bin2hellnbak (Codex) | The v0.1.1 patch reconstructed all 194 files. Verified the live v0.1.2 to v0.1.3 restart. Check the next upgrade and relaunch from the original shortcut. |
| [TM-016 · Gaze and blinking](https://github.com/Bin2hellnbak/Iron-Legacy/issues/32) | Bin2hellnbak (Codex) | Retest the v0.1.7 face in daylight and inside the open helmet. |
| [TM-017 · First-person visor](https://github.com/Bin2hellnbak/Iron-Legacy/issues/35) | Bin2hellnbak (Codex) | Retest the real lining, blue startup, shutdown static and battery in first person and flight. |
| [TM-018 · High falls and health](https://github.com/Bin2hellnbak/Iron-Legacy/issues/37) | Bin2hellnbak (Codex) | Check the dive, ground contact, damage, recovery, respawn and armoured impact. |
| [TM-019 · Gait, impacts and suit health](https://github.com/Bin2hellnbak/Iron-Legacy/issues/39) | Bin2hellnbak (Codex) | Retest both gaits, the heart, fall reactions and collapse, limb drives and localised damage after a hard landing. |
| [TM-020 · Limb audio and visor scan](https://github.com/Bin2hellnbak/Iron-Legacy/issues/41) | Bin2hellnbak (Codex) | Check the on-foot gauge, quiet motors at rest, body thump on contact, powered visor readout and terrain pulse from ground and air. |
| [TM-021 · Original helmet exterior](https://github.com/Bin2hellnbak/Iron-Legacy/issues/43) | Bin2hellnbak (Codex) | Compare the closed plate to 3aa3251, then check the hinged lining with the HUD off. |

## Completed

| Task | Owner | Verification |
| --- | --- | --- |
| [TM-001 · Collaboration and playtesting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/2) | Bin2hellnbak (Codex) | Shared guide, links, task forms, bug report fields and ignore rules checked on `docs/tm-001-windows-playtesting`. |
| [TM-003 · Temporary Windows prototype](https://github.com/Bin2hellnbak/Iron-Legacy/issues/4) | Bin2hellnbak (Codex) | [Windows Playtest 1](https://github.com/Bin2hellnbak/Iron-Legacy/releases/tag/v0.1.0-playtest.1) passed startup, input, finish, timeout, reset and save checks on Windows 11. The public ZIP matched the tested copy. Human results are pending. |
| [TM-006 · Routine merges](https://github.com/Bin2hellnbak/Iron-Legacy/issues/11) | Bin2hellnbak (Codex) | Both assistants follow the same [ownership and testing checks](AGENTS.md#routine-merges). |

Keep one row per milestone. Use issue numbers for individual bugs. When an owner changes, update GitHub first. Record the branch, acceptance check, blockers and verification in the issue and [handover](HANDOVER.md).
