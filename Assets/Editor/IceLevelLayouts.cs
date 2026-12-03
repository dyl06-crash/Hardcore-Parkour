#if UNITY_EDITOR
using UnityEngine;

// Layouts for the three Icy Kingdom levels (World 1). Built by IceLevelBuilder.cs.
//
// Numbers: x = left/right, z = forward, "top" = height of the walking surface. All in metres.
// The player always heads roughly toward +z. Gaps in the comments are edge to edge.
//
// Jump limits, worked out from PlayerMovement (jumpForce 8, gravity -20, walk 7, sprint 12):
//   a jump lasts 0.8 s and goes 1.6 m high
//   walking jump ~5.6 m across, sprinting jump ~9.6 m across (flat)
//   jumping UP 0.5 m: sprint ~8.8 m     UP 1.2 m: sprint ~7.2 m     DOWN 1.5 m: sprint ~11.5 m
// No double jump is needed anywhere in this world.
//
// TEAM RULES FOR LEVEL DESIGN:
//   - ICE levels must REQUIRE SPRINT: every route (main, alternate and secret) needs at least one gap
//     longer than a walking jump (~5.6 m). Use 6-7 m gaps so it's needed but still forgiving.
//   - CLIFF levels must REQUIRE DASH in the same way: every route needs at least one gap that can't be
//     cleared without dashing.
//
// Every level has three ways to the goal, and the easy way is never the fast way:
//   EASY   (blue signs)  long and twisty: walled switchbacks, ramps up and down, ice runs. Smaller jumps.
//   HARD   (red signs)   shorter: pillars, thin ice, drops and ledge climbs. Bigger jumps.
//   SECRET (no signs)    the fastest: a dead-straight line of ledges (6 m gaps), hidden behind a snow
//                        ridge. Each level's secret starts somewhere different around the spawn.
// Easy and hard meet halfway at a Midway checkpoint. Lots of height changes on every route.
//
// Difficulty goes up each level (biggest flat gap as a share of a full sprint jump):
//            easy        hard
//   Ice_1    ~62%        ~68%
//   Ice_2    ~68%        ~70%
//   Ice_3    ~68%        ~80%

public static partial class IceLevelBuilder
{
    // ======================================================================================
    // Ice_1 - Frozen Fjord: intro level. Learn to sprint-jump, slide on ice and climb.
    // Easy (long and twisty), hard (short, risky) and a straight secret route behind the spawn.
    // ======================================================================================
    static string BuildIce1()
    {
        BeginScene("Level_Ice_1_FrozenFjord", "AllSkyFree/Overcast Low/AllSky_Overcast4_Low.mat", new Color(0.8f, 0.86f, 0.92f));

        // Three ways to the goal (it sits 12 m up, about 160 m north of the spawn):
        //   EASY   (blue signs)  long and twisty: walled switchbacks, ramps up and down, an ice corner,
        //                        an ice slalom. Smaller jumps, but by far the longest way round.
        //   HARD   (red signs)   shorter: zig-zag pillars, thin ice, big drops and two ledge climbs.
        //   SECRET (no signs)    the fastest: one dead-straight line of ledges, 6 m gaps, climbing the
        //                        whole way, hidden behind a snow ridge. The entrance is the slot behind the
        //                        spawn's left wall.
        // Both main routes meet halfway at the Midway checkpoint. Every route needs Sprint (6 m+ gaps).
        // Walls stick 0.1 m past the platform edges and never overlap each other (overlaps flicker).

        // ================= SPAWN (Sprint Shrine). Exits: EASY east, HARD north, SECRET through the left wall.
        Mesa("Start", 0f, 0f, 14f, 14f, 0f, G.Shared);
        Wall("Start Backstop", 0f, -7.4f, 15f, 1f, 3f);
        // Left wall is two staggered pieces. The 1.4 m slot between them (enter from the back corner)
        // leads to a hidden alcove; drop off its edge onto the secret ledges.
        Wall("Start Wall L Outer", -7.4f, -2.95f, 1f, 7.9f, 2.5f);
        Wall("Start Wall L Inner", -5f, 3.55f, 1f, 7.1f, 2.5f);
        Wall("Start Wall L Cap", -6.7f, 7.4f, 2.4f, 1f, 2.5f);

        // ================= EASY, part 1: spawn -> Midway. East, north, west, north, east, north, west.
        Mesa("E1 Step", 16f, 0f, 6f, 6f, 0f, G.Easy);                       // gap 6 off the spawn (sprint)
        Wall("E1 Wall S", 15.9f, -3.4f, 6f, 1f, 2.5f);
        Ramp("E2 Ramp Up", 19f, 0f, 0f, 29f, 0f, 2.5f, 4f, false, true, G.Easy);  // up 2.5 heading east
        Mesa("E3 Corner", 33f, 0f, 8f, 8f, 2.5f, G.Easy);
        Wall("E3 Backstop", 37.4f, 0f, 1f, 8.2f, 5.5f);                      // forces the turn north
        Wall("E3 Wall S", 32.45f, -4.4f, 8.9f, 1f, 5f);
        Mesa("E4 Ice Corner", 33f, 14f, 8f, 8f, 2.5f, G.Easy);               // gap 6 (sprint)
        IcePatch("E4 Ice", 33f, 14f, 8f, 8f, 2.5f, G.Easy);
        Wall("E4 Wall E", 37.4f, 13.9f, 1f, 8f, 5f);
        Wall("E4 Backstop", 33f, 18.4f, 9.8f, 1f, 5.5f);                     // slide into it, turn west
        Bridge("E5 Bridge", 29f, 14f, 23f, 14f, 2.5f, 3f, G.Easy);
        Mesa("E6 Foot", 20f, 14f, 6f, 6f, 2.5f, G.Easy);
        Wall("E6 Wall W", 16.6f, 13.9f, 1f, 6f, 5f);
        Ramp("E7 Ramp Up", 20f, 17f, 2.5f, 20f, 29f, 5.5f, 4f, false, true, G.Easy);  // up 3 heading north
        Mesa("E8 Lookout", 20f, 33f, 8f, 8f, 5.5f, G.Easy);                  // Checkpoint (easy)
        Wall("E8 Backstop", 20f, 37.4f, 9f, 1f, 8.5f);                       // forces the turn east
        Wall("E8 Wall W", 15.6f, 32.9f, 1f, 8f, 8f);
        Mesa("E9 Drop", 32f, 33f, 6f, 6f, 5f, G.Easy);                        // gap 5, down 0.5
        Mesa("E10 Lower", 32f, 44f, 6f, 6f, 4f, G.Easy);                      // gap 5, down 1
        Wall("E10 Wall E", 35.4f, 44f, 1f, 6.2f, 6.5f);
        Mesa("E11 Runway", 32f, 57f, 6f, 14f, 4f, G.Easy);                    // gap 3
        IcePatch("E11 Ice", 32f, 54f, 6f, 8f, 4f, G.Easy);                    // 8 m of ice, then 6 m of snow
        Wall("E11 Wall W", 28.6f, 57f, 1f, 14.2f, 6.5f);
        Wall("E11 Wall E", 35.4f, 57f, 1f, 14.2f, 6.5f);
        Mesa("E12 Shelf", 32f, 74f, 8f, 8f, 5f, G.Easy);                      // gap 6, up 1 (sprint)
        Wall("E12 Backstop", 32f, 78.4f, 9f, 1f, 8f);                        // forces the turn west
        Wall("E12 Wall E", 36.4f, 73.9f, 1f, 8f, 7.5f);
        Ramp("E13 Ramp Up", 28f, 75f, 5f, 18f, 75f, 6f, 3f, false, true, G.Easy);     // up 1 onto Midway

        // ================= HARD, part 1: spawn -> Midway. Zig-zag pillars, thin ice, a drop, a ledge climb.
        Pillar("H1 Pillar", 1f, 15f, 3f, 0.5f, G.Hard);                     // gap 6.5, up 0.5 (sprint)
        Pillar("H2 Pillar", 5f, 23.5f, 3f, 1.5f, G.Hard);                    // ~5.6 diagonal, up 1
        ThinIce("H3 Thin Ice", 0f, 31f, 3f, 3f, 1.5f, true, G.Hard);         // ~4.9 diagonal
        ThinIce("H4 Thin Ice", -1f, 38.5f, 3f, 3f, 1.5f, true, G.Hard);      // gap 4.5
        Mesa("H5 Perch", 3f, 48f, 4f, 4f, 0f, G.Hard);                       // gap 6, DOWN 1.5
        Mesa("H6 Cliff", 8f, 60f, 8f, 8f, 4.8f, G.Hard);                     // climb it: Checkpoint (hard)
        Ledge("H6 Climb1", 5.5f, 54.5f, 3f, 3f, 1.2f, G.Hard);               // gap 3, up 1.2
        Ledge("H6 Climb2", 10f, 54.5f, 3f, 3f, 2.4f, G.Hard);                // gap 1.5, up 1.2
        Ledge("H6 Climb3", 13.5f, 58f, 3f, 3f, 3.6f, G.Hard);                // round the corner, up 1.2, then up 1.2 onto the top
        Pillar("H7 Pillar", 10f, 67.5f, 3f, 5.3f, G.Hard);                   // gap 2, up 0.5, then gap 5 up 0.7 to Midway

        // ================= MIDWAY: both routes meet here. Checkpoint.
        Mesa("Midway", 11f, 80f, 14f, 12f, 6f, G.Shared);
        Wall("Midway Wall W", 3.6f, 80f, 1f, 12.2f, 9f);

        // ================= EASY, part 2: Midway -> goal. East, north (ice slalom), east, north, west, north, west.
        Mesa("EE1 Step", 25f, 90f, 6f, 8f, 6.5f, G.Easy);                     // ~4 hop off Midway's corner, up 0.5
        Mesa("EE2 Slalom", 25f, 106f, 6f, 18f, 6.5f, G.Easy);                 // gap 3
        IcePatch("EE2 Ice", 25f, 103f, 6f, 12f, 6.5f, G.Easy);
        Wall("EE2 Wall W", 21.6f, 105.9f, 1f, 18f, 9f);
        Wall("EE2 Wall E", 28.4f, 103.9f, 1f, 14f, 9f);                      // stops 4 m short: the exit east
        Wall("EE2 Block 1", 23.55f, 101f, 2.9f, 1f, 8.5f);
        Wall("EE2 Block 2", 26.45f, 106f, 2.9f, 1f, 8.5f);
        Wall("EE2 Backstop", 25f, 115.4f, 7.8f, 1f, 9.5f);                   // forces the turn east
        Mesa("EE3 Hop", 37f, 112f, 6f, 6f, 7f, G.Easy);                       // gap 6, up 0.5 (sprint)
        Ramp("EE4 Ramp Up", 37f, 115f, 7f, 37f, 127f, 9.5f, 4f, false, true, G.Easy);   // up 2.5 heading north
        Mesa("EE5 Crest", 37f, 131f, 8f, 8f, 9.5f, G.Easy);                  // Checkpoint (easy)
        Wall("EE5 Backstop", 37f, 135.4f, 9f, 1f, 12.5f);                    // forces the turn west
        Wall("EE5 Wall E", 41.4f, 130.9f, 1f, 8f, 12f);
        Mesa("EE6 Dip", 25f, 131f, 6f, 6f, 8.5f, G.Easy);                     // gap 5, down 1
        Wall("EE6 Wall W", 21.6f, 130.9f, 1f, 6f, 11f);
        Ramp("EE7 Ramp Up", 25f, 134f, 8.5f, 25f, 150f, 11f, 4f, false, true, G.Easy);  // up 2.5 heading north
        Mesa("EE8 Gate", 25f, 154f, 8f, 8f, 11f, G.Easy);
        Wall("EE8 Backstop", 25f, 158.4f, 9f, 1f, 14f);                      // forces the turn west
        Wall("EE8 Wall E", 29.4f, 153.9f, 1f, 8f, 13.5f);
        Ramp("EE9 Ramp Up", 21f, 155f, 11f, 10f, 155f, 12f, 3f, false, true, G.Easy);  // up 1 onto the goal

        // ================= HARD, part 2: Midway -> goal. Pillars, thin ice, a long drop, a tower climb.
        Pillar("HH1 Pillar", 8f, 93.5f, 3f, 6.5f, G.Hard);                   // gap 6, up 0.5 (sprint)
        Pillar("HH2 Pillar", 2f, 101f, 3f, 7f, G.Hard);                      // ~5.4 diagonal, up 0.5
        ThinIce("HH3 Thin Ice", 6f, 108.5f, 3f, 3f, 7f, true, G.Hard);       // ~4.6 diagonal
        ThinIce("HH4 Thin Ice", 1f, 115.5f, 3f, 3f, 7f, true, G.Hard);       // ~4.5 diagonal
        Mesa("HH5 Spire", 5f, 127f, 4f, 4f, 6f, G.Hard);                     // gap 8, down 1 (sprint)
        Mesa("HH6 Tower", 5f, 140f, 6f, 6f, 10.8f, G.Hard);                  // climb it: Checkpoint (hard)
        Ledge("HH6 Climb1", 3.5f, 135.5f, 3f, 3f, 7.2f, G.Hard);             // gap 5, up 1.2
        Ledge("HH6 Climb2", 7f, 135.5f, 3f, 3f, 8.4f, G.Hard);               // gap 0.5, up 1.2
        Ledge("HH6 Climb3", 9.5f, 139f, 3f, 3f, 9.6f, G.Hard);               // round the corner, up 1.2, then up 1.2 onto the top
        Pillar("HH7 Pillar", 5f, 147.5f, 3f, 11.4f, G.Hard);                 // gap 3, up 0.6, then gap 3 up 0.6 to the goal

        // ================= GOAL plateau (12 m up), walled on the north and west
        Mesa("GoalPlateau", -2f, 160f, 24f, 16f, 12f, G.Shared);
        Wall("Goal Wall N", -2.3f, 168.4f, 25.4f, 1f, 15.5f);
        Wall("Goal Wall W", -14.4f, 159.9f, 1f, 16f, 15.5f);

        // ================= SECRET: dead straight north from the spawn alcove to the goal. 15 ledges,
        // every gap 6 m (sprint), every jump 0.9 m higher. Fastest way by a long way. Hidden behind a snow ridge.
        Mesa("Secret01", -12f, 4f, 4f, 4f, -1.5f, G.Hard);                   // drop 1.5 off the alcove, gap 3
        Mesa("Secret02", -12f, 14f, 4f, 4f, -0.6f, G.Hard);
        Mesa("Secret03", -12f, 24f, 4f, 4f, 0.3f, G.Hard);
        Mesa("Secret04", -12f, 34f, 4f, 4f, 1.2f, G.Hard);
        Mesa("Secret05", -12f, 44f, 4f, 4f, 2.1f, G.Hard);
        Mesa("Secret06", -12f, 54f, 4f, 4f, 3f, G.Hard);
        Mesa("Secret07", -12f, 64f, 4f, 4f, 3.9f, G.Hard);
        Mesa("Secret08", -12f, 74f, 4f, 4f, 4.8f, G.Hard);
        Mesa("Secret09", -12f, 84f, 4f, 4f, 5.7f, G.Hard);
        Mesa("Secret10", -12f, 94f, 4f, 4f, 6.6f, G.Hard);
        Mesa("Secret11", -12f, 104f, 4f, 4f, 7.5f, G.Hard);
        Mesa("Secret12", -12f, 114f, 4f, 4f, 8.4f, G.Hard);
        Mesa("Secret13", -12f, 124f, 4f, 4f, 9.3f, G.Hard);
        Mesa("Secret14", -12f, 134f, 4f, 4f, 10.2f, G.Hard);
        Mesa("Secret15", -12f, 144f, 4f, 4f, 11.1f, G.Hard);                 // then gap 6, up 0.9 onto the goal
        // Snow ridge between the secret ledges and the rest of the level, 3.5 m above the ledge beside it,
        // so from the main routes it just looks like a canyon wall.
        Wall("Secret Ridge 01", -8.4f, 12.9f, 1f, 10f, 3.3f);
        Wall("Secret Ridge 02", -8.4f, 22.9f, 1f, 10f, 4.2f);
        Wall("Secret Ridge 03", -8.4f, 32.9f, 1f, 10f, 5.1f);
        Wall("Secret Ridge 04", -8.4f, 42.9f, 1f, 10f, 6f);
        Wall("Secret Ridge 05", -8.4f, 52.9f, 1f, 10f, 6.9f);
        Wall("Secret Ridge 06", -8.4f, 62.9f, 1f, 10f, 7.8f);
        Wall("Secret Ridge 07", -8.4f, 72.9f, 1f, 10f, 8.7f);
        Wall("Secret Ridge 08", -8.4f, 82.9f, 1f, 10f, 9.6f);
        Wall("Secret Ridge 09", -8.4f, 92.9f, 1f, 10f, 10.5f);
        Wall("Secret Ridge 10", -8.4f, 102.9f, 1f, 10f, 11.4f);
        Wall("Secret Ridge 11", -8.4f, 112.9f, 1f, 10f, 12.3f);
        Wall("Secret Ridge 12", -8.4f, 122.9f, 1f, 10f, 13.2f);
        Wall("Secret Ridge 13", -8.4f, 132.9f, 1f, 10f, 14.1f);
        Wall("Secret Ridge 14", -8.4f, 142.9f, 1f, 10f, 14.6f);
        Wall("Secret Ridge 15", -8.4f, 148.95f, 1f, 2.1f, 14.6f);

        // ================= Gameplay
        PlayerStart(0f, -4f, 0f);
        Shrine(SprintShrinePrefab, -2f, 1f, 0f, 180f);
        Sign("HOLD SHIFT\nTO SPRINT", 4f, -1.5f, 0f, 0f, Color.white);
        CheckpointAt(20f, 33f, 5.5f, 8f, 8f);        // easy, part 1 (E8 Lookout)
        CheckpointAt(8f, 60f, 4.8f, 8f, 8f);         // hard, part 1 (top of H6 Cliff)
        CheckpointAt(11f, 80f, 6f, 14f, 12f);        // Midway (both routes)
        CheckpointAt(37f, 131f, 9.5f, 8f, 8f);       // easy, part 2 (EE5 Crest)
        CheckpointAt(5f, 140f, 10.8f, 6f, 6f);       // hard, part 2 (top of HH6 Tower)
        PortalGate(-2f, 165f, 12f, 0f, "Ice_2");

        // Route signs (readable by a player looking north)
        Sign("EASY\n(LONG) -->", 4.5f, 3f, 0f, 0f, SafeColor);
        Sign("HARD\n(QUICK)", -3.3f, 5.5f, 0f, 0f, FastColor);
        Sign("HARD\n(QUICK)", 5f, 82f, 6f, 0f, FastColor);
        Sign("EASY\n(LONG) -->", 15f, 82f, 6f, 0f, SafeColor);

        // ================= Decoration (clear of the walls, jumps and the secret slot)
        Tree("tree-snow", -2.5f, -5.5f, 0f, 3f, 0f);
        Tree("tree-pine-snow", 5.5f, -5.5f, 0f, 3f, 270f);
        Tree("tree-pine-snow", 35.5f, -2f, 2.5f, 2.6f, 0f);
        Prop("rocks", 22.5f, 35.5f, 5.5f, 1.3f, 90f);
        Tree("tree-pine-snow", 17.5f, 35.5f, 5.5f, 2.6f, 0f);
        Prop("stones", 34.5f, 75.5f, 5f, 1.3f, 0f);
        Tree("tree-pine-snow", 5.5f, 76.5f, 6f, 2.8f, 90f);
        Tree("tree-snow", 16.5f, 76.5f, 6f, 2.6f, 0f);
        Prop("rocks", 39.5f, 133.5f, 9.5f, 1.3f, 180f);
        Tree("tree-pine-snow", 27.5f, 156.5f, 11f, 2.6f, 0f);
        Tree("tree-snow", -12f, 166f, 12f, 3f, 0f);
        Tree("tree-pine-snow", 8f, 166f, 12f, 3f, 270f);

        return EndScene("Ice_1");
    }

    // ======================================================================================
    // Ice_2 - Glacier Pass: ice chute, ice runs, crevasses, thin ice, terrace climb, serac climb.
    // Easy (long and twisty, west), hard (short and risky, middle) and a hidden straight secret route (east).
    // ======================================================================================
    static string BuildIce2()
    {
        BeginScene("Level_Ice_2_GlacierPass", "AllSkyFree/Cold Sunset/Cold Sunset.mat", new Color(0.82f, 0.8f, 0.86f));

        // Three ways to the goal (14 m up, about 190 m north of the spawn). The spawn starts high (4 m).
        //   EASY   (blue signs)  long and twisty, out to the west: a walled ice chute down, switchbacks,
        //                        ramps, two long walled ice runs with slaloms, bridges.
        //   HARD   (red signs)   shorter, up the middle: crevasse pillars, thin ice, a drop, a terrace climb,
        //                        more thin ice, a long drop-jump and a serac tower climb.
        //   SECRET (no signs)    the fastest: dead straight up the east side, hidden behind a snow ridge.
        //                        The entrance is the gap at the back of the spawn's right wall: step off
        //                        the back-right corner.
        // Both main routes meet at the Midway checkpoint. Every route needs Sprint (6 m+ gaps).
        // Walls stick 0.1 m past the platform edges and never overlap each other (overlaps flicker).

        // ================= SPAWN (Sprint Shrine), 4 m up. Exits: EASY west (ice chute), HARD north, SECRET east.
        Mesa("Start", 0f, 0f, 14f, 14f, 4f, G.Shared);
        Wall("Start Backstop", 0f, -7.4f, 15f, 1f, 7f);
        Wall("Start Wall R", 7.4f, 1.6f, 1f, 11f, 6.5f);                     // stops 3 m short at the back: secret exit
        Wall("Start Wall L", -7.4f, 4.55f, 1f, 5.1f, 6.5f);                  // the chute entrance is south of it

        // ================= EASY, part 1: west down the ice chute, north, west, north up the ice run, east.
        Ramp("A1 Ice Chute", -7f, -2f, 4f, -19f, -2f, 1f, 4f, true, true, G.Easy);   // slide down 3 m
        Mesa("A2 Chute Foot", -23f, -2f, 8f, 8f, 1f, G.Easy);
        IcePatch("A2 Ice", -23f, -2f, 8f, 8f, 1f, G.Easy);
        Wall("A2 Backstop", -27.4f, -2f, 1f, 8.2f, 4f);                     // slide into it, turn north
        Wall("A2 Wall S", -23f, -6.4f, 7.8f, 1f, 3.5f);
        Mesa("A3 Step", -23f, 11f, 6f, 6f, 1.5f, G.Easy);                     // gap 6, up 0.5 (sprint)
        Mesa("A4 Step", -23f, 22f, 6f, 6f, 2.5f, G.Easy);                     // gap 5, up 1
        Wall("A4 Wall W", -26.4f, 21.9f, 1f, 6f, 5f);
        Ramp("A5 Ramp Up", -23f, 25f, 2.5f, -23f, 37f, 5.5f, 4f, false, true, G.Easy);  // up 3 heading north
        Mesa("A6 Lookout", -23f, 41f, 8f, 8f, 5.5f, G.Easy);                  // Checkpoint (easy)
        Wall("A6 Backstop", -23f, 45.4f, 9f, 1f, 8.5f);                      // forces the turn west
        Wall("A6 Wall E", -18.6f, 40.9f, 1f, 8f, 8f);
        Mesa("A7 Hop", -35f, 41f, 6f, 6f, 5f, G.Easy);                        // gap 5, down 0.5
        Mesa("A8 Ice Run", -35f, 61f, 6f, 28f, 5f, G.Easy);                   // gap 3
        IcePatch("A8 Ice", -35f, 58f, 6f, 22f, 5f, G.Easy);                   // 22 m of ice, then 6 m of snow
        Wall("A8 Wall W", -38.4f, 60.9f, 1f, 28f, 7.5f);
        Wall("A8 Wall E", -31.6f, 58.4f, 1f, 23f, 7.5f);                     // stops 5 m short: the exit east
        Wall("A8 Backstop", -35f, 75.4f, 7.8f, 1f, 8f);
        Wall("A8 Block 1", -36.45f, 55f, 2.9f, 1f, 7f);
        Wall("A8 Block 2", -33.55f, 61f, 2.9f, 1f, 7f);
        Wall("A8 Block 3", -36.45f, 66f, 2.9f, 1f, 7f);
        Mesa("A9 Shelf", -24f, 72f, 6f, 6f, 5.5f, G.Easy);                    // gap 5, up 0.5
        Wall("A9 Wall E", -20.6f, 71.9f, 1f, 6f, 8f);
        Ramp("A10 Ramp Up", -24f, 75f, 5.5f, -24f, 84f, 7.8f, 4f, false, true, G.Easy); // up 2.3 onto Midway

        // ================= HARD, part 1: crevasse pillars, thin ice, a drop, then a terrace climb to Midway.
        Pillar("B1 Pillar", 0f, 14.5f, 3f, 4f, G.Hard);                      // gap 6 (sprint)
        Pillar("B2 Pillar", -4f, 23.5f, 3f, 4.5f, G.Hard);                   // ~6.1 diagonal, up 0.5 (sprint)
        ThinIce("B3 Thin Ice", 1f, 32f, 3f, 3f, 4.5f, true, G.Hard);         // ~5.9 diagonal
        ThinIce("B4 Thin Ice", -3f, 40f, 3f, 3f, 4.5f, true, G.Hard);        // ~5.1 diagonal
        Mesa("B5 Ledge", -6f, 50f, 4f, 4f, 3f, G.Hard);                      // gap 6.5, DOWN 1.5: Checkpoint (hard)
        Mesa("B6 Terrace", -9f, 57f, 4f, 4f, 4.2f, G.Hard);                  // the terrace climb: gap 3, up 1.2 each
        Mesa("B7 Terrace", -12f, 64f, 4f, 4f, 5.4f, G.Hard);
        Mesa("B8 Terrace", -15f, 71f, 4f, 4f, 6.6f, G.Hard);
        Mesa("B9 Terrace", -17.5f, 78.5f, 4f, 4f, 7.8f, G.Hard);             // up 1.2, then gap 3.5 onto Midway

        // ================= MIDWAY: both routes meet here. Checkpoint.
        Mesa("Midway", -20f, 90f, 14f, 12f, 7.8f, G.Shared);

        // ================= EASY, part 2: west, north up the second ice run, east, north, east, north.
        Ramp("D1 Ramp Up", -27f, 92f, 7.8f, -37f, 92f, 9.8f, 3f, false, true, G.Easy);  // up 2 heading west
        Mesa("D2 Corner", -41f, 92f, 8f, 8f, 9.8f, G.Easy);
        Wall("D2 Backstop", -45.4f, 92f, 1f, 8.2f, 13f);                     // forces the turn north
        Wall("D2 Wall S", -41f, 87.6f, 7.8f, 1f, 12.5f);
        Mesa("D3 Step", -41f, 104f, 6f, 6f, 9.3f, G.Easy);                    // gap 5, down 0.5
        Mesa("D4 Ice Run", -41f, 125f, 6f, 30f, 9.3f, G.Easy);                // gap 3
        IcePatch("D4 Ice", -41f, 121f, 6f, 22f, 9.3f, G.Easy);                // 22 m of ice, then 8 m of snow
        Wall("D4 Wall W", -44.4f, 124.9f, 1f, 30f, 12f);
        Wall("D4 Wall E", -37.6f, 121.4f, 1f, 23f, 12f);                     // stops 7 m short: the exit east
        Wall("D4 Backstop", -41f, 140.4f, 7.8f, 1f, 12.5f);
        Wall("D4 Block 1", -42.45f, 117f, 2.9f, 1f, 11.3f);
        Wall("D4 Block 2", -39.55f, 123f, 2.9f, 1f, 11.3f);
        Wall("D4 Block 3", -42.45f, 129f, 2.9f, 1f, 11.3f);
        Mesa("D5 Hop", -30f, 137f, 6f, 6f, 9.8f, G.Easy);                     // gap 5, up 0.5
        Ramp("D6 Ramp Up", -30f, 140f, 9.8f, -30f, 152f, 12.8f, 4f, false, true, G.Easy); // up 3 heading north
        Mesa("D7 Crest", -30f, 156f, 8f, 8f, 12.8f, G.Easy);                  // Checkpoint (easy)
        Wall("D7 Backstop", -30f, 160.4f, 9f, 1f, 15.8f);                    // forces the turn east
        Wall("D7 Wall W", -34.4f, 155.9f, 1f, 8f, 15.3f);
        Mesa("D8 Hop", -17f, 156f, 6f, 6f, 13.3f, G.Easy);                    // gap 6, up 0.5 (sprint)
        Mesa("D9 Hop", -15f, 168f, 6f, 6f, 13.6f, G.Easy);                    // gap 6, up 0.3 (sprint)
        Wall("D9 Wall W", -18.4f, 168f, 1f, 6.2f, 16f);
        Ramp("D10 Ramp Up", -15f, 171f, 13.6f, -15f, 182f, 14f, 3f, false, true, G.Easy); // onto the goal

        // ================= HARD, part 2: pillars, thin ice, a long drop-jump, a serac tower climb.
        Pillar("C1 Pillar", -9f, 102.5f, 3f, 8.3f, G.Hard);                  // ~5.6 off Midway's corner, up 0.5
        Pillar("C2 Pillar", -4f, 110.5f, 3f, 8.8f, G.Hard);                  // ~5.4 diagonal, up 0.5
        ThinIce("C3 Thin Ice", -7f, 119f, 3f, 3f, 8.8f, true, G.Hard);       // gap 5.5
        ThinIce("C4 Thin Ice", -2f, 127f, 3f, 3f, 8.8f, true, G.Hard);       // ~5.4 diagonal
        Mesa("C5 Drop", 0f, 138f, 4f, 4f, 7.3f, G.Hard);                     // gap 7.5, DOWN 1.5 (sprint)
        Mesa("C6 Hop", 3f, 148f, 4f, 4f, 7.8f, G.Hard);                      // gap 6, up 0.5 (sprint)
        Mesa("C7 Serac", -1f, 160f, 6f, 6f, 12.6f, G.Hard);                  // climb it: Checkpoint (hard)
        Ledge("C7 Climb1", 0.5f, 155.5f, 3f, 3f, 9f, G.Hard);                // gap 4, up 1.2
        Ledge("C7 Climb2", -2.5f, 155.5f, 3f, 3f, 10.2f, G.Hard);            // right next to it, up 1.2
        Ledge("C7 Climb3", -5.5f, 159f, 3f, 3f, 11.4f, G.Hard);              // round the corner, up 1.2, then up 1.2 onto the top
        Pillar("C8 Pillar", -1f, 167f, 3f, 13.1f, G.Hard);                   // gap 2.5, up 0.5
        Pillar("C9 Pillar", 2f, 176f, 3f, 13.6f, G.Hard);                    // gap 6, up 0.5 (sprint), then gap 4.5 onto the goal

        // ================= GOAL plateau (14 m up), walled on the north and west
        Mesa("GoalPlateau", -1f, 190f, 34f, 16f, 14f, G.Shared);
        Wall("Goal Wall N", -1.3f, 198.4f, 35.4f, 1f, 17.5f);
        Wall("Goal Wall W", -18.4f, 189.9f, 1f, 16f, 17.5f);

        // ================= SECRET: step off the spawn's back-right corner, then dead straight north up the
        // east side. Every gap 6 m (sprint). A snow ridge west of the ledges hides them from the other routes.
        Mesa("Secret01", 13f, -5f, 4f, 4f, 2f, G.Hard);
        Mesa("Secret02", 13f, 5f, 4f, 4f, 2.63f, G.Hard);
        Mesa("Secret03", 13f, 15f, 4f, 4f, 3.26f, G.Hard);
        Mesa("Secret04", 13f, 25f, 4f, 4f, 3.89f, G.Hard);
        Mesa("Secret05", 13f, 35f, 4f, 4f, 4.53f, G.Hard);
        Mesa("Secret06", 13f, 45f, 4f, 4f, 5.16f, G.Hard);
        Mesa("Secret07", 13f, 55f, 4f, 4f, 5.79f, G.Hard);
        Mesa("Secret08", 13f, 65f, 4f, 4f, 6.42f, G.Hard);
        Mesa("Secret09", 13f, 75f, 4f, 4f, 7.05f, G.Hard);
        Mesa("Secret10", 13f, 85f, 4f, 4f, 7.68f, G.Hard);
        Mesa("Secret11", 13f, 95f, 4f, 4f, 8.32f, G.Hard);
        Mesa("Secret12", 13f, 105f, 4f, 4f, 8.95f, G.Hard);
        Mesa("Secret13", 13f, 115f, 4f, 4f, 9.58f, G.Hard);
        Mesa("Secret14", 13f, 125f, 4f, 4f, 10.21f, G.Hard);
        Mesa("Secret15", 13f, 135f, 4f, 4f, 10.84f, G.Hard);
        Mesa("Secret16", 13f, 145f, 4f, 4f, 11.47f, G.Hard);
        Mesa("Secret17", 13f, 155f, 4f, 4f, 12.11f, G.Hard);
        Mesa("Secret18", 13f, 165f, 4f, 4f, 12.74f, G.Hard);
        Mesa("Secret19", 13f, 175f, 4f, 4f, 13.37f, G.Hard);
        Wall("Secret Ridge 01", 8.4f, 8f, 1f, 10f, 6.6f);
        Wall("Secret Ridge 02", 8.4f, 18f, 1f, 10f, 7.3f);
        Wall("Secret Ridge 03", 8.4f, 28f, 1f, 10f, 7.9f);
        Wall("Secret Ridge 04", 8.4f, 38f, 1f, 10f, 8.5f);
        Wall("Secret Ridge 05", 8.4f, 48f, 1f, 10f, 9.2f);
        Wall("Secret Ridge 06", 8.4f, 58f, 1f, 10f, 9.8f);
        Wall("Secret Ridge 07", 8.4f, 68f, 1f, 10f, 10.4f);
        Wall("Secret Ridge 08", 8.4f, 78f, 1f, 10f, 11.1f);
        Wall("Secret Ridge 09", 8.4f, 88f, 1f, 10f, 11.7f);
        Wall("Secret Ridge 10", 8.4f, 98f, 1f, 10f, 12.3f);
        Wall("Secret Ridge 11", 8.4f, 108f, 1f, 10f, 13f);
        Wall("Secret Ridge 12", 8.4f, 118f, 1f, 10f, 13.6f);
        Wall("Secret Ridge 13", 8.4f, 128f, 1f, 10f, 14.2f);
        Wall("Secret Ridge 14", 8.4f, 138f, 1f, 10f, 14.8f);
        Wall("Secret Ridge 15", 8.4f, 148f, 1f, 10f, 15.5f);
        Wall("Secret Ridge 16", 8.4f, 158f, 1f, 10f, 16.1f);
        Wall("Secret Ridge 17", 8.4f, 168f, 1f, 10f, 16.7f);
        Wall("Secret Ridge 18", 8.4f, 174.5f, 1f, 3f, 16.9f);

        // ================= Gameplay
        PlayerStart(0f, -4f, 4f);
        Shrine(SprintShrinePrefab, 3.5f, 3.5f, 4f, 180f);
        Sign("HOLD SHIFT\nTO SPRINT", 4.5f, -1f, 4f, 0f, Color.white);
        CheckpointAt(-23f, 41f, 5.5f, 8f, 8f);       // easy, part 1 (A6 Lookout)
        CheckpointAt(-6f, 50f, 3f, 4f, 4f);          // hard, part 1 (B5 Ledge)
        CheckpointAt(-20f, 90f, 7.8f, 14f, 12f);     // Midway (both routes)
        CheckpointAt(-30f, 156f, 12.8f, 8f, 8f);     // easy, part 2 (D7 Crest)
        CheckpointAt(-1f, 160f, 12.6f, 6f, 6f);      // hard, part 2 (top of C7 Serac)
        PortalGate(-1f, 194f, 14f, 0f, "Ice_3");

        // Route signs (readable by a player looking north)
        Sign("<-- EASY\n(LONG)", -4.5f, 4f, 4f, 0f, SafeColor);
        Sign("HARD\n(QUICK)", -2.5f, 5.5f, 4f, 0f, FastColor);
        Sign("HARD\n(QUICK)", -15.5f, 93f, 7.8f, 0f, FastColor);
        Sign("<-- EASY\n(LONG)", -24.5f, 88f, 7.8f, 0f, SafeColor);

        // ================= Decoration (clear of the walls, jumps and the secret exit)
        Tree("tree-snow", -5f, -5.5f, 4f, 3f, 0f);
        Tree("tree-pine-snow", -25f, 0.5f, 1f, 2.6f, 0f);
        Prop("rocks", -25.5f, 43.5f, 5.5f, 1.3f, 90f);
        Tree("tree-pine-snow", -20.5f, 43.5f, 5.5f, 2.6f, 0f);
        Tree("tree-pine-snow", -25.5f, 94.5f, 7.8f, 2.8f, 90f);
        Tree("tree-snow", -14.5f, 85.5f, 7.8f, 2.6f, 0f);
        Prop("stones", -43f, 94.5f, 9.8f, 1.3f, 0f);
        Tree("tree-pine-snow", -32.5f, 158.5f, 12.8f, 2.6f, 0f);
        Tree("tree-snow", -14f, 196f, 14f, 3f, 0f);
        Tree("tree-pine-snow", 12f, 196f, 14f, 3f, 270f);

        return EndScene("Ice_2");
    }

    // ======================================================================================
    // Ice_3 - Frozen Citadel: rampart walks, icy staircases, spiral climb up the spire, leap of faith, keep climb.
    // Easy (long and twisty, east), hard (short and risky, middle) and a hidden straight secret route (west).
    // ======================================================================================
    static string BuildIce3()
    {
        BeginScene("Level_Ice_3_FrozenCitadel", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.72f, 0.78f, 0.9f));

        // Three ways up to the citadel (18 m up, about 195 m north of the spawn). The hardest Ice level.
        //   EASY   (blue signs)  long and twisty, out to the east: rampart walkways, two icy staircases,
        //                        switchbacks and ramps that wind up to the citadel.
        //   HARD   (red signs)   shorter, up the middle: pillars and thin-ice plates with 7 m gaps, a big
        //                        drop, a bastion climb, a spiral climb round the spire, a leap of faith off
        //                        the spire, then a climb up the keep.
        //   SECRET (no signs)    the fastest: dead straight up the west side, hidden behind a snow ridge.
        //                        The entrance is behind the spawn: the back wall stops short on the left,
        //                        drop off that back-left corner.
        // Both main routes meet at the Midway checkpoint. Every route needs Sprint (6 m+ gaps).
        // Walls stick 0.1 m past the platform edges and never overlap each other (overlaps flicker).

        // ================= SPAWN (Sprint Shrine). Exits: EASY east, HARD north, SECRET off the back-left corner.
        Mesa("Start", 0f, 0f, 14f, 14f, 0f, G.Shared);
        Wall("Start Backstop", 1.75f, -7.4f, 11.5f, 1f, 3f);                 // stops 3 m short on the left: secret exit
        Wall("Start Wall L", -7.4f, 0.1f, 1f, 14f, 2.5f);

        // ================= EASY, part 1: rampart walk east, icy staircase north, ramp east, rampart north, west.
        Bridge("A1 Rampart", 7f, 0f, 17f, 0f, 0f, 3f, G.Easy);
        Mesa("A2 Tower", 21f, 0f, 8f, 8f, 0f, G.Easy);
        Wall("A2 Backstop", 25.4f, 0f, 1f, 8.2f, 3f);                       // forces the turn north
        Wall("A2 Wall S", 20.9f, -4.4f, 8f, 1f, 2.5f);
        IceMesa("A3 Icy Stair", 21f, 10f, 6f, 4f, 0.5f, G.Easy);             // icy staircase: gap 4, up 0.5 each
        IceMesa("A4 Icy Stair", 21f, 18f, 6f, 4f, 1f, G.Easy);
        IceMesa("A5 Icy Stair", 21f, 26f, 6f, 4f, 1.5f, G.Easy);
        Mesa("A6 Landing", 21f, 36f, 8f, 8f, 2f, G.Easy);                    // gap 4: Checkpoint (easy)
        Wall("A6 Backstop", 21f, 40.4f, 9f, 1f, 5f);                        // forces the turn east
        Wall("A6 Wall W", 16.6f, 35.9f, 1f, 8f, 4.5f);
        Ramp("A7 Ramp Up", 25f, 36f, 2f, 35f, 36f, 4.5f, 4f, false, true, G.Easy);     // up 2.5 heading east
        Mesa("A8 Tower", 39f, 36f, 8f, 8f, 4.5f, G.Easy);
        Wall("A8 Backstop", 43.4f, 36f, 1f, 8.2f, 7.5f);                    // forces the turn north
        Bridge("A9 Rampart", 39f, 40f, 39f, 56f, 4.5f, 3f, G.Easy);
        Mesa("A10 Tower", 39f, 60f, 8f, 8f, 4.5f, G.Easy);
        Wall("A10 Backstop", 39f, 64.4f, 9f, 1f, 7.5f);                     // forces the turn west
        Wall("A10 Wall E", 43.4f, 59.9f, 1f, 8f, 7f);
        Mesa("A11 Hop", 26f, 60f, 6f, 6f, 5f, G.Easy);                       // gap 6, up 0.5 (sprint)
        Mesa("A12 Hop", 26f, 71f, 6f, 6f, 4.5f, G.Easy);                     // gap 5, down 0.5
        Ramp("A13 Ramp Up", 26f, 74f, 4.5f, 26f, 84f, 5f, 4f, false, true, G.Easy);
        Mesa("A14 Gate", 26f, 88f, 6f, 8f, 5f, G.Easy);
        Wall("A14 Backstop", 26f, 92.4f, 7f, 1f, 8f);                       // forces the turn west
        Wall("A14 Wall E", 29.4f, 88f, 1f, 7.8f, 7.5f);                     // then gap 6 (sprint) onto Midway

        // ================= HARD, part 1: 7 m pillar jumps, thin-ice plates, a big drop, a bastion climb.
        Pillar("B1 Pillar", 1f, 15.5f, 3f, 0f, G.Hard);                     // gap 7 (sprint)
        Pillar("B2 Pillar", 5f, 25f, 3f, 0.5f, G.Hard);                     // ~6.6 diagonal, up 0.5 (sprint)
        ThinIce("B3 Thin Ice", 0f, 34.5f, 3f, 3f, 0.5f, true, G.Hard);      // ~6.8 diagonal (sprint)
        ThinIce("B4 Thin Ice", 4f, 43f, 3f, 3f, 0.5f, true, G.Hard);        // ~5.6 diagonal
        Mesa("B5 Drop", 0f, 55f, 4f, 4f, -1f, G.Hard);                      // gap 8.5, DOWN 1.5 (sprint)
        Mesa("B6 Bastion", 2f, 68f, 8f, 8f, 3.8f, G.Hard);                  // climb it: Checkpoint (hard)
        Ledge("B6 Climb1", -0.5f, 61.5f, 3f, 3f, 0.2f, G.Hard);             // gap 3, up 1.2
        Ledge("B6 Climb2", 3f, 61.5f, 3f, 3f, 1.4f, G.Hard);                // gap 0.5, up 1.2
        Ledge("B6 Climb3", 7.5f, 65f, 3f, 3f, 2.6f, G.Hard);                // round the corner, up 1.2, then up 1.2 onto the top
        Pillar("B7 Pillar", 4f, 80.5f, 3f, 4.3f, G.Hard);                   // gap 7, up 0.5 (sprint), then gap 4 onto Midway

        // ================= MIDWAY: the gatehouse court. Both routes meet here. Checkpoint.
        Mesa("Midway", 10f, 92f, 14f, 12f, 5f, G.Shared);

        // ================= EASY, part 2: rampart east, icy staircase north, west, ramps up to the citadel.
        Mesa("D1 Step", 20f, 104f, 6f, 6f, 5.5f, G.Easy);                   // ~3 hop off Midway's corner, up 0.5
        Bridge("D2 Rampart", 23f, 104f, 33f, 104f, 5.5f, 3f, G.Easy);
        Mesa("D3 Tower", 37f, 104f, 8f, 8f, 5.5f, G.Easy);
        Wall("D3 Backstop", 41.4f, 104f, 1f, 8.2f, 8.5f);                   // forces the turn north
        Wall("D3 Wall S", 36.9f, 99.6f, 8f, 1f, 8f);
        IceMesa("D4 Icy Stair", 37f, 114f, 6f, 4f, 6f, G.Easy);             // icy staircase: gap 4, up 0.5 each
        IceMesa("D5 Icy Stair", 37f, 122f, 6f, 4f, 6.5f, G.Easy);
        IceMesa("D6 Icy Stair", 37f, 130f, 6f, 4f, 7f, G.Easy);
        Mesa("D7 Landing", 37f, 140f, 8f, 8f, 7.5f, G.Easy);                // gap 4
        Wall("D7 Backstop", 37f, 144.4f, 9f, 1f, 10.5f);                    // forces the turn west
        Wall("D7 Wall E", 41.4f, 139.9f, 1f, 8f, 10f);
        Mesa("D8 Hop", 24f, 140f, 6f, 6f, 8f, G.Easy);                       // gap 6, up 0.5 (sprint)
        Ramp("D9 Ramp Up", 24f, 143f, 8f, 24f, 155f, 11f, 4f, false, true, G.Easy);    // up 3 heading north
        Mesa("D10 Bastion", 24f, 159f, 8f, 8f, 11f, G.Easy);                // Checkpoint (easy)
        Wall("D10 Backstop", 24f, 163.4f, 9f, 1f, 14f);                     // forces the turn west
        Wall("D10 Wall E", 28.4f, 158.9f, 1f, 8f, 13.5f);
        Ramp("D11 Ramp Up", 20f, 160f, 11f, 15f, 160f, 12.2f, 3f, false, true, G.Easy);
        Mesa("D12 Landing", 11f, 160f, 8f, 8f, 12.2f, G.Easy);
        Wall("D12 Wall W", 6.6f, 159.9f, 1f, 8f, 15.2f);
        Ramp("D13 Ramp Up", 11f, 164f, 12.2f, 11f, 179.5f, 16.8f, 3f, false, true, G.Easy); // up 4.6 heading north
        Mesa("D14 Steps", 11f, 183.5f, 6f, 8f, 16.8f, G.Easy);              // then gap 0.5, up 1.2 onto the citadel

        // ================= HARD, part 2: the spire spiral, a leap of faith, the keep climb.
        Pillar("C1 Pillar", 8f, 106.5f, 3f, 5.5f, G.Hard);                  // gap 7, up 0.5 (sprint)
        ThinIce("C2 Thin Ice", 3f, 114f, 3f, 3f, 5.5f, true, G.Hard);       // ~4.9 diagonal
        Mesa("C3 Spire", 4f, 127f, 8f, 8f, 14.5f, G.Hard);                  // spiral climb round it, anticlockwise
        Ledge("C3 Spiral1", 1.5f, 121.5f, 3f, 3f, 6.7f, G.Hard);            // gap 4.5, up 1.2
        Ledge("C3 Spiral2", 5f, 121.5f, 3f, 3f, 7.9f, G.Hard);
        Ledge("C3 Spiral3", 9.5f, 123.5f, 3f, 3f, 9.1f, G.Hard);            // east face
        Ledge("C3 Spiral4", 9.5f, 127f, 3f, 3f, 10.3f, G.Hard);
        Ledge("C3 Spiral5", 9.5f, 130.5f, 3f, 3f, 11.5f, G.Hard);
        Ledge("C3 Spiral6", 6f, 132.5f, 3f, 3f, 12.7f, G.Hard);             // north face
        Ledge("C3 Spiral7", 2.5f, 132.5f, 3f, 3f, 13.9f, G.Hard);           // then up 0.6 onto the spire top: Checkpoint (hard)
        Mesa("C4 Leap", -3f, 140f, 4f, 4f, 10f, G.Hard);                    // LEAP OF FAITH off the spire's west side: ~7, down 4.5
        Pillar("C5 Pillar", 2f, 149.5f, 3f, 10.5f, G.Hard);                 // ~6.2 diagonal, up 0.5 (sprint)
        ThinIce("C6 Thin Ice", -2f, 158f, 3f, 3f, 10.5f, true, G.Hard);     // ~5.6 diagonal
        Mesa("C7 Keep", 0f, 172f, 8f, 8f, 16.5f, G.Hard);                   // climb the keep
        Ledge("C7 Climb1", -2.5f, 166.5f, 3f, 3f, 11.7f, G.Hard);           // gap 5.5, up 1.2
        Ledge("C7 Climb2", 1f, 166.5f, 3f, 3f, 12.9f, G.Hard);
        Ledge("C7 Climb3", 5.5f, 169.5f, 3f, 3f, 14.1f, G.Hard);            // east face
        Ledge("C7 Climb4", 5.5f, 173f, 3f, 3f, 15.3f, G.Hard);              // then up 1.2 onto the keep
        Pillar("C8 Pillar", 0f, 180.5f, 3f, 17f, G.Hard);                   // gap 3, up 0.5, then gap 6 up 1 onto the citadel

        // ================= CITADEL top (goal, 18 m up), walled on the north and west
        Mesa("Citadel", 0f, 196f, 32f, 16f, 18f, G.Shared);
        Wall("Citadel Wall N", -0.3f, 204.4f, 33.4f, 1f, 21.5f);
        Wall("Citadel Wall W", -16.4f, 195.9f, 1f, 16f, 21.5f);

        // ================= SECRET: drop off the spawn's back-left corner, then dead straight north up the
        // west side. Every gap 6 m (sprint). A snow ridge east of the ledges hides them from the other routes.
        Mesa("Secret01", -12f, -10f, 4f, 4f, -1.5f, G.Hard);
        Mesa("Secret02", -12f, 0f, 4f, 4f, -0.53f, G.Hard);
        Mesa("Secret03", -12f, 10f, 4f, 4f, 0.45f, G.Hard);
        Mesa("Secret04", -12f, 20f, 4f, 4f, 1.42f, G.Hard);
        Mesa("Secret05", -12f, 30f, 4f, 4f, 2.4f, G.Hard);
        Mesa("Secret06", -12f, 40f, 4f, 4f, 3.38f, G.Hard);
        Mesa("Secret07", -12f, 50f, 4f, 4f, 4.35f, G.Hard);
        Mesa("Secret08", -12f, 60f, 4f, 4f, 5.33f, G.Hard);
        Mesa("Secret09", -12f, 70f, 4f, 4f, 6.3f, G.Hard);
        Mesa("Secret10", -12f, 80f, 4f, 4f, 7.28f, G.Hard);
        Mesa("Secret11", -12f, 90f, 4f, 4f, 8.25f, G.Hard);
        Mesa("Secret12", -12f, 100f, 4f, 4f, 9.22f, G.Hard);
        Mesa("Secret13", -12f, 110f, 4f, 4f, 10.2f, G.Hard);
        Mesa("Secret14", -12f, 120f, 4f, 4f, 11.17f, G.Hard);
        Mesa("Secret15", -12f, 130f, 4f, 4f, 12.15f, G.Hard);
        Mesa("Secret16", -12f, 140f, 4f, 4f, 13.12f, G.Hard);
        Mesa("Secret17", -12f, 150f, 4f, 4f, 14.1f, G.Hard);
        Mesa("Secret18", -12f, 160f, 4f, 4f, 15.07f, G.Hard);
        Mesa("Secret19", -12f, 170f, 4f, 4f, 16.05f, G.Hard);
        Mesa("Secret20", -12f, 180f, 4f, 4f, 17.02f, G.Hard);
        Wall("Secret Ridge 01", -8.4f, 12.1f, 1f, 10f, 4.6f);
        Wall("Secret Ridge 02", -8.4f, 22.1f, 1f, 10f, 5.6f);
        Wall("Secret Ridge 03", -8.4f, 32.1f, 1f, 10f, 6.6f);
        Wall("Secret Ridge 04", -8.4f, 42.1f, 1f, 10f, 7.6f);
        Wall("Secret Ridge 05", -8.4f, 52.1f, 1f, 10f, 8.5f);
        Wall("Secret Ridge 06", -8.4f, 62.1f, 1f, 10f, 9.5f);
        Wall("Secret Ridge 07", -8.4f, 72.1f, 1f, 10f, 10.5f);
        Wall("Secret Ridge 08", -8.4f, 82.1f, 1f, 10f, 11.5f);
        Wall("Secret Ridge 09", -8.4f, 92.1f, 1f, 10f, 12.4f);
        Wall("Secret Ridge 10", -8.4f, 102.1f, 1f, 10f, 13.4f);
        Wall("Secret Ridge 11", -8.4f, 112.1f, 1f, 10f, 14.4f);
        Wall("Secret Ridge 12", -8.4f, 122.1f, 1f, 10f, 15.4f);
        Wall("Secret Ridge 13", -8.4f, 132.1f, 1f, 10f, 16.3f);
        Wall("Secret Ridge 14", -8.4f, 142.1f, 1f, 10f, 17.3f);
        Wall("Secret Ridge 15", -8.4f, 152.1f, 1f, 10f, 18.3f);
        Wall("Secret Ridge 16", -8.4f, 162.1f, 1f, 10f, 19.3f);
        Wall("Secret Ridge 17", -8.4f, 172.1f, 1f, 10f, 20.2f);
        Wall("Secret Ridge 18", -8.4f, 179.55f, 1f, 4.9f, 20.5f);

        // ================= Gameplay
        PlayerStart(0f, -4f, 0f);
        Shrine(SprintShrinePrefab, 3.5f, 3.5f, 0f, 180f);
        Sign("HOLD SHIFT\nTO SPRINT", 4.5f, -1f, 0f, 0f, Color.white);
        CheckpointAt(21f, 36f, 2f, 8f, 8f);          // easy, part 1 (A6 Landing)
        CheckpointAt(2f, 68f, 3.8f, 8f, 8f);         // hard, part 1 (top of B6 Bastion)
        CheckpointAt(10f, 92f, 5f, 14f, 12f);        // Midway (both routes)
        CheckpointAt(24f, 159f, 11f, 8f, 8f);        // easy, part 2 (D10 Bastion)
        CheckpointAt(4f, 127f, 14.5f, 8f, 8f);       // hard, part 2 (top of C3 Spire)
        PortalGate(0f, 200f, 18f, 0f, "Forest_1");
        DoubleJumpSpot(4f, 199f, 18f);

        // Route signs (readable by a player looking north)
        Sign("EASY\n(LONG) -->", 4.5f, 5.5f, 0f, 0f, SafeColor);
        Sign("HARD\n(QUICK)", -2.5f, 5.5f, 0f, 0f, FastColor);
        Sign("HARD\n(QUICK)", 5.5f, 95f, 5f, 0f, FastColor);
        Sign("EASY\n(LONG) -->", 14.5f, 95f, 5f, 0f, SafeColor);
        Sign("LEAP OF\nFAITH <--", 1.5f, 129.5f, 14.5f, 0f, FastColor);

        // ================= Decoration (clear of the walls, jumps and the secret exit)
        Tree("tree-snow", 5.5f, -5.5f, 0f, 3f, 0f);
        Tree("tree-pine-snow", 23.5f, -2f, 0f, 2.6f, 0f);
        Prop("rocks", 23.5f, 38.5f, 2f, 1.3f, 90f);
        Tree("tree-pine-snow", 41f, 34f, 4.5f, 2.6f, 0f);
        Tree("tree-snow", 41f, 62f, 4.5f, 2.6f, 0f);
        Tree("tree-pine-snow", 14.5f, 88f, 5f, 2.8f, 90f);
        Prop("stones", 39.5f, 106.5f, 5.5f, 1.3f, 0f);
        Tree("tree-pine-snow", 26.5f, 161.5f, 11f, 2.6f, 0f);
        Tree("tree-snow", -12f, 202f, 18f, 3f, 0f);
        Tree("tree-pine-snow", 12f, 202f, 18f, 3f, 270f);

        return EndScene("Ice_3");
    }
}
#endif
