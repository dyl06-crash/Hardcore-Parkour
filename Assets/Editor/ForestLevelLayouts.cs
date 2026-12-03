#if UNITY_EDITOR
using UnityEngine;

// Layouts for the three Forest levels (World 2). Built by ForestLevelBuilder.cs
// (Tools > Hardcore Parkour > Build Forest Levels). Change the designs here, not in the scenes.
//
// Numbers: x = left/right, z = forward, "top" = height of the walking surface. All in metres.
// Gaps in the comments are edge to edge.
//
// Jump limits at WALKING speed (the Forest doesn't hand out Sprint), from PlayerMovement
// (jumpForce 8, gravity -20, walk 7) + DoubleJumpAbility:
//   single jump: 1.6 m high, ~5.6 m across (flat)
//   double jump: 3.2 m high, ~11 m across (flat, perfect timing); UP 2.2 m: ~8.7 m; UP 2.6 m: ~8 m
//
// TEAM RULE: FOREST levels must REQUIRE DOUBLE JUMP. Every route (easy, hard and secret) has climbs of
// 1.7 m or more, which no single jump (or sprint jump) can reach.
//
// Like the Ice levels, every Forest level has three ways to the goal, and the easy way is never the fast way:
//   EASY    long and twisty, walled corners, double-jump step-ups. Jumps at most ~70% of the limit.
//   HARD    shorter: stumps, crumbling and blinking platforms, bigger climbs. Jumps up to ~85%.
//   SECRET  the fastest and straightest, with a hidden entrance.
// Each level has its own shape:
//   Forest_1  THE GREAT TREE: easy and hard spiral round a hollow trunk up to its canopy; the secret climbs
//             straight up INSIDE the trunk (its doorway is hidden behind the bush at the base).
//   Forest_2  THE HEDGE MAZE: easy follows the corridors over three terraces; hard runs along the low hedge
//             tops; the secret drops through a hole under a bush and runs straight UNDER the maze.
//   Forest_3  THE MOUNTAIN: easy S-curves up the front face; hard cuts diagonally across it, criss-crossing
//             the easy route; the secret runs straight up the hidden BACK of the mountain spine.
public static partial class ForestLevelBuilder
{
    // ======================================================================================
    // Forest_1 - Canopy Trail: THE GREAT TREE.
    // Easy and hard spiral round a hollow trunk up to its canopy (24 m); the secret climbs up inside the trunk.
    // ======================================================================================
    static string BuildForest1()
    {
        BeginScene("Level_Forest_1_CanopyTrail", "AllSkyFree/Cartoon Base BlueSky/Day_BlueSky_Nothing.mat", new Color(0.7f, 0.82f, 0.74f));

        // ================= SPAWN (Double Jump Shrine), just south of the Great Tree.
        Island("Spawn", 0f, -11.05f, 12f, 9.9f, 0f, 3f, G.Shared);
        Column("Spawn Backstop", 0f, -16.4f, 13f, 1f, 3f, 4f, G.Shared);

        // ================= THE GREAT TREE: a hollow trunk, 12 x 12, with a 9 x 9 shaft inside. The goal is
        // its canopy (24 m up): four thin canopy islands resting on top of the trunk round the shaft.
        Column("Trunk Wall W", -5.25f, 0f, 1.5f, 12f, 23f, 49f, G.Shared);
        Column("Trunk Wall E", 5.25f, 0f, 1.5f, 12f, 23f, 49f, G.Shared);
        Column("Trunk Wall N", 0f, 5.25f, 9f, 1.5f, 23f, 49f, G.Shared);
        Column("Trunk Wall S Left", -2.75f, -5.25f, 3.5f, 1.5f, 23f, 49f, G.Shared);
        Column("Trunk Wall S Right", 2.75f, -5.25f, 3.5f, 1.5f, 23f, 49f, G.Shared);
        Column("Trunk Doorway Lintel", 0f, -5.25f, 2f, 1.5f, 23f, 20f, G.Shared);   // 3 m tall doorway under it, hidden behind a bush
        Column("Trunk Doorway Floor", 0f, -5.25f, 2f, 1.5f, 0f, 26f, G.Secret);
        Column("Shaft Floor", 0f, 0f, 9f, 9f, 0f, 26f, G.Secret);
        Island("Canopy N", 0f, 7.25f, 20f, 5.5f, 24f, 1f, G.Shared);   // the goal: four canopy islands round the top of the shaft
        Island("Canopy S", 0f, -7.25f, 20f, 5.5f, 24f, 1f, G.Shared);
        Island("Canopy W", -7.25f, 0f, 5.5f, 9f, 24f, 1f, G.Shared);
        Island("Canopy E", 7.25f, 0f, 5.5f, 9f, 24f, 1f, G.Shared);

        // ================= EASY: a wide walled spiral round the tree, about one and a quarter laps.
        // East side (going north)
        Island("E1 Step", 13.5f, -11f, 5f, 5f, 0.5f, 3f, G.Easy);   // gap 5
        Island("E2 Root", 21f, -14f, 6f, 6f, 2.6f, 3f, G.Easy);   // gap 2, up 2.1 (double jump)
        Column("E2 Wall E", 24.4f, -14f, 1f, 6.2f, 5.1f, 3.5f, G.Easy);
        Plank("E3 Bridge", 21f, -7f, 3f, 8f, 2.6f, G.Easy);
        Island("E4 Walk", 21f, 1f, 6f, 8f, 2.6f, 3f, G.Easy);
        Column("E4 Wall E", 24.4f, 1f, 1f, 8.2f, 5.1f, 3.5f, G.Easy);
        Island("E5 Step", 21f, 12f, 6f, 6f, 4.8f, 3f, G.Easy);   // gap 4, up 2.2 (double jump)
        Island("E6 Corner", 21f, 21f, 8f, 8f, 4.8f, 3f, G.Easy);   // gap 2
        Column("E6 Wall E", 25.4f, 20.9f, 1f, 8f, 7.3f, 3.5f, G.Easy);
        Column("E6 Backstop", 21f, 25.4f, 9f, 1f, 7.8f, 4f, G.Easy);   // turn west
        // North side (going west)
        Island("E7 Step", 11f, 21f, 6f, 6f, 7f, 3f, G.Easy);   // gap 3, up 2.2 (double jump)
        Plank("E8 Bridge", 2f, 21f, 12f, 3f, 7f, G.Easy);
        Island("E9 Walk", -8f, 21f, 6f, 6f, 7f, 3f, G.Easy);
        Column("E9 Wall N", -8f, 24.4f, 6.2f, 1f, 9.5f, 3.5f, G.Easy);
        Island("E10 Corner", -19f, 21f, 8f, 8f, 9.2f, 3f, G.Easy);   // gap 4, up 2.2 (double jump): Checkpoint (easy)
        Column("E10 Wall W", -23.4f, 20.9f, 1f, 8f, 11.7f, 3.5f, G.Easy);
        Column("E10 Backstop", -19f, 25.4f, 9f, 1f, 12.2f, 4f, G.Easy);   // turn south
        // West side (going south)
        Island("E11 Step", -19f, 11f, 6f, 6f, 11.4f, 3f, G.Easy);   // gap 3, up 2.2 (double jump)
        Plank("E12 Bridge", -19f, 2f, 3f, 12f, 11.4f, G.Easy);
        Island("E13 Walk", -19f, -8f, 6f, 8f, 11.4f, 3f, G.Easy);
        Column("E13 Wall W", -22.4f, -8f, 1f, 8.2f, 13.9f, 3.5f, G.Easy);
        Island("E14 Corner", -19f, -22f, 8f, 8f, 13.6f, 3f, G.Easy);   // gap 6, up 2.2 (double jump)
        Column("E14 Wall W", -23.4f, -21.9f, 1f, 8f, 16.1f, 3.5f, G.Easy);
        Column("E14 Backstop", -19f, -26.4f, 9f, 1f, 16.6f, 4f, G.Easy);   // turn east
        // South side (going east), high above the spawn
        Island("E15 Walk", -8f, -22f, 6f, 6f, 13.6f, 3f, G.Easy);   // gap 4
        Island("E16 Step", 3f, -22f, 6f, 6f, 15.8f, 3f, G.Easy);   // gap 5, up 2.2 (double jump)
        Island("E17 Walk", 13f, -22f, 6f, 6f, 15.8f, 3f, G.Easy);   // gap 4
        Island("E18 Corner", 22f, -22f, 6f, 8f, 18f, 3f, G.Easy);   // gap 3, up 2.2 (double jump): Checkpoint (easy)
        Column("E18 Wall E", 25.4f, -21.9f, 1f, 8f, 20.5f, 3.5f, G.Easy);
        Column("E18 Backstop", 22f, -26.4f, 7f, 1f, 21f, 4f, G.Easy);
        // East side again, higher, then the bridge in to the canopy
        Island("E19 Step", 22f, -12f, 6f, 6f, 20.2f, 3f, G.Easy);   // gap 3, up 2.2 (double jump)
        Island("E20 Step", 22f, 0f, 6f, 6f, 22f, 3f, G.Easy);   // gap 6, up 1.8 (double jump)
        Column("E20 Wall E", 25.4f, 0f, 1f, 6.2f, 24.5f, 3.5f, G.Easy);
        Plank("E21 Bridge", 15.05f, 0f, 7.9f, 3f, 22f, G.Easy);   // then up 2 onto the canopy (double jump)

        // ================= HARD: a tight ring of stumps and crumbling platforms, spiralling up the other way.
        Hex("H1 Stump", -11f, -11f, 3f, 0.5f, 4f, G.Hard);   // gap 3.5
        Hex("H2 Stump", -13f, -4f, 3f, 3f, 4f, G.Hard);   // gap 4, up 2.5 (double jump)
        Vanish("H3 Crumble", -13f, 3f, 3f, 3f, 3f, G.Hard);   // gap 4
        Hex("H4 Stump", -13f, 10f, 3f, 5.6f, 4f, G.Hard);   // gap 4, up 2.6 (double jump)
        Hex("H5 Stump", -6f, 13f, 3f, 8.2f, 4f, G.Hard);   // gap 4, up 2.6 (double jump)
        Vanish("H6 Crumble", 1f, 13f, 3f, 3f, 8.2f, G.Hard);   // gap 4
        Hex("H7 Stump", 8f, 13f, 3f, 10.8f, 4f, G.Hard);   // gap 4, up 2.6 (double jump)
        Hex("H8 Stump", 13f, 7f, 3f, 13.4f, 4f, G.Hard);   // ~3.6 diagonal, up 2.6 (double jump): Checkpoint (hard)
        Vanish("H9 Crumble", 13f, 0f, 3f, 3f, 13.4f, G.Hard);   // gap 4
        Hex("H10 Stump", 13f, -7f, 3f, 16f, 4f, G.Hard);   // gap 4, up 2.6 (double jump)
        Hex("H11 Stump", 7f, -13f, 3f, 18.6f, 4f, G.Hard);   // ~4.2 diagonal, up 2.6 (double jump)
        Vanish("H12 Crumble", 0f, -13f, 3f, 3f, 18.6f, G.Hard);   // gap 4
        Hex("H13 Stump", -7f, -13f, 3f, 21.2f, 4f, G.Hard);   // gap 4, up 2.6 (double jump), then gap 1.5 up 2.8 onto the canopy

        // ================= SECRET: through the doorway hidden behind the bush, then straight up the inside of
        // the hollow trunk: ledges on the north and south walls, each 2.6 m higher (double jump every time).
        Ledge("Shaft Ledge 1", 0f, 3.5f, 3f, 2f, 2.8f, G.Secret);   // first one: up 2.8 from the floor
        Ledge("Shaft Ledge 2", 0f, -3.5f, 3f, 2f, 5.4f, G.Secret);
        Ledge("Shaft Ledge 3", 0f, 3.5f, 3f, 2f, 8f, G.Secret);
        Ledge("Shaft Ledge 4", 0f, -3.5f, 3f, 2f, 10.6f, G.Secret);
        Ledge("Shaft Ledge 5", 0f, 3.5f, 3f, 2f, 13.2f, G.Secret);
        Ledge("Shaft Ledge 6", 0f, -3.5f, 3f, 2f, 15.8f, G.Secret);
        Ledge("Shaft Ledge 7", 0f, 3.5f, 3f, 2f, 18.4f, G.Secret);
        Ledge("Shaft Ledge 8", 0f, -3.5f, 3f, 2f, 21f, G.Secret);
        Ledge("Shaft Ledge 9", 0f, 3.5f, 3f, 2f, 23.6f, G.Secret);   // then up 0.4 onto the canopy

        // ================= Gameplay
        PlayerStart(0f, -13f, 0f);
        Shrine(DoubleJumpShrinePrefab, -3.5f, -9f, 0f, 180f);
        CheckpointAt(-19f, 21f, 9.2f, 8f, 8f);       // easy (E10 Corner)
        CheckpointAt(22f, -22f, 18f, 6f, 8f);        // easy (E18 Corner)
        CheckpointAt(13f, 7f, 13.4f, 3f, 3f);        // hard (H8 Stump)
        PortalGate(0f, 8f, 24f, 0f, "Forest_2");

        // ================= Decoration
        Prop("hedge", 0f, -6.7f, 0f, 2.4f, 0f);      // the bush hiding the trunk's doorway (no collider: walk through it)
        Tree("tree", 4f, -13.5f, 0f, 2.6f, 0f);
        Prop("flowers", -4f, -14.5f, 0f, 1.2f, 0f);
        Prop("mushrooms", 3.5f, -8f, 0f, 1.2f, 90f);
        Tree("tree-pine", 19f, 23f, 4.8f, 2.2f, 0f);
        Tree("tree", -17f, 23f, 9.2f, 2.2f, 90f);
        Prop("plant", -21f, -24f, 13.6f, 1.3f, 0f);
        Tree("tree-pine-small", 23.5f, -23.5f, 18f, 2.2f, 0f);
        Tree("tree", -7f, 7.5f, 24f, 2.4f, 0f);
        Tree("tree-pine", 7f, -7.5f, 24f, 2.4f, 180f);
        ForestFloor(-45f, 45f, -45f, 45f);
        FloorTree("tree", -35f, 30f, 9f, 0f);
        FloorTree("tree-pine", 35f, -35f, 10f, 90f);
        FloorTree("tree", 38f, 30f, 8f, 0f);
        FloorTree("tree-pine", -38f, -30f, 9f, 180f);

        return EndScene("Forest_1");
    }

    // ======================================================================================
    // Forest_2 - Hollow Grove: THE HEDGE MAZE.
    // Easy follows the corridors over three terraces, hard runs along the hedge tops, the secret runs under the maze.
    // ======================================================================================
    static string BuildForest2()
    {
        BeginScene("Level_Forest_2_HollowGrove", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.8f, 0.74f, 0.64f));

        // ================= THE MAZE: 5 x 5 cells of 8 m on three terraces (0, 2.2 and 4.4 m up). Stepping up a
        // terrace needs a double jump. Corridors are walled with hedges.
        Island("Spawn", -15f, 4f, 6f, 8f, 0f, 3f, G.Shared);   // the spawn cell (Double Jump Shrine)
        Island("Spawn Corner", -19f, 5f, 2f, 6f, 0f, 3f, G.Shared);   // leaves a 1.5 m hole in the back-left corner, hidden under a bush
        Island("Cell 1-0", -8f, 4f, 8f, 8f, 0f, 3f, G.Easy);
        Island("Cell 2-0", 0f, 4f, 8f, 8f, 0f, 3f, G.Easy);
        Island("Cell 3-0", 8f, 4f, 8f, 8f, 0f, 3f, G.Easy);
        Island("Cell 4-0", 16f, 4f, 8f, 8f, 0f, 3f, G.Easy);
        Island("Cell 0-1", -16f, 12f, 8f, 8f, 0f, 3f, G.Easy);
        Island("Cell 1-1", -8f, 12f, 8f, 8f, 0f, 3f, G.Easy);
        Vanish("Pit Crumble", 0f, 12f, 3f, 3f, 0f, G.Easy);   // a pit with one crumbling platform: drop 2.2 onto it, then on
        Island("Cell 3-1", 8f, 12f, 8f, 8f, 0f, 3f, G.Easy);
        Island("Cell 4-1", 16f, 12f, 8f, 8f, 0f, 3f, G.Easy);
        Island("Cell 0-2", -16f, 20f, 8f, 8f, 2.2f, 3f, G.Easy);
        Island("Cell 1-2", -8f, 20f, 8f, 8f, 2.2f, 3f, G.Easy);
        Island("Cell 2-2", 0f, 20f, 8f, 8f, 2.2f, 3f, G.Easy);
        Island("Cell 3-2", 8f, 20f, 8f, 8f, 2.2f, 3f, G.Easy);
        Island("Cell 4-2", 16f, 20f, 8f, 8f, 2.2f, 3f, G.Easy);
        Island("Cell 0-3", -16f, 28f, 8f, 8f, 2.2f, 3f, G.Easy);
        Island("Cell 1-3", -8f, 28f, 8f, 8f, 2.2f, 3f, G.Easy);
        Island("Cell 2-3", 0f, 28f, 8f, 8f, 2.2f, 3f, G.Easy);
        Island("Cell 3-3", 8f, 28f, 8f, 8f, 2.2f, 3f, G.Easy);
        Plank("Plank Bridge", 16f, 28f, 3f, 8f, 2.2f, G.Easy);   // a narrow plank across an open cell
        Island("Cell 0-4", -16f, 36f, 8f, 8f, 4.4f, 3f, G.Easy);
        Island("Cell 1-4", -8f, 36f, 8f, 8f, 4.4f, 3f, G.Easy);
        Island("Cell 2-4", 0f, 36f, 8f, 8f, 4.4f, 3f, G.Easy);
        Blink("Blink Step", 8f, 36f, 4f, 4f, 4.4f, 2.5f, 1.5f, 0f, G.Easy);   // an open cell with one blinking platform
        Island("Cell 4-4", 16f, 36f, 8f, 8f, 4.4f, 3f, G.Easy);

        // Hedges (on the cell borders) and posts (at the corners). The low hedges, 2.8 m above the floor, are the
        // hard route; every other hedge is 4.5 m tall so the maze can't be cut through.
        Column("Hedge H00", -16f, 0f, 7f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Hedge H01", -16f, 8f, 7f, 1f, 2.8f, 3.8f, G.Hard);
        Column("Hedge H04", -16f, 32f, 7f, 1f, 8.9f, 7.7f, G.Shared);
        Column("Hedge H05", -16f, 40f, 7f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Hedge H10", -8f, 0f, 7f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Hedge H12", -8f, 16f, 7f, 1f, 6.7f, 7.7f, G.Shared);
        Column("Hedge H14", -8f, 32f, 7f, 1f, 8.9f, 7.7f, G.Shared);
        Column("Hedge H15", -8f, 40f, 7f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Hedge H20", 0f, 0f, 7f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Hedge H23", 0f, 24f, 7f, 1f, 6.7f, 5.5f, G.Shared);
        Column("Hedge H25", 0f, 40f, 7f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Hedge H30", 8f, 0f, 7f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Hedge H31", 8f, 8f, 7f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Hedge H33", 8f, 24f, 7f, 1f, 5f, 3.8f, G.Hard);
        Column("Hedge H34", 8f, 32f, 7f, 1f, 8.9f, 7.7f, G.Shared);
        Column("Hedge H35", 8f, 40f, 7f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Hedge H40", 16f, 0f, 7f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Hedge H42", 16f, 16f, 7f, 1f, 6.7f, 7.7f, G.Shared);
        Column("Hedge H44", 16f, 32f, 7f, 1f, 7.2f, 6f, G.Hard);
        Column("Hedge V00", -20f, 4f, 1f, 7f, 4.5f, 5.5f, G.Shared);
        Column("Hedge V01", -20f, 12f, 1f, 7f, 4.5f, 5.5f, G.Shared);
        Column("Hedge V02", -20f, 20f, 1f, 7f, 6.7f, 5.5f, G.Shared);
        Column("Hedge V03", -20f, 28f, 1f, 7f, 6.7f, 5.5f, G.Shared);
        Column("Hedge V04", -20f, 36f, 1f, 7f, 8.9f, 5.5f, G.Shared);
        Column("Hedge V12", -12f, 20f, 1f, 7f, 6.7f, 5.5f, G.Shared);
        Column("Hedge V20", -4f, 4f, 1f, 7f, 4.5f, 5.5f, G.Shared);
        Column("Hedge V21", -4f, 12f, 1f, 7f, 2.8f, 3.8f, G.Hard);
        Column("Hedge V23", -4f, 28f, 1f, 7f, 6.7f, 5.5f, G.Shared);
        Column("Hedge V31", 4f, 12f, 1f, 7f, 2.8f, 3.8f, G.Hard);
        Column("Hedge V32", 4f, 20f, 1f, 7f, 5f, 3.8f, G.Hard);
        Column("Hedge V50", 20f, 4f, 1f, 7f, 4.5f, 5.5f, G.Shared);
        Column("Hedge V51", 20f, 12f, 1f, 7f, 4.5f, 5.5f, G.Shared);
        Column("Hedge V52", 20f, 20f, 1f, 7f, 6.7f, 5.5f, G.Shared);
        Column("Hedge V53", 20f, 28f, 1f, 7f, 6.7f, 5.5f, G.Shared);
        Column("Hedge V54", 20f, 36f, 1f, 7f, 7.2f, 3.8f, G.Hard);
        Column("Post P00", -20f, 0f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P01", -20f, 8f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P02", -20f, 16f, 1f, 1f, 6.7f, 7.7f, G.Shared);
        Column("Post P03", -20f, 24f, 1f, 1f, 6.7f, 5.5f, G.Shared);
        Column("Post P04", -20f, 32f, 1f, 1f, 8.9f, 7.7f, G.Shared);
        Column("Post P05", -20f, 40f, 1f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Post P10", -12f, 0f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P11", -12f, 8f, 1f, 1f, 2.8f, 3.8f, G.Hard);
        Column("Post P12", -12f, 16f, 1f, 1f, 6.7f, 7.7f, G.Shared);
        Column("Post P13", -12f, 24f, 1f, 1f, 6.7f, 5.5f, G.Shared);
        Column("Post P14", -12f, 32f, 1f, 1f, 8.9f, 7.7f, G.Shared);
        Column("Post P15", -12f, 40f, 1f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Post P20", -4f, 0f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P21", -4f, 8f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P22", -4f, 16f, 1f, 1f, 6.7f, 7.7f, G.Shared);
        Column("Post P23", -4f, 24f, 1f, 1f, 6.7f, 5.5f, G.Shared);
        Column("Post P24", -4f, 32f, 1f, 1f, 8.9f, 7.7f, G.Shared);
        Column("Post P25", -4f, 40f, 1f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Post P30", 4f, 0f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P31", 4f, 8f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P32", 4f, 16f, 1f, 1f, 5f, 6f, G.Hard);
        Column("Post P33", 4f, 24f, 1f, 1f, 5f, 3.8f, G.Hard);
        Column("Post P34", 4f, 32f, 1f, 1f, 8.9f, 7.7f, G.Shared);
        Column("Post P35", 4f, 40f, 1f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Post P40", 12f, 0f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P41", 12f, 8f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P42", 12f, 16f, 1f, 1f, 6.7f, 7.7f, G.Shared);
        Column("Post P43", 12f, 24f, 1f, 1f, 5f, 3.8f, G.Hard);
        Column("Post P44", 12f, 32f, 1f, 1f, 8.9f, 7.7f, G.Shared);
        Column("Post P45", 12f, 40f, 1f, 1f, 8.9f, 5.5f, G.Shared);
        Column("Post P50", 20f, 0f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P51", 20f, 8f, 1f, 1f, 4.5f, 5.5f, G.Shared);
        Column("Post P52", 20f, 16f, 1f, 1f, 6.7f, 7.7f, G.Shared);
        Column("Post P53", 20f, 24f, 1f, 1f, 6.7f, 5.5f, G.Shared);
        Column("Post P54", 20f, 32f, 1f, 1f, 7.2f, 6f, G.Hard);
        Column("Post P55", 20f, 40f, 1f, 1f, 7.2f, 3.8f, G.Hard);

        // ================= GOAL: a raised glade just north of the maze (6.6 m up). The maze exit is the gap in
        // the north hedge above the far-right cell: gap 4, up 2.2 (double jump).
        Island("Goal", 12f, 49f, 20f, 10f, 6.6f, 3f, G.Shared);

        // ================= SECRET: fall through the hole under the bush in the spawn's back-left corner. A dead
        // straight line of stumps runs diagonally UNDER the maze floor, then two double-jump climbs up to the goal.
        Hex("Secret 01", -18.75f, 1.25f, 3f, -6f, 3f, G.Secret);   // straight under the hole: a 6 m drop
        Hex("Secret 02", -15.71f, 8.29f, 3f, -5.2f, 3f, G.Secret);
        Hex("Secret 03", -12.67f, 15.33f, 3f, -5.2f, 3f, G.Secret);
        Hex("Secret 04", -9.62f, 22.38f, 3f, -4f, 3f, G.Secret);
        Hex("Secret 05", -6.58f, 29.42f, 3f, -3f, 3f, G.Secret);
        Hex("Secret 06", -3.54f, 36.46f, 3f, -1.8f, 3f, G.Secret);
        Hex("Secret 07", -0.5f, 43.5f, 3f, -0.6f, 3f, G.Secret);
        Hex("Secret Climb 1", -0.5f, 47.5f, 3f, 2f, 3f, G.Secret);   // just west of the goal: double jump up
        Hex("Secret Climb 2", -0.5f, 51.5f, 3f, 4.6f, 3f, G.Secret);   // double jump up, then double jump onto the goal

        // ================= Gameplay
        PlayerStart(-15f, 2.5f, 0f);
        Shrine(DoubleJumpShrinePrefab, -13.5f, 6f, 0f, 180f);
        CheckpointAt(-16f, 28f, 2.2f, 8f, 8f);       // easy (cell 0-3)
        CheckpointAt(16f, 12f, 0f, 8f, 8f);          // easy (cell 4-1)
        CheckpointAt(8f, 24f, 5f, 7f, 2f);           // hard (on top of hedge H33)
        PortalGate(16f, 51f, 6.6f, 0f, "Forest_3");

        // ================= Decoration
        Prop("hedge", -18.75f, 1.25f, 0f, 1.4f, 0f);  // the bush over the hole in the spawn's back-left corner (walk into it, fall through)
        Prop("mushrooms", -16f, 36f, 4.4f, 1.5f, 0f);  // the dead end
        Prop("flowers", -8f, 36f, 4.4f, 1.3f, 90f);
        Prop("plant", 16f, 4f, 0f, 1.3f, 0f);
        Prop("grass", -16f, 20f, 2.2f, 1.3f, 0f);
        Tree("tree", 6f, 52f, 6.6f, 2.6f, 0f);
        Tree("tree-pine", 20f, 52f, 6.6f, 2.4f, 90f);
        ForestFloor(-45f, 45f, -25f, 75f);
        FloorTree("tree", -35f, 55f, 9f, 0f);
        FloorTree("tree-pine", 35f, -15f, 10f, 90f);
        FloorTree("tree", 38f, 60f, 8f, 0f);
        FloorTree("tree-pine", -38f, 5f, 9f, 180f);

        return EndScene("Forest_2");
    }

    // ======================================================================================
    // Forest_3 - Ancient Heights: THE MOUNTAIN.
    // Easy S-curves up the front face, hard criss-crosses it, the secret runs up the hidden back of the spine.
    // ======================================================================================
    static string BuildForest3()
    {
        BeginScene("Level_Forest_3_AncientHeights", "AllSkyFree/Cold Sunset/Cold Sunset.mat", new Color(0.64f, 0.64f, 0.74f));

        // ================= SPAWN (Double Jump Shrine) at the west foot of the mountain. Exits: EASY and HARD south-east,
        // SECRET through the bush in the gap of the north wall.
        Island("Spawn", -44f, 0f, 12f, 12f, 0f, 3f, G.Shared);
        Column("Spawn Wall W", -50.4f, -0.1f, 1f, 12f, 3f, 4f, G.Shared);
        Column("Spawn Wall N West", -44.95f, 6.4f, 9.9f, 1f, 3f, 4f, G.Shared);   // stops 2 m short: the bush in the gap hides the secret way

        // ================= THE MOUNTAIN SPINE: a tall ridge running east to the summit. The front (south) face has
        // the easy and hard routes; the back (north) face hides the secret route.
        Column("Spine West", -23f, 0f, 26f, 2f, 12f, 38f, G.Shared);
        Column("Spine Middle", 0f, 0f, 20f, 2f, 18f, 44f, G.Shared);
        Column("Spine East", 20f, 0f, 20f, 2f, 24f, 50f, G.Shared);
        Island("Summit", 38f, 0f, 16f, 20f, 20f, 4f, G.Shared);   // the goal, 20 m up (Dash Shrine and portal)

        // ================= EASY: a big S-curve up the front face: four legs south and north, walled corners, plank
        // bridges along the bottom and top, a double-jump step-up (2.2 m) on every leg.
        Island("E1 Step", -32f, -10f, 6f, 6f, 0.5f, 3f, G.Easy);   // ~3.2 off the spawn corner
        Island("E2 Junction", -30f, -22f, 6f, 6f, 2.7f, 3f, G.Easy);   // gap 6, up 2.2 (double jump). The hard route crosses here too
        Island("E3 Corner", -30f, -34f, 8f, 8f, 2.7f, 3f, G.Easy);   // gap 5
        Column("E3 Wall W", -34.4f, -33.9f, 1f, 8f, 5.2f, 3.5f, G.Easy);
        Column("E3 Backstop", -30.4f, -38.4f, 9f, 1f, 5.7f, 4f, G.Easy);   // turn east
        Plank("E4 Bridge", -20f, -34f, 12f, 3f, 2.7f, G.Easy);
        Island("E5 Corner", -10f, -34f, 8f, 8f, 4.9f, 3f, G.Easy);   // up 2.2 off the bridge (double jump): Checkpoint (easy)
        Column("E5 Backstop", -9.6f, -38.4f, 9f, 1f, 7.9f, 4f, G.Easy);
        Column("E5 Wall E", -5.6f, -33.9f, 1f, 8f, 7.4f, 3.5f, G.Easy);   // turn north
        Island("E6 Step", -10f, -22f, 6f, 6f, 4.9f, 3f, G.Easy);   // gap 5
        Island("E7 Junction", -10f, -10f, 6f, 8f, 7.1f, 3f, G.Easy);   // gap 5, up 2.2 (double jump). The hard route joins here
        Column("E7 Backstop", -10f, -5.6f, 6.2f, 1f, 10.1f, 4f, G.Easy);   // turn east
        Plank("E8 Bridge", 0f, -10f, 14f, 3f, 7.1f, G.Easy);
        Island("E9 Junction", 11f, -10f, 8f, 8f, 9.3f, 3f, G.Easy);   // up 2.2 off the bridge (double jump): Checkpoint (both routes)
        Column("E9 Backstop", 11f, -5.6f, 8.2f, 1f, 12.3f, 4f, G.Easy);   // turn south (the hard route leaves off the far corner)
        Island("E10 Step", 11f, -22f, 6f, 6f, 9.3f, 3f, G.Easy);   // gap 5
        Island("E11 Corner", 11f, -34f, 8f, 8f, 11.5f, 3f, G.Easy);   // gap 5, up 2.2 (double jump): Checkpoint (easy)
        Column("E11 Wall W", 6.6f, -33.9f, 1f, 8f, 14f, 3.5f, G.Easy);
        Column("E11 Backstop", 10.6f, -38.4f, 9f, 1f, 14.5f, 4f, G.Easy);   // turn east
        Plank("E12 Bridge", 21f, -34f, 12f, 3f, 11.5f, G.Easy);
        Island("E13 Corner", 31f, -34f, 8f, 8f, 13.7f, 3f, G.Easy);   // up 2.2 off the bridge (double jump)
        Column("E13 Backstop", 31.4f, -38.4f, 9f, 1f, 16.7f, 4f, G.Easy);
        Column("E13 Wall E", 35.4f, -33.9f, 1f, 8f, 16.2f, 3.5f, G.Easy);   // turn north
        Island("E14 Junction", 31f, -22f, 6f, 6f, 15.9f, 3f, G.Easy);   // gap 5, up 2.2 (double jump). The hard route joins here
        Island("E15 Step", 31f, -13.25f, 6f, 5.5f, 18.1f, 3f, G.Easy);   // gap 3, up 2.2 (double jump), then up 1.9 onto the summit

        // ================= HARD: cuts diagonally across the easy S-curve, criss-crossing it at three junctions:
        // stumps, a crumbling and a blinking platform, 2.6 m double-jump climbs.
        Hex("H1 Stump", -40f, -12.5f, 3f, 1f, 4f, G.Hard);   // gap 5 off the spawn, up 1
        Vanish("H2 Crumble", -36f, -19f, 3f, 3f, 1f, G.Hard);   // ~3.6 diagonal, then gap 1.5 up 1.7 onto E2 Junction
        Hex("H3 Stump", -22f, -15f, 3f, 5.3f, 4f, G.Hard);   // ~4.3 off E2 Junction, up 2.6 (double jump)
        Blink("H4 Blink", -17f, -12f, 3f, 3f, 5.3f, 2.5f, 1.5f, 0f, G.Hard);   // gap 2, then gap 2.5 up 1.8 onto E7 Junction
        Hex("H5 Stump", 19f, -18f, 3f, 11.9f, 4f, G.Hard);   // ~3.5 off E9 Junction's far corner, up 2.6 (double jump)
        Vanish("H6 Crumble", 24f, -24f, 3f, 3f, 11.9f, G.Hard);   // ~3.6 diagonal
        Hex("H7 Stump", 25f, -30.5f, 3f, 14.5f, 4f, G.Hard);   // gap 3.5, up 2.6 (double jump), then ~4.3 up 1.4 onto E14 Junction

        // ================= SECRET: through the bush, then dead straight east along the hidden back of the spine:
        // seven stumps, every gap 5.5, every jump 2.8 m higher (double jump each time).
        Hex("Secret 1", -34f, 8f, 4f, 0.5f, 4f, G.Secret);   // gap 2 off the spawn corner
        Hex("Secret 2", -24.5f, 8f, 4f, 3.3f, 4f, G.Secret);
        Hex("Secret 3", -15f, 8f, 4f, 6.1f, 4f, G.Secret);
        Hex("Secret 4", -5.5f, 8f, 4f, 8.9f, 4f, G.Secret);
        Hex("Secret 5", 4f, 8f, 4f, 11.7f, 4f, G.Secret);
        Hex("Secret 6", 13.5f, 8f, 4f, 14.5f, 4f, G.Secret);
        Hex("Secret 7", 23f, 8f, 4f, 17.3f, 4f, G.Secret);   // then gap 5, up 2.7 onto the summit

        // ================= Gameplay
        PlayerStart(-44f, -3f, 0f);
        Shrine(DoubleJumpShrinePrefab, -47f, 2f, 0f, 90f);
        CheckpointAt(-10f, -34f, 4.9f, 8f, 8f);      // easy (E5 Corner)
        CheckpointAt(11f, -10f, 9.3f, 8f, 8f);       // both routes (E9 Junction)
        CheckpointAt(11f, -34f, 11.5f, 8f, 8f);      // easy (E11 Corner)
        Shrine(DashShrinePrefab, 42f, 6f, 20f, 230f);   // Dash: the ability found in the Forest world
        PortalGate(42f, -4f, 20f, 90f, "MovementTest");

        // ================= Decoration
        Prop("hedge", -39f, 6.4f, 0f, 2.2f, 0f);     // the bush in the gap of the spawn's north wall (walk through it)
        Tree("tree", -48f, -4f, 0f, 2.6f, 0f);
        Prop("flowers", -41f, -4.5f, 0f, 1.2f, 0f);
        Tree("tree-pine", -32f, -36f, 2.7f, 2.2f, 0f);
        Prop("mushrooms", -8f, -36.5f, 4.9f, 1.3f, 0f);
        Tree("tree", 9f, -36f, 11.5f, 2.2f, 90f);
        Prop("plant", 33f, -36f, 13.7f, 1.3f, 0f);
        Tree("tree-pine", 44f, 8f, 20f, 2.6f, 0f);
        Tree("tree", 36f, -7f, 20f, 2.4f, 0f);
        ForestFloor(-60f, 56f, -48f, 20f);
        FloorTree("tree", -50f, -40f, 9f, 0f);
        FloorTree("tree-pine", 50f, -40f, 10f, 90f);
        FloorTree("tree", 0f, 15f, 9f, 0f);
        FloorTree("tree-pine", -55f, 15f, 8f, 180f);

        return EndScene("Forest_3");
    }
}
#endif
