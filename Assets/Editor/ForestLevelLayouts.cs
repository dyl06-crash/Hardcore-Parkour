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
//   Forest_2  THE FALLEN GIANT: a hollow tree lies across a ravine. Easy dips into the ravine and weaves under
//             the trunk twice; hard runs along the top of the trunk round its bark stubs; the secret runs
//             straight THROUGH the hollow trunk (its opening is hidden behind the bushes at the roots).
//   Forest_3  TREETOP NETWORK: giant trees linked by branches at different heights. Easy loops round the edge
//             on wide bridges; hard zig-zags through the middle over the easy bridge; the secret climbs round
//             the back of the Elder Tree and runs straight along the highest branch.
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
    // Forest_2 - Hollow Grove: THE FALLEN GIANT.
    // Easy weaves under the fallen trunk, hard runs along its top, the secret runs straight through it.
    // ======================================================================================
    static string BuildForest2()
    {
        BeginScene("Level_Forest_2_HollowGrove", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.8f, 0.74f, 0.64f));

        // ================= WEST BANK (spawn, Double Jump Shrine). A giant hollow tree has fallen across the ravine,
        // roots on this side, crown on the far (east) bank. Its trunk is 72 m long and climbs 7 m from end to end.
        Island("West Bank", -48f, 0f, 16f, 20f, 0f, 4f, G.Shared);

        // The root ball: a tall knot of roots round the trunk's open end. The opening is hidden behind two bushes.
        Column("Root Floor", -38f, 0f, 4f, 5f, 0f, 1.5f, G.Secret);   // the floor of the hidden opening, level with the bank
        Column("Root N", -38f, 4.25f, 4f, 3.5f, 9f, 10.5f, G.Shared);
        Column("Root S", -38f, -4.25f, 4f, 3.5f, 9f, 10.5f, G.Shared);
        Column("Root Cap", -38f, 0f, 4f, 5f, 9f, 3f, G.Shared);   // the opening under it is 6 m tall

        // The trunk, in four 18 m sections, each 2.4 m higher than the last. Every section is a hollow tube:
        // a floor, two side walls and a roof, with a 5 x 6 m tunnel inside. A short rim seals each step in the roof.
        // A bark stub in the middle of each roof is too tall to jump, so the hard route has to go round it.
        Column("Log Floor 1", -27f, 0f, 18f, 5f, 0f, 1.5f, G.Secret);   // inside floor
        Column("Log Wall N 1", -27f, 3.25f, 18f, 1.5f, 6f, 7.5f, G.Shared);
        Column("Log Wall S 1", -27f, -3.25f, 18f, 1.5f, 6f, 7.5f, G.Shared);
        Column("Log Roof 1", -27f, 0f, 18f, 8f, 7.5f, 1.5f, G.Hard);   // the top of the trunk (hard route)
        Column("Bark Stub 1", -27f, 0f, 1f, 8f, 12f, 4.5f, G.Hard);   // 4.5 m tall: go round it
        Column("Log Floor 2", -9f, 0f, 18f, 5f, 2.4f, 1.5f, G.Secret);   // inside floor: up 2.4 from the section before (double jump)
        Column("Log Wall N 2", -9f, 3.25f, 18f, 1.5f, 8.4f, 7.5f, G.Shared);
        Column("Log Wall S 2", -9f, -3.25f, 18f, 1.5f, 8.4f, 7.5f, G.Shared);
        Column("Log Roof 2", -9f, 0f, 18f, 8f, 9.9f, 1.5f, G.Hard);   // the top of the trunk (hard route)
        Column("Log Rim 1", -18f, 0f, 1f, 5f, 8.4f, 0.9f, G.Shared);
        Column("Bark Stub 2", -9f, 0f, 1f, 8f, 14.4f, 4.5f, G.Hard);   // 4.5 m tall: go round it
        Column("Log Floor 3", 9f, 0f, 18f, 5f, 4.8f, 1.5f, G.Secret);   // inside floor: up 2.4 from the section before (double jump)
        Column("Log Wall N 3", 9f, 3.25f, 18f, 1.5f, 10.8f, 7.5f, G.Shared);
        Column("Log Wall S 3", 9f, -3.25f, 18f, 1.5f, 10.8f, 7.5f, G.Shared);
        Column("Log Roof 3", 9f, 0f, 18f, 8f, 12.3f, 1.5f, G.Hard);   // the top of the trunk (hard route)
        Column("Log Rim 2", 0f, 0f, 1f, 5f, 10.8f, 0.9f, G.Shared);
        Column("Bark Stub 3", 9f, 0f, 1f, 8f, 16.8f, 4.5f, G.Hard);   // 4.5 m tall: go round it
        Column("Log Floor 4", 27f, 0f, 18f, 5f, 7.2f, 1.5f, G.Secret);   // inside floor: up 2.4 from the section before (double jump)
        Column("Log Wall N 4", 27f, 3.25f, 18f, 1.5f, 13.2f, 7.5f, G.Shared);
        Column("Log Wall S 4", 27f, -3.25f, 18f, 1.5f, 13.2f, 7.5f, G.Shared);
        Column("Log Roof 4", 27f, 0f, 18f, 8f, 14.7f, 1.5f, G.Hard);   // the top of the trunk (hard route)
        Column("Log Rim 3", 18f, 0f, 1f, 5f, 13.2f, 0.9f, G.Shared);
        Column("Bark Stub 4", 27f, 0f, 1f, 8f, 19.2f, 4.5f, G.Hard);   // 4.5 m tall: go round it

        // ================= EAST BANK (goal, 9.6 m up), where the crown of the tree came down.
        Island("East Bank", 48f, 0f, 16f, 20f, 9.6f, 4f, G.Shared);

        // ================= EASY: down into the ravine on the south side, under the trunk to the north side, back
        // under it to the south, then up through the fallen crown to the east bank. Double-jump climbs on the way up.
        Island("E1 Ledge", -46f, -16f, 8f, 6f, -1.5f, 3f, G.Easy);   // gap 3, down 1.5
        Island("E2 Ledge", -36f, -17f, 6f, 6f, -3.7f, 3f, G.Easy);   // gap 3, down 2.2
        Island("E3 Hollow", -36f, -29f, 6f, 6f, -5.9f, 3f, G.Easy);   // gap 6, down 2.2: the bottom of the ravine
        Plank("E4 Root Bridge", -27f, -29f, 12f, 3f, -5.9f, G.Easy);
        Island("E5 Hollow", -17f, -29f, 8f, 8f, -5.9f, 3f, G.Easy);   // Checkpoint (easy)
        Island("E6 Step", -17f, -17f, 6f, 6f, -3.7f, 3f, G.Easy);   // gap 5, up 2.2 (double jump)
        Plank("E7 Under Bridge", -15f, -4f, 3f, 20f, -3.7f, G.Easy);   // under the trunk (4.6 m of headroom)
        Island("E8 Step", -12f, 12f, 8f, 8f, -1.5f, 3f, G.Easy);   // gap 2, up 2.2 (double jump)
        Island("E9 Step", -1f, 12f, 6f, 6f, 0.7f, 3f, G.Easy);   // gap 4, up 2.2 (double jump)
        Plank("E10 Bridge", 7f, 12f, 10f, 3f, 0.7f, G.Easy);
        Island("E11 Corner", 16f, 12f, 8f, 8f, 0.7f, 3f, G.Easy);   // Checkpoint (easy)
        Plank("E12 Under Bridge", 16.5f, 1f, 3f, 14f, 0.7f, G.Easy);   // back under the trunk (2.6 m of headroom)
        Island("E13 Step", 17f, -12f, 8f, 8f, 2.9f, 3f, G.Easy);   // gap 2, up 2.2 (double jump)
        Island("E14 Branch", 27f, -12f, 6f, 6f, 5.1f, 3f, G.Easy);   // gap 3, up 2.2 (double jump): the fallen crown
        Hex("E15 Branch", 34f, -13f, 3f, 7.3f, 4f, G.Easy);   // gap 2.5, up 2.2 (double jump), then ~4.7 up 2.3 onto the east bank

        // ================= HARD: up the roots onto the trunk and along its top, round a bark stub on every section
        // (a crumbling, a blinking and two stump detours), a double-jump climb at every section, then a drop onto
        // the east bank.
        Hex("H1 Root", -38f, 8.5f, 3f, 2.4f, 4f, G.Hard);   // off the bank's corner, up 2.4 (double jump)
        Hex("H2 Root", -32f, 9.5f, 2.5f, 4.8f, 4f, G.Hard);   // gap 3, up 2.4 (double jump), then gap 4.25 up 2.7 onto the trunk
        Vanish("H3 Crumble", -27f, -11.5f, 2f, 3f, 6.3f, G.Hard);   // round stub 1 on the south side: gap 6, down 1.2, then gap 6 up 1.2 back on
        Hex("H4 Branch", -9f, 11.5f, 2.5f, 8.7f, 4f, G.Hard);   // round stub 2 on the north side: gap 6, down 1.2, then gap 6 up 1.2 back on
        Blink("H5 Blink", 9f, -11.5f, 2.5f, 3f, 11.1f, 2.5f, 1.5f, 0f, G.Hard);   // round stub 3 on the south side: gap 6, down 1.2, then gap 6 up 1.2 back on
        Hex("H6 Branch", 27f, 11.5f, 2.5f, 13.5f, 4f, G.Hard);   // round stub 4 on the north side: gap 6, down 1.2, then gap 6 up 1.2 back on. Then off the end: gap 4, down 5.1

        // ================= Gameplay
        PlayerStart(-50f, 0f, 0f);
        Shrine(DoubleJumpShrinePrefab, -53f, 5f, 0f, 90f);
        CheckpointAt(-17f, -29f, -5.9f, 8f, 8f);     // easy (E5 Hollow)
        CheckpointAt(16f, 12f, 0.7f, 8f, 8f);        // easy (E11 Corner)
        CheckpointAt(-14f, 0f, 9.9f, 7f, 8f);        // hard (on top of trunk section 2)
        PortalGate(52f, 0f, 9.6f, 90f, "Forest_3");

        // ================= Decoration
        Prop("hedge", -41f, -1.3f, 0f, 2.6f, 0f);    // the two bushes hiding the trunk's open end (walk through them)
        Prop("hedge", -41f, 1.3f, 0f, 2.6f, 0f);
        Tree("tree", -53f, -7f, 0f, 2.6f, 0f);
        Tree("tree-pine", -53f, 8f, 0f, 2.4f, 90f);
        Prop("mushrooms", -45f, -8.5f, 0f, 1.3f, 0f);
        Prop("plant", -36f, -31f, -5.9f, 1.3f, 0f);
        Prop("mushrooms", -19f, -32f, -5.9f, 1.4f, 90f);
        Prop("grass", 18f, 15f, 0.7f, 1.3f, 0f);
        Prop("mushrooms", -31f, 2.5f, 7.5f, 1.2f, 0f);  // on top of the trunk
        Prop("plant", 4f, -2.5f, 12.3f, 1.2f, 0f);
        Tree("tree", 54f, -8f, 9.6f, 2.6f, 0f);
        Tree("tree-pine", 54f, 8f, 9.6f, 2.4f, 90f);
        Prop("flowers", 44f, 7f, 9.6f, 1.3f, 0f);
        ForestFloor(-70f, 70f, -45f, 30f);
        FloorTree("tree", -60f, -30f, 9f, 0f);
        FloorTree("tree-pine", -5f, 25f, 10f, 90f);
        FloorTree("tree", 30f, -35f, 8f, 0f);
        FloorTree("tree-pine", 62f, 22f, 9f, 180f);

        return EndScene("Forest_2");
    }

    // ======================================================================================
    // Forest_3 - Ancient Heights: TREETOP NETWORK.
    // Easy loops round the edge, hard zig-zags through the middle, the secret runs along the highest branch.
    // ======================================================================================
    static string BuildForest3()
    {
        BeginScene("Level_Forest_3_AncientHeights", "AllSkyFree/Cold Sunset/Cold Sunset.mat", new Color(0.64f, 0.64f, 0.74f));

        // ================= SPAWN GLADE (Double Jump Shrine). A forest of giant trees; the goal is the canopy of the
        // Crown Tree, 17.6 m up on the far (east) side. Every tree top is linked by branches at a different height.
        Island("Spawn Glade", -44f, 0f, 14f, 14f, 0f, 4f, G.Shared);

        // ================= EASY: south and round the long way, tree to tree over wide branch bridges (with bark
        // rails), UNDER the hard route's branch, then north UNDER the secret branch and back east to the Crown Tree.
        Island("E1 Step", -38f, -12f, 6f, 6f, 2.2f, 3f, G.Easy);   // gap 2, up 2.2 (double jump)
        Island("E2 Oak", -30f, -22f, 10f, 10f, 4.4f, 2f, G.Easy);   // gap 2, up 2.2 (double jump)
        Column("E2 Oak Trunk", -30f, -22f, 3f, 3f, 2.4f, 16.4f, G.Shared);
        Plank("E3 Branch Bridge", -16f, -22f, 18f, 3f, 4.4f, G.Easy);
        Column("E3 Rail", -16f, -23.75f, 18f, 0.5f, 5.6f, 1.5f, G.Easy);   // a bark rail, flush with the bottom of the branch
        Island("E4 Beech", -2f, -22f, 10f, 10f, 4.4f, 2f, G.Easy);
        Column("E4 Beech Trunk", -2f, -22f, 3f, 3f, 2.4f, 16.4f, G.Shared);
        Hex("E5 Stump", 8f, -30f, 3f, 6.6f, 4f, G.Easy);   // gap 3.8, up 2.2 (double jump)
        Island("E6 Elm", 18f, -26f, 8f, 8f, 8.8f, 2f, G.Easy);   // gap 4.5, up 2.2 (double jump). Checkpoint (easy)
        Column("E6 Elm Trunk", 18f, -26f, 3f, 3f, 6.8f, 20.8f, G.Shared);
        Column("E6 Wall S", 18f, -29.7f, 8.2f, 0.8f, 11.3f, 3.5f, G.Easy);
        Column("E6 Wall E", 21.7f, -25.7f, 0.8f, 7.2f, 11.3f, 3.5f, G.Easy);
        Plank("E7 Branch Bridge", 18f, -13.5f, 3f, 17f, 8.8f, G.Easy);   // under the hard route's branch (3.3 m of headroom)
        Column("E7 Rail", 19.75f, -13.5f, 0.5f, 17f, 10f, 1.5f, G.Easy);   // a bark rail, flush with the bottom of the branch
        Island("E8 Heart Tree", 18f, 0f, 10f, 10f, 8.8f, 2f, G.Easy);
        Column("E8 Heart Tree Trunk", 18f, 0f, 4f, 4f, 6.8f, 20.8f, G.Shared);
        Column("E8 Wall E", 22.7f, 0f, 0.8f, 10.2f, 11.3f, 3.5f, G.Easy);
        Plank("E9 Branch Bridge", 15f, 7.5f, 3f, 5f, 8.8f, G.Easy);   // under the secret branch (4.1 m of headroom)
        Island("E9 Knot", 13f, 13f, 6f, 6f, 8.8f, 3f, G.Easy);
        Island("E10 Ash", 2f, 23f, 8f, 8f, 11f, 2f, G.Easy);   // gap 5, up 2.2 (double jump)
        Column("E10 Ash Trunk", 2f, 23f, 3f, 3f, 9f, 23f, G.Shared);
        Plank("E11 Branch Bridge", 16f, 23f, 20f, 3f, 11f, G.Easy);
        Column("E11 Rail", 16f, 24.75f, 20f, 0.5f, 12.2f, 1.5f, G.Easy);   // a bark rail, flush with the bottom of the branch
        Island("E12 Maple", 31f, 23f, 10f, 10f, 11f, 2f, G.Easy);   // Checkpoint (easy)
        Column("E12 Maple Trunk", 31f, 23f, 3f, 3f, 9f, 23f, G.Shared);
        Column("E12 Wall N", 31f, 27.7f, 10.2f, 0.8f, 13.5f, 3.5f, G.Easy);
        Column("E12 Wall E", 35.7f, 23.9f, 0.8f, 6.8f, 13.5f, 3.5f, G.Easy);
        Island("E13 Knot", 42f, 16f, 4f, 4f, 13.2f, 3f, G.Easy);   // gap 4, up 2.2 (double jump)
        Hex("E14 Stump", 46f, 10f, 3f, 15.4f, 4f, G.Easy);   // gap 2.5, up 2.2 (double jump), then gap 1.5 up 2.2 onto the Crown Tree

        // ================= HARD: a zig-zag straight through the middle on small stumps, a crumbling and a blinking
        // platform, every hop a double-jump climb, and a high branch OVER the easy route.
        Hex("H1 Stump", -30f, 3f, 3f, 2.4f, 4f, G.Hard);   // gap 5.5, up 2.4 (double jump)
        Vanish("H2 Crumble", -22f, -4f, 3f, 3f, 4.8f, G.Hard);   // gap 6.4, up 2.4 (double jump)
        Island("H3 Birch", -12f, 2f, 6f, 6f, 7.2f, 2f, G.Hard);   // gap 6.5, up 2.4 (double jump). Checkpoint (hard)
        Column("H3 Birch Trunk", -12f, 2f, 3f, 3f, 5.2f, 19.2f, G.Shared);
        Blink("H4 Blink", -2f, -6f, 3f, 3f, 9.6f, 2.5f, 1.5f, 0f, G.Hard);   // gap 6.5, up 2.4 (double jump)
        Hex("H5 Stump", 6f, -12f, 2.5f, 12f, 4f, G.Hard);   // gap 5.9, up 2.4 (double jump)
        Plank("H6 High Branch", 18f, -12f, 14f, 2f, 12.4f, G.Hard);   // over the easy bridge; 3.6 m above it, too high to double jump onto
        Vanish("H7 Crumble", 31f, -6f, 3f, 3f, 14.8f, G.Hard);   // gap 5.7, up 2.4 (double jump), then gap 2.5 up 2.8 onto the Crown Tree

        // ================= SECRET: the bush on the stub beside the Elder Tree (north-east corner of the glade) hides a
        // ledge. Ledges climb round the BACK of the trunk to its canopy, then the highest branch runs dead straight
        // east, over the hard route and the easy route, to the Crown Tree.
        Ledge("S1 Stub", -36.5f, 11f, 2f, 3f, 2.2f, G.Secret);   // gap 2.5, up 2.2 (double jump), hidden in the bush
        Column("Elder Trunk", -33f, 11f, 5f, 5f, 6.8f, 20.8f, G.Shared);
        Island("Elder Tree", -33f, 11f, 5f, 5f, 8.8f, 2f, G.Secret);
        Ledge("S2 Stub", -33f, 14.5f, 3f, 2f, 4.4f, G.Secret);   // round the back: up 2.2 (double jump)
        Ledge("S3 Stub", -29.5f, 14.5f, 2f, 2f, 6.6f, G.Secret);   // up 2.2 (double jump), then up 2.2 onto the Elder Tree
        Plank("S4 High Branch", -17f, 8f, 22f, 2f, 11f, G.Secret);   // gap 2.5, up 2.2 (double jump)
        Plank("S5 High Branch", 6f, 8f, 18f, 2f, 13.2f, G.Secret);   // gap 3, up 2.2 (double jump)
        Plank("S6 High Branch", 25f, 8f, 16f, 2f, 15.4f, G.Secret);   // gap 2, up 2.2 (double jump), then gap 2 up 2.2 onto the Crown Tree

        // ================= THE CROWN TREE (goal)
        Island("Crown Tree", 42f, 0f, 14f, 14f, 17.6f, 2f, G.Shared);
        Column("Crown Tree Trunk", 42f, 0f, 5f, 5f, 15.6f, 29.6f, G.Shared);

        // ================= Gameplay
        PlayerStart(-46f, -2f, 0f);
        Shrine(DoubleJumpShrinePrefab, -48f, 3f, 0f, 90f);
        CheckpointAt(18f, -26f, 8.8f, 8f, 8f);       // easy (E6 Elm)
        CheckpointAt(31f, 23f, 11f, 10f, 10f);       // easy (E12 Maple)
        CheckpointAt(-12f, 2f, 7.2f, 6f, 6f);        // hard (H3 Birch)
        Shrine(DashShrinePrefab, 47f, -5f, 17.6f, 230f);   // Dash: the ability found in the Forest world
        PortalGate(43f, 1f, 17.6f, 90f, "Cliffs_1");   // on to the Cliffs world

        // ================= Decoration
        Prop("hedge", -36.5f, 11f, 2.2f, 2.4f, 0f);  // the bush on the stub beside the Elder Tree (jump into it)
        Tree("tree-pine", -49f, -5f, 0f, 2.6f, 0f);
        Prop("flowers", -40f, -5f, 0f, 1.2f, 0f);
        Prop("mushrooms", -31.5f, 12.5f, 8.8f, 1.2f, 0f);
        Tree("tree", -33f, -25f, 4.4f, 2.2f, 0f);
        Prop("plant", -5f, -25.5f, 4.4f, 1.3f, 90f);
        Prop("mushrooms", 16f, -28.5f, 8.8f, 1.3f, 0f);
        Tree("tree", 21f, 3.5f, 8.8f, 2.2f, 90f);
        Tree("tree-pine", -0.5f, 25.5f, 11f, 2.2f, 0f);
        Prop("grass", 33f, 25.5f, 11f, 1.3f, 0f);
        Tree("tree-pine", 47f, 5f, 17.6f, 2.6f, 0f);
        ForestFloor(-60f, 56f, -40f, 36f);
        FloorTree("tree", -50f, -32f, 9f, 0f);
        FloorTree("tree-pine", 48f, -30f, 10f, 90f);
        FloorTree("tree", -20f, 28f, 9f, 0f);
        FloorTree("tree-pine", 50f, 32f, 8f, 180f);

        return EndScene("Forest_3");
    }
}
#endif
