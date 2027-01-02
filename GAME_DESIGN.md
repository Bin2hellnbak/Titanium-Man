# Iron Legacy game design

## Suit combat · TM-061

The director requested independent repulsors, a chest cannon, microguns, missiles and a PvP setting for free attacks. The host enables combat once per session. Both pilots can then fire without invitations. Use a separate 100-point combat shield so PvP does not spend saved armour integrity or building materials. Cover stops shots, and defeated pilots get a short protected return to play. Pause and fitting interrupt firing.

## Coastal light

The sky and sea mist follow the world clock. The same low sun catches coated metal, wet stone and tower glazing differently. Preserve readable silhouettes at dusk and the existing light cues underwater and inside the mountain. Keep first-person blur restrained and give each pilot local controls for blur and volumetric fog.

## Helmet link and shared worlds

The caller sees the other pilot's animated face behind that pilot's own reversed instruments. Each pilot opts in. A raised mask permits an incoming ring but hides the invitation. Opening either mask interrupts video until both are closed. Closing the link restores the normal 32 m voice range. Existing voice permissions, mute and push-to-talk apply throughout.

Today one host shares a single site and its materials. Guests help construct it and retain their separate personal world. Multiple independent sites and a natural island coastline are [future work](TASKS.md#available). The eight-night lunar cycle follows shared session time.

## Interface, weather and flight · TM-051

Arc is the shared menu style. Display, Audio, Key bindings and Jarvis are separate pages. The physical visor and power transitions remain common to the suit. Each future suit gets its own display identity and startup. Mark III OS identifies itself during the first seal of a fitting. A third-person seal counts too. Resealing or changing perspective restores the HUD directly. Keep armour condition colour-only. The long vertical battery sits to the left of the damage silhouette with charge below. The unsuited heart stays off the helmet display.

A moving boost produces a single immediate kick in the direction of input, then climbs toward 81 m/s. The jet paths trace curved turns. Flight with the mask up blurs world text and construction holograms. Water seals the helmet, with each nozzle independently changing to bubbles. The wearer hears the regulator more clearly than observers.

Outdoor rain falls through the world. Keep visor impacts separate, infrequent and large enough to read. Droplets cling, run with gravity, shed sideways at speed and fade. The weather follows the shared day clock. The recording layers and the metal patter respond to cover and suit state.

## Current direction · TM-048

Iron Legacy is a grounded, open-ended survival sandbox. Begin as an ordinary person in the largest chamber of a mountain hideout. Climb through pools of lamplight to a sparse, rocky desert. Follow rutted roads to potential factory sites, forested snowy high ground and the coastal city. The areas belong to one walkable, flyable map. No travel or free suit shortcuts in the shared game.

The first loop is finding open land, placing a gantry, delivering supplies and fitting an MK3 to explore farther. The crew shares one starter stock and one construction site. Build a full-detail hologram from final geometry. Show the name and supplied and remaining materials on the plan. Keep bag contents in the I grid. Leave the world visible during B selection and placement. Both use the Arc style. V or the controller switches camera during play.

The MK3 is one personal suit. Later players should be able to own several. Future bases have shared power. Allow wall clearance around an unchanged gantry. See [the building backlog](ROADMAP.md#sandbox-backlog). Foundation snapping, energy and additional suits are future mechanics.

## Arc menus (TM-047)

The director chose the cyan Arc interface. The holographic portrait uses the MK3 model. Round icon rings, illuminated edges and a brighter press state identify interactive buttons. This applies to menus and fitting choices. Preserve the established in-suit HUD, visor boot and shutdown. The original instrumental **Arc Drive** loops during title navigation and fades away in The City.

## Voice copilot (TM-042)

The director chose push to talk or continuous gameplay listening, optional on-device answers and one specific Fish Audio voice. The player can issue the same commands by typing. Only a fixed set of game commands can move the pilot. Answers are display and speech only. Fly via the existing suit and collision controller, approaching above the goal and returning control on arrival, obstruction, loss of contact or manual input. Use the other pilot already visible in the shared city.

**First playtest question**

Can both players find a level site and build a working gantry without a waypoint, teleport or outside instructions?

## Current decisions

**Optional two-player free roam.** The director chose automatic LAN discovery so two friends can meet on the same Wi-Fi or private Radmin network. Keep the solo start unchanged. Each player controls their own pilot, camera, armour, health and settings. The host owns city time and the single shared gantry, including the approach. The other player can keep exploring or call in armour. Leaving as host ends the shared session. See [networking](NETWORKING.md).

The director wants two ways to fit the MK3. Keep the short walk onto the built pad and let the pilot call individual plates from a standing position, including on a roof. Each plate arrives on its own curve and settles into the same wearable shell. Fire trails follow each palm and sole through turns. Starting flight during a fall retains downward speed while thrust builds, so a late catch can still end in a hard landing.

Use **The City** for the coastal region. North Quay, Meridian and Tideway are local names for navigation. Match the original quay’s industrial materials, human-sized details and readable landmarks across the bay, on foot and in flight. Leave the North Quay warehouse closed. The pilot rolls through each step with a relaxed arm swing. In the MK3, longer steps, steadier wrists and a stronger shift of weight convey the mass of the suit at the same walking speed.

| Topic | Status | Question for discussion |
| --- | --- | --- |
| Vision and audience | Open | Who is the game for and what should they remember? |
| Genre and presentation | Survival sandbox | Do nearby and distant views feel like one coherent world? |
| Core actions | Explore and build | Can a new player supply and operate their first gantry? |
| Goals and progression | Open | What, if anything, gives the player a reason to continue? |
| Controls | Open | Which controls make the intended experience easiest to learn? |
| First playable scope | Open | What is the smallest experiment that would tell us whether the idea works? |

## Decision record

Keep proposals separate from approved decisions. For each approval, record the date, decision, reason, who approved it and the related task or pull request. When a decision changes, link the replacement and preserve the original reasoning.

On 30 December 2026 the director chose **Unity 6 with C#** and standalone Windows 10/11 x64 distribution. The team needs downloadable test builds that run without the editor. See [the prototype task](https://github.com/Bin2hellnbak/Iron-Legacy/issues/4).

The director also requested [small optional updates](https://github.com/Bin2hellnbak/Iron-Legacy/issues/6). Check for a new stable release at launch, keep playing possible offline and let the player decide whether to download.

The three-checkpoint trial is a temporary way to test the build, controls and save location. It leaves the final game design open.

On 30 December 2026 the director requested more weight in the [walk, sprint and reversal](https://github.com/Bin2hellnbak/Iron-Legacy/issues/18), quieter [shoe impacts](https://github.com/Bin2hellnbak/Iron-Legacy/issues/16) at each foot and a [one-click update](https://github.com/Bin2hellnbak/Iron-Legacy/issues/6). Players choose when to download and restart. Preserve the previous installation and keep saves separate.

On 30 December 2026 the director requested a [wearable metallic suit](https://github.com/Bin2hellnbak/Iron-Legacy/issues/20) with a neutral finish so players can recolour it in game. The prototype shares the walking rig and lets players change the main plates and trim independently. This is a cosmetic change.

On 30 December 2026 the director asked for [mechanical suit movement](https://github.com/Bin2hellnbak/Iron-Legacy/issues/22), metallic boots, an opening faceplate and more natural jumps in either outfit. Armour takes slightly longer to accelerate and turn. Top speed, maximum jump impulse and the existing controller stay shared. The director also requested sharper painted metal with the selected colours preserved.

The director requested [a main menu and corrected helmet](https://github.com/Bin2hellnbak/Iron-Legacy/issues/24). Keep the original face at full size. Fit the existing helmet around it and move just the large gold panel, including the inset eyes. Its geometry stays the same when the trim colour changes. The title previews the player's paint without equipping the suit. Continue resumes the current session.

For [TM-014](https://github.com/Bin2hellnbak/Iron-Legacy/issues/29), the director asked for less coasting with a weighty turn. Brake sideways motion independently of body rotation. Keep the momentum of the suit flight added in [#27](https://github.com/Bin2hellnbak/Iron-Legacy/pull/27). The raised plate should stop just above the eyes. Use machined panel edges, graphite, exposed alloy and routed cables on the existing surfaces. Preserve both paint choices.

For [TM-016](https://github.com/Bin2hellnbak/Iron-Legacy/issues/32), the director asked for eyes that can look around and natural blinks. Use coordinated gaze with occasional glances and a quicker close than release. Keep the character’s original head shape in both outfits. The eyes remain active in the paused outfit preview.

For [TM-017](https://github.com/Bin2hellnbak/Iron-Legacy/issues/35), the director requested a quick first-person helmet startup. Let the physical faceplate seal before the two blue projections meet. Assemble the readouts near the centre, then move them to the edges so the middle of the view stays clear. Use actual movement and camera values. Keep controls available throughout.

When power cuts out, the display briefly breaks up over the real hinged plate. A manual display switch lets players look through the lenses. As a first tuning pass, each session starts full and lasts 24 hours on foot or 12 in flight. Removing the suit recharges it in two hours of active play. Pausing freezes the gauge. An empty battery cuts the projection and keeps flight and visor controls available for a safe return.

## High falls

[TM-018](https://github.com/Bin2hellnbak/Iron-Legacy/issues/37) adds freefall and separate landing responses at the director's request. The first tuning pass measures lost height since the apex. Ordinary jumps and drops of up to four metres are safe. Unprotected hard falls cost eight health per additional metre from a pool of 100. Show the remaining fraction in a white heart outside the suit. The fill rises from the bottom. Damage persists across outfit changes. Survivors get back up after the ragdoll settles. Lethal falls end with a short pause and a fresh spawn at the quay. Resetting restores health.

Use the director's `hud-05.svg` outline outside the suit. The white gauge fills vertically through a fixed angular heart. Half health puts the horizontal edge at the centre. Leave a dark line between the fill and the white frame to keep full health readable in daylight.

The suit protects its wearer, hides the heart and braces for a three-point landing before a hard impact. The impact rings out against the surface and kicks up dust. Holding altitude and normal powered touchdowns should keep their existing feel.

[TM-019](https://github.com/Bin2hellnbak/Iron-Legacy/issues/39) carries the falling pose and velocity into the collapse. Every fall that costs pilot health triggers a reaction. Keep this rule local to falling. The suit takes damage independently in 18 zones. A hard landing sends load into the boots and shins, reaching the thighs on larger hits. Brief lens vibration and a heavier metallic impact scale with speed. Show armour integrity exclusively in the powered first-person visor. Show damage by colour on the left silhouette, with a separate charge meter. Repair on the built gantry. No movement penalties are attached to plate damage in this pass.

Keep foot tracks separate in both outfits. Use a stronger arm swing, forward lean and restrained hip roll at sprint speed. The 12 joint drives in the suit follow local movement. Fast swings raise pitch. Let the motors settle quietly between movements.

The director wants the original exterior of the faceplate preserved. For [TM-021](https://github.com/Bin2hellnbak/Iron-Legacy/issues/43), use the exterior shading at `3aa3251` as the baseline. Keep the extra depth and hardware on the inner surface.

[TM-020](https://github.com/Bin2hellnbak/Iron-Legacy/issues/41) uses low shaft and gear harmonics for the limb drives. The first joint to reach the ground in an unarmoured collapse triggers a single body thump. Keep the voice separate. The sealed visor projects fine scales, a model-derived suit diagram and a terrain pulse. The pulse samples the actual map surfaces out to 340 metres once on the initial first-person boot per fitting. The view returns to the unlit faceplate when powered down. Both perspectives use the same armour mesh, hinge, material and lining. Build relief into the inward face of the plate so the carrier rails and nose brace follow it as it opens.

The director wants [fast forward flight](https://github.com/Bin2hellnbak/Iron-Legacy/issues/67) to follow vertical camera aim. Keep hover and normal cruise level while the player looks around. Fade in guidance as speed builds and keep the manual altitude controls available.

In armour, [one tap of the flight control](https://github.com/Bin2hellnbak/Iron-Legacy/issues/62) lifts the pilot about a metre from the ground and holds altitude. Midair toggles do not add height. Climb and descent stay under player control.

The director named the game **Iron Legacy**. Use the same title for the Windows game and distribution. Import existing saves once and keep older players able to update. In the [revised fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/58), close the chest before the pilot lifts his arms. Expose the catches, telescoping rods and rotary locks under each plate as the tools work.

The director requested a [gantry fitting for the MK3](https://github.com/Bin2hellnbak/Iron-Legacy/issues/55). Equipping from the quay guides the pilot inside the warehouse. The [40-second fitting](https://github.com/Bin2hellnbak/Iron-Legacy/issues/57) follows the pilot from alignment to the last faceplate latch and a four-second reveal. The original instrumental *Cold Steel* starts on the pad. Each assembly gets four seconds with individual seating motions. Players can skip the sequence once on the pad. Removal stays immediate, including in flight.
