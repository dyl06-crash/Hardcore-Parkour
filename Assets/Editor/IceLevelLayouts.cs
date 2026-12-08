#if UNITY_EDITOR
using UnityEngine;

// Layouts for the three Icy Kingdom levels (World 1). Built by IceLevelBuilder.cs.
//
// Numbers: x = left/right, z = forward, "top" = height of the walking surface. All in metres.
// The player always heads roughly toward +z. Gaps in the comments are edge to edge.
//
// Abilities: the Ice world's LevelLoadout gives Sprint only (no double jump or dash here). The Practice level
// (PracticeLevelLayout.cs) comes first and hands out Sprint at its shrine; Ice_3 ends with the Double Jump shrine.
//
// Jump limits, worked out from PlayerMovement (jumpForce 8, gravity -20, walk 7, sprint 12):
//   a jump lasts 0.8 s and goes 1.6 m high
//   walking jump ~5.6 m across, sprinting jump ~9.6 m across (flat), plus ~0.5 m of capsule edge
//   jumping UP 0.5 m: sprint ~8.8 m     UP 1.2 m: sprint ~7.2 m     DOWN 1.5 m: sprint ~11.5 m
//
// TEAM RULE: ICE levels must REQUIRE SPRINT: every route (easy, hard and secret) has at least one gap longer
// than a walking jump (~5.6 m plus the edge).
//
// Every level has three ways to the goal, and the harder the way, the faster it is when done right:
//   EASY   (blue signs)  long and twisty: walled switchbacks, ramps, ice runs. Smaller jumps.
//   HARD   (red signs)   shorter: pillars, thin ice, blinking ice and drops. Bigger jumps, ~20%+ faster than easy.
//   SECRET (no signs)    the fastest (~10% faster than hard) and the hardest, behind a hidden entrance.
// Unsigned MEDIUM crossovers (where a level has them) sit between easy and hard in time and difficulty.
// Each level has its own shape so they don't play the same:
//   Ice_1  FROZEN FJORD: a climb north. Easy switchbacks up the east side, hard zig-zags over pillars and thin ice
//          up the middle, the secret runs straight north behind the Fjord Ridge (slot behind the spawn's left wall).
//   Ice_2  GLACIER PASS: a DESCENT from a 20 m summit to a lakeside camp. Easy goes down the west side, hard drops
//          over the lake to the north, the secret plunges down a sealed ice canyon (slot in the summit rim).
//   Ice_3  FROZEN CITADEL: a switchback climb to a 22 m citadel. Easy zigzags up the east side in six legs, hard
//          zig-zags up the west side between three watchtowers, the secret climbs a canyon in the middle (a hidden
//          step over the spawn's north wall). The Double Jump shrine waits at the goal.
//
// Difficulty goes up each level (hardest required jump as a share of a full sprint jump):
//            easy        hard
//   Ice_1    ~66%        ~73%
//   Ice_2    ~66%        ~78%
//   Ice_3    ~69%        ~80%

public static partial class IceLevelBuilder
{
    // =====================================================================================================
    // ICE 1 - FROZEN FJORD  (redesign)
    // A climb north up a frozen fjord under a low overcast sky: spawn on a lake shelf at 0 m, goal plateau 12 m up and
    // about 160 m north, portal to Ice_2. The gentlest real level. No ability shrine (Sprint comes from the level's
    // loadout); a "HOLD SHIFT TO SPRINT" sign at the spawn reminds you.
    //
    //   EASY   (blue signs, east)  walled switchbacks: two ramps, an ice corner, a rope bridge, an ice runway, the sprint
    //          gate (E11 -> E12: 7.6 m, down 1.5 = 66%; a walking jump falls 0.4 m short), Midway, an ice slalom, more
    //          ramps. Small jumps (31-66%), by far the longest way round (~246 m).                       ~20.7 s
    //   HARD   (red signs, north)  a rising zig-zag of hex pillars and thin ice, then a staircase of precise jumps
    //          instead of the old ledge climb (P2), Midway, a sprint-length thin-ice zig-zag (P7), a perch, three
    //          pillars. Hardest jump H4 -> H5 (6 m, up 0.8 = 73%: inside the brief's hard band); the rest 58-71%,
    //          plus an easy step onto the goal. ~191 m.                                                  ~15.6 s (24.6% faster than easy)
    //   SECRET (no signs)  the slot behind the spawn's left wall -> a hidden alcove -> a straight channel north behind
    //          the Fjord Ridge: 6 m climbing leaps (76-80%), two 8 m+ flat leaps (S1 -> S2 84%, and S11 -> S12 87%
    //          off thin ice: the level's hardest jump, a ~0.9 m landing window on the hex tip), an icy chute and a long
    //          drop over a spike bed (9.3 m, down 1.5 = 81%). Four thin-ice plates (S3, S5, S11, S13). It tops out in
    //          the goal's west corner, right beside the portal. ~165 m.                                   ~13.8 s (11.6% faster than hard)
    //
    // Every route needs Sprint: easy at E11 -> E12 (7.6 m vs 7.2 m walking reach), hard at Start -> H1 (6.3 m, up 0.5;
    // 0.65 m beyond a walk) and H4 -> H5, secret at S1 -> S2 (8.1 m flat; 2 m beyond a walk) and every later secret jump.
    // Medium crossovers (UNSIGNED, for players to find), all between easy and hard in time and difficulty:
    //   - hard part 1 + easy part 2 through Midway                                          ~17.7 s, peak 73%
    //   - easy part 1 + hard part 2 through Midway                                          ~18.9 s, peak 71%
    //   - Midway -> EE1 Step -> HH1 Pillar (46% + 68% instead of Midway -> HH1 at 71%)       ~16.3 s, peak 73%
    // Times are DP-optimal perfect lines (12 m/s sprint, real airtime per hop, 0.12 s start acceleration, takeoff and
    // landing anywhere on each collider, corner cuts allowed), ending at the portal. Hard and secret need every hop near
    // full sprint reach, so hard's zig-zag landings cost it a little time. Easy's ice corner and slalom cost an expert little.
    //
    // Fixes from LevelReview/Ice.md: the ridge-top run is gone (walls are not Ground, and the Fjord Ridge stands 2.3 m
    // above every platform within 9 m, so it can't be climbed and blocks every hard <-> secret hop); P2 staircase;
    // P3 eased sprint gate (77.5% -> 66%); P7 thin-ice zig-zag at sprint length; NP3 E8 Backstop (x 15.5..28.5);
    // P1 slalom blocks at top 9 (2.5 m above the ice). Barrier tops sit 2 m+ above every takeoff within jump reach
    // (E1 Wall S, E4 Backstop, E6 Wall W, E10 Wall E, E12 Backstop, EE2 Wall W, EE2 Backstop and EE6 Wall W raised for
    // that; raising only removes footholds), and you can't jump off a wall anyway.
    // The portal stands at the secret's arrival corner (facing SE toward all three arrivals) and HH8 sits east, so the
    // secret's straight channel gains its ~10%+ over hard on the summit run.
    // Ice has no secret group, so the secret pieces are built in G.Hard.
    // Props have no colliders and sit off every run, takeoff and landing line; trees (trunk colliders) too.
    // LevelPolish adds the snowfall, backdrop, post-processing, rock scatter, Ice music and footsteps
    // (snow everywhere, wood on the E5 rope bridge).
    // =====================================================================================================
    static string BuildIce1()
    {
        BeginScene("Level_Ice_1_FrozenFjord", "AllSkyFree/Overcast Low/AllSky_Overcast4_Low.mat", new Color(0.8f, 0.86f, 0.92f));

        // ================= SPAWN. Exits: EASY east, HARD north, SECRET through the slot in the left (west) wall.
        Mesa("Start", 0f, 0f, 14f, 14f, 0f, G.Shared);                                          // x[-7,7] z[-7,7]
        Wall("Start Backstop", 0f, -7.4f, 15f, 1f, 3f);
        // Left wall is two staggered pieces. The 1.4 m slot between them (x -6.9..-5.5, enter from the back corner,
        // which is kept clear: the spawn's back-left tree stands east of it) leads to a hidden alcove
        // (x -7..-5.5, z 1..6.9) that is open to the west: jump off its edge onto S1.
        Wall("Start Wall L Outer", -7.4f, -2.95f, 1f, 7.9f, 2.5f);                              // x[-7.9,-6.9] z[-6.9,1]
        Wall("Start Wall L Inner", -5f, 3.55f, 1f, 7.1f, 2.5f);                                 // x[-5.5,-4.5] z[0,7.1]
        Wall("Start Wall L Cap", -6.7f, 7.4f, 2.4f, 1f, 2.5f);                                  // x[-7.9,-5.5] z[6.9,7.9], meets Fjord Ridge 1

        // ================= EASY, part 1: spawn -> Midway. East, north, west, north, east, north, west.
        Mesa("E1 Step", 16f, 0f, 6f, 6f, 0f, G.Easy);                                           // gap 6 off the spawn (62%)
        Wall("E1 Wall S", 15.9f, -3.4f, 6f, 1f, 4f);                                           // 4 m: out of reach from the E2 ramp
        Ramp("E2 Ramp Up", 19f, 0f, 0f, 29f, 0f, 2.5f, 4f, false, true, G.Easy);                // up 2.5 heading east
        Mesa("E3 Corner", 33f, 0f, 8f, 8f, 2.5f, G.Easy);
        Wall("E3 Backstop", 37.4f, 0f, 1f, 8.2f, 5.5f);                                         // forces the turn north
        Wall("E3 Wall S", 32.45f, -4.4f, 8.9f, 1f, 5f);
        Mesa("E4 Ice Corner", 33f, 14f, 8f, 8f, 2.5f, G.Easy);                                  // gap 6 (62%)
        IcePatch("E4 Ice", 33f, 14f, 8f, 8f, 2.5f, G.Easy);
        Wall("E4 Wall E", 37.4f, 13.9f, 1f, 8f, 5f);
        Wall("E4 Backstop", 33f, 18.4f, 9.8f, 1f, 6.5f);                                        // slide into it, turn west (out of reach from the E7 ramp)
        Bridge("E5 Snow Span", 29f, 14f, 23f, 14f, 2.5f, 3f, G.Easy);                              // rope bridge (wood footsteps)
        Mesa("E6 Foot", 20f, 14f, 6f, 6f, 2.5f, G.Easy);
        Wall("E6 Wall W", 16.6f, 13.9f, 1f, 6f, 6.5f);                                         // 6.5: out of reach from the E7 ramp
        Ramp("E7 Ramp Up", 20f, 17f, 2.5f, 20f, 29f, 5.5f, 4f, false, true, G.Easy);            // up 3 heading north
        Mesa("E8 Lookout", 20f, 33f, 8f, 8f, 5.5f, G.Easy);                                     // Checkpoint (easy, part 1)
        Wall("E8 Backstop", 22f, 37.4f, 13f, 1f, 8.5f);                                         // x[15.5,28.5]: blocks the E8 -> E10 diagonal (NP3)
        Wall("E8 Wall W", 15.6f, 32.9f, 1f, 8f, 8f);
        Mesa("E9 Drop", 32f, 33f, 6f, 6f, 5f, G.Easy);                                          // gap 5, down 0.5 (48%)
        Mesa("E10 Lower", 32f, 44f, 6f, 6f, 4f, G.Easy);                                        // gap 5, down 1 (46%)
        Wall("E10 Wall E", 35.4f, 44f, 1f, 6.2f, 7f);                                          // 2 m above E9 (5)
        Mesa("E11 Runway", 32f, 57f, 6f, 14f, 4f, G.Easy);                                      // gap 3 (31%)
        IcePatch("E11 Ice", 32f, 54f, 6f, 8f, 4f, G.Easy);                                      // 8 m of ice, then 6 m of snow to sprint on
        Wall("E11 Wall W", 28.6f, 57f, 1f, 14.2f, 6.5f);
        Wall("E11 Wall E", 35.4f, 57f, 1f, 14.2f, 6.5f);
        Mesa("E12 Shelf", 32f, 75.6f, 8f, 8f, 2.5f, G.Easy);                                    // EASY'S SPRINT GATE: gap 7.6, down 1.5 (66%; walking reach ~7.2)
        Wall("E12 Backstop", 32f, 80f, 9f, 1f, 8.5f);                                           // forces the turn west; 2 m above EE1 (6.5), so no hop onto it
        Wall("E12 Wall E", 36.4f, 75.5f, 1f, 8f, 6.5f);
        Ramp("E13 Ramp Up", 28f, 76.5f, 2.5f, 18f, 76.5f, 6f, 3f, false, true, G.Easy);         // up 3.5 heading west onto Midway

        // ================= MIDWAY: both signed routes meet here. Checkpoint.
        Mesa("Midway", 11f, 80f, 14f, 12f, 6f, G.Shared);                                       // x[4,18] z[74,86]
        Wall("Midway Wall W", 3.6f, 80f, 1f, 12.2f, 9f);

        // ================= EASY, part 2: Midway -> goal. East, north (ice slalom), east, north, west, north, west.
        Mesa("EE1 Step", 25f, 90f, 6f, 8f, 6.5f, G.Easy);                                       // corner hop off Midway: gap 4, up 0.5 (46%)
        Mesa("EE2 Slalom", 25f, 106f, 6f, 18f, 6.5f, G.Easy);                                   // gap 3 (31%)
        IcePatch("EE2 Ice", 25f, 103f, 6f, 12f, 6.5f, G.Easy);
        Wall("EE2 Wall W", 21.6f, 105.9f, 1f, 18f, 11.5f);                                     // 2.3 m above HH5 (9.2): no hop in from hard
        Wall("EE2 Wall E", 28.4f, 103.9f, 1f, 14f, 9f);                                         // stops 4 m short: the exit east
        Wall("EE2 Block 1", 23.55f, 101f, 2.9f, 1f, 9f);                                        // slalom blocks 2.5 m above the ice (P1 correction)
        Wall("EE2 Block 2", 26.45f, 106f, 2.9f, 1f, 9f);
        Wall("EE2 Backstop", 25f, 115.4f, 7.8f, 1f, 11.5f);                                     // forces the turn east (out of reach from HH5)
        Mesa("EE3 Hop", 36.5f, 112f, 6f, 6f, 7f, G.Easy);                                       // gap 5.5, up 0.5 (63%)
        Ramp("EE4 Ramp Up", 36.5f, 115f, 7f, 36.5f, 127f, 9.5f, 4f, false, true, G.Easy);       // up 2.5 heading north
        Mesa("EE5 Crest", 36.5f, 131f, 8f, 8f, 9.5f, G.Easy);                                   // Checkpoint (easy, part 2)
        Wall("EE5 Backstop", 36.5f, 135.4f, 9f, 1f, 12.5f);                                     // forces the turn west
        Wall("EE5 Wall E", 40.9f, 130.9f, 1f, 8f, 12f);
        Mesa("EE6 Dip", 25f, 131f, 6f, 6f, 8.5f, G.Easy);                                       // gap 4.5, down 1 (41%)
        Wall("EE6 Wall W", 21.6f, 130.9f, 1f, 6f, 12f);                                        // 12: out of reach from the EE7 ramp
        Ramp("EE7 Ramp Up", 25f, 134f, 8.5f, 25f, 150f, 11f, 4f, false, true, G.Easy);          // up 2.5 heading north
        Mesa("EE8 Gate", 25f, 154f, 8f, 8f, 11f, G.Easy);
        Wall("EE8 Backstop", 25f, 158.4f, 9f, 1f, 14f);                                         // forces the turn west
        Wall("EE8 Wall E", 29.4f, 153.9f, 1f, 8f, 13.5f);
        Ramp("EE9 Ramp Up", 21f, 155f, 11f, 10f, 155f, 12f, 3f, false, true, G.Easy);           // up 1 onto the goal

        // ================= GOAL plateau (12 m up), walled on the north and west. Portal to Ice_2.
        Mesa("GoalPlateau", -2f, 160f, 24f, 16f, 12f, G.Shared);                                // x[-14,10] z[152,168]
        Wall("Goal Wall N", -2.3f, 168.4f, 25.4f, 1f, 15.5f);
        Wall("Goal Wall W", -14.4f, 159.9f, 1f, 16f, 15.5f);

        // ================= HARD, part 1: spawn -> Midway. A rising zig-zag of pillars and thin ice, then a staircase
        // of precise jumps up to Midway (P2: no ledge climb). Pillars are hexagons with their corners pointing north/south.
        Pillar("H1 Pillar", 1f, 15f, 3f, 0.5f, G.Hard);                                         // HARD'S SPRINT GATE: gap 6.3, up 0.5 (71%)
        Pillar("H2 Pillar", 7.5f, 20.9f, 3f, 1.5f, G.Hard);                                     // gap 5.4, up 1 (70%)
        ThinIce("H3 Thin Ice", 0.5f, 27.2f, 3f, 3f, 2f, true, G.Hard);                          // gap 5.6, up 0.5 (64%)
        ThinIce("H4 Thin Ice", -2.5f, 35.3f, 3f, 3f, 2.5f, true, G.Hard);                       // gap 5.1, up 0.5 (58%)
        Mesa("H5 Perch", 4f, 44f, 4f, 4f, 3.3f, G.Hard);                                        // gap 6, up 0.8 (73%: hard's hardest)
        Mesa("H6 Cliff", 9.5f, 55.4f, 8f, 9f, 4.5f, G.Hard);                                    // gap 4.9, up 1.2 (68%). Checkpoint (hard, part 1)
        Pillar("H7 Pillar", 16f, 66.8f, 3f, 5.2f, G.Hard);                                      // gap 5.7, up 0.7 (68%), then gap 5.5, up 0.8 (67%) onto Midway

        // ================= HARD, part 2: Midway -> goal. A sprint-length thin-ice zig-zag (P7), a perch, three pillars.
        Pillar("HH1 Pillar", 14f, 94f, 3f, 6.5f, G.Hard);                                       // gap 6.3, up 0.5 (71%)
        Pillar("HH2 Pillar", 7f, 100.2f, 3f, 7f, G.Hard);                                       // gap 6, up 0.5 (68%)
        ThinIce("HH3 Thin Ice", 13f, 107.6f, 2.5f, 2.5f, 7.5f, true, G.Hard);                   // gap 6.2, up 0.5 (71%)
        ThinIce("HH4 Thin Ice", 6f, 114f, 2.5f, 2.5f, 8f, true, G.Hard);                        // gap 6, up 0.5 (68%)
        Mesa("HH5 Perch", 11f, 123f, 4f, 6f, 9.2f, G.Hard);                                     // gap 5.1, up 1.2 (70%). Checkpoint (hard, part 2)
        Pillar("HH6 Pillar", 5f, 131.2f, 3f, 10.4f, G.Hard);                                    // gap 5, up 1.2 (70%)
        Pillar("HH7 Pillar", 10f, 138.8f, 3f, 11f, G.Hard);                                     // gap 6.1, up 0.6 (71%)
        Pillar("HH8 Pillar", 8.5f, 147.5f, 3f, 11.4f, G.Hard);                                  // gap 5.45, up 0.4 (61%), then gap 2.8, up 0.6 onto the goal's
                                                                                                //   east end: hard tops out ~20 m from the portal

        // ================= SECRET (no signs): north from the spawn alcove up a hidden channel behind the Fjord Ridge.
        // The level's biggest and most precise jumps (76-87%). Four thin-ice plates (S3, S5, S11, S13), so you can't stop
        // and line up on them.
        Mesa("S1 Ledge", -12f, 6f, 4f, 10f, -0.5f, G.Hard);                                     // off the alcove's west edge: gap 3, down 0.5
        Pillar("S2 Pillar", -12f, 20.5f, 2.5f, -0.5f, G.Hard);                                  // SECRET'S SPRINT GATE: gap 8.1, flat (84%)
        ThinIce("S3 Thin Ice", -13.6f, 29.2f, 2.5f, 2.5f, 0.5f, true, G.Hard);                  // gap 6, up 1 (78%)
        Pillar("S4 Pillar", -11.6f, 38f, 2.5f, 1.5f, G.Hard);                                   // gap 6.2, up 1 (80%)
        ThinIce("S5 Thin Ice", -13.4f, 46.6f, 2.5f, 2.5f, 2.5f, true, G.Hard);                  // gap 5.9, up 1 (77%)
        Mesa("S6 Chute Foot", -12f, 55.4f, 3f, 3f, 3.5f, G.Hard);                               // gap 6.1, up 1 (78%)
        Ramp("S7 Ice Chute", -12f, 56.9f, 3.5f, -12f, 73.4f, 7.5f, 3f, true, true, G.Hard);     // icy, up 4: come in straight, you can't steer on it
        Mesa("S8 Chute Top", -12f, 74.9f, 3f, 3f, 7.5f, G.Hard);
        Mesa("S9 Spike Shelf", -12f, 87.4f, 3f, 9f, 6f, G.Hard);                                // gap 6.5, down 1.5, but you must clear the spikes' kill box
        Spikes("S9 Spikes", -12f, 84.1f, 3f, 2.4f, 6f);                                         //   (top 6.45, z<=85.2) and land at z>=85.7: 9.3 m (81%). In plain view from the chute.
        Pillar("S10 Pillar", -11f, 99.2f, 2.5f, 7f, G.Hard);                                    // gap 5.9, up 1 (76%)
        ThinIce("S11 Thin Ice", -13.5f, 107.9f, 2.5f, 2.5f, 8f, true, G.Hard);                  // gap 6.1, up 1 (79%)
        Pillar("S12 Pillar", -12f, 118.9f, 2.5f, 8f, G.Hard);                                   // gap 8.3, flat, off thin ice (87%: the level's hardest jump)
        ThinIce("S13 Thin Ice", -13.8f, 127.5f, 2.5f, 2.5f, 9f, true, G.Hard);                  // gap 5.9, up 1 (77%)
        Pillar("S14 Pillar", -11.5f, 136.2f, 2.5f, 10f, G.Hard);                                // gap 6.1, up 1 (79%)
        Mesa("S15 Perch", -12.8f, 144.8f, 2.5f, 2.5f, 11f, G.Hard);                             // gap 5.9, up 1 (76%), then gap 6, up 1 (77%) onto the goal

        // Fjord Ridge: the snowbank between the secret channel and the rest of the level (x -9.4..-7.9, z 7.9..152).
        // Each piece is 2.3 m above every platform within 9 m of it, so nobody can get on top, and every hard <-> secret
        // hop (H1 -> S1, H3 -> S2, H4 -> S3/S4, S4 -> H4) runs into it. From the main routes it reads as the fjord wall
        // and hides the channel. Pieces touch end to end (no overlaps).
        Wall("Fjord Ridge 1", -8.65f, 12.9f, 1.5f, 10f, 2.8f);                                  // z[7.9,17.9]
        Wall("Fjord Ridge 2", -8.65f, 27.9f, 1.5f, 20f, 4.8f);                                  // z[17.9,37.9]
        Wall("Fjord Ridge 3", -8.65f, 42.9f, 1.5f, 10f, 5.8f);                                  // z[37.9,47.9]
        Wall("Fjord Ridge 4", -8.65f, 52.9f, 1.5f, 10f, 8.3f);                                  // z[47.9,57.9]
        Wall("Fjord Ridge 5", -8.65f, 77.9f, 1.5f, 40f, 9.8f);                                  // z[57.9,97.9]
        Wall("Fjord Ridge 6", -8.65f, 102.9f, 1.5f, 10f, 10.3f);                                // z[97.9,107.9]
        Wall("Fjord Ridge 7", -8.65f, 112.9f, 1.5f, 10f, 11.3f);                                // z[107.9,117.9]
        Wall("Fjord Ridge 8", -8.65f, 122.9f, 1.5f, 10f, 12.3f);                                // z[117.9,127.9]
        Wall("Fjord Ridge 9", -8.65f, 132.9f, 1.5f, 10f, 13.3f);                                // z[127.9,137.9]
        Wall("Fjord Ridge 10", -8.65f, 144.95f, 1.5f, 14.1f, 14.3f);                            // z[137.9,152], meets the goal plateau

        // ================= GAMEPLAY
        PlayerStart(-2.5f, -4f, 0f, 0f);                        // facing north: HARD ahead, EASY to the right, the slot behind-left
        Sign("HOLD SHIFT\nTO SPRINT", -3f, 3.5f, 0f, 0f, Color.white);
        Sign("HARD\n(QUICK)", 3.4f, 5.6f, 0f, 0f, FastColor);   // just right of the H1 takeoff line
        Sign("EASY\n(LONG) -->", 5.6f, 1.8f, 0f, 0f, SafeColor);
        Sign("HARD\n(QUICK)", 11.6f, 85f, 6f, 0f, FastColor);   // Midway: board x 10.5..12.7, just left of the hard line (x~14) to HH1;
                                                                //   faces the hard arrivals coming north off H7
        Sign("EASY\n(LONG) -->", 16f, 80.5f, 6f, 270f, SafeColor); // Midway: faces the E13-ramp arrivals (looking west), arrow points north
                                                                //   to the NE-corner hop onto EE1; board z 79.4..81.6, between the two lines
        CheckpointAt(20f, 33f, 5.5f, 8f, 8f, 90f);              // easy, part 1 (E8 Lookout), facing E9
        CheckpointAt(7.3f, 57.5f, 4.5f, 12f, 9f, 45f);          // hard, part 1 (H6 Cliff, pole off the run line), facing H7
        CheckpointAt(11f, 80f, 6f, 14f, 12f, 0f);               // Midway (both routes), facing north
        CheckpointAt(36.5f, 131f, 9.5f, 8f, 8f, 270f);          // easy, part 2 (EE5 Crest), facing EE6
        CheckpointAt(11f, 123f, 9.2f, 5f, 6f, 324f);            // hard, part 2 (HH5 Perch), facing HH6
        CheckpointAt(-11.5f, 89f, 6f, 5f, 6f, 0f);              // secret, halfway (S9 Spike Shelf, past the spikes): trigger x -13.5..-9.5 covers the
                                                                //   shelf's full width; respawn (-12.3, 89), 1.2 m in from the west edge, facing S10
        PortalGate(-11.5f, 156.5f, 12f, -45f, "Ice_2");         // at the secret's arrival corner, facing SE toward all three arrivals; posts at
                                                                //   (-12.53,155.47) and (-10.47,157.53), clear of the secret landing (z 152-153.8)

        // ================= DECORATION (collider-free props; trees keep their trunks off every line)
        // Spawn: a little camp by the backstop, a guide, snowy trees in the back corners.
        Tree("tree-pine-snow", -4.6f, -6.1f, 0f, 3f, 0f);         // east of the slot's back corner: a straight run into the slot stays open
        Tree("tree-snow", 5.6f, -5.6f, 0f, 3f, 270f);
        Prop("character-oopi", 3.8f, -5.6f, 0f, 1.2f, 285f);    // looks at you as you spawn
        Prop("barrel", 1.2f, -6.2f, 0f, 1f, 0f);
        Prop("crate", 2.4f, -6f, 0f, 1f, 15f);
        Prop("flag", 6.3f, 6.3f, 0f, 1.2f, 0f);
        // Secret hints (nothing that looks like a pickup): loose stones at the foot of the outer wall lead to the slot,
        // a warm glow lights the alcove (it spills out through the slot), and a second glow lights S1 below.
        Prop("stones", -6.6f, -3f, 0f, 0.9f, 0f);                // along the outer wall, beside (not on) the walk in
        Prop("stones", -6.6f, -0.8f, 0f, 0.8f, 60f);
        IceGlow("Alcove Glow", -6.4f, 4.5f, 1.4f, 3.5f, 1.6f);    // a light, no model: nothing on the alcove takeoff strip (x -7..-6);
                                                                //   r 3.5 stops short of the spawn's sprint sign
        IceGlow("S1 Glow", -13.3f, 2.2f, 0.7f, 5f, 1.4f);         // over S1's south-west corner: shows the landing from the alcove
        // Easy route
        Tree("tree-pine-snow", 35.5f, -2.3f, 2.5f, 2.6f, 0f);    // E3 Corner, back corner
        Tree("tree-pine-snow", 17f, 36f, 5.5f, 2.6f, 0f);        // E8 Lookout, back corner
        Prop("barrel", 35f, 78.6f, 2.5f, 1f, 0f);                // E12 Shelf, back corner
        Prop("crate-strong", 35.1f, 77.3f, 2.5f, 1f, 10f);
        Prop("barrel", 39.6f, 134f, 9.5f, 1f, 0f);               // EE5 Crest, back corner
        Prop("barrel", 38.7f, 134.2f, 9.5f, 1f, 40f);
        Tree("tree-pine-snow", 27.6f, 156.5f, 11f, 2.6f, 0f);    // EE8 Gate, back corner
        // Midway: trees and a guide on the west side, away from both lines
        Tree("tree-pine-snow", 5.6f, 75.8f, 6f, 2.8f, 90f);
        Tree("tree-snow", 5.6f, 84.3f, 6f, 2.6f, 0f);
        Prop("character-ooli", 7f, 79f, 6f, 1.2f, 90f);
        // Hard route
        Tree("tree-pine-snow-small", 12.5f, 51.8f, 4.5f, 3f, 0f); // H6 Cliff, south-east corner
        // Goal: summit camp, a greeter, flags beside the portal, the secret's chest tucked behind it in the west corner
        // (all off the three approach lines to the portal).
        Tree("tree-pine-snow", 7.5f, 166f, 12f, 3f, 270f);
        Tree("tree-snow", -12.3f, 166.3f, 12f, 3f, 0f);
        Tree("tree-pine-snow-small", 1.5f, 166.6f, 12f, 3f, 90f);
        Prop("character-oodi", -4.5f, 165.2f, 12f, 1.2f, 160f);
        Prop("barrel", -2f, 166.8f, 12f, 1f, 0f);
        Prop("crate", -0.9f, 167f, 12f, 1f, 20f);
        Prop("flag", -13.4f, 158.2f, 12f, 1.3f, 315f);
        Prop("flag", -9.3f, 158.7f, 12f, 1.3f, 315f);
        Prop("chest", -13f, 162f, 12f, 1.2f, 90f);               // reward where the secret tops out

        return EndScene("Ice_1");
    }

    // =====================================================================================================
    // ICE 2 - GLACIER PASS  (redesign)
    // A descent at sunset: spawn on a snowbound summit 20 m up, finish at a lakeside camp 2 m up, portal to Ice_3.
    // No ability shrine in this level (the old Sprint shrine is gone; sprint is part of the fixed loadout).
    // The old "South Drop" is closed: a 3.4 m snowbank rim rings the summit and the South Ridge walls off the
    // valley, so the only ways down are the three exits below.
    //
    //   EASY   (signed, west)  icy chute -> ramp -> sprint leap (8.5 m, -3, 66%) -> rope bridge -> 2-gate ice
    //          slalom -> long ramp -> camp.  Small jumps, lots of running.                    ~12.9 s
    //   HARD   (signed, north) six drop-jumps over the lake: two pillars, thin ice, a perch (9 m, 78%),
    //          thin ice, then ONE long drop (NP1) into the camp.                              ~8.1 s (~37% faster)
    //   SECRET (unsigned, east) a slot in the summit rim -> hidden alcove -> canyon shelf -> three huge
    //          drops (81 / 84 / 83%) down a sealed ice canyon straight into the portal.      ~6.0 s (~26% faster)
    //
    // Every route needs sprint (each has a jump longer than walk reach + capsule). No medium crossover:
    // easy and hard sit on opposite sides of the summit and the canyon ridges keep the secret sealed.
    // Ice has no G.Secret group, so the secret pieces are built in G.Hard.
    // Props have no colliders; trees (trunk colliders) are kept off every run and jump line.
    // LevelPolish adds the snow, backdrop, post-processing, rock scatter, Ice music and Footsteps
    // (the rope bridge gives wood footsteps).
    // =====================================================================================================
    static string BuildIce2()
    {
        BeginScene("Level_Ice_2_GlacierPass", "AllSkyFree/Cold Sunset/Cold Sunset.mat", new Color(0.82f, 0.8f, 0.86f));

        // ================= THE SUMMIT (spawn), 20 m up. A snowbank rim (3.4 m: too high to jump) closes it in, so
        // the only ways off are the three exits: EASY west (icy chute), HARD north (open edge), SECRET east (the slot).
        Mesa("Summit", 0f, 0f, 16f, 16f, 20f, G.Shared);                                         // x[-8,8] z[-8,8]
        Wall("Summit Rim S", 0f, -8.4f, 17.8f, 1f, 23.4f);                                       // no drop off the south side (this was the old South Drop)
        Wall("Summit Rim W1", -8.4f, -5.45f, 1f, 4.9f, 23.4f);                                   // z[-7.9,-3]: south of the chute mouth
        Wall("Summit Rim W2", -8.4f, 5.45f, 1f, 4.9f, 23.4f);                                    // z[3,7.9]: north of the chute mouth
        Wall("Summit Rim NW", -6.15f, 8.4f, 5.5f, 1f, 23.4f);                                    // x[-8.9,-3.4]; the HARD exit is the open edge x[-3.4,5.5]
        // East rim in two staggered pieces. The 1.4 m slot between them (enter from the south, x 6.5..7.9) leads to a
        // hidden alcove (x 6.5..8, z 1..7.9); step off its east edge onto the Secret Shelf in the canyon below.
        Wall("Summit Rim E Outer", 8.4f, -3.45f, 1f, 8.9f, 23.4f);                               // x[7.9,8.9] z[-7.9,1]
        Wall("Summit Rim E Inner", 6f, 3.95f, 1f, 7.9f, 23.4f);                                  // x[5.5,6.5] z[0,7.9]
        Wall("Summit Rim E Cap", 7.2f, 8.4f, 3.4f, 1f, 23.4f);                                   // x[5.5,8.9] z[7.9,8.9]

        // ================= EASY: west down the icy chute, south down a ramp, east along the valley (a sprint leap,
        // a rope bridge, an ice slalom, a long ramp down), then north down into the camp. Smaller jumps, longest way.
        Ramp("E1 Icy Chute", -8f, 0f, 20f, -21f, 0f, 17f, 4f, true, true, G.Easy);               // slide down 3 m heading west
        Mesa("E2 Chute Foot", -24f, -0.5f, 6f, 7f, 17f, G.Easy);                                 // x[-27,-21] z[-4,3], all ice
        IcePatch("E2 Ice", -24f, -0.5f, 6f, 7f, 17f, G.Easy);
        Wall("E2 Backstop", -27.4f, -0.5f, 1f, 7f, 20f);                                         // slide into it, turn south (x[-27.9,-26.9] z[-4,3])
        Wall("E2 Snowbank N", -24.45f, 3.5f, 6.9f, 1f, 20f);                                     // x[-27.9,-21] z[3,4]
        Wall("E2 Corner Plug", -20.5f, -3.5f, 1f, 1f, 19.5f);                                    // closes the notch between the chute rail and the E3 rail
        Ramp("E3 Ramp Down", -24f, -4f, 17f, -24f, -16f, 14f, 4f, false, true, G.Easy);          // down 3 heading south
        Mesa("E4 Corner", -24f, -20f, 8f, 8f, 14f, G.Easy);                                      // x[-28,-20] z[-24,-16]: Checkpoint (easy 1)
        Wall("E4 Snowbank W", -28.4f, -19.9f, 1f, 8f, 17f);                                      // z[-23.9,-15.9]
        Wall("E4 Backstop S", -24.4f, -24.4f, 9f, 1f, 17f);                                      // x[-28.9,-19.9]: forces the turn east
        Mesa("E5 Landing", -8.5f, -20f, 6f, 6f, 11f, G.Easy);                                    // x[-11.5,-5.5]. SPRINT GATE: gap 8.5, DOWN 3 = 66% (walk 7.55 + 0.5 capsule = 8.05)
        Bridge("E6 Snow Span", -5.5f, -20f, 4.4f, -20f, 11f, 3f, G.Easy);                      // rope bridge (wood footsteps)
        Mesa("E7 Lookout", 8.4f, -20f, 8f, 8f, 11f, G.Easy);                                     // x[4.4,12.4] z[-24,-16]: Checkpoint (easy 2)
        Mesa("E8 Ice Slalom", 23.4f, -20f, 16f, 6f, 11f, G.Easy);                                // gap 3 (31%), x[15.4,31.4] z[-23,-17], all ice
        IcePatch("E8 Ice", 23.4f, -20f, 16f, 6f, 11f, G.Easy);
        Wall("E8 Snowbank N", 23.4f, -16.6f, 16f, 1f, 13.5f);                                    // 2.45 m above the ice: no hopping out
        Wall("E8 Snowbank S", 23.4f, -23.4f, 16f, 1f, 13.5f);
        Wall("E8 Gate 1", 19.9f, -21.05f, 1f, 3.7f, 13.5f);                                      // two gates, 2.1 m openings (north, then south): weave on the ice
        Wall("E8 Gate 2", 26.9f, -18.95f, 1f, 3.7f, 13.5f);
        Ramp("E9 Ramp Down", 31.4f, -20f, 11f, 54f, -20f, 6f, 4f, false, true, G.Easy);          // down 5 heading east
        Mesa("E10 Corner", 58f, -20f, 8f, 8f, 6f, G.Easy);                                       // x[54,62] z[-24,-16]
        Wall("E10 Backstop E", 62.4f, -20f, 1f, 8.2f, 9f);                                       // forces the turn north
        Wall("E10 Snowbank S", 57.95f, -24.4f, 7.9f, 1f, 9f);                                    // x[54,61.9]
        Ramp("E11 Ramp Down", 58f, -16f, 6f, 58f, -6f, 2f, 4f, false, true, G.Easy);             // down 4 into the camp from the south
        // The South Ridge: a glacier ridge between the summit/chute and the valley, so nothing high can drop onto
        // the valley leg (every chute, E2 and E3 line to E5-E7 crosses it; 3.4 m above the summit).
        Wall("South Ridge", -6f, -13f, 30f, 2f, 23.4f);                                          // x[-21,9] z[-14,-12]

        // ================= HARD: north round the summit. Six drop-jumps onto small targets over the lake, then one
        // long efficient drop into the camp. No climbs: every second of hard is a jump that has to be right.
        Pillar("H1 Pillar", 1f, 17.5f, 3f, 18.5f, G.Hard);                                       // gap 8, DOWN 1.5 = 70% (walk 6.7 + 0.5 = 7.2: SPRINT) off the open north edge
        Pillar("H2 Pillar", 9f, 25f, 3f, 17f, G.Hard);                                           // gap 8.0 pillar to pillar, DOWN 1.5 = 69%
        ThinIce("H3 Thin Ice", 19.5f, 28.5f, 3f, 3f, 15.5f, true, G.Hard);                       // gap 7.7, DOWN 1.5 = 67% (thin ice: keep moving)
        Mesa("H4 Perch", 32f, 25f, 4f, 4f, 14f, G.Hard);                                         // gap 9.0, DOWN 1.5 = 78% (the hardest HARD jump, off thin ice): Checkpoint (hard)
        ThinIce("H5 Thin Ice", 45f, 20.5f, 3f, 3f, 11.5f, true, G.Hard);                         // x[43.5,46.5] z[19,22]: 9.55 diagonal, DOWN 2.5 = 77%
        //   H5 -> camp: the tail is ONE long drop. 10.7 m reaches the camp corner (DOWN 9.5 = 61%), but the fast line
        //   flies ~14 m (80%) toward the portal instead of landing short and running.

        // ================= THE CAMP (goal), low by the lake, 2 m up
        Mesa("Camp", 64f, 4f, 16f, 20f, 2f, G.Shared);                                           // x[56,72] z[-6,14]

        // ================= SECRET: the canyon plunge. From the alcove, straight east down a hidden ice canyon between
        // two ridges: three big drops onto small targets, the level's hardest jumps (81-84%), and by far the fastest.
        Mesa("Secret Shelf", 11f, 4.5f, 6f, 7f, 18.5f, G.Hard);                                  // x[8,14] z[1,8]: step down 1.5 off the alcove, 6 m run-up
        Mesa("Secret01", 26.5f, 3.5f, 4f, 3f, 15.5f, G.Hard);                                    // x[24.5,28.5] z[2,5]: gap 10.5, DOWN 3 = 81% (walk 7.55 + 0.5: SPRINT)
        Spikes("Secret01 Spikes", 28f, 3.5f, 1f, 3f, 15.5f);                                     // far metre spiked: land short, take off before x 27.1
        ThinIce("Secret02", 39.5f, 5.5f, 3f, 3f, 12.5f, true, G.Hard);                           // x[38,41] z[4,7]: 10.85 from the spike line, DOWN 3 = 84% (thin ice)
        //   Secret02 -> camp: gap 15, DOWN 10.5 = 83% (land at the canyon mouth, run straight into the portal)
        // Canyon ridges either side, stepping down with the route and always 2.4 m+ above anything you can jump from.
        Wall("Canyon Ridge S1", 13.9f, -0.5f, 10f, 1f, 23.4f);                                   // x[8.9,18.9]
        Wall("Canyon Ridge S2", 25.9f, -0.5f, 14f, 1f, 21f);                                     // x[18.9,32.9]
        Wall("Canyon Ridge S3", 39.9f, -0.5f, 14f, 1f, 18f);                                     // x[32.9,46.9]
        Wall("Canyon Ridge S4", 51.45f, -0.5f, 9.1f, 1f, 15f);                                   // x[46.9,56]
        Wall("Canyon Ridge N1", 13.9f, 9.4f, 10f, 1f, 23.4f);
        Wall("Canyon Ridge N2", 25.9f, 9.4f, 14f, 1f, 21f);
        Wall("Canyon Ridge N3", 39.9f, 9.4f, 14f, 1f, 18f);
        Wall("Canyon Ridge N4", 51.45f, 9.4f, 9.1f, 1f, 15f);

        // ================= Gameplay
        PlayerStart(0f, -4f, 20f, 0f);                                                           // facing north: HARD ahead, EASY to the left
        CheckpointAt(-24f, -20f, 14f, 8f, 8f, 90f);                                              // easy 1 (E4 Corner), facing the sprint leap
        CheckpointAt(8.4f, -20f, 11f, 8f, 8f, 90f);                                              // easy 2 (E7 Lookout), facing the slalom
        CheckpointAt(32f, 25f, 14f, 4f, 4f, 108f);                                               // hard (H4 Perch), facing H5
        PortalGate(66f, 4f, 2f, 90f, "Ice_3");                                                   // walk in heading east

        // Route signs (readable by a player looking north)
        Sign("<-- EASY\n(LONG)", -6.2f, 1.8f, 20f, 0f, SafeColor);
        Sign("HARD\n(QUICK)", -2.6f, 6.6f, 20f, 0f, FastColor);

        // ================= Decoration (collider-free props; trees only where no jump or run line passes)
        Prop("flag", -4.2f, -7.1f, 20f, 1.6f, 30f);                                              // summit flag
        Prop("character-oobi", 3.8f, -6.4f, 20f, 1.2f, 315f);                                    // a mountaineer seeing you off
        Tree("tree-pine-snow", -6.6f, -6.6f, 20f, 2.4f, 0f);
        Tree("tree-snow", -6f, 6.1f, 20f, 2.6f, 90f);
        Prop("rocks", 4.2f, 6.6f, 20f, 1.2f, 0f);
        Prop("stones", 6f, -0.7f, 20f, 0.8f, 30f);                                               // hint: loose stones at the slot mouth, by the Inner rim's
                                                                                                 //   south end (west of the slot lane x 6.5..7.9)
        IceGlow("Alcove Glow", 7.2f, 4.5f, 21.4f, 3.5f, 1.6f);                                   // hint: warm light in the alcove, seen through the slot
        Tree("tree-pine-snow", -26.8f, -22.8f, 14f, 2.6f, 0f);
        Prop("stones", -27.2f, -17.1f, 14f, 1.2f, 0f);
        Tree("tree-snow", 11.2f, -22.9f, 11f, 2.6f, 0f);                                         // E7 south-east corner
        Prop("barrel", 5.4f, -23f, 11f, 1f, 0f);
        Prop("crate", 6.4f, -23.1f, 11f, 1f, 15f);
        Tree("tree-pine-snow-small", 60.8f, -22.8f, 6f, 2.4f, 0f);
        Prop("rocks", 55f, -23f, 6f, 1.1f, 90f);
        Tree("tree-pine-snow", -16f, -13f, 23.4f, 3.2f, 0f);
        Tree("tree-pine-snow-small", -9f, -12.7f, 23.4f, 2.6f, 90f);
        Tree("tree-pine-snow", -1f, -13.3f, 23.4f, 2.8f, 180f);
        Tree("tree-snow", 6f, -13f, 23.4f, 3f, 0f);
        Prop("stones", 33.4f, 26.4f, 14f, 0.9f, 0f);                                             // H4 corner
        // Warm glows light the landing of each plunge down the canyon (lights only, nothing in the air to dodge)
        IceGlow("Secret01 Glow", 25.8f, 3.5f, 17.3f, 5f, 1.6f);                                  // first plunge: over Secret01's safe part (spikes from x 27.5)
        IceGlow("Secret02 Glow", 39.5f, 5.5f, 14.3f, 5f, 1.6f);                                  // second: over the Secret02 thin ice
        IceGlow("Canyon Mouth Glow", 57.4f, 0.5f, 3.4f, 6f, 1.6f);                               // third: over the chest at the canyon mouth
        Prop("chest", 57.4f, 0.5f, 2f, 1.1f, 60f);                                               // reward at the canyon mouth
        Prop("character-oodi", 68.4f, 7.6f, 2f, 1.2f, 240f);                                     // camp keeper
        Prop("character-oopi", 69.6f, 0.6f, 2f, 1.2f, 290f);
        Tree("tree-pine-snow", 70.5f, 12.6f, 2f, 3f, 0f);
        Tree("tree-snow", 70.6f, -4.6f, 2f, 3f, 0f);
        Tree("tree-pine-snow-small", 67.5f, 12.8f, 2f, 2.4f, 90f);
        Prop("crate-strong", 70.8f, 9.8f, 2f, 1f, 0f);
        Prop("crate", 70.6f, 8.6f, 2f, 1f, 20f);
        Prop("barrel", 64.2f, -5f, 2f, 1f, 0f);
        Prop("barrel", 65.2f, -5.1f, 2f, 1f, 0f);
        Prop("flag", 71f, 4f, 2f, 1.8f, 270f);                                                   // behind the portal
        Prop("poles", 62.5f, 13.2f, 2f, 1f, 0f);
        Prop("fence-rope", 71.7f, -1.5f, 2f, 1f, 90f);
        Prop("fence-rope", 71.7f, 1f, 2f, 1f, 90f);

        return EndScene("Ice_2");
    }

    // ======================================================================================
    // Ice_3 - Frozen Citadel (blue sunset). The hardest Ice level: a switchback climb 22 m up from the frozen lake
    // to a walled citadel with a keep. Abilities: Sprint only (the LevelLoadout); no shrine at the spawn any more.
    // At the goal you pass the Double Jump shrine (the ability for the Forest) on the way to the portal to Forest_1.
    // Look and sound: the sun sits low in the north where the Epic_BlueSunset sky glows (warm light, cool shadows),
    // the world finale gets its own music track (NotJam "CriticalTheme"), snowy pines in the easy route's corners,
    // banners on the three watchtowers, boulders at the ridge feet, icicles under every blinking slab, a low
    // parapet fence on the citadel rim. LevelPolish adds the snow, backdrop, post-processing, rock scatter and footsteps.
    //
    //   EASY   (blue signs)  east side: a mountain-road zigzag of six long legs (ramps, rampart bridges, a walled
    //                        ice slalom, an icy staircase), 5 checkpoints. Hardest jumps 6.6 m flat = 69%
    //                        (EA12->EA13 and EA29->EA30, the Sprint gates: a walking jump reaches 6.1 m with the
    //                        edge catch, so 0.5 m short). Perfect run ~29.5 s.
    //   HARD   (red signs)   west side: pillars, thin ice and blinking ice zig-zag between three watchtowers (two quick
    //                        +1.4 m hop-climbs and a wall-less icy chute) with a spiked landing, 3 checkpoints.
    //                        Jumps 64-80% (HB14->HB15 5.78 m up 1.2 = 80.3%, Start->HB1 7 m up 0.5 = 79.7%).
    //                        Perfect run ~17.8 s, about 40% faster than easy.
    //   SECRET (no signs)    a sealed canyon straight up the middle. Way in: the hidden step behind the big pine in the
    //                        spawn's north-west corner (a crate and a warm glow on the wall top above it are the hint),
    //                        up onto the 2.4 m north wall, walk off into the canyon. Four wall-less ramps, three 6.2 m
    //                        hops up 1.2 (86.1%) onto thin ice, blinking ice and thin ice, then a flat leap over the
    //                        citadel's spiked lip (79.7% at the landing, 83.5% from the last legal take-off spot). The
    //                        hardest jumps in the level and the fastest way: perfect run ~11 s, about 38% faster than
    //                        hard. One checkpoint halfway (Secret04, ~5 s in). A chest waits where it lands.
    //   MEDIUM crossovers: none. The two sides are 17+ m apart with the sealed canyon between them.
    //
    // Every route needs Sprint: none of them can be finished with walking jumps (easy 6.6 m flat vs 6.1 m walking
    // reach, hard 7 m up 0.5 vs 5.6 m, secret 6.2 m up 1.2 vs 4.7 m).
    // The canyon is sealed: its ridges stand 2 m+ above every floor in reach on EASY and HARD (E01/E02 10.5 m,
    // W03/W04 16 m), the EA11/EA22 ramps have 3.5 m rails instead of ramp walls, EA21 has a south wall and EA12/EA23
    // have no tree trunks (their corner pines are collider-free props). The only way in is the step and the wall.
    // Tower steps are +1.4 m (not +1.5): the per-frame jump apex is ~1.53 m at 60 fps and ~1.47 m at 30 fps, so +1.4
    // clears at any frame rate, and a held jump still re-fires the moment you are over the next step (ground ray 0.2 m).
    // Blink phases (LevelStopwatch time, solid windows): HB10 10.5-12.1 s, HB14 14.8-16.4 s (1.6 s on / 0.8 s off),
    // Secret05 5.45-6.65 s (1.2 / 1.2), centred on the reviewer's and the designer's perfect-run splits. A perfect HARD run takes off for HB10 at ~10.1-10.3 and for HB14 at ~14.2-14.45,
    // so the slab appears about as you leave and you land with 0.5 s+ to spare (estimate: the +1.4 steps and the
    // higher HB7 land ~0.1-0.35 s earlier than the reviewed +1.5 layout, so both windows moved earlier to match).
    // On a perfect SECRET run Secret05 appears ~0.25 s AFTER you take off (~5.05): jump on the rhythm (it is the same
    // every run), or see it, then jump: a take-off at 5.3 still lands at ~5.85, inside the window.
    // Target times (perfect runs): secret ~11 s < hard ~17.8 s < easy ~29.5 s.
    // ======================================================================================
    static string BuildIce3()
    {
        music = "CriticalTheme_Loopable.wav";   // the Ice world's finale gets its own, tenser track (NotJam pack)
        try
        {
            BeginScene("Level_Ice_3_FrozenCitadel", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.72f, 0.78f, 0.9f));
            Ice3_BlueSunset();

            // ================= SPAWN. No shrine (the LevelLoadout gives Sprint). Exits: EASY east over the rampart,
            // HARD west onto the first pillar, SECRET over the north wall (hidden step behind the pine in the left corner).
            Mesa("Start", 0f, 0f, 14f, 14f, 0f, G.Shared);   // x -7..7, z -7..7
            Wall("Start Backstop", 0f, -7.4f, 15f, 1f, 3f);
            Wall("Start Wall N", 0f, 7.4f, 15f, 1f, 2.4f);   // 2.4 m: too high to jump from the floor (apex 1.6)
            Ledge("Secret Step", -5f, 5.9f, 2f, 2f, 1.2f, G.Hard);   // hidden step (x -6..-4, z 4.9..6.9): up 1.2, then up 1.2 onto the wall top
            Tree("tree-pine-snow", -5.5f, 3.3f, 0f, 3.2f, 0f);   // hides the step from the spawn (come at it from the east, along the wall)
            Ice3_Column("Secret Step Support", "block-snow-large-tall", -5f, 5.9f, 0.7f, 1.2f);   // the step no longer floats

            // ================= EASY (blue): six legs back and forth up the east side. Hardest jumps 6.6 m flat = 69%
            // (EA12->EA13 and EA29->EA30, the Sprint gates: a walking jump only reaches 5.6 m + the 0.5 m edge catch).
            // Leg 1 (east, z 0)
            Bridge("EA1 Rampart", 7f, 0f, 15f, 0f, 0f, 3f, G.Easy);
            Mesa("EA2 Tower", 19f, 0f, 8f, 8f, 0f, G.Easy);
            Ramp("EA3 Ramp Up", 23f, 0f, 0f, 35f, 0f, 3f, 4f, false, true, G.Easy);
            Mesa("EA4 Tower", 39f, 0f, 8f, 8f, 3f, G.Easy);
            Mesa("EA5 Corner", 50f, 0f, 6f, 6f, 3.5f, G.Easy);   // gap 4, up 0.5
            Wall("EA5 Backstop", 53.4f, -0.1f, 1f, 6f, 6.5f);   // turn north
            // Turn 1, then leg 2 (west, z 19): an ice run with a slalom
            Ramp("EA6 Ramp Up", 50f, 3f, 3.5f, 50f, 15f, 6.5f, 4f, false, true, G.Easy);
            Mesa("EA7 Corner", 50f, 19f, 6f, 8f, 6.5f, G.Easy);   // Checkpoint (easy 1)
            Wall("EA7 Backstop", 50f, 23.4f, 7f, 1f, 9.5f);   // turn west
            Wall("EA7 Wall E", 53.4f, 19f, 1f, 7.8f, 9f);
            Mesa("EA8 Hop", 41f, 19f, 6f, 6f, 7f, G.Easy);   // gap 3, up 0.5
            Mesa("EA9 Ice Run", 28f, 19f, 14f, 6f, 7f, G.Easy);   // gap 3
            IcePatch("EA9 Ice", 30f, 19f, 10f, 6f, 7f, G.Easy);   // 10 m of ice, then 4 m of snow
            Wall("EA9 Wall N", 28f, 22.4f, 14.2f, 1f, 9.5f);
            Wall("EA9 Wall S", 28f, 15.6f, 14.2f, 1f, 9.5f);
            Wall("EA9 Block 1", 31.5f, 17.55f, 1f, 2.9f, 9f);
            Wall("EA9 Block 2", 28f, 20.45f, 1f, 2.9f, 9f);
            Mesa("EA10 Corner", 15f, 19f, 6f, 6f, 7f, G.Easy);   // gap 3
            Wall("EA10 Backstop", 11.6f, 18.9f, 1f, 6f, 10.5f);   // turn north (3.5 m: no way over toward the canyon)
            // Turn 2, then leg 3 (east, z 38): hops. Tall rails instead of ramp walls, so nothing next to the canyon
            // can be used as a step (every barrier here is 3.5 m above the floor beside it).
            Ramp("EA11 Ramp Up", 15f, 22f, 7f, 15f, 34f, 10f, 4f, false, false, G.Easy);
            Wall("EA11 Rail W", 12.5f, 28f, 1f, 12f, 13.5f);
            Wall("EA11 Rail E", 17.5f, 28f, 1f, 12f, 13.5f);
            Mesa("EA12 Corner", 15f, 38f, 8f, 8f, 10f, G.Easy);   // Checkpoint (easy 2)
            Wall("EA12 Backstop", 15f, 42.4f, 9f, 1f, 13.5f);   // turn east
            Wall("EA12 Wall W", 10.6f, 37.9f, 1f, 8f, 13.5f);
            Mesa("EA13 Hop", 28.6f, 38f, 6f, 6f, 10f, G.Easy);   // x 25.6..31.6: gap 6.6, flat = 69% (SPRINT: a walking jump reaches 6.1)
            Mesa("EA14 Hop", 39f, 38f, 6f, 6f, 11f, G.Easy);   // gap 4.4, up 1 = 57%
            Mesa("EA15 Corner", 50f, 38f, 6f, 8f, 12f, G.Easy);   // gap 5, up 1 = 65%
            Wall("EA15 Backstop", 53.4f, 37.9f, 1f, 8f, 15f);   // turn north
            // Turn 3, then leg 4 (west, z 58): rampart bridge and hops
            Ramp("EA16 Ramp Up", 50f, 42f, 12f, 50f, 54f, 15f, 4f, false, true, G.Easy);
            Mesa("EA17 Corner", 50f, 58f, 6f, 8f, 15f, G.Easy);
            Wall("EA17 Backstop", 50f, 62.4f, 7f, 1f, 18f);   // turn west
            Wall("EA17 Wall E", 53.4f, 58f, 1f, 7.8f, 17.5f);
            Bridge("EA18 Rampart", 47f, 58f, 37f, 58f, 15f, 3f, G.Easy);
            Mesa("EA19 Tower", 33f, 58f, 8f, 8f, 15f, G.Easy);   // Checkpoint (easy 3)
            Mesa("EA20 Hop", 23f, 58f, 6f, 6f, 15.5f, G.Easy);   // gap 3, up 0.5
            Mesa("EA21 Corner", 14f, 58f, 6f, 6f, 16f, G.Easy);   // gap 3, up 0.5
            Wall("EA21 Backstop", 10.6f, 57.9f, 1f, 6f, 19.5f);   // turn north
            Wall("EA21 Wall S", 14.1f, 54.6f, 6f, 1f, 19.5f);   // closes the corner toward the canyon
            // Turn 4, then leg 5 (east, z 77): an icy staircase
            Ramp("EA22 Ramp Up", 14f, 61f, 16f, 14f, 73f, 19f, 4f, false, false, G.Easy);
            Wall("EA22 Rail W", 11.5f, 67f, 1f, 12f, 22.5f);
            Wall("EA22 Rail E", 16.5f, 67f, 1f, 12f, 22.5f);
            Mesa("EA23 Corner", 14f, 77f, 8f, 8f, 19f, G.Easy);   // Checkpoint (easy 4)
            Wall("EA23 Backstop", 14f, 81.4f, 9f, 1f, 22.5f);   // turn east
            Wall("EA23 Wall W", 9.6f, 76.9f, 1f, 8f, 22.5f);
            IceMesa("EA24 Icy Stair", 24f, 77f, 4f, 6f, 19.5f, G.Easy);   // icy staircase: gap 4, up 0.5 each (46%)
            IceMesa("EA25 Icy Stair", 32f, 77f, 4f, 6f, 20f, G.Easy);
            IceMesa("EA26 Icy Stair", 40f, 77f, 4f, 6f, 20.5f, G.Easy);
            Mesa("EA27 Corner", 49f, 77f, 6f, 8f, 21f, G.Easy);   // gap 4, up 0.5
            Wall("EA27 Backstop", 52.4f, 76.9f, 1f, 8f, 24f);   // turn north
            // Turn 5 (a long ramp north), then leg 6 (west): the rampart bridge into the citadel
            Ramp("EA28 Ramp Up", 49f, 81f, 21f, 49f, 109f, 22f, 4f, false, true, G.Easy);
            Mesa("EA29 Corner", 49f, 113f, 6f, 8f, 22f, G.Easy);   // Checkpoint (easy 5)
            Wall("EA29 Backstop", 49f, 117.4f, 7f, 1f, 25f);   // turn west
            Wall("EA29 Wall E", 52.4f, 113f, 1f, 7.8f, 24.5f);
            Mesa("EA30 Hop", 36.4f, 113f, 6f, 6f, 22f, G.Easy);   // x 33.4..39.4: gap 6.6, flat = 69% (SPRINT)
            Bridge("EA31 Rampart", 33.4f, 113f, 15f, 113f, 22f, 3f, G.Easy);   // into the citadel

            // ================= HARD (red): west side. Pillars, thin ice and blinking ice zig-zag between three watchtowers.
            // Towers 1 and 2 are quick +1.4 m hop-climbs, tower 3 is a wall-less icy chute. Jumps 64-80%.
            Pillar("HB1 Pillar", -15.5f, 0f, 3f, 0.5f, G.Hard);   // gap 7.0, up 0.5 = 80% (SPRINT: walking reaches 5.6)
            Pillar("HB2 Pillar", -23.5f, 6f, 3f, 1f, G.Hard);   // gap 6.57 diagonal, up 0.5 = 75%
            ThinIce("HB3 Thin Ice", -33f, 2f, 3f, 3f, 1f, true, G.Hard);   // gap 6.7 diagonal = 70%
            // Watchtower 1: three +1.4 hops round its south and west faces, then +1.4 onto the top
            Mesa("HB4 Tower", -40f, 14f, 6f, 6f, 6.6f, G.Hard);   // Checkpoint (hard 1)
            Ledge("HB4 Climb1", -36.5f, 9.5f, 3f, 3f, 2.4f, G.Hard);   // gap 4.53, up 1.4 = 70%
            Ledge("HB4 Climb2", -40f, 9.5f, 3f, 3f, 3.8f, G.Hard);   // gap 0.5, up 1.4
            Ledge("HB4 Climb3", -44.5f, 12.5f, 3f, 3f, 5.2f, G.Hard);   // gap 1.5, up 1.4, then up 1.4 onto the top
            Pillar("HB5 Pillar", -32.5f, 23.5f, 3f, 7.3f, G.Hard);   // gap 6.38, up 0.7 = 76%
            ThinIce("HB6 Thin Ice", -25f, 30f, 3f, 3f, 7.3f, true, G.Hard);   // gap 6.1 = 64%
            Pillar("HB7 Pillar", -16f, 33f, 3f, 8.2f, G.Hard);   // gap 6.0, up 0.9 = 76%
            // Watchtower 2: three +1.4 hops round its south and east faces, then +1.4 onto the top
            Mesa("HB8 Tower", -14f, 46f, 6f, 6f, 13.8f, G.Hard);   // Checkpoint (hard 2)
            Ledge("HB8 Climb1", -15.5f, 40.5f, 3f, 3f, 9.6f, G.Hard);   // gap 4.27, up 1.4 = 66% (stands on a snow column, 1 m off the tower)
            Ledge("HB8 Climb2", -12f, 41.5f, 3f, 3f, 11f, G.Hard);   // gap 0.5, up 1.4
            Ledge("HB8 Climb3", -9.5f, 44.5f, 3f, 3f, 12.4f, G.Hard);   // up 1.4, then up 1.4 onto the top
            Pillar("HB9 Pillar", -22.5f, 55f, 3f, 14.3f, G.Hard);   // gap 6.5, up 0.5 = 74%
            BlinkIce("HB10 Blink Ice", -32f, 61f, 3f, 3f, 14.3f, 1.6f, 0.8f, 1.5f, G.Hard);    // gap 7.45 = 78%, blinks: solid 10.5-12.1 s
            Mesa("HB11 Drop", -40f, 69f, 4f, 4f, 12.8f, G.Hard);   // DOWN 1.5 (~70%); its south-east quarter is spiked: land past them
            Spikes("HB11 Spikes", -39f, 68f, 2f, 2f, 12.8f);
            // Watchtower 3: an icy chute with no walls (33.7 deg, 2.5 m wide): hit it straight or slide off
            Ramp("HB12 Ice Chute", -40f, 71f, 12.8f, -40f, 80f, 18.8f, 2.5f, true, false, G.Hard);
            Mesa("HB12 Tower", -39f, 83f, 6f, 6f, 18.8f, G.Hard);   // x -42..-36, z 80..86. Checkpoint (hard 3)
            Pillar("HB13 Pillar", -29.5f, 91f, 3f, 19.3f, G.Hard);   // gap 6.5, up 0.5 = 74%
            BlinkIce("HB14 Blink Ice", -20.5f, 97.5f, 3f, 3f, 19.3f, 1.6f, 0.8f, 2.0f, G.Hard);    // gap 7.3 = 76%, blinks: solid 14.8-16.4 s
            Pillar("HB15 Pillar", -13f, 103.5f, 3f, 20.5f, G.Hard);   // gap 5.78, up 1.2 = 80.3% (hard's hardest)
            Ledge("HB16 Wall Step", -11.5f, 108.5f, 3f, 3f, 21.7f, G.Hard);   // gap 1.8, up 1.2, then up 0.3 onto the citadel (or skip it: 4.77 m up 1.5 = 79.5%)

            // ================= SECRET (no signs): from the top of the spawn's north wall, straight up the canyon between the
            // ridges. Wall-less ramps, three 86% hops (6.2 m, up 1.2) onto thin ice / blinking ice, and a last leap over the
            // spiked lip of the citadel. The fastest way, and the hardest jumps in the level.
            Mesa("Secret01", 0f, 11f, 4f, 4f, 0.5f, G.Hard);   // walk off the wall top: drop 1.9
            Ramp("Secret Ramp 1", 0f, 13f, 0.5f, 0f, 25f, 4.7f, 3f, false, false, G.Hard);
            Mesa("Secret02", 0f, 27f, 3f, 4f, 4.7f, G.Hard);
            ThinIce("Secret03", 0f, 36.7f, 3f, 3f, 5.9f, true, G.Hard);   // gap 6.2, up 1.2 = 86% (SPRINT), cracks 0.45 s after you land
            Ramp("Secret Ramp 2", 0f, 38.2f, 5.9f, 0f, 50f, 10.1f, 3f, false, false, G.Hard);
            Mesa("Secret04", 0f, 52f, 4f, 4f, 10.1f, G.Hard);   // x -2..2, z 50..54: the secret's checkpoint, up to 3.5 m of run-up
            BlinkIce("Secret05", 0f, 61.7f, 3f, 3f, 11.3f, 1.2f, 1.2f, 1.75f, G.Hard);  // gap 6.2, up 1.2 = 86%, blinks: solid 5.45-6.65 s
            Ramp("Secret Ramp 3", 0f, 63.2f, 11.3f, 0f, 75f, 15.5f, 3f, true, false, G.Hard);
            Mesa("Secret06", 0f, 77f, 3f, 4f, 15.5f, G.Hard);
            ThinIce("Secret07", 0f, 86.7f, 3f, 3f, 16.7f, true, G.Hard);   // gap 6.2, up 1.2 = 86%
            Ramp("Secret Ramp 4", 0f, 88.2f, 16.7f, 0f, 100.8f, 22f, 3f, false, false, G.Hard);
            Mesa("Secret08", 0f, 102.3f, 3f, 3f, 22f, G.Hard);   // then a flat leap over the citadel's spiked lip (see below)
            // Canyon ridges, tall enough that nothing on EASY or HARD can get over them (2 m+ above every floor in reach).
            Wall("Secret Ridge W 01", -5.5f, 12.9f, 1f, 10f, 10.5f);
            Wall("Secret Ridge E 01", 5.5f, 12.9f, 1f, 10f, 10.5f);
            Wall("Secret Ridge W 02", -5.5f, 22.9f, 1f, 10f, 10.5f);
            Wall("Secret Ridge E 02", 5.5f, 22.9f, 1f, 10f, 10.5f);
            Wall("Secret Ridge W 03", -5.5f, 32.9f, 1f, 10f, 16f);
            Wall("Secret Ridge E 03", 5.5f, 32.9f, 1f, 10f, 16f);
            Wall("Secret Ridge W 04", -5.5f, 42.9f, 1f, 10f, 16f);
            Wall("Secret Ridge E 04", 5.5f, 42.9f, 1f, 10f, 16f);
            Wall("Secret Ridge W 05", -5.5f, 52.9f, 1f, 10f, 18f);
            Wall("Secret Ridge E 05", 5.5f, 52.9f, 1f, 10f, 18f);
            Wall("Secret Ridge W 06", -5.5f, 62.9f, 1f, 10f, 18f);
            Wall("Secret Ridge E 06", 5.5f, 62.9f, 1f, 10f, 18f);
            Wall("Secret Ridge W 07", -5.5f, 72.9f, 1f, 10f, 21.5f);
            Wall("Secret Ridge E 07", 5.5f, 72.9f, 1f, 10f, 21.5f);
            Wall("Secret Ridge W 08", -5.5f, 82.9f, 1f, 10f, 21.5f);
            Wall("Secret Ridge E 08", 5.5f, 82.9f, 1f, 10f, 21.5f);
            Wall("Secret Ridge W 09", -5.5f, 92.9f, 1f, 10f, 23.4f);
            Wall("Secret Ridge E 09", 5.5f, 92.9f, 1f, 10f, 23.4f);
            Wall("Secret Ridge W 10", -5.5f, 102.9f, 1f, 10f, 25.2f);
            Wall("Secret Ridge E 10", 5.5f, 102.9f, 1f, 10f, 25.2f);
            Wall("Secret Ridge W 11", -5.5f, 108.9f, 1f, 2f, 25.5f);
            Wall("Secret Ridge E 11", 5.5f, 108.9f, 1f, 2f, 25.5f);

            // ================= THE FROZEN CITADEL (goal, 22 m up): courtyard, walls, a keep behind the portal
            Mesa("Citadel", 0f, 118f, 30f, 16f, 22f, G.Shared);   // x -15..15, z 110..126
            Wall("Citadel Wall N", -0.3f, 126.4f, 31.4f, 1f, 25.5f);
            Wall("Citadel Wall W", -15.4f, 117.9f, 1f, 16f, 25.5f);
            Wall("Citadel Wall E", 15.4f, 120.6f, 1f, 10.6f, 25.5f);   // north of the rampart gate
            Wall("Citadel Keep", 0f, 130.4f, 20f, 7f, 34f);   // behind the portal: the landmark you see from the spawn
            Wall("Citadel Gate Tower W", -4.5f, 124.9f, 2f, 2f, 28f);
            Wall("Citadel Gate Tower E", 4.5f, 124.9f, 2f, 2f, 28f);
            Spikes("Citadel Lip Spikes", 0f, 110.5f, 10f, 1f, 22f);   // secret finale: flat leap from Secret08 over these (79.7% at the landing); take off at z >= 102.21 (its last 1.59 m) at full sprint: 83.5%

            // ================= Gameplay
            PlayerStart(0f, -4f, 0f, 0f);   // facing north: easy exits east, hard west
            Sign("EASY\n(LONG) -->", 3.5f, 1.5f, 0f, 0f, SafeColor);
            Sign("<-- HARD\n(QUICK)", -5f, 0.5f, 0f, 0f, FastColor);   // beside the hard line, 1.3 m clear of the walk to the hidden step
            // Checkpoints: yaw points the respawn at the next jump (0 = +z, 90 = +x).
            CheckpointAt(50f, 19f, 6.5f, 6f, 8f, 270f);   // easy 1 (EA7 Corner)
            CheckpointAt(15f, 38f, 10f, 8f, 8f, 90f);   // easy 2 (EA12 Corner)
            CheckpointAt(33f, 58f, 15f, 8f, 8f, 270f);   // easy 3 (EA19 Tower)
            CheckpointAt(14f, 77f, 19f, 8f, 8f, 90f);   // easy 4 (EA23 Corner)
            CheckpointAt(49f, 113f, 22f, 6f, 8f, 270f);   // easy 5 (EA29 Corner)
            CheckpointAt(-40f, 14f, 6.6f, 6f, 6f, 40f);   // hard 1 (top of watchtower 1)
            CheckpointAt(-14f, 46f, 13.8f, 6f, 6f, 315f);   // hard 2 (top of watchtower 2)
            CheckpointAt(-39f, 83f, 18.8f, 6f, 6f, 45f);   // hard 3 (top of watchtower 3)
            // Secret (halfway, ~5 s of ~11 s): Secret04. The flag pole stands 0.8 m east of the run line so you don't sprint
            // through it; the respawn is dead centre (0, 52) facing +z at Secret05, and the 3.6 x 3 trigger (x -1..2.6)
            // covers every line up Ramp 2. From the respawn there is 2 m of run-up (1.44 m reaches 12 m/s); you wait at most
            // 1.2 s for Secret05.
            CheckpointAt(0.8f, 52f, 10.1f, 4.6f, 4f, 0f);
            // Goal: the Double Jump shrine stands in the courtyard on the way to the portal (the ability for the Forest).
            Shrine(DoubleJumpShrinePrefab, 3.5f, 117f, 22f, 180f);   // faces the courtyard entrance
            Sign("DOUBLE JUMP\nPRESS E", 6f, 116.2f, 22f, 330f, new Color(0.55f, 1f, 0.55f));   // faces the easy arrivals (from the east)
            Sign("DOUBLE JUMP -->\nPRESS E", -3.2f, 116.2f, 22f, 0f, new Color(0.55f, 1f, 0.55f));   // faces the south courtyard (secret and hard arrivals), points at the shrine
            PortalGate(0f, 123f, 22f, 0f, "Forest_1");   // between the gate towers, in front of the keep

            // ================= Decoration (collider-free props, and trees kept off every run and jump line)
            // Spawn: a guide by the easy sign, supplies by the backstop, and a crate lit by a warm glow on the wall top above
            // the hidden step
            Prop("character-oobi", 5.6f, 3.2f, 0f, 1.2f, 230f);   // a guide by the easy sign, looking back at you
            Prop("crate", -5.6f, -6.2f, 0f, 1.8f, 15f);
            Prop("barrel", -4.4f, -6.3f, 0f, 1.6f, 0f);
            Prop("crate", -6.9f, 7.4f, 2.4f, 1f, 20f);   // hint: someone stores things up there (the way into the canyon); west of the
                                                         //   step's climb (x -6..-4), sticks up over the wall from the spawn
            IceGlow("Wall Top Glow", -6.6f, 7.4f, 3.4f, 4f, 1.8f);   // warms the wall top, the hidden step and the pine in front of it
            Tree("tree-snow", 5.5f, -5.5f, 0f, 3f, 0f);
            // Easy route: snowy pines in the outside corners of the turns, away from every run and take-off line
            Tree("tree-pine-snow", 21.5f, -2f, 0f, 2.6f, 0f);
            Tree("tree-pine-snow-small", 36.3f, -3.3f, 3f, 2.4f, 0f);   // EA4, south-west corner (0.9 m clear of the ramp exit lane)
            Prop("stones", 36f, 3.3f, 3f, 1.3f, 0f);   // EA4, north-west corner
            Prop("rocks", 52f, -2.3f, 3.5f, 1.2f, 90f);   // EA5, south-east corner by the backstop
            Tree("tree-pine-snow-small", 52f, 22f, 6.5f, 2.2f, 0f);   // EA7, north-east corner
            Prop("tree-pine-snow-small", 12.2f, 40.8f, 10f, 2.4f, 90f);   // EA12, north-west corner (canyon side: no trunk collider)
            Tree("tree-pine-snow-small", 52f, 35f, 12f, 2.4f, 0f);   // EA15, south-east corner
            Tree("tree-pine-snow-small", 52f, 61f, 15f, 2.4f, 90f);   // EA17, north-east corner
            Tree("tree-pine-snow", 35.5f, 60.5f, 15f, 2.6f, 0f);   // EA19
            Prop("tree-pine-snow-small", 11.2f, 79.8f, 19f, 2.4f, 0f);   // EA23, north-west corner (canyon side: no trunk collider)
            Tree("tree-pine-snow-small", 51f, 74f, 21f, 2.4f, 0f);   // EA27, south-east corner
            Tree("tree-pine-snow-small", 51f, 116f, 22f, 2.4f, 90f);   // EA29, north-east corner
            // Hard route: a banner on each watchtower (corners away from the arrival and exit lines), and supports so
            // nothing floats: icicles under the blinking slabs (they stay when the slab blinks out, so you can see where
            // it will come back) and a snow column under the free-standing first ledge of tower 2
            Prop("flag", -42.4f, 16.4f, 6.6f, 2f, 0f);   // watchtower 1, north-west corner
            Prop("flag", -11.6f, 48.4f, 13.8f, 2f, 0f);   // watchtower 2, north-east corner
            Prop("flag", -41.4f, 85.4f, 18.8f, 2f, 0f);   // watchtower 3, north-west corner
            Ice3_Column("HB10 Blink Ice Icicle", "block-snow-narrow", -32f, 61f, 14.3f - 0.6f, 0.7f);
            Ice3_Column("HB14 Blink Ice Icicle", "block-snow-narrow", -20.5f, 97.5f, 19.3f - 0.6f, 0.7f);
            Ice3_Column("Secret05 Icicle", "block-snow-narrow", 0f, 61.7f, 11.3f - 0.6f, 0.7f);
            Ice3_Column("HB8 Climb1 Support", "block-snow-large-tall", -15.5f, 40.5f, 9.6f - 0.5f, 1.2f);
            // Boulders at the feet of the canyon ridges and the citadel, on the frozen lake (seen when you look down)
            Prop("rocks", 8f, 16f, LakeTop, 3.5f, 0f);
            Prop("stones", 7.5f, 47f, LakeTop, 3f, 90f);
            Prop("rocks", -8f, 28f, LakeTop, 3.5f, 180f);
            Prop("rocks", -8f, 72f, LakeTop, 3f, 90f);
            Prop("rocks", -3.2f, 44f, LakeTop, 3f, 0f);   // inside the canyon, under Ramp 2
            Prop("stones", 3.2f, 70f, LakeTop, 2.6f, 0f);   // inside the canyon, under Ramp 3
            Prop("rocks", 3f, 95f, LakeTop, 3f, 180f);   // inside the canyon, under Ramp 4
            Prop("rocks", -17f, 114f, LakeTop, 4f, 0f);   // the citadel's feet
            Prop("rocks", 17.5f, 122f, LakeTop, 4f, 90f);
            // The citadel: banners on the gate towers and the keep, snow merlons along the walls, stores in the corners,
            // a low parapet along the open south rim between the secret's spiked lip and the easy gate
            Prop("flag", -4.5f, 124.9f, 28f, 2.5f, 0f);
            Prop("flag", 4.5f, 124.9f, 28f, 2.5f, 0f);
            Prop("flag", 0f, 130.4f, 34f, 4f, 0f);   // the keep's banner: the landmark you aim for from the spawn
            Prop("flag", -9.2f, 127.6f, 34f, 3f, 0f);
            Prop("flag", 9.2f, 127.6f, 34f, 3f, 0f);
            Ice3_Merlons(-14f, 126.4f, 14f, 126.4f, 25.5f, 8);   // north wall
            Ice3_Merlons(-15.4f, 111f, -15.4f, 125f, 25.5f, 5);   // west wall
            Ice3_Merlons(15.4f, 116f, 15.4f, 125.2f, 25.5f, 4);   // east wall
            Ice3_Merlons(-8f, 127.4f, 8f, 127.4f, 34f, 5);   // the keep's south rim
            Prop("fence-low-straight", 7f, 110.45f, 22f, 2f, 0f);   // south rim parapet, x 6..14 (1.1 m clear of the rampart lane)
            Prop("fence-low-straight", 9f, 110.45f, 22f, 2f, 0f);
            Prop("fence-low-straight", 11f, 110.45f, 22f, 2f, 0f);
            Prop("fence-low-straight", 13f, 110.45f, 22f, 2f, 0f);
            Tree("tree-snow", -11.5f, 123.5f, 22f, 3f, 0f);
            Tree("tree-pine-snow", 11.5f, 123.5f, 22f, 3f, 270f);
            Prop("barrel", -14.1f, 125.1f, 22f, 1.6f, 0f);
            Prop("barrel", -13f, 125.3f, 22f, 1.6f, 50f);
            Prop("crate", -14f, 123.7f, 22f, 1.8f, 20f);
            Prop("crate-strong", 14f, 125f, 22f, 1.8f, 0f);
            Prop("barrel", 12.8f, 125.2f, 22f, 1.6f, 0f);
            Prop("character-oozi", 7.5f, 111f, 22f, 1.2f, 120f);   // the shrine keeper, by the south rim between the easy and secret arrivals
            // The secret's reward, just past the spiked lip where it lands
            Prop("chest", -3.8f, 112.6f, 22f, 1.8f, 180f);

            return EndScene("Ice_3");
        }
        finally { music = null; }   // back to the Ice world's track for anything built after this
    }

    // Blue sunset: the Epic_BlueSunset sky glows low in the north, so the sun comes from there (a little west of north),
    // warm, with cool blue ambient in the shadows. Overrides the daytime light BeginScene sets; LevelPolish doesn't
    // touch either. 30 deg up (the sky's sun is lower) so platform tops stay well lit for reading the jumps.
    static void Ice3_BlueSunset()
    {
        var sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(30f, 170f, 0f);
            var l = sun.GetComponent<Light>();
            if (l != null)
            {
                l.color = new Color(1f, 0.85f, 0.72f);
                l.intensity = 1.15f;
            }
        }
        RenderSettings.ambientSkyColor = new Color(0.6f, 0.7f, 0.9f);
        RenderSettings.ambientEquatorColor = new Color(0.52f, 0.58f, 0.74f);
        RenderSettings.ambientGroundColor = new Color(0.28f, 0.31f, 0.42f);
    }

    // Collider-free snow column from topY down into the frozen lake (looks only), built like ThinIce's icicle spike:
    // holds up a blinking slab ("block-snow-narrow", 0.7 m) or a free-standing ledge ("block-snow-large-tall") so
    // nothing floats. Its top layer reaches 0.35 m above topY, so put topY just under the piece it holds up.
    static void Ice3_Column(string name, string model, float x, float z, float topY, float width)
    {
        var col = new GameObject(name).transform;
        col.SetParent(GroupFor(G.Hard), false);
        col.position = new Vector3(x, topY, z);
        StraightBody(col, model, width, width, 0f, topY - LakeTop + 0.5f, 4f, MaxTile, null);
    }

    // Snow merlons (collider-free block-snow props) spaced evenly along a wall top from (x1, z1) to (x2, z2)
    static void Ice3_Merlons(float x1, float z1, float x2, float z2, float top, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float t = count > 1 ? i / (float)(count - 1) : 0.5f;
            Prop("block-snow", Mathf.Lerp(x1, x2, t), Mathf.Lerp(z1, z2, t), top, 0.8f, 0f);
        }
    }

    // Warm point light at (x, y, z) (no shadows, no model, no collider), the secret hints in all three Ice levels:
    // a glow reads as "something is over there" without looking like a pickup. No shadows means it shines through
    // walls, so keep the range short near the signed routes. Same warm colour as the Cliffs lamps.
    static void IceGlow(string name, float x, float z, float y, float range, float intensity)
    {
        var l = new GameObject(name).AddComponent<Light>();
        l.transform.SetParent(decorGroup, false);
        l.transform.position = new Vector3(x, y, z);
        l.type = LightType.Point;
        l.color = new Color(1f, 0.76f, 0.48f);
        l.range = range;
        l.intensity = intensity;
        l.shadows = LightShadows.None;
    }
}
#endif
