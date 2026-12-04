#if UNITY_EDITOR
using UnityEngine;

// Layouts for the three Cliffs levels (World 3). Built by CliffLevelBuilder.cs
// (Tools > Hardcore Parkour > Build Cliff Levels). Change the designs here, not in the scenes.
//
// Numbers: x = left/right, z = forward, "top" = height of the walking surface. All in metres.
// Gaps in the comments are edge to edge.
//
// TEAM RULE: CLIFFS levels must REQUIRE DASH (DashAbility, Q). By this world the player has Sprint and
// Double Jump too, and in the open those reach ~19 m, so a plain long gap can't force a dash. Instead every
// route (easy, hard and secret) has a DASH TUNNEL: a pit inside a rock tunnel whose roof is only 2.2 m above
// the floor. The low roof stops you jumping high, so, from PlayerMovement (jumpForce 8, gravity -20,
// sprint 12, CharacterController 2 m tall):
//   sprint + jump + double jump, no dash:   about 6 m at best  (the pits are 7.2 m or more)
//   sprint + jump + double jump + dash:     about 9.5 m        (easy pits 7.2 m, hard 8 m, secret 7.5 m)
//   walking + jump + double jump + dash:    about 7.5 m        (so: take a run-up, sprinting)
// Best way across: sprint, jump, double jump, then press Q. Tunnel floors stick 2 m out of each end, so you
// never have to jump up while still under the roof. Lamps light every tunnel and cave.
// The layouts were also checked so that no other way round reaches the goal without a dash.
// Every spawn has a Sprint, a Double Jump and a Dash shrine, so the levels work from Level Select too.
//
// Like the Ice and Forest levels, every Cliffs level has three ways to the goal, and the easy way is never the fast way:
//   EASY    long and twisty: ledges, rope bridges and walled corners, double-jump step-ups. Jumps at most ~70%.
//   HARD    shorter: rock pillars, crumbling and blinking blocks, the widest dash pit. Jumps up to ~85%.
//   SECRET  the fastest and straightest: a cave with a hidden doorway, climbing in double-jump steps.
// Each level has its own shape:
//   Cliffs_1  THE CANYON: a narrow canyon running north. Easy zig-zags up ledges on both walls over rope bridges;
//             hard hops pillars up the middle; the secret cave runs straight up INSIDE the west wall.
//   Cliffs_2  THE CLIFF FACE: a sheer cliff with sea stacks in front. Easy climbs three tiers of ledges and
//             boardwalks across the face; hard hops the sea stacks; the secret cave runs straight behind the face.
//   Cliffs_3  THE MESAS: a valley of mesas split by a tall rock spine. Easy winds through the east half, hard
//             zig-zags up the west half, the secret runs straight through the spine and up a shaft to the summit.
public static partial class CliffLevelBuilder
{
    // ======================================================================================
    // Cliffs_1 - THE CANYON.
    // Easy zig-zags up ledges and rope bridges, hard hops pillars up the middle, the secret cave runs inside the west wall.
    // ======================================================================================
    static string BuildCliffs1()
    {
        BeginScene("Level_Cliffs_1_TheCanyon", "AllSkyFree/Epic_GloriousPink/Epic_GloriousPink.mat", new Color(0.86f, 0.72f, 0.66f));

        // ================= THE CANYON. A deep, narrow canyon running north. Spawn on the ledge at its south end,
        // goal on the lookout that closes its north end, 12 m up. Both canyon walls are 16 m tall: too tall to climb.
        Rock("Spawn Ledge", 0f, 4f, 24f, 8f, 0f, 18f, G.Shared);
        Rock("South Wall", 0f, -2f, 24f, 4f, 4f, 22f, G.Shared);
        Rock("Lookout", 0f, 102f, 24f, 12f, 12f, 30f, G.Shared);   // the goal
        Rock("North Wall", 0f, 110f, 24f, 4f, 16f, 34f, G.Shared);

        // West canyon wall, in two layers with the secret cave running between them (x -17.5 .. -14.5).
        Rock("West Wall Outer", -18.75f, 54f, 2.5f, 116f, 16f, 34f, G.Shared);
        Rock("West Wall Inner S", -13.25f, -1f, 2.5f, 6f, 16f, 34f, G.Shared);
        Rock("West Wall Door S", -13.25f, 3.5f, 2.5f, 3f, 16f, 13.4f, G.Shared);   // lintel over the cave door (hidden behind the rocks)
        Rock("Cave Door S Floor", -13.25f, 3.5f, 2.5f, 3f, 0f, 18f, G.Secret);
        Rock("West Wall Inner", -13.25f, 51.5f, 2.5f, 93f, 16f, 34f, G.Shared);
        Rock("West Wall Door N", -13.25f, 99.5f, 2.5f, 3f, 16f, 1.4f, G.Shared);   // lintel over the cave's exit onto the lookout
        Rock("Cave Door N Floor", -13.25f, 99.5f, 2.5f, 3f, 12f, 30f, G.Secret);
        Rock("West Wall Inner N", -13.25f, 106.5f, 2.5f, 11f, 16f, 34f, G.Shared);

        // East canyon wall. The easy route's tunnel cuts through a buttress of it (z 44 .. 58).
        Rock("East Wall S", 16f, 20f, 8f, 48f, 16f, 34f, G.Shared);
        Rock("East Wall N", 16f, 85f, 8f, 54f, 16f, 34f, G.Shared);
        Rock("East Wall Mid", 16.75f, 51f, 6.5f, 14f, 16f, 34f, G.Shared);

        // ================= EASY: up the ledges on the canyon walls, zig-zagging across on rope bridges, through the
        // tunnel in the east buttress (dash the pit), back across and up the west wall to the lookout.
        Ledge("E1 Ledge", -10.5f, 14f, 3f, 12f, 0f, G.Easy);
        Ledge("E2 Ledge", -10.5f, 26f, 3f, 8f, 2.2f, G.Easy);   // gap 2, up 2.2 (double jump)
        Bridge("E3 Rope Bridge", 0f, 28f, 18f, 3f, 2.2f, G.Easy);
        Ledge("E4 Ledge", 10.5f, 30f, 3f, 10f, 2.2f, G.Easy);
        Ledge("E5 Ledge", 10.5f, 39.5f, 3f, 5f, 4.4f, G.Easy);   // gap 2, up 2.2 (double jump)
        // Easy tunnel through the east buttress. Checkpoint on its far floor.
        Rock("ET Floor A", 10.5f, 44.7f, 3f, 5.4f, 4.4f, 22.4f, G.Easy);
        Rock("ET Floor B", 10.5f, 57.3f, 3f, 5.4f, 4.4f, 22.4f, G.Easy);   // DASH GAP 7.2 m under a 2.2 m roof
        Rock("ET Wall L", 8.25f, 51f, 1.5f, 14f, 6.6f, 24.6f, G.Shared);
        Rock("ET Wall R", 12.75f, 51f, 1.5f, 14f, 6.6f, 24.6f, G.Shared);
        Rock("ET Roof", 10.5f, 51f, 6f, 14f, 16f, 9.4f, G.Shared);   // 2.2 m above the tunnel floor: too low to jump the pit, dash it
        Lamp(10.5f, 51f, 6.3f);
        Ledge("E6 Ledge", 10.5f, 66f, 3f, 10f, 6.6f, G.Easy);   // gap 1, up 2.2 (double jump)
        Bridge("E7 Rope Bridge", 0f, 65.5f, 18f, 3f, 6.6f, G.Easy);
        Ledge("E8 Ledge", -10.5f, 68f, 3f, 10f, 6.6f, G.Easy);
        Ledge("E9 Ledge", -10.5f, 78f, 3f, 6f, 8.8f, G.Easy);   // gap 2, up 2.2 (double jump)
        Ledge("E10 Ledge", -10.5f, 87f, 3f, 8f, 11f, G.Easy);   // gap 2, up 2.2 (double jump), then gap 5 up 1 onto the lookout

        // ================= HARD: straight up the middle of the canyon on rock pillars and crumbling / blinking
        // slabs, over both rope bridges, and through the tunnel in the rock fin in the middle (dash the wider pit).
        Rock("H1 Pillar", -2f, 12.5f, 3f, 3f, 2.4f, 20.4f, G.Hard);   // gap 3, up 2.4 (double jump)
        Rock("H2 Pillar", 3f, 19f, 3f, 3f, 4.8f, 22.8f, G.Hard);   // gap 4, up 2.4 (double jump)
        Vanish("H3 Crumble", -1f, 24f, 2.5f, 2.5f, 7.2f, G.Hard);   // gap 2.6, up 2.4 (double jump)
        Rock("H4 Pillar", 2f, 32.5f, 3f, 3f, 8f, 26f, G.Hard);   // over the first bridge: gap 5.75, up 0.8
        // Hard tunnel through the rock fin in the middle of the canyon.
        Rock("HT Floor A", 0f, 38.5f, 3f, 5f, 8f, 26f, G.Hard);
        Rock("HT Floor B", 0f, 51.5f, 3f, 5f, 8f, 26f, G.Hard);   // DASH GAP 8 m under a 2.2 m roof
        Rock("HT Wall L", -2.25f, 45f, 1.5f, 14f, 10.2f, 28.2f, G.Shared);
        Rock("HT Wall R", 2.25f, 45f, 1.5f, 14f, 10.2f, 28.2f, G.Shared);
        Rock("HT Roof", 0f, 45f, 6f, 14f, 12.5f, 2.3f, G.Shared);   // 2.2 m above the tunnel floor: too low to jump the pit, dash it
        Lamp(0f, 45f, 9.9f);
        Rock("H5 Pillar", -2f, 57f, 3f, 3f, 10.4f, 28.4f, G.Hard);   // gap 3.5, up 2.4 (double jump). Checkpoint (hard)
        Blink("H6 Blink", 2f, 61.5f, 3f, 2.5f, 12f, 2.5f, 1.5f, 0f, G.Hard);   // gap 2, up 1.6 (double jump)
        Rock("H7 Pillar", -1f, 70f, 3f, 3f, 12.4f, 30.4f, G.Hard);   // over the second bridge: gap 5.75, up 0.4
        Vanish("H8 Crumble", 2f, 78f, 2.5f, 2.5f, 12.4f, G.Hard);   // gap 5.25
        Rock("H9 Pillar", -1f, 86.5f, 3f, 3f, 12.4f, 30.4f, G.Hard);   // gap 5.5, then gap 8 onto the lookout

        // ================= SECRET: the rocks in the spawn's west corner hide a door into a cave INSIDE the west
        // canyon wall. It runs dead straight north, climbing in double-jump steps, with one low pit to dash,
        // and comes out on the lookout. Lamps light the way.
        Rock("C0 Cave Floor", -16f, 7f, 3f, 10f, 0f, 18f, G.Secret);   // the cave entrance
        Rock("C0 Cave Roof", -16f, 7f, 3f, 10f, 16f, 10.4f, G.Shared);
        Lamp(-16f, 7f, 4.5f);
        Rock("C1 Cave Floor", -16f, 17f, 3f, 10f, 2.2f, 20.2f, G.Secret);   // up 2.2 (double jump)
        Rock("C1 Cave Roof", -16f, 17f, 3f, 10f, 16f, 8.2f, G.Shared);
        Lamp(-16f, 17f, 6.7f);
        Rock("C2 Cave Floor", -16f, 27f, 3f, 10f, 4.4f, 22.4f, G.Secret);   // up 2.2 (double jump)
        Rock("C2 Cave Roof", -16f, 27f, 3f, 10f, 16f, 6f, G.Shared);
        Lamp(-16f, 27f, 8.9f);
        Rock("C3 Cave Floor A", -16f, 34f, 3f, 4f, 4.4f, 22.4f, G.Secret);
        Rock("C3 Cave Floor B", -16f, 45.75f, 3f, 4.5f, 4.4f, 22.4f, G.Secret);   // DASH GAP 7.5 m under a 2.2 m roof. Checkpoint (secret)
        Rock("C3 Cave Roof", -16f, 39.25f, 3f, 14.5f, 16f, 9.4f, G.Shared);   // 2.2 m above the cave floor: dash the pit. It stops 1.5 m short of the next step so you can jump up
        Lamp(-16f, 40f, 6.3f);
        Rock("C4 Cave Floor", -16f, 53f, 3f, 10f, 6.6f, 24.6f, G.Secret);   // up 2.2 (double jump)
        Rock("C4 Cave Roof", -16f, 53f, 3f, 10f, 16f, 3.8f, G.Shared);
        Lamp(-16f, 53f, 8.9f);
        Rock("C5 Cave Floor", -16f, 63f, 3f, 10f, 8.8f, 26.8f, G.Secret);   // up 2.2 (double jump)
        Rock("C5 Cave Roof", -16f, 63f, 3f, 10f, 16f, 1.6f, G.Shared);
        Lamp(-16f, 63f, 11.1f);
        Rock("C6 Cave Floor", -16f, 73f, 3f, 10f, 11f, 29f, G.Secret);   // up 2.2 (double jump)
        Rock("C6 Cave Roof", -16f, 73f, 3f, 10f, 16f, 1.4f, G.Shared);
        Lamp(-16f, 73f, 13.3f);
        Rock("C7 Cave Floor", -16f, 89.5f, 3f, 23f, 12f, 30f, G.Secret);   // up 1, out through the door on the right
        Rock("C7 Cave Roof", -16f, 89.5f, 3f, 23f, 16f, 1.4f, G.Shared);
        Lamp(-16f, 89.5f, 14.3f);
        Rock("Cave End", -16f, 106.5f, 3f, 11f, 16f, 34f, G.Shared);
        Rock("Cave Start", -16f, -1f, 3f, 6f, 16f, 34f, G.Shared);

        // ================= Gameplay
        PlayerStart(0f, 3f, 0f);
        Shrines(8f, 4f, 0f, 270f);                   // Sprint, Double Jump and Dash shrines in a row
        Sign("DASH = Q", -5f, 6.5f, 0f, 0f, new Color(1f, 0.55f, 0.2f));
        CheckpointAt(10.5f, 57.3f, 4.4f, 3f, 5.4f);  // easy (after its tunnel)
        CheckpointAt(-10.5f, 68f, 6.6f, 3f, 10f);    // easy (E8 Ledge)
        CheckpointAt(-2f, 57f, 10.4f, 3f, 3f);       // hard (H5 Pillar)
        CheckpointAt(-16f, 45.75f, 4.4f, 3f, 4.5f);  // secret (after the cave's pit)
        PortalGate(0f, 104f, 12f, 0f, "Cliffs_2");

        // ================= Decoration
        Prop("rocks", -11f, 3.5f, 0f, 2.8f, 0f);     // the boulders hiding the cave door (no collider: walk through them)
        Prop("stones", -10.6f, 1.6f, 0f, 2.2f, 90f);
        Prop("rocks", -10.8f, 5.4f, 0f, 2.2f, 180f);
        Tree("tree-pine-small", -7f, 1.5f, 0f, 2.4f, 0f);
        Prop("plant", 10.5f, 33f, 2.2f, 1.2f, 0f);
        Prop("stones", -10.5f, 24.5f, 2.2f, 1.2f, 0f);
        Prop("plant", -10.5f, 71.5f, 6.6f, 1.2f, 90f);
        Prop("rocks", -10.5f, 89.5f, 11f, 1.4f, 0f);
        Tree("tree-pine", 8f, 106f, 12f, 2.6f, 0f);
        Tree("tree-pine-small", -8f, 106f, 12f, 2.4f, 90f);
        Prop("rocks", 9f, 98.5f, 12f, 1.8f, 0f);
        Prop("flag", 3.5f, 104f, 12f, 1.6f, 0f);
        CanyonFloor(-20f, 20f, -4f, 112f);

        return EndScene("Cliffs_1");
    }

    // ======================================================================================
    // Cliffs_2 - THE CLIFF FACE.
    // Easy climbs three tiers along the face, hard hops the sea stacks, the secret cave runs behind the face.
    // ======================================================================================
    static string BuildCliffs2()
    {
        BeginScene("Level_Cliffs_2_TheCliffFace", "AllSkyFree/Deep Dusk/Deep Dusk.mat", new Color(0.74f, 0.64f, 0.64f));

        // ================= THE CLIFF FACE. A sheer sandstone cliff (26 m tall) with its face along z = 0, facing south.
        // Spawn on the beach ledge at its foot (west end), goal on the high ledge at the east end, 15.4 m up.
        // Sea stacks stand out in front of it.
        Rock("Beach Ledge", -50f, -5f, 20f, 10f, 0f, 18f, G.Shared);   // spawn
        Rock("High Ledge", 48f, -5f, 16f, 10f, 15.4f, 33.4f, G.Shared);   // the goal
        Rock("Cliff W", -53.5f, 10f, 17f, 20f, 26f, 44f, G.Shared);
        Rock("Cliff E", 53.5f, 10f, 17f, 20f, 26f, 44f, G.Shared);
        Rock("Cliff Skin", 0f, 0.75f, 84f, 1.5f, 26f, 44f, G.Shared);   // the front 1.5 m of the cliff (the secret cave runs right behind it)
        Rock("Cliff Back", 0f, 12.25f, 90f, 15.5f, 26f, 44f, G.Shared);

        // ================= EASY: three tiers of ledges and boardwalks along the face: east, back west, east again.
        // The first tier ends in a gallery cut into the face with a pit to dash.
        Ledge("E1 Ledge", -34f, -1.5f, 12f, 3f, 0f, G.Easy);
        Ledge("E2 Ledge", -22f, -1.5f, 8f, 3f, 2.2f, G.Easy);   // gap 2, up 2.2 (double jump)
        Bridge("E3 Boardwalk", -12f, -1.5f, 12f, 3f, 2.2f, G.Easy);
        Ledge("E4 Ledge", -2f, -1.5f, 8f, 3f, 2.2f, G.Easy);
        Ledge("E5 Ledge", 7f, -1.5f, 6f, 3f, 4.4f, G.Easy);   // gap 2, up 2.2 (double jump)
        // Easy gallery: a tunnel cut into the cliff face, open at both ends.
        Rock("EG Floor A", 12.7f, -3f, 5.4f, 3f, 4.4f, 22.4f, G.Easy);
        Rock("EG Floor B", 25.3f, -3f, 5.4f, 3f, 4.4f, 22.4f, G.Easy);   // DASH GAP 7.2 m under a 2.2 m roof
        Rock("EG Wall L", 19f, -5.25f, 14f, 1.5f, 6.6f, 24.6f, G.Shared);
        Rock("EG Wall R", 19f, -0.75f, 14f, 1.5f, 6.6f, 24.6f, G.Shared);
        Rock("EG Roof", 19f, -3f, 14f, 6f, 8.1f, 1.5f, G.Shared);   // 2.2 m above the tunnel floor: too low to jump the pit, dash it
        Lamp(19f, -3f, 6.3f);
        Ledge("E6 Ledge", 31f, -1.5f, 6f, 3f, 6.6f, G.Easy);   // up 2.2 (double jump)
        Ledge("E7 Ledge", 37f, -1.5f, 6f, 3f, 8.8f, G.Easy);   // up 2.2 (double jump): turn back west
        Ledge("E8 Ledge", 29f, -1.5f, 6f, 3f, 11f, G.Easy);   // gap 2, up 2.2 (double jump)
        Bridge("E9 Boardwalk", 16f, -1.5f, 20f, 3f, 11f, G.Easy);
        Ledge("E10 Ledge", 2f, -1.5f, 8f, 3f, 11f, G.Easy);   // Checkpoint (easy)
        Ledge("E11 Ledge", -7f, -1.5f, 6f, 3f, 13.2f, G.Easy);   // gap 2, up 2.2 (double jump): turn back east
        Ledge("E12 Ledge", 1f, -1.5f, 6f, 3f, 15.4f, G.Easy);   // gap 2, up 2.2 (double jump)
        Bridge("E13 Boardwalk", 11f, -1.5f, 14f, 3f, 15.4f, G.Easy);
        Ledge("E14 Ledge", 21f, -1.5f, 6f, 3f, 15.4f, G.Easy);
        Bridge("E15 Boardwalk", 32f, -1.5f, 16f, 3f, 15.4f, G.Easy);   // onto the high ledge

        // ================= HARD: out over the water on the sea stacks, through the arch in the big stack (dash the
        // wider pit), and up the last stacks to the high ledge. Its stacks stay out of reach of the easy ledges.
        Rock("H1 Stack", -34f, -14f, 3f, 3f, 2.6f, 20.6f, G.Hard);   // gap 5.1, up 2.6 (double jump)
        Rock("H2 Stack", -26f, -18f, 3f, 3f, 5.2f, 23.2f, G.Hard);   // gap 5.1, up 2.6 (double jump)
        Vanish("H3 Crumble", -19f, -15f, 2.5f, 2.5f, 7.7f, G.Hard);   // gap 4.8, up 2.5 (double jump)
        // The arch: a tunnel through the biggest sea stack.
        Rock("HA Floor A", -11.5f, -14f, 5f, 3f, 7.7f, 25.7f, G.Hard);
        Rock("HA Floor B", 1.5f, -14f, 5f, 3f, 7.7f, 25.7f, G.Hard);   // DASH GAP 8 m under a 2.2 m roof
        Rock("HA Wall L", -5f, -16.25f, 14f, 1.5f, 9.9f, 27.9f, G.Shared);
        Rock("HA Wall R", -5f, -11.75f, 14f, 1.5f, 9.9f, 27.9f, G.Shared);
        Rock("HA Roof", -5f, -14f, 14f, 6f, 12f, 2.1f, G.Shared);   // 2.2 m above the tunnel floor: too low to jump the pit, dash it
        Lamp(-5f, -14f, 9.6f);
        Rock("H4 Stack", 8f, -14f, 3f, 3f, 10.1f, 28.1f, G.Hard);   // gap 2.5, up 2.4 (double jump)
        Blink("H5 Blink", 15f, -16f, 3f, 3f, 12.5f, 2.5f, 1.5f, 0f, G.Hard);   // gap 4, up 2.4 (double jump)
        Rock("H6 Stack", 23f, -13f, 3f, 3f, 12.5f, 30.5f, G.Hard);   // gap 6.5. Checkpoint (hard)
        Vanish("H7 Crumble", 31f, -15f, 2.5f, 2.5f, 14.9f, G.Hard);   // gap 5.25, up 2.4 (double jump)
        Rock("H8 Stack", 37f, -12f, 2.5f, 2.5f, 15.4f, 33.4f, G.Hard);   // gap 3.5, then gap 1.75 onto the high ledge

        // ================= SECRET: the door in the cliff behind the boulders on the beach. A cave runs straight east
        // just behind the cliff face, climbing in double-jump steps, with one low pit to dash, and comes out on the
        // high ledge. Lamps light the way.
        Rock("Door W Lintel", -43.5f, 0.75f, 3f, 1.5f, 26f, 23.4f, G.Shared);
        Rock("Door W Floor", -43.5f, 0.75f, 3f, 1.5f, 0f, 18f, G.Secret);
        Rock("Door E Lintel", 43.5f, 0.75f, 3f, 1.5f, 26f, 8f, G.Shared);
        Rock("Door E Floor", 43.5f, 0.75f, 3f, 1.5f, 15.4f, 33.4f, G.Secret);
        Rock("S0 Cave Floor", -40.5f, 3f, 9f, 3f, 0f, 18f, G.Secret);
        Rock("S0 Cave Roof", -40.5f, 3f, 9f, 3f, 26f, 20.4f, G.Shared);
        Lamp(-40.5f, 3f, 3.7f);
        Rock("S1 Cave Floor", -31.5f, 3f, 9f, 3f, 2.2f, 20.2f, G.Secret);   // up 2.2 (double jump)
        Rock("S1 Cave Roof", -31.5f, 3f, 9f, 3f, 26f, 18.2f, G.Shared);
        Lamp(-31.5f, 3f, 5.9f);
        Rock("S2 Cave Floor", -22.5f, 3f, 9f, 3f, 4.4f, 22.4f, G.Secret);   // up 2.2 (double jump)
        Rock("S2 Cave Roof", -22.5f, 3f, 9f, 3f, 26f, 16f, G.Shared);
        Lamp(-22.5f, 3f, 8.1f);
        Rock("S3 Cave Floor", -11.5f, 3f, 13f, 3f, 6.6f, 24.6f, G.Secret);
        Rock("S4 Cave Floor", 11.5f, 3f, 9f, 3f, 8.8f, 26.8f, G.Secret);   // up 2.2 (double jump)
        Rock("S4 Cave Roof", 11.5f, 3f, 9f, 3f, 26f, 11.6f, G.Shared);
        Lamp(11.5f, 3f, 12.5f);
        Rock("S5 Cave Floor", 20.5f, 3f, 9f, 3f, 11f, 29f, G.Secret);   // up 2.2 (double jump)
        Rock("S5 Cave Roof", 20.5f, 3f, 9f, 3f, 26f, 9.4f, G.Shared);
        Lamp(20.5f, 3f, 14.7f);
        Rock("S6 Cave Floor", 29.5f, 3f, 9f, 3f, 13.2f, 31.2f, G.Secret);   // up 2.2 (double jump)
        Rock("S6 Cave Roof", 29.5f, 3f, 9f, 3f, 26f, 7.2f, G.Shared);
        Lamp(29.5f, 3f, 16.9f);
        Rock("S7 Cave Floor", 39.5f, 3f, 11f, 3f, 15.4f, 33.4f, G.Secret);   // up 2.2 (double jump)
        Rock("S7 Cave Roof", 39.5f, 3f, 11f, 3f, 26f, 8f, G.Shared);
        Lamp(39.5f, 3f, 17.7f);
        Rock("S3 Cave Roof", -13.5f, 3f, 9f, 3f, 26f, 13.8f, G.Shared);
        Lamp(-13.5f, 3f, 10.3f);
        Rock("SD Cave Floor B", 4.75f, 3f, 4.5f, 3f, 6.6f, 24.6f, G.Secret);   // DASH GAP 7.5 m under a 2.2 m roof. Checkpoint (secret)
        Rock("SD Cave Roof", -1.75f, 3f, 14.5f, 3f, 26f, 17.2f, G.Shared);   // 2.2 m above the floor: dash the pit. Stops 1.5 m short of the next step
        Lamp(-1.75f, 3f, 8.5f);

        // ================= Gameplay
        PlayerStart(-52f, -6f, 0f);
        Shrines(-54f, -2f, 0f, 180f);                // Sprint, Double Jump and Dash shrines in a row
        Sign("DASH = Q", -48f, -1.5f, 0f, 0f, new Color(1f, 0.55f, 0.2f));
        CheckpointAt(2f, -1.5f, 11f, 8f, 3f);        // easy (E10 Ledge)
        CheckpointAt(23f, -13f, 12.5f, 3f, 3f);      // hard (H6 Stack)
        CheckpointAt(4.75f, 3f, 6.6f, 4.5f, 3f);     // secret (after the cave's pit)
        PortalGate(52f, -5f, 15.4f, 90f, "Cliffs_3");

        // ================= Decoration
        Prop("rocks", -43.5f, -1f, 0f, 2.8f, 0f);    // the boulders hiding the cave door (no collider: walk through them)
        Prop("stones", -42f, -2f, 0f, 2.2f, 90f);
        Tree("tree-pine", -46.8f, -1.6f, 0f, 2.6f, 0f);
        Tree("tree-pine-small", -58f, -8f, 0f, 2.4f, 0f);
        Prop("stones", -57f, -3f, 0f, 1.6f, 90f);
        Prop("plant", -34f, -1.5f, 0f, 1.2f, 0f);
        Prop("rocks", 31f, -1.5f, 6.6f, 1.2f, 0f);
        Prop("plant", -7f, -1.5f, 13.2f, 1.2f, 90f);
        Prop("rocks", 21f, -1.5f, 15.4f, 1.2f, 0f);
        Tree("tree-pine", 54f, -8.5f, 15.4f, 2.6f, 0f);
        Tree("tree-pine-small", 47f, -8.5f, 15.4f, 2.2f, 90f);
        Prop("flag", 55f, -1.5f, 15.4f, 1.6f, 0f);
        CanyonFloor(-62f, 62f, -25f, 20f);

        return EndScene("Cliffs_2");
    }

    // ======================================================================================
    // Cliffs_3 - THE MESAS.
    // Easy winds through the east half, hard zig-zags up the west half, the secret runs inside the spine.
    // ======================================================================================
    static string BuildCliffs3()
    {
        BeginScene("Level_Cliffs_3_TheMesas", "AllSkyFree/Cartoon Base BlueSky/Day_BlueSky_Nothing.mat", new Color(0.86f, 0.78f, 0.66f));

        // ================= THE MESAS. A valley of flat-topped mesas split down the middle by THE SPINE, a 26 m rock
        // ridge. Spawn on the south mesa, goal on the summit mesa at the north end of the spine, 17.6 m up.
        // The easy route winds through the east half, the hard route through the west half, the secret through the spine.
        Rock("Spawn Mesa", 0f, -40f, 14f, 10f, 0f, 18f, G.Shared);
        Rock("Summit Mesa", 0f, 40f, 14f, 10f, 17.6f, 35.6f, G.Shared);   // the goal
        Rock("Spine W", -3f, 0f, 3f, 70f, 26f, 44f, G.Shared);
        Rock("Spine E", 3f, 0f, 3f, 70f, 26f, 44f, G.Shared);

        // ================= EASY: a long S through the east half: east along the south, north through the tunnel in
        // the arch mesa (dash the pit), back west, north, east, then west over the last bridge to the summit.
        Rock("E1 Mesa", 12f, -38f, 8f, 8f, 2.2f, 20.2f, G.Easy);   // gap 1, up 2.2 (double jump)
        Bridge("E2 Bridge", 22f, -38f, 12f, 3f, 2.2f, G.Easy);
        Rock("E3 Mesa", 33f, -38f, 10f, 10f, 2.2f, 20.2f, G.Easy);
        Rock("E3 Wall S", 33f, -42.7f, 10.2f, 0.8f, 4.7f, 3.5f, G.Easy);
        Rock("E3 Wall E", 37.7f, -37.6f, 0.8f, 9.4f, 4.7f, 3.5f, G.Easy);
        Rock("E4 Mesa", 38f, -24f, 8f, 8f, 4.4f, 22.4f, G.Easy);   // gap 5, up 2.2 (double jump)
        // The arch mesa: a tunnel straight through it.
        Rock("ET Floor A", 38f, -17.2f, 3f, 5.6f, 4.4f, 22.4f, G.Easy);
        Rock("ET Floor B", 38f, -4.6f, 3f, 5.2f, 4.4f, 22.4f, G.Easy);   // DASH GAP 7.2 m under a 2.2 m roof
        Rock("ET Wall L", 35.75f, -11f, 1.5f, 14f, 6.6f, 24.6f, G.Shared);
        Rock("ET Wall R", 40.25f, -11f, 1.5f, 14f, 6.6f, 24.6f, G.Shared);
        Rock("ET Roof", 38f, -11f, 6f, 14f, 12f, 5.4f, G.Shared);   // 2.2 m above the tunnel floor: too low to jump the pit, dash it
        Lamp(38f, -10.8f, 6.3f);
        Rock("E5 Mesa", 38f, 4f, 8f, 8f, 6.6f, 24.6f, G.Easy);   // gap 2, up 2.2 (double jump)
        Rock("E5 Wall E", 41.7f, 3.6f, 0.8f, 7.4f, 9.1f, 3.5f, G.Easy);
        Rock("E5 Wall N", 38f, 7.7f, 8.2f, 0.8f, 9.1f, 3.5f, G.Easy);
        Bridge("E6 Bridge", 25f, 4f, 18f, 3f, 6.6f, G.Easy);
        Rock("E7 Mesa", 12f, 4f, 8f, 8f, 6.6f, 24.6f, G.Easy);   // Checkpoint (easy)
        Rock("E8 Mesa", 12f, 15f, 6f, 6f, 8.8f, 26.8f, G.Easy);   // gap 4, up 2.2 (double jump)
        Rock("E9 Mesa", 12f, 25f, 6f, 6f, 11f, 29f, G.Easy);   // gap 4, up 2.2 (double jump)
        Bridge("E10 Bridge", 22f, 25f, 14f, 3f, 11f, G.Easy);
        Rock("E11 Mesa", 34f, 25f, 10f, 10f, 11f, 29f, G.Easy);
        Rock("E11 Wall E", 38.7f, 25f, 0.8f, 10.2f, 13.5f, 3.5f, G.Easy);
        Rock("E12 Mesa", 34f, 36f, 6f, 6f, 13.2f, 31.2f, G.Easy);   // gap 3, up 2.2 (double jump)
        Rock("E13 Mesa", 25f, 40f, 6f, 6f, 15.4f, 33.4f, G.Easy);   // gap 3, up 2.2 (double jump)
        Bridge("E14 Bridge", 15f, 40f, 14f, 3f, 15.4f, G.Easy);   // then gap 1, up 2.2 (double jump) onto the summit

        // ================= HARD: zig-zags up the west half on rock pillars, a crumbling and a blinking block, and
        // through the narrow arch (dash the wider pit).
        Rock("H1 Pillar", -10f, -30f, 3f, 3f, 2.4f, 20.4f, G.Hard);   // gap 3.8, up 2.4 (double jump)
        Rock("H2 Pillar", -18f, -24f, 3f, 3f, 4.8f, 22.8f, G.Hard);   // gap 5.8, up 2.4 (double jump)
        Vanish("H3 Crumble", -24f, -17f, 2.5f, 2.5f, 7.2f, G.Hard);   // gap 5.35, up 2.4 (double jump)
        // The narrow arch.
        Rock("HT Floor A", -26f, -11.5f, 3f, 5f, 7.2f, 25.2f, G.Hard);
        Rock("HT Floor B", -26f, 1.5f, 3f, 5f, 7.2f, 25.2f, G.Hard);   // DASH GAP 8 m under a 2.2 m roof
        Rock("HT Wall L", -28.25f, -5f, 1.5f, 14f, 9.4f, 27.4f, G.Shared);
        Rock("HT Wall R", -23.75f, -5f, 1.5f, 14f, 9.4f, 27.4f, G.Shared);
        Rock("HT Roof", -26f, -5f, 6f, 14f, 14f, 4.6f, G.Shared);   // 2.2 m above the tunnel floor: too low to jump the pit, dash it
        Lamp(-26f, -5f, 9.1f);
        Rock("H4 Pillar", -22f, 8f, 3f, 3f, 9.6f, 27.6f, G.Hard);   // gap 2.7, up 2.4 (double jump)
        Blink("H5 Blink", -14f, 14f, 3f, 3f, 12f, 2.5f, 1.5f, 0f, G.Hard);   // gap 5.8, up 2.4 (double jump)
        Rock("H6 Pillar", -20f, 22f, 3f, 3f, 12f, 30f, G.Hard);   // gap 5.8. Checkpoint (hard)
        Vanish("H7 Crumble", -14f, 28f, 2.5f, 2.5f, 14.4f, G.Hard);   // gap 4.6, up 2.4 (double jump)
        Rock("H8 Pillar", -11f, 36f, 2.5f, 2.5f, 16.8f, 34.8f, G.Hard);   // gap 5.5, up 2.4 (double jump), then gap 2.75 onto the summit

        // ================= SECRET: the doorway in the south end of the spine, behind the boulders and the pine. A cave
        // runs dead straight north INSIDE the spine, climbing in double-jump steps with one low pit to dash, and comes
        // up a shaft right onto the summit. Lamps light the way.
        Rock("Spine Door", 0f, -34.5f, 3f, 1f, 26f, 23.4f, G.Shared);   // lintel over the doorway
        Rock("K0 Cave Floor", 0f, -31f, 3f, 8f, 0f, 18f, G.Secret);
        Rock("K0 Cave Roof", 0f, -30.5f, 3f, 7f, 26f, 20.4f, G.Shared);
        Lamp(0f, -30.5f, 4f);
        Rock("K1 Cave Floor", 0f, -23f, 3f, 8f, 2.2f, 20.2f, G.Secret);   // up 2.2 (double jump)
        Rock("K1 Cave Roof", 0f, -23f, 3f, 8f, 26f, 18.2f, G.Shared);
        Lamp(0f, -23f, 6.2f);
        Rock("K2 Cave Floor", 0f, -15f, 3f, 8f, 4.4f, 22.4f, G.Secret);   // up 2.2 (double jump)
        Rock("K2 Cave Roof", 0f, -15f, 3f, 8f, 26f, 16f, G.Shared);
        Lamp(0f, -15f, 8.4f);
        Rock("K3 Cave Floor", 0f, -5f, 3f, 12f, 6.6f, 24.6f, G.Secret);
        Rock("K4 Cave Floor", 0f, 17f, 3f, 8f, 8.8f, 26.8f, G.Secret);   // up 2.2 (double jump)
        Rock("K4 Cave Roof", 0f, 17f, 3f, 8f, 26f, 11.6f, G.Shared);
        Lamp(0f, 17f, 12.8f);
        Rock("K5 Cave Floor", 0f, 24f, 3f, 6f, 11f, 29f, G.Secret);   // up 2.2 (double jump)
        Rock("K5 Cave Roof", 0f, 24f, 3f, 6f, 26f, 9.4f, G.Shared);
        Lamp(0f, 24f, 15f);
        Rock("K6 Cave Floor", 0f, 29f, 3f, 4f, 13.2f, 31.2f, G.Secret);   // up 2.2 (double jump)
        Rock("K6 Cave Roof", 0f, 29f, 3f, 4f, 26f, 7.2f, G.Shared);
        Lamp(0f, 29f, 17.2f);
        Rock("K7 Cave Floor", 0f, 33f, 3f, 4f, 15.4f, 33.4f, G.Secret);   // up 2.2 (double jump)
        Rock("K7 Cave Roof", 0f, 32.25f, 3f, 2.5f, 26f, 5f, G.Shared);   // stops 1.5 m short of the summit: jump up the shaft
        Lamp(0f, 32.25f, 19.4f);
        Rock("K3 Cave Roof", 0f, -8f, 3f, 6f, 26f, 13.8f, G.Shared);
        Lamp(0f, -8f, 10f);
        Rock("KD Cave Floor B", 0f, 10.75f, 3f, 4.5f, 6.6f, 24.6f, G.Secret);   // DASH GAP 7.5 m under a 2.2 m roof. Checkpoint (secret)
        Rock("KD Cave Roof", 0f, 3.25f, 3f, 16.5f, 26f, 17.2f, G.Shared);   // 2.2 m above the floor: dash the pit. Stops 1.5 m short of the next step
        Rock("KD Shaft Roof", 0f, 12.25f, 3f, 1.5f, 26f, 13.8f, G.Shared);
        Lamp(0f, 4.5f, 8.5f);

        // ================= Gameplay
        PlayerStart(0f, -43f, 0f);
        Shrines(-5f, -40f, 0f, 90f);                 // Sprint, Double Jump and Dash shrines in a row
        Sign("DASH = Q", 4.5f, -38.5f, 0f, 0f, new Color(1f, 0.55f, 0.2f));
        CheckpointAt(12f, 4f, 6.6f, 8f, 8f);         // easy (E7 Mesa)
        CheckpointAt(-20f, 22f, 12f, 3f, 3f);        // hard (H6 Pillar)
        CheckpointAt(0f, 10.75f, 6.6f, 3f, 4.5f);    // secret (after the cave's pit)
        PortalGate(0f, 42f, 17.6f, 0f, "MainMenu");  // the end of the game (for now): back to the main menu

        // ================= Decoration
        Prop("rocks", -0.8f, -36f, 0f, 2.8f, 0f);    // the boulders hiding the doorway in the spine (walk through them)
        Prop("rocks", 1f, -36.3f, 0f, 2.4f, 90f);
        Tree("tree-pine", 2.6f, -36.8f, 0f, 2.6f, 0f);
        Prop("stones", 5f, -44f, 0f, 1.6f, 0f);
        Prop("plant", 33f, -40f, 2.2f, 1.3f, 0f);
        Tree("tree-pine-small", 30f, -35f, 2.2f, 2.2f, 0f);
        Prop("rocks", 9.5f, 1.5f, 6.6f, 1.4f, 0f);
        Tree("tree-pine-small", 35f, 28f, 11f, 2.2f, 90f);
        Prop("plant", 12f, 27f, 11f, 1.2f, 0f);
        Tree("tree-pine", 5f, 44f, 17.6f, 2.6f, 0f);
        Tree("tree-pine-small", -5.5f, 43.5f, 17.6f, 2.2f, 0f);
        Prop("flag", -5f, 37f, 17.6f, 1.6f, 0f);
        CanyonFloor(-30f, 45f, -45f, 45f);

        return EndScene("Cliffs_3");
    }
}
#endif
