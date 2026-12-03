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
//   EASY   (blue signs)  long and twisty: walled switchbacks, ramps, ice runs. Smaller jumps.
//   HARD   (red signs)   shorter: pillars, thin ice, drops and tower/ledge climbs. Bigger jumps.
//   SECRET (no signs)    the fastest and straightest, hidden behind snow ridges, with a hidden entrance.
// Each level has its own shape so they don't play the same:
//   Ice_1  a long climb north. Easy loops up the east side, hard zig-zags up the middle, the secret is a
//          straight line of ledges up the west side (slot behind the spawn's left wall).
//   Ice_2  a DESCENT. You start on a 20 m glacier peak and go down to a goal by the lake to the east. Easy
//          goes round the south in a U, hard arcs round the north, the secret plunges straight down a
//          canyon in between (slot in the peak's east battlement).
//   Ice_3  a SWITCHBACK climb to a 22 m citadel. Easy zigzags back and forth up the east side in six long
//          legs, hard zig-zags up the west side between three towers, the secret runs straight up a canyon
//          in the middle on steep ramps (a hidden step lets you climb over the spawn's north wall).
//
// Difficulty goes up each level (biggest flat-ish gap as a share of a full sprint jump):
//            easy        hard
//   Ice_1    ~62%        ~68%
//   Ice_2    ~63%        ~70%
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
    // Ice_2 - Glacier Pass: a descent from a glacier peak down to the lake.
    // Easy (a U round the south), hard (an arc round the north) and a hidden straight canyon plunge between them.
    // ======================================================================================
    static string BuildIce2()
    {
        BeginScene("Level_Ice_2_GlacierPass", "AllSkyFree/Cold Sunset/Cold Sunset.mat", new Color(0.82f, 0.8f, 0.86f));

        // A DESCENT: you start on top of a glacier peak (20 m up) and work your way DOWN to the goal, which
        // sits low by the lake about 60 m east of the peak.
        //   EASY   (blue signs)  a long U round the south of the peak: an icy chute down, ramps down,
        //                        a walled ice run, more ramps down, and into the goal from the south.
        //   HARD   (red signs)   arcs round the north: drop-jumps between pillars and thin ice, one tower
        //                        climb, then a big leap down off the tower and into the goal from the north.
        //   SECRET (no signs)    straight down a hidden ice canyon east of the peak: three big drops and
        //                        you're there. The entrance is the slot in the peak's east battlement.
        // Every route needs Sprint. Walls stick 0.1 m past the platform edges and never overlap each other.

        // ================= THE PEAK (spawn, Sprint Shrine), 20 m up. Exits: EASY west, HARD north, SECRET east.
        Mesa("Peak", 0f, 0f, 16f, 16f, 20f, G.Shared);
        // East battlement in two staggered pieces. The 1.4 m slot between them (enter from the south end)
        // leads to a hidden alcove; drop off its edge into the canyon.
        Wall("Peak Battlement Outer", 8.4f, -3.55f, 1f, 9.1f, 23f);
        Wall("Peak Battlement Inner", 6f, 4.05f, 1f, 8.1f, 23f);
        Wall("Peak Battlement Cap", 7.7f, 8.4f, 2.4f, 1f, 23f);

        // ================= EASY: west down the icy chute, south, east (ramps down, ice run), north into the goal.
        Ramp("E1 Icy Chute", -8f, 0f, 20f, -20f, 0f, 17f, 4f, true, true, G.Easy);     // slide down 3 m
        Mesa("E2 Chute Foot", -24f, 0f, 8f, 8f, 17f, G.Easy);
        IcePatch("E2 Ice", -24f, 0f, 8f, 8f, 17f, G.Easy);
        Wall("E2 Backstop", -28.4f, 0f, 1f, 8.2f, 20f);                     // slide into it, turn south
        Wall("E2 Wall N", -24f, 4.4f, 7.8f, 1f, 19.5f);
        Ramp("E3 Ramp Down", -24f, -4f, 17f, -24f, -16f, 14f, 4f, false, true, G.Easy); // down 3 heading south
        Mesa("E4 Corner", -24f, -20f, 8f, 8f, 14f, G.Easy);                 // Checkpoint (easy)
        Wall("E4 Wall W", -28.4f, -19.9f, 1f, 8f, 17f);
        Wall("E4 Backstop", -24f, -24.4f, 9f, 1f, 17f);                     // forces the turn east
        Mesa("E5 Hop", -10.5f, -20f, 6f, 6f, 13.5f, G.Easy);                 // gap 6.5, down 0.5 (sprint)
        Mesa("E6 Hop", -1.5f, -20f, 6f, 6f, 12.5f, G.Easy);                  // gap 3, down 1
        Ramp("E7 Ramp Down", 1.5f, -20f, 12.5f, 13.5f, -20f, 9.5f, 4f, false, true, G.Easy);  // down 3 heading east
        Mesa("E8 Shelf", 17.5f, -20f, 8f, 8f, 9.5f, G.Easy);                // Checkpoint (easy)
        Wall("E8 Wall S", 17.5f, -24.4f, 8.2f, 1f, 12f);
        Mesa("E9 Ice Run", 31.5f, -20f, 14f, 6f, 9.5f, G.Easy);             // gap 3
        IcePatch("E9 Ice", 29.5f, -20f, 10f, 6f, 9.5f, G.Easy);             // 10 m of ice, then 4 m of snow
        Wall("E9 Wall N", 31.4f, -16.6f, 14f, 1f, 12f);
        Wall("E9 Wall S", 31.4f, -23.4f, 14f, 1f, 12f);
        Wall("E9 Block 1", 28f, -21.45f, 1f, 2.9f, 11.5f);
        Wall("E9 Block 2", 31.5f, -18.55f, 1f, 2.9f, 11.5f);
        Ramp("E10 Ramp Down", 38.5f, -20f, 9.5f, 54f, -20f, 5.5f, 4f, false, true, G.Easy);   // down 4 heading east
        Mesa("E11 Corner", 58f, -20f, 8f, 8f, 5.5f, G.Easy);
        Wall("E11 Backstop", 62.4f, -20f, 1f, 8.2f, 8.5f);                  // forces the turn north
        Wall("E11 Wall S", 57.9f, -24.4f, 8f, 1f, 8f);
        Ramp("E12 Ramp Down", 58f, -16f, 5.5f, 58f, -6f, 2f, 4f, false, true, G.Easy);  // down into the goal

        // ================= HARD: north round the peak. Drop-jumps, a tower climb, a big leap down.
        Pillar("H1 Pillar", 2f, 17.5f, 3f, 18.5f, G.Hard);                  // gap 8, DOWN 1.5 (sprint)
        Pillar("H2 Pillar", 10f, 24.5f, 3f, 17f, G.Hard);                   // ~6.4 diagonal, down 1.5
        ThinIce("H3 Thin Ice", 20f, 28f, 3f, 3f, 15.5f, true, G.Hard);      // gap 7, down 1.5 (sprint)
        Mesa("H4 Perch", 31f, 24f, 4f, 4f, 14f, G.Hard);                    // gap 7.5, down 1.5 (sprint)
        Mesa("H5 Tower", 40f, 28f, 6f, 6f, 17.6f, G.Hard);                  // climb it: Checkpoint (hard)
        Ledge("H5 Climb1", 38.5f, 23.5f, 3f, 3f, 15.2f, G.Hard);            // gap 4, up 1.2
        Ledge("H5 Climb2", 42f, 23.5f, 3f, 3f, 16.4f, G.Hard);              // gap 0.5, up 1.2, then up 1.2 onto the top
        Mesa("H6 Leap", 50f, 24f, 4f, 4f, 10f, G.Hard);                     // LEAP off the tower: gap 5, down 7.6
        ThinIce("H7 Thin Ice", 58f, 18.5f, 3f, 3f, 8.5f, true, G.Hard);     // ~4.9 diagonal, down 1.5, then gap 7 down 6.5 into the goal

        // ================= GOAL, low by the lake (2 m up), walled on the east
        Mesa("Goal", 62f, 2f, 16f, 16f, 2f, G.Shared);
        Wall("Goal Wall E", 70.4f, 2f, 1f, 16.2f, 5.5f);

        // ================= SECRET: from the alcove behind the battlement, straight east down the ice canyon.
        // Three big drops (gap 9, down 3: sprint), then one last drop into the goal.
        Mesa("Secret01", 19f, 4.5f, 4f, 4f, 17f, G.Hard);                    // gap 9, DOWN 3 (sprint)
        Mesa("Secret02", 32f, 4.5f, 4f, 4f, 14f, G.Hard);                    // gap 9, DOWN 3 (sprint)
        Mesa("Secret03", 45f, 4.5f, 4f, 4f, 11f, G.Hard);                    // gap 9, DOWN 3 (sprint), then gap 7 DOWN 9 into the goal
        // Snow ridges either side of the canyon, 3.5 m above the drop beside them.
        Wall("Secret Ridge S 01", 13.9f, -0.5f, 10f, 1f, 23.3f);
        Wall("Secret Ridge S 02", 23.9f, -0.5f, 10f, 1f, 20.5f);
        Wall("Secret Ridge S 03", 33.9f, -0.5f, 10f, 1f, 18.2f);
        Wall("Secret Ridge S 04", 43.9f, -0.5f, 10f, 1f, 15.9f);
        Wall("Secret Ridge S 05", 51.4f, -0.5f, 5f, 1f, 10.6f);
        Wall("Secret Ridge N 01", 13.9f, 9.5f, 10f, 1f, 23.3f);
        Wall("Secret Ridge N 02", 23.9f, 9.5f, 10f, 1f, 20.5f);
        Wall("Secret Ridge N 03", 33.9f, 9.5f, 10f, 1f, 18.2f);
        Wall("Secret Ridge N 04", 43.9f, 9.5f, 10f, 1f, 15.9f);
        Wall("Secret Ridge N 05", 51.4f, 9.5f, 5f, 1f, 10.6f);

        // ================= Gameplay
        PlayerStart(-3f, -4f, 20f);
        Shrine(SprintShrinePrefab, 2f, -5f, 20f, 0f);
        Sign("HOLD SHIFT\nTO SPRINT", -3f, -1f, 20f, 0f, Color.white);
        CheckpointAt(-24f, -20f, 14f, 8f, 8f);       // easy (E4 Corner)
        CheckpointAt(17.5f, -20f, 9.5f, 8f, 8f);     // easy (E8 Shelf)
        CheckpointAt(40f, 28f, 17.6f, 6f, 6f);       // hard (top of H5 Tower)
        PortalGate(65f, 2f, 2f, 90f, "Ice_3");

        // Route signs (readable by a player looking north)
        Sign("<-- EASY\n(LONG)", -5.5f, 2f, 20f, 0f, SafeColor);
        Sign("HARD\n(QUICK)", -1.5f, 6f, 20f, 0f, FastColor);

        // ================= Decoration (clear of the walls, jumps and the secret slot)
        Tree("tree-snow", -5.5f, -6f, 20f, 3f, 0f);
        Tree("tree-pine-snow", 4f, -6.5f, 20f, 2.6f, 90f);
        Prop("rocks", -26.5f, -22.5f, 14f, 1.3f, 90f);
        Tree("tree-pine-snow", 20.5f, -22.5f, 9.5f, 2.6f, 0f);
        Prop("stones", 60.5f, -22.5f, 5.5f, 1.3f, 0f);
        Tree("tree-pine-snow", 42f, 30f, 17.6f, 2.4f, 0f);
        Tree("tree-snow", 67f, 8f, 2f, 3f, 0f);
        Tree("tree-pine-snow", 67f, -4f, 2f, 3f, 270f);

        return EndScene("Ice_2");
    }

    // ======================================================================================
    // Ice_3 - Frozen Citadel: a switchback climb up to the citadel.
    // Easy (six-leg zigzag, east), hard (zig-zag between three towers, west), hidden straight canyon (middle).
    // ======================================================================================
    static string BuildIce3()
    {
        BeginScene("Level_Ice_3_FrozenCitadel", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.72f, 0.78f, 0.9f));

        // A SWITCHBACK CLIMB up to the citadel (22 m up, about 115 m north of the spawn). The hardest Ice level.
        //   EASY   (blue signs)  east side: a mountain-road zigzag of six long legs going back and forth,
        //                        climbing with ramps, rampart bridges, ice runs and an icy staircase.
        //   HARD   (red signs)   west side: a tighter zigzag of 7 m pillar and thin-ice jumps, with three
        //                        tower climbs and a drop, then up the citadel wall.
        //   SECRET (no signs)    straight up a hidden canyon in the middle: steep ramps and sprint hops.
        //                        The entrance: the wall ahead of the spawn is too high to jump, but a small
        //                        step hidden behind the tree in its left corner gets you on top of it.
        // Every route needs Sprint. Walls stick 0.1 m past the platform edges and never overlap each other.

        // ================= SPAWN (Sprint Shrine). Exits: EASY east, HARD west, SECRET over the north wall.
        Mesa("Start", 0f, 0f, 14f, 14f, 0f, G.Shared);
        Wall("Start Wall N", 0f, 7.4f, 15f, 1f, 2.4f);                       // 2.4 m: too high to jump from the floor
        Wall("Start Backstop", 0f, -7.4f, 15f, 1f, 3f);
        Ledge("Secret Step", -5f, 5.9f, 2f, 2f, 1.2f, G.Hard);               // hidden step: onto it, then onto the wall

        // ================= EASY: six legs, back and forth up the east side.
        // Leg 1 (east, z 0)
        Bridge("EA1 Rampart", 7f, 0f, 15f, 0f, 0f, 3f, G.Easy);
        Mesa("EA2 Tower", 19f, 0f, 8f, 8f, 0f, G.Easy);
        Ramp("EA3 Ramp Up", 23f, 0f, 0f, 35f, 0f, 3f, 4f, false, true, G.Easy);
        Mesa("EA4 Tower", 39f, 0f, 8f, 8f, 3f, G.Easy);
        Mesa("EA5 Corner", 50f, 0f, 6f, 6f, 3.5f, G.Easy);                  // gap 4, up 0.5
        Wall("EA5 Backstop", 53.4f, -0.1f, 1f, 6f, 6.5f);                    // turn north
        // Turn 1, then leg 2 (west, z 19): an ice run with a slalom
        Ramp("EA6 Ramp Up", 50f, 3f, 3.5f, 50f, 15f, 6.5f, 4f, false, true, G.Easy);
        Mesa("EA7 Corner", 50f, 19f, 6f, 8f, 6.5f, G.Easy);
        Wall("EA7 Backstop", 50f, 23.4f, 7f, 1f, 9.5f);                     // turn west
        Wall("EA7 Wall E", 53.4f, 19f, 1f, 7.8f, 9f);
        Mesa("EA8 Hop", 41f, 19f, 6f, 6f, 7f, G.Easy);                       // gap 6, up 0.5 (sprint)
        Mesa("EA9 Ice Run", 28f, 19f, 14f, 6f, 7f, G.Easy);                  // gap 3
        IcePatch("EA9 Ice", 30f, 19f, 10f, 6f, 7f, G.Easy);                  // 10 m of ice, then 4 m of snow
        Wall("EA9 Wall N", 28f, 22.4f, 14.2f, 1f, 9.5f);
        Wall("EA9 Wall S", 28f, 15.6f, 14.2f, 1f, 9.5f);
        Wall("EA9 Block 1", 31.5f, 17.55f, 1f, 2.9f, 9f);
        Wall("EA9 Block 2", 28f, 20.45f, 1f, 2.9f, 9f);
        Mesa("EA10 Corner", 15f, 19f, 6f, 6f, 7f, G.Easy);                  // gap 3
        Wall("EA10 Backstop", 11.6f, 18.9f, 1f, 6f, 10f);                   // turn north
        // Turn 2, then leg 3 (east, z 38): hops
        Ramp("EA11 Ramp Up", 15f, 22f, 7f, 15f, 34f, 10f, 4f, false, true, G.Easy);
        Mesa("EA12 Corner", 15f, 38f, 8f, 8f, 10f, G.Easy);                 // Checkpoint (easy)
        Wall("EA12 Backstop", 15f, 42.4f, 9f, 1f, 13f);                     // turn east
        Wall("EA12 Wall W", 10.6f, 37.9f, 1f, 8f, 12.5f);
        Mesa("EA13 Hop", 28f, 38f, 6f, 6f, 10.5f, G.Easy);                   // gap 6, up 0.5 (sprint)
        Mesa("EA14 Hop", 39f, 38f, 6f, 6f, 11.5f, G.Easy);                   // gap 5, up 1
        Mesa("EA15 Corner", 50f, 38f, 6f, 8f, 12f, G.Easy);                  // gap 5, up 0.5
        Wall("EA15 Backstop", 53.4f, 37.9f, 1f, 8f, 15f);                   // turn north
        // Turn 3, then leg 4 (west, z 58): rampart bridge and hops
        Ramp("EA16 Ramp Up", 50f, 42f, 12f, 50f, 54f, 15f, 4f, false, true, G.Easy);
        Mesa("EA17 Corner", 50f, 58f, 6f, 8f, 15f, G.Easy);
        Wall("EA17 Backstop", 50f, 62.4f, 7f, 1f, 18f);                     // turn west
        Wall("EA17 Wall E", 53.4f, 58f, 1f, 7.8f, 17.5f);
        Bridge("EA18 Rampart", 47f, 58f, 37f, 58f, 15f, 3f, G.Easy);
        Mesa("EA19 Tower", 33f, 58f, 8f, 8f, 15f, G.Easy);
        Mesa("EA20 Hop", 23f, 58f, 6f, 6f, 15.5f, G.Easy);                   // gap 6, up 0.5 (sprint)
        Mesa("EA21 Corner", 14f, 58f, 6f, 6f, 16f, G.Easy);                  // gap 3, up 0.5
        Wall("EA21 Backstop", 10.6f, 57.9f, 1f, 6f, 19f);                   // turn north
        // Turn 4, then leg 5 (east, z 77): an icy staircase
        Ramp("EA22 Ramp Up", 14f, 61f, 16f, 14f, 73f, 19f, 4f, false, true, G.Easy);
        Mesa("EA23 Corner", 14f, 77f, 8f, 8f, 19f, G.Easy);                 // Checkpoint (easy)
        Wall("EA23 Backstop", 14f, 81.4f, 9f, 1f, 22f);                     // turn east
        Wall("EA23 Wall W", 9.6f, 76.9f, 1f, 8f, 21.5f);
        IceMesa("EA24 Icy Stair", 24f, 77f, 4f, 6f, 19.5f, G.Easy);          // icy staircase: gap 4, up 0.5 each
        IceMesa("EA25 Icy Stair", 32f, 77f, 4f, 6f, 20f, G.Easy);
        IceMesa("EA26 Icy Stair", 40f, 77f, 4f, 6f, 20.5f, G.Easy);
        Mesa("EA27 Corner", 49f, 77f, 6f, 8f, 21f, G.Easy);                  // gap 4, up 0.5
        Wall("EA27 Backstop", 52.4f, 76.9f, 1f, 8f, 24f);                   // turn north
        // Turn 5 (a long ramp north), then leg 6 (west): the rampart bridge into the citadel
        Ramp("EA28 Ramp Up", 49f, 81f, 21f, 49f, 109f, 21.5f, 4f, false, true, G.Easy);
        Mesa("EA29 Corner", 49f, 113f, 6f, 8f, 21.5f, G.Easy);
        Wall("EA29 Backstop", 49f, 117.4f, 7f, 1f, 24.5f);                  // turn west
        Wall("EA29 Wall E", 52.4f, 113f, 1f, 7.8f, 24f);
        Mesa("EA30 Hop", 37f, 113f, 6f, 6f, 22f, G.Easy);                    // gap 6, up 0.5 (sprint)
        Bridge("EA31 Rampart", 34f, 113f, 15f, 113f, 22f, 3f, G.Easy);        // into the citadel

        // ================= HARD: west side. 7 m jumps zig-zagging between three tower climbs.
        Pillar("HB1 Pillar", -15.5f, 0f, 3f, 0.5f, G.Hard);                 // gap 7, up 0.5 (sprint)
        Pillar("HB2 Pillar", -24f, 6f, 3f, 1f, G.Hard);                     // ~6.3 diagonal, up 0.5
        ThinIce("HB3 Thin Ice", -33f, 2f, 3f, 3f, 1f, true, G.Hard);        // ~6.1 diagonal
        Mesa("HB4 Tower", -40f, 14f, 6f, 6f, 6.8f, G.Hard);                 // tower 1
        Ledge("HB4 Climb1", -36.5f, 9.5f, 3f, 3f, 2.2f, G.Hard);            // gap 4.5, up 1.2
        Ledge("HB4 Climb2", -40f, 9.5f, 3f, 3f, 3.4f, G.Hard);
        Ledge("HB4 Climb3", -44.5f, 12.5f, 3f, 3f, 4.6f, G.Hard);           // west face
        Ledge("HB4 Climb4", -44.5f, 16f, 3f, 3f, 5.8f, G.Hard);             // then up 1 onto the top
        Pillar("HB5 Pillar", -33f, 22.5f, 3f, 7.3f, G.Hard);                // ~4.7 diagonal, up 0.5
        ThinIce("HB6 Thin Ice", -24.5f, 29f, 3f, 3f, 7.3f, true, G.Hard);   // ~6 diagonal
        Pillar("HB7 Pillar", -16f, 33f, 3f, 7.8f, G.Hard);                  // ~5.9 diagonal, up 0.5
        Mesa("HB8 Tower", -14f, 46f, 6f, 6f, 13.8f, G.Hard);                // tower 2: Checkpoint (hard)
        Ledge("HB8 Climb1", -15.5f, 41.5f, 3f, 3f, 9f, G.Hard);             // gap 5.5, up 1.2
        Ledge("HB8 Climb2", -12f, 41.5f, 3f, 3f, 10.2f, G.Hard);
        Ledge("HB8 Climb3", -9.5f, 44.5f, 3f, 3f, 11.4f, G.Hard);           // east face
        Ledge("HB8 Climb4", -9.5f, 48f, 3f, 3f, 12.6f, G.Hard);             // then up 1.2 onto the top
        Pillar("HB9 Pillar", -22.5f, 55f, 3f, 14.3f, G.Hard);               // ~6 diagonal, up 0.5
        ThinIce("HB10 Thin Ice", -32f, 61f, 3f, 3f, 14.3f, true, G.Hard);   // ~7.2 diagonal (sprint)
        Mesa("HB11 Drop", -40f, 69f, 4f, 4f, 12.8f, G.Hard);                // ~6.4 diagonal, DOWN 1.5
        Mesa("HB12 Tower", -38f, 82f, 6f, 6f, 18.8f, G.Hard);               // tower 3
        Ledge("HB12 Climb1", -39.5f, 77.5f, 3f, 3f, 14f, G.Hard);           // gap 5, up 1.2
        Ledge("HB12 Climb2", -36f, 77.5f, 3f, 3f, 15.2f, G.Hard);
        Ledge("HB12 Climb3", -33.5f, 80.5f, 3f, 3f, 16.4f, G.Hard);         // east face
        Ledge("HB12 Climb4", -33.5f, 84f, 3f, 3f, 17.6f, G.Hard);           // then up 1.2 onto the top
        Pillar("HB13 Pillar", -29f, 91.5f, 3f, 19.3f, G.Hard);              // ~6.7 diagonal, up 0.5
        ThinIce("HB14 Thin Ice", -20f, 98f, 3f, 3f, 19.3f, true, G.Hard);   // ~6.9 diagonal (sprint)
        Pillar("HB15 Pillar", -12f, 103.5f, 3f, 20.5f, G.Hard);             // ~5.6 diagonal, up 1.2
        Ledge("HB16 Wall Step", -11.5f, 108.5f, 3f, 3f, 21.7f, G.Hard);     // gap 1.5, up 1.2, then up 0.3 onto the citadel

        // ================= CITADEL (goal, 22 m up), walled on the north and west
        Mesa("Citadel", 0f, 118f, 30f, 16f, 22f, G.Shared);
        Wall("Citadel Wall N", -0.3f, 126.4f, 31.4f, 1f, 25.5f);
        Wall("Citadel Wall W", -15.4f, 117.9f, 1f, 16f, 25.5f);

        // ================= SECRET: from the top of the spawn's north wall, straight up the middle canyon:
        // steep ramps, each followed by a sprint hop (gap 5, up 1.2). Ridges either side hide it.
        Mesa("Secret01", 0f, 11f, 4f, 4f, 0.5f, G.Hard);                     // drop 1.9 off the wall top
        Ramp("Secret Ramp 1", 0f, 13f, 0.5f, 0f, 25f, 4.7f, 4f, false, true, G.Hard);
        Mesa("Secret02", 0f, 27f, 4f, 4f, 4.7f, G.Hard);
        Mesa("Secret03", 0f, 36f, 4f, 4f, 5.9f, G.Hard);                     // gap 5, up 1.2 (sprint)
        Ramp("Secret Ramp 2", 0f, 38f, 5.9f, 0f, 50f, 10.1f, 4f, false, true, G.Hard);
        Mesa("Secret04", 0f, 52f, 4f, 4f, 10.1f, G.Hard);
        Mesa("Secret05", 0f, 61f, 4f, 4f, 11.3f, G.Hard);                    // gap 5, up 1.2 (sprint)
        Ramp("Secret Ramp 3", 0f, 63f, 11.3f, 0f, 75f, 15.5f, 4f, false, true, G.Hard);
        Mesa("Secret06", 0f, 77f, 4f, 4f, 15.5f, G.Hard);
        Mesa("Secret07", 0f, 86f, 4f, 4f, 16.7f, G.Hard);                    // gap 5, up 1.2 (sprint)
        Ramp("Secret Ramp 4", 0f, 88f, 16.7f, 0f, 101f, 20.9f, 4f, false, true, G.Hard);
        Mesa("Secret08", 0f, 103f, 4f, 4f, 20.9f, G.Hard);                   // then gap 5, up 1.1 onto the citadel
        // Snow ridges either side of the canyon, 3.5 m above the secret route beside them.
        Wall("Secret Ridge W 01", -5.5f, 12.9f, 1f, 10f, 5.9f);
        Wall("Secret Ridge W 02", -5.5f, 22.9f, 1f, 10f, 8.2f);
        Wall("Secret Ridge W 03", -5.5f, 32.9f, 1f, 10f, 9.4f);
        Wall("Secret Ridge W 04", -5.5f, 42.9f, 1f, 10f, 12.9f);
        Wall("Secret Ridge W 05", -5.5f, 52.9f, 1f, 10f, 14.5f);
        Wall("Secret Ridge W 06", -5.5f, 62.9f, 1f, 10f, 16.5f);
        Wall("Secret Ridge W 07", -5.5f, 72.9f, 1f, 10f, 19f);
        Wall("Secret Ridge W 08", -5.5f, 82.9f, 1f, 10f, 20.2f);
        Wall("Secret Ridge W 09", -5.5f, 92.9f, 1f, 10f, 23.4f);
        Wall("Secret Ridge W 10", -5.5f, 102.9f, 1f, 10f, 25.2f);
        Wall("Secret Ridge W 11", -5.5f, 108.9f, 1f, 2f, 25.5f);
        Wall("Secret Ridge E 01", 5.5f, 12.9f, 1f, 10f, 5.9f);
        Wall("Secret Ridge E 02", 5.5f, 22.9f, 1f, 10f, 8.2f);
        Wall("Secret Ridge E 03", 5.5f, 32.9f, 1f, 10f, 9.4f);
        Wall("Secret Ridge E 04", 5.5f, 42.9f, 1f, 10f, 12.9f);
        Wall("Secret Ridge E 05", 5.5f, 52.9f, 1f, 10f, 14.5f);
        Wall("Secret Ridge E 06", 5.5f, 62.9f, 1f, 10f, 16.5f);
        Wall("Secret Ridge E 07", 5.5f, 72.9f, 1f, 10f, 19f);
        Wall("Secret Ridge E 08", 5.5f, 82.9f, 1f, 10f, 20.2f);
        Wall("Secret Ridge E 09", 5.5f, 92.9f, 1f, 10f, 23.4f);
        Wall("Secret Ridge E 10", 5.5f, 102.9f, 1f, 10f, 25.2f);
        Wall("Secret Ridge E 11", 5.5f, 108.9f, 1f, 2f, 25.5f);

        // ================= Gameplay
        PlayerStart(0f, -4f, 0f);
        Shrine(SprintShrinePrefab, 3.5f, 3f, 0f, 180f);
        Sign("HOLD SHIFT\nTO SPRINT", 4.5f, -1f, 0f, 0f, Color.white);
        CheckpointAt(15f, 38f, 10f, 8f, 8f);         // easy (EA12 Corner)
        CheckpointAt(14f, 77f, 19f, 8f, 8f);         // easy (EA23 Corner)
        CheckpointAt(-40f, 14f, 6.8f, 6f, 6f);       // hard (top of tower 1)
        CheckpointAt(-14f, 46f, 13.8f, 6f, 6f);      // hard (top of tower 2)
        CheckpointAt(-38f, 82f, 18.8f, 6f, 6f);      // hard (top of tower 3)
        PortalGate(0f, 121f, 22f, 0f, "Forest_1");
        DoubleJumpSpot(4f, 120f, 22f);

        // Route signs (readable by a player looking north)
        Sign("EASY\n(LONG) -->", 4.5f, 4.5f, 0f, 0f, SafeColor);
        Sign("<-- HARD\n(QUICK)", -2f, 4.5f, 0f, 0f, FastColor);

        // ================= Decoration (the tree in the front-left corner hides the secret step from the spawn)
        Tree("tree-pine-snow", -5.3f, 3.8f, 0f, 3.2f, 0f);
        Tree("tree-snow", 5.5f, -5.5f, 0f, 3f, 0f);
        Tree("tree-pine-snow", 21.5f, -2f, 0f, 2.6f, 0f);
        Prop("rocks", 17.5f, 40.5f, 10f, 1.3f, 90f);
        Tree("tree-pine-snow", 35.5f, 60.5f, 15f, 2.6f, 0f);
        Tree("tree-snow", 11.5f, 79.5f, 19f, 2.6f, 0f);
        Prop("stones", -42f, 16f, 6.8f, 1.2f, 0f);
        Tree("tree-snow", -12f, 124f, 22f, 3f, 0f);
        Tree("tree-pine-snow", 12f, 124f, 22f, 3f, 270f);

        return EndScene("Ice_3");
    }
}
#endif
