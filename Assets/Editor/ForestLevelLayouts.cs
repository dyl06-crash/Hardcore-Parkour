#if UNITY_EDITOR
using UnityEngine;

// Layouts for the three Forest levels (World 2). Built by ForestLevelBuilder.cs
// (Tools > Hardcore Parkour > Build Forest Levels). Change the designs here, not in the scenes.
//
// Numbers: x = left/right, z = forward, "top" = height of the walking surface. All in metres.
// Gaps in the comments are edge to edge.
//
// Abilities: the Forest world's LevelLoadout gives Sprint + Double Jump. Forest_3 ends with the Dash shrine.
// Jump limits from PlayerMovement (jumpForce 8, gravity -20, walk 7, sprint 12) + DoubleJumpAbility:
//   single jump: 1.6 m high, ~5.6 m across walking / ~9.6 m sprinting (flat)
//   double jump: ~3.2 m high, ~19 m across at a sprint (flat, timed for distance). Each level's header has its table.
//
// TEAM RULE: FOREST levels must REQUIRE DOUBLE JUMP. Every route (easy, hard and secret) has climbs that no
// single jump (or sprint jump) can reach.
//
// Like the Ice levels, every Forest level has three ways to the goal, and the harder the way, the faster it is:
//   EASY    (blue sign) long and twisty: islands, plank bridges, double-jump step-ups. The smallest jumps.
//   HARD    (red sign)  shorter: stumps, crumbling and blinking platforms, long sprint + double-jump gaps.
//   SECRET  (no signs)  the fastest and the hardest, behind a hidden entrance.
// Unsigned MEDIUM crossovers (where a level has them) sit between easy and hard in time and difficulty.
// Each level has its own shape:
//   Forest_1  THE ELDER TREE: a giant trunk right in front of the spawn splits the routes. Easy loops east round the
//             Lookout Oak, hard runs west over stumps; the secret goes through a tunnel under the Elder Tree (hidden by
//             the hedge on the Root Lip) and straight down a lane of low snags.
//   Forest_2  HOLLOW GROVE: a hollow tree fallen across a ravine. Easy dips into the ravine on the south side, hard
//             runs along the trunk's top (the thorn leap, the bramble stub), the secret runs straight THROUGH the trunk.
//   Forest_3  ANCIENT HEIGHTS: three giant trees in a row. Easy goes round the south and down through the forest,
//             hard runs through the middle round the Heart Tree, the secret runs dead straight along narrow branch
//             planks. The Dash shrine stands on the Crown Tree before the portal.
public static partial class ForestLevelBuilder
{
    // ======================================================================================
    // Forest_1 - Canopy Trail: THE ELDER TREE.
    // World 2, level 1 (the gentlest Forest level). Loadout: Sprint + Double Jump (EndScene writes it; no shrine).
    // Clear blue day. Tree-top islands and stumps high over the forest floor (-26), with a giant Elder Tree
    // (a 20 x 22 m trunk on two root flares, 16 m tall) standing right in front of the spawn. It blocks the
    // view and the straight line north, so the routes fork round it. Three signs at the spawn, all on screen at
    // the start and not hiding each other: a double-jump reminder (10-27 deg right of the view axis),
    // <-- HARD (30-45 deg left) and EASY --> (30-45 deg right).
    //
    //   EASY   (blue sign, east) a long loop of tree-top islands and rope-railed plank bridges round the
    //          Lookout Oak. Every rise is 2.2 m (double jump), every gap is short: the biggest required jump is
    //          5 m up 2.2 (57% of a WALKING double jump, 33% at sprint). 165 m: 13.9-14.0 s perfect with sprint +
    //          double jump; 13.7-13.8 s with the optional E13 -> goal SE corner jump (9.2 m flat, 48%).
    //   HARD   (red sign, west) a straight run of stumps, branch stubs and one crumbling platform. Sprint + double
    //          jump gaps of 60-71% of reach (biggest: 13.6 m flat and 15.65 m down 2.2, both 71%; ~75% from real
    //          take-off and landing spots). 122 m: 10.3 s perfect on the 71% line (10.1-10.2 s pushing 75%+):
    //          24.5-27% faster than easy.
    //   SECRET (no signs) the hedge on the low Root Lip between the two root flares hides a pit and a tunnel that
    //          runs straight under the Elder Tree. Out of the tunnel's back, a dead-straight lane of low snags runs
    //          to the goal's south lip: 15 m and 15.5 m flat (78% / 81% of the 19.2 m sprint+DJ reach), then two
    //          9.5 m climbs of 2.8 m (73% of the 13.0 m reach, 88% of the double-jump height). 103 m dead straight:
    //          8.74 s perfect, 13-15% faster than hard, with the hardest jumps in the level. Frame-checked against
    //          PlayerMovement's update order: the climbs' double-jump window is 0.17 s at 30 fps and 0.23 s at
    //          60 fps (the old +3.0 climbs were impossible at 30 fps).
    //          Hidden: from the spawn eye the hedge (1.68 m tall on the 1 m lip) covers the pit and the tunnel mouth
    //          (the sight line is >= 3.4 m high at the mouth, which tops out at 1.8 m); the root flares hide the nook
    //          from E1 and H1-H3. Fair hints: a green glow comes from behind the hedge and lights the trunk face over
    //          the nook (visible over the hedge from the spawn), the same green glow and a mushroom clump mark the
    //          tunnel's exit step (seen from H3), and from the hard route's H3-H5 you can see the snag
    //          lane (and drop onto it: those crossovers are slower than both hard and secret and keep the secret's
    //          78-81% jumps). The lane sits 2.8-7.8 m below everything else, so nothing climbs out of it onto a shortcut.
    //   MEDIUM (unsigned) on the easy loop: E6 Rest -> E8 Corner skips E7 with an 11.2 m flat jump (58% of reach):
    //          ~0.25 s faster than easy (~13.4-13.8 s). In between easy and hard in both time and difficulty.
    //
    // Every route needs Double Jump: every easy/hard rise is 2.2 m (> 1.6 single-jump apex, 1.9 with the 0.3 step
    // offset), hard's H1 -> H2 is 12.8 m flat (> 9.6 m sprint single jump + 0.5 edge), and the secret needs 15 m
    // flat and two +2.8 climbs. Checked lines: no line is both easier and faster than hard (every easy-family line
    // with jumps <= 71% of reach takes >= 13.3 s); hard -> secret and easy -> secret crossovers are slower than the
    // secret and hard and keep the secret's jumps; easy and hard are 29 m+ apart.
    // Gaps are edge to edge. "Reach" = sprint (12 m/s) + double jump: flat 19.2 m, up 2.2 15.0 m, up 2.8 13.0 m,
    // down 2.2 22.1 m. Walking double jump: up 2.2 8.7 m, flat 11.2 m, down 2.2 12.9 m.
    // Sound: LevelPolish adds the Forest music and Kenney footsteps; every bridge/plank keeps "Bridge" in its name so
    // it plays the wood steps, the islands and stumps play grass.
    // ======================================================================================
    static string BuildForest1()
    {
        BeginScene("Level_Forest_1_CanopyTrail", "AllSkyFree/Cartoon Base BlueSky/Day_BlueSky_Nothing.mat", new Color(0.7f, 0.82f, 0.74f));

        Color easyBlue = new Color(0.45f, 0.8f, 1f);     // same blue as the Ice levels' SafeColor
        Color hardRed = new Color(1f, 0.45f, 0.35f);     // same red as the Ice levels' FastColor
        Color djGreen = new Color(0.55f, 1f, 0.55f);     // the Practice level's double-jump sign colour
        Color warmGlow = new Color(1f, 0.78f, 0.5f);

        // ================= SPAWN: the Spawn Crown, a wide tree-top island at the foot of the Elder Tree.
        Island("Spawn Crown", 0f, -0.5f, 16f, 11f, 0f, 4f, G.Shared);            // x -8..8, z -6..5
        Barrier("Spawn Crown Trunk", 0f, -0.5f, 3f, 2.6f, -3.8f, 22.2f, G.Shared);   // trunk under the island (top hidden inside it)

        // ================= THE ELDER TREE: two root flares, then a solid trunk with a low tunnel through it.
        // The Root Lip is a deliberately LOW barrier (1 m): you hop over it into the hidden pit behind the hedge.
        // It is layer 0, so you can't jump off it; a double jump from it only reaches 2.6 m (nothing up there).
        // It is 1.3 m deep so the 1.26 m deep hedge sits fully on it (no floating underside seen from the spawn).
        Barrier("Root Lip", 0f, 5.65f, 4f, 1.3f, 1f, 27f, G.Shared);             // x -2..2, z 5..6.3
        Barrier("Elder Root W", -6f, 9f, 8f, 8f, 6.4f, 32.4f, G.Shared);          // x -10..-2, z 5..13 (4.2 m above H1/E1)
        Barrier("Elder Root E", 6f, 9f, 8f, 8f, 6.4f, 32.4f, G.Shared);           // x 2..10
        Barrier("Elder Trunk W", -6f, 24f, 8f, 22f, 16f, 42f, G.Shared);          // z 13..35
        Barrier("Elder Trunk E", 6f, 24f, 8f, 22f, 16f, 42f, G.Shared);
        Barrier("Elder Trunk Roof", 0f, 24f, 4f, 22f, 16f, 14.2f, G.Shared);      // over the tunnel: bottom at 1.8 (3 m headroom over the -1.2 floor)

        // ================= GOAL: the Old Crown, behind the Elder Tree. x -7..7, z 96.5..108.5.
        // Named "...Rim" so LevelPolish scatters no props on it: the south lip (where hard and secret land) and the
        // east edge (where easy lands) stay clear. Its decoration is hand-placed on the back half below.
        Island("Old Crown Rim", 0f, 102.5f, 14f, 12f, 4.4f, 4f, G.Shared);
        Barrier("Old Crown Trunk", 0f, 102.5f, 3f, 2.8f, 0.6f, 26.6f, G.Shared);

        // ================= EASY: the long loop east and round the Lookout Oak (blue sign).
        // The east loop (E2-E11) runs 6 m further east than the first draft: +12 m of path (+1.0 s), so hard is a
        // clear 24.5-27% faster than a perfect sprint + double-jump easy run.
        Island("E1 Step", 16f, -0.5f, 6f, 6f, 2.2f, 3f, G.Easy);                  // gap 5, up 2.2 (double jump: 57% of walking DJ, 33% at sprint)
        Plank("E2 Bridge", 27f, -0.5f, 16f, 3f, 2.2f, G.Easy);                     // walk east (x 19..35)
        Island("E3 Bend", 38f, -0.5f, 6f, 6f, 2.2f, 3f, G.Easy);                  // walk, turn north
        Island("E4 Step", 38f, 10f, 6f, 6f, 4.4f, 3f, G.Easy);                    // gap 4.5, up 2.2 (double jump, 52% of walking DJ)
        Plank("E5 Bridge", 38f, 20.5f, 3f, 15f, 4.4f, G.Easy);                     // walk
        Island("E6 Rest", 38f, 32f, 8f, 8f, 4.4f, 3f, G.Easy);                    // walk: checkpoint (easy)
        Barrier("E6 Rest Trunk", 38f, 32f, 2.4f, 2.4f, 1.6f, 27.6f, G.Easy);
        Island("E7 Hop", 38f, 45f, 6f, 6f, 4.4f, 3f, G.Easy);                     // gap 6, flat (31% of reach; a sprint single jump makes it)
        Barrier("Lookout Oak", 39f, 60f, 12f, 10f, 20f, 46f, G.Easy);              // x 33..45, z 55..65: blocks the chord, 15.6 m above E7-E9
        Island("E8 Corner", 50f, 49f, 6f, 6f, 4.4f, 3f, G.Easy);                  // gap 6, flat, east round the oak
        // MEDIUM (unsigned): E6 Rest NE corner (42,36) -> E8 Corner SW corner (47,46), 11.2 m flat (58% of reach), skips E7.
        Plank("E9 Bridge", 50f, 61f, 3f, 18f, 4.4f, G.Easy);                       // walk north past the oak
        Island("E10 Step", 50f, 76f, 6f, 6f, 6.6f, 3f, G.Easy);                   // gap 3, up 2.2 (double jump)
        Plank("E11 Bridge", 35f, 76f, 24f, 3f, 6.6f, G.Easy);                      // walk west (x 23..47)
        Island("E12 Rest", 20f, 76f, 6f, 6f, 6.6f, 3f, G.Easy);                   // walk: checkpoint (easy)
        Barrier("E12 Rest Trunk", 20f, 76f, 2f, 2f, 3.8f, 29.8f, G.Easy);
        Island("E13 Drop", 18f, 89f, 6f, 6f, 4.4f, 3f, G.Easy);                   // gap 7, down 2.2 (54% of walking DJ)
        Plank("E14 Bridge", 18.5f, 97.75f, 3f, 11.5f, 4.4f, G.Easy);               // walk north (x 17..20, z 92..103.5)
        Plank("E15 Bridge", 12f, 102f, 10f, 3f, 4.4f, G.Easy);                     // walk west onto the goal's east edge
        // (E13 -> goal SE corner is a 9.2 m flat jump, 48% of reach: a natural easy shortcut, still 13.7 s+.)

        // ================= HARD: west of the Elder Tree, straight north on stumps and branch stubs (red sign).
        // The perches are named "Stub" so LevelPolish scatters no props on these small landings.
        Hex("H1 Stump", -18.5f, 2.5f, 3f, 2.2f, 28.2f, G.Hard);                    // gap 9, up 2.2 (sprint + DJ: 60% of 15.0 m)
        Island("H2 Stub", -19.5f, 19f, 4f, 4f, 2.2f, 3f, G.Hard);                 // gap 12.8, flat, from H1's north tip (66% of 19.2 m; > sprint single jump)
        Island("H3 Stub", -20f, 33f, 5f, 5f, 4.4f, 3f, G.Hard);                   // gap 9.5, up 2.2 (63%): checkpoint (hard)
        Barrier("H3 Stub Trunk", -20f, 33f, 1.8f, 1.8f, 1.6f, 27.6f, G.Hard);
        Vanish("H4 Crumble", -20f, 50f, 3f, 3f, 4.4f, G.Hard);                    // gap 13, flat (68%): crumbles, keep moving
        Hex("H5 Stump", -19f, 63.23f, 3f, 6.6f, 32.6f, G.Hard);                    // gap 10 to its south tip, up 2.2 (67%; ~74% to land inside the tip)
        Island("H6 Stub", -16f, 80.5f, 4f, 4f, 6.6f, 3f, G.Hard);                 // gap 13.6, flat, from H5's north tip (71%): checkpoint (hard)
        // then H6 NE corner -> goal SW corner: 15.65 m diagonal, down 2.2 (71% of 22.1 m; ~75% from real spots)

        // ================= SECRET: over the Root Lip, through the hedge, down 2.2 into the pit, along the tunnel.
        // Sprint hop from z -0.9..2.6 on the spawn: it clears the lip and lands in the pit or tunnel (head clears the
        // roof edge at z 13), losing no time. The tunnel exits onto an open step (z 35..38) behind the trunk.
        // The whole lane sits 0.4 m higher than the first draft so both climbs are +2.8 (doable at 30 fps).
        Column("Root Tunnel Floor", 0f, 22.15f, 4f, 31.7f, -1.2f, 24.8f, G.Secret);  // x -2..2, z 6.3..38: pit, tunnel, exit step
        Column("S1 Snag", 0f, 54.5f, 3f, 3f, -1.2f, 24.8f, G.Secret);             // gap 15, flat (78% of 19.2 m)
        Column("S2 Snag", 0f, 73f, 3f, 3f, -1.2f, 24.8f, G.Secret);               // gap 15.5, flat (81%): the level's hardest jump
        Column("S3 Snag", 0f, 85.5f, 3f, 3f, 1.6f, 27.6f, G.Secret);              // gap 9.5, up 2.8 (73% of 13.0 m; 88% of DJ height)
        // then S3 -> goal south lip: gap 9.5, up 2.8 (same), landing 4 m from the portal.

        // ================= Gameplay
        PlayerStart(0f, -3f, 0f, 0f);                                              // facing the Elder Tree: hard left, easy right
        Sign("SPACE IN THE AIR\n= DOUBLE JUMP", 2.4f, 4.1f, 0f, 18f, djGreen);     // 10-27 deg right of the view axis, off the secret's x 0 line
        Sign("<-- HARD\n(QUICK)", -5.4f, 4f, 0f, -35f, hardRed);                   // 30-45 deg left, facing the spawn
        Sign("EASY\n(LONG) -->", 5.4f, 4f, 0f, 35f, easyBlue);                     // 30-45 deg right, clear of the double-jump sign
        CheckpointAt(38f, 32f, 4.4f, 8f, 8f, 0f);                                  // easy (E6 Rest), facing E7
        CheckpointAt(20f, 76f, 6.6f, 7f, 7f, 0f);                                  // easy (E12 Rest): trigger covers the whole top (corner cuts and the E11 -> E13 skip still set it)
        CheckpointAt(-20f, 33f, 4.4f, 5f, 5f, 0f);                                 // hard (H3 Stub), facing H4
        CheckpointAt(-16f, 80.5f, 6.6f, 4f, 4f, 27f);                              // hard (H6 Stub), facing the goal's SW corner
        CheckpointAt(0.8f, 33f, -1.2f, 5f, 4f, 0f);                                // secret (in the tunnel): respawn (0, 33), 5 m run-up to J1
        KillZone("Secret Lane Miss", 0f, 66f, 10f, 62f, -5f, 4f);                  // 3.8 m under the snag lane: a fall-then-double-jump peaks at -1.8, below every snag
        PortalGate(0f, 101f, 4.4f, 0f, "Forest_2");

        // ================= Decoration (no colliders unless noted; nothing on a takeoff or landing line)
        // Spawn: the hedge that hides the pit, the hints behind it, a friendly NPC, trees and a low fence.
        Prop("hedge", 0f, 5.65f, 1f, 4.2f, 0f);                   // 4.2 x 1.68 x 1.26 m bush, centred on the Root Lip (walk/hop through it)
        Forest1_Glow("Root Nook Glow", 0f, 9.5f, 0.8f, new Color(0.7f, 1f, 0.55f), 6f, 1.6f);
        Forest1_Glow("Root Nook Glow High", 0f, 10.5f, 3.4f, new Color(0.7f, 1f, 0.55f), 3.6f, 1.8f); // lights the trunk face over
                                                                  // the nook (visible over the hedge from the spawn: the sight line
                                                                  // clears it above y 3.4 at z 13); r 3.6 stops short of the hedge
        Prop("character-oobi", -3.4f, 4.3f, 0f, 1.2f, 155f);      // between the hard sign and the hedge, facing the player
        Tree("tree", -6.8f, -5.2f, 0f, 2.4f, 0f);
        Tree("tree-pine", 6.8f, -5.2f, 0f, 2.6f, 90f);
        Prop("fence-low-straight", -3f, -5.75f, 0f, 2f, 0f);
        Prop("fence-low-straight", -1f, -5.75f, 0f, 2f, 0f);
        Prop("fence-low-straight", 1f, -5.75f, 0f, 2f, 0f);
        Prop("fence-low-straight", 3f, -5.75f, 0f, 2f, 0f);
        Prop("flowers-tall", -7.3f, 4.5f, 0f, 1.4f, 0f);
        Prop("flowers-tall", 7.3f, 4.5f, 0f, 1.4f, 90f);

        // The Elder Tree: hedges framing the nook, small pines, rocks and mushrooms on the (unreachable) root flares,
        // a crown of trees on the trunk.
        Prop("hedge-corner", -3f, 6f, 6.4f, 2f, 0f);
        Prop("hedge-corner", 3f, 6f, 6.4f, 2f, 90f);
        Tree("tree-pine-small", -6.5f, 9f, 6.4f, 2.6f, 0f);
        Tree("tree-pine-small", 6.5f, 9.5f, 6.4f, 2.4f, 90f);
        Prop("rocks", -8.6f, 11.8f, 6.4f, 1.3f, 0f);
        Prop("mushrooms", 4.2f, 11.6f, 6.4f, 1.2f, 90f);
        Prop("plant", 9f, 6f, 6.4f, 1.2f, 180f);
        Tree("tree", -5f, 19f, 16f, 6f, 0f);
        Tree("tree-pine", 5f, 24f, 16f, 6.5f, 90f);
        Tree("tree", -2f, 31f, 16f, 5f, 180f);

        // Inside the pit and the root tunnel: warm lights, with mushrooms, grass and stones along the foot of the walls
        // leading you through (all off the x 0 run line).
        Prop("grass", -1.5f, 7f, -1.2f, 1.4f, 0f);
        Prop("mushrooms", 1.5f, 7.2f, -1.2f, 1.3f, 45f);
        Forest1_Glow("Tunnel Glow 1", 0f, 17f, 1.3f, warmGlow, 8f, 2f);
        Forest1_Glow("Tunnel Glow 2", 0f, 25f, 1.3f, warmGlow, 8f, 2f);
        Forest1_Glow("Tunnel Glow 3", 0f, 33f, 1.3f, warmGlow, 8f, 2f);
        Prop("mushrooms", -1.55f, 15f, -1.2f, 1.3f, 0f);
        Prop("mushrooms", 1.55f, 19.5f, -1.2f, 1.3f, 90f);
        Prop("mushrooms", -1.55f, 24f, -1.2f, 1.3f, 180f);
        Prop("mushrooms", 1.55f, 28.5f, -1.2f, 1.3f, 270f);
        Prop("grass", 1.55f, 16.5f, -1.2f, 1.3f, 0f);
        Prop("stones", -1.55f, 21f, -1.2f, 1.2f, 0f);
        Prop("grass", 1.55f, 25.5f, -1.2f, 1.3f, 90f);
        Prop("stones", -1.55f, 30f, -1.2f, 1.2f, 180f);
        // the tunnel's exit step: a mushroom clump in the nook's green glow (seen from H3), on the west side just out of
        // the tunnel mouth, 2 m back from the J1 lip and off the x 0 run line
        Prop("mushrooms", -1.5f, 35.8f, -1.2f, 1.5f, 30f);
        Forest1_Glow("Exit Step Glow", -1.2f, 36.2f, -0.2f, new Color(0.7f, 1f, 0.55f), 3.5f, 1.8f);

        // Easy loop: rope handrails on the outer side of each bridge (both sides on E5), small trees on spare corners.
        Forest1_RopeRail("E2 Bridge Rail", 27f, -1.85f, 16f, 2.2f, false);
        Forest1_RopeRail("E5 Bridge Rail E", 39.35f, 20.5f, 15f, 4.4f, true);
        Forest1_RopeRail("E5 Bridge Rail W", 36.65f, 20.5f, 15f, 4.4f, true);
        Forest1_RopeRail("E9 Bridge Rail", 51.35f, 61f, 18f, 4.4f, true);
        Forest1_RopeRail("E11 Bridge Rail", 35f, 77.35f, 24f, 6.6f, false);
        Forest1_RopeRail("E14 Bridge Rail", 19.85f, 97.6f, 11.2f, 4.4f, true);
        Forest1_RopeRail("E15 Bridge Rail", 13.35f, 103.35f, 12.7f, 4.4f, false);
        Tree("tree-pine-small", 40.2f, -2.7f, 2.2f, 2.4f, 0f);   // E3 SE corner
        Tree("tree", 34.8f, 28.8f, 4.4f, 2.4f, 0f);              // E6 SW corner
        Tree("tree-pine", 52.2f, 46.8f, 4.4f, 2.4f, 0f);         // E8 SE corner
        Tree("tree", 52.2f, 78.2f, 6.6f, 2.4f, 90f);             // E10 NE corner
        Tree("tree-pine-small", 17.8f, 73.8f, 6.6f, 2.4f, 0f);   // E12 SW corner
        Tree("tree", 39f, 60f, 20f, 7f, 0f);                      // the Lookout Oak's crown
        Tree("tree-pine-small", 35f, 57f, 20f, 3f, 90f);
        Tree("tree-pine-small", 43f, 63f, 20f, 2.6f, 0f);

        // Goal: trees on the back corners, a treasure chest and a second NPC behind the portal, a flag,
        // and hand-placed plants on the back half only (z >= 104.5, never on the south lip or E15's landing).
        Tree("tree", -5.6f, 107.2f, 4.4f, 2.6f, 0f);
        Tree("tree-pine", 5.6f, 107.2f, 4.4f, 2.8f, 90f);
        Prop("chest", -2.6f, 104.8f, 4.4f, 1.3f, 180f);
        Prop("character-oodi", 2.6f, 105f, 4.4f, 1.2f, 200f);
        Prop("flag", -3.3f, 101.6f, 4.4f, 1.6f, 0f);
        Prop("flowers", -6.2f, 104.6f, 4.4f, 1.2f, 0f);
        Prop("grass", -3.8f, 108f, 4.4f, 1.3f, 0f);
        Prop("grass", -0.8f, 108f, 4.4f, 1.4f, 90f);
        Prop("flowers-tall", 1.4f, 107.9f, 4.4f, 1f, 0f);
        Prop("plant", 3.8f, 108f, 4.4f, 1f, 270f);
        Prop("mushrooms", 6.2f, 105.4f, 4.4f, 1.1f, 180f);

        // Forest floor far below: big trees kept 8 m+ clear of every route so their crowns never look like landings.
        ForestFloor(-45f, 70f, -30f, 130f);
        FloorTree("tree", -34f, -12f, 10f, 0f);
        FloorTree("tree-pine", -36f, 22f, 11f, 90f);
        FloorTree("tree", -33f, 58f, 9f, 180f);
        FloorTree("tree-pine", -35f, 92f, 10f, 0f);
        FloorTree("tree", -28f, 120f, 9f, 90f);
        FloorTree("tree-pine", -9f, 48f, 9f, 0f);
        FloorTree("tree", -10f, 70f, 8f, 90f);
        FloorTree("tree", 14f, 30f, 9f, 0f);
        FloorTree("tree-pine", 16f, 55f, 10f, 0f);
        FloorTree("tree", 62f, 20f, 10f, 0f);
        FloorTree("tree-pine", 64f, 62f, 11f, 180f);
        FloorTree("tree", 55f, 100f, 9f, 90f);
        FloorTree("tree-pine", 32f, 112f, 10f, 0f);
        FloorTree("tree-pine", -14f, -24f, 10f, 0f);
        FloorTree("tree", 18f, -20f, 9f, 90f);
        FloorTree("tree", 30f, 95f, 8f, 0f);
        FloorProp("rocks", -20f, 40f, 7f, 0f);
        FloorProp("rocks", 40f, 40f, 8f, 90f);
        FloorProp("rocks", -25f, 100f, 6f, 180f);
        FloorProp("rocks", 25f, 10f, 7f, 270f);
        FloorProp("mushrooms", 6f, 82f, 9f, 0f);

        return EndScene("Forest_1");
    }

    // Warm point light (no shadows), used in Forest_1's root nook and tunnel so the secret is never dark.
    static void Forest1_Glow(string name, float x, float z, float y, Color color, float range, float intensity)
    {
        var l = new GameObject(name).AddComponent<Light>();
        l.transform.SetParent(decorGroup, false);
        l.transform.position = new Vector3(x, y, z);
        l.type = LightType.Point;
        l.color = color;
        l.range = range;
        l.intensity = intensity;
        l.shadows = LightShadows.None;
    }

    // Rope handrail (Kenney fence-rope) standing on a bridge at (x, top, z), `length` long along z or x.
    // It has a collider (layer 0: blocks you but isn't Ground, so you can't jump off it), like the Cliffs railings.
    // Keep "Bridge" in the name: the footsteps then play wood if you ever stand on it.
    static void Forest1_RopeRail(string name, float x, float z, float length, float top, bool alongZ)
    {
        var rail = new GameObject(name).transform;
        rail.SetParent(decorGroup, false);
        rail.position = new Vector3(x, top, z);
        rail.gameObject.isStatic = true;
        var box = rail.gameObject.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.5f, 0f);
        box.size = alongZ ? new Vector3(0.2f, 1f, length) : new Vector3(length, 1f, 0.2f);

        int n = Mathf.Max(1, Mathf.CeilToInt(length / 1.9f));   // ~2 m fence pieces
        float seg = length / n;
        for (int i = 0; i < n; i++)
        {
            float along = -length / 2f + seg / 2f + seg * i;
            var piece = alongZ
                ? Spawn("fence-rope", rail, new Vector3(0f, 0f, along), new Vector3(0.25f, 0.9f, seg), 90f)
                : Spawn("fence-rope", rail, new Vector3(along, 0f, 0f), new Vector3(seg, 0.9f, 0.25f), 0f);
            if (piece != null) SetLayer(piece, 0);
        }
    }

    // ======================================================================================
    // Forest_2 - Hollow Grove (sunset): A HOLLOW TREE FALLEN ACROSS THE RAVINE.
    // A giant hollow trunk lies west -> east between the spawn bank and the grove: its root ball (x -42..-34) on the
    // spawn side, a 34 m low section (roof 5.7), a 36 m high section (roof 8.1), then its fallen crown (x 36..46)
    // sitting on the goal grove. Pink sunset sky, warm low sun, glowing mushrooms inside the hollow.
    // Coordinates: x = east (the way you run), z = north. Loadout (EndScene): Sprint + Double Jump.
    // Physics used for every number below: walk 7 / sprint 12 m/s, jump 8, g -20, one double jump (DJ, vy = +8),
    // capsule 2 m tall, radius 0.5, skin 0.08. "share" = the jump's centre travel / the most that move can reach
    // (sprint + DJ, with any ceiling and kill zone).
    //
    // EASY (blue sign, south, ~13.0 s perfect, ~13.3 s platform by platform): down into the ravine on the south side,
    //   mushroom hollow, a log bridge, one long sprint + double-jump gap (11 m flat, share 57%, the biggest easy jump),
    //   stumps, then three double-jump climbs (+2.2) up the crown's roots to the grove. Corner cuts and skips at 60-80%
    //   shares stay at 13.0-13.2 s: the geometry, not the reach, limits it.
    // HARD (red sign, north then along the trunk's top, ~10.0-10.1 s optimal, ~10.3 s realistic): two root-knot stumps
    //   (+2.2, +2.0), up 1.5 onto the low roof, the THORN LEAP (the thorn kill box sits 0.45 m above the roof, so you
    //   take off at x -14.3..-10.4: 10.4-10.8 m up 2.4 onto the high roof, 72-75%, DJ window up to ~0.38 s, impossible at
    //   walk), the BRAMBLE STUB (a 7 m bramble bed right in front of a bark stub 2.4 m above the roof: double-jump over
    //   it; feet must clear 2.48 of the 3.28 a DJ gives = 75.6%, the same rise as the thorn leap; sprint only, take off
    //   x ~4..8.3, DJ window 0.25-0.34 s, land x ~20.6-25.7), then off the roof's north edge to the Crown Bough
    //   (12 m, down 1.7, 56%) and down into the grove. Hard's hardest shares (68-76%) all sit in the level-2 hard band and
    //   below every secret pit (78-82%). The stub runs 6 m past both sides of the trunk (z -10..10) and the thorn bed
    //   covers the whole roof width, so neither can be air-strafed around (skirting the stub needs >= 1.73 s of
    //   out-and-back flight against the 1.6 s that sprint + DJ gives; passing under its overhang needs a +3.1 m rise).
    //   Skipping the bough with a curved leap round the crown's north corner saves ~1 m at ~72%: not a real shortcut.
    // SECRET (no sign, ~8.6-8.7 s: the straight line spawn -> portal, ~102 m): walk through the hedge in front of the root
    //   ball into a 2.3 m slot, then sprint THROUGH the hollow trunk. Low "sag" ceilings over the floor's rotten holes
    //   leave only 0.84 m of free rise (you bonk), so each hole needs a late double jump right before your feet drop into
    //   the kill zone just under the floor line (bonk-limited reach 10.7 m to the far floor, 11.06 m of travel before your
    //   feet reach the kill line): Pit A 8.6 m (78-80%, take off x -30.0..-28.6, DJ window 0.05-0.12 s), Pit B 8.8 m
    //   (79-82%, window 0.03-0.11 s: the level's hardest jump), a +2.4 step with 0.14 m head clearance (sprint: jump
    //   anywhere from the step floor's west edge to x -5.0, DJ window 0.08-0.28 s, so the held jump from the Pit B
    //   landing just works), then two 6 m hops via a 2 m crumbling plank (DJ windows 0.13-0.17 s, then 0.15-0.29 s) and
    //   out through the crown onto the portal.
    // MEDIUM crossovers: none. The roof and the ravine routes are 35-45 m apart; any line whose jumps are all <= 70%
    //   takes >= 13.0 s, and every roof -> ravine bail is slower than hard's own tail (roof -> E11 is ~56 m against 32 m
    //   for hard's own tail; roof -> south grove is slower than hard). (Unsigned, nothing to sign.)
    // Measured (perfect runs, 0.12 s start-up): easy ~13.0-13.1 s, hard ~10.0-10.1 s, secret ~8.6-8.7 s: hard 22-23%
    //   faster than easy; secret 13-14% faster than hard, with the tightest DJ windows in the level. (The portal now sits
    //   0.5 m further south: easy ~0.04 s quicker, hard ~0.04 s slower; worst case hard is still 21.8% faster than easy
    //   and the secret 13% faster than hard.)
    // Every route needs Double Jump (easy: the 11 m gap and the +2.2 climbs; hard: H1 +2.2, H2 +2.0, the thorn leap +2.4,
    //   the stub +2.4; secret: every pit (a single bonk jump reaches 5.3 m), the +2.4 step and crumble hop 2).
    // Checkpoints: every trigger (w-1 x 3 x d-1) stays inside its own platform's footprint (the secret ones are sealed
    //   inside the trunk walls and roof), so no other line can set one and then die to respawn past the hard parts.
    // Barrier tops: root ball 9.6 (3.9 above the low roof), crown 12.5 (4.4 above the high roof): nobody gets on top.
    //   The bark stub (10.5) is only 2.4 above the roof on purpose: it IS the vault, and its top is a layer-0 dead end
    //   (you need the double jump to get up there, so you can't jump again; the only way off is east onto the roof).
    // Sound: the trunk's inner floors (wooden planks), the bridges and the crown floor are named "...Boardwalk"/
    //   "...Bridge"/"Plank" so the footstep system plays wood on them; the log's mossy roof (grass tiles) plays grass like
    //   everything else that looks like grass. Inside the hollow a row of hallway-reverb zones makes your steps and
    //   landings echo (only while you are inside the log; they also wet the music a little in there, which suits it), and
    //   a quiet Kenney pizzicato jingle plays by the secret chest (audible within 6 m, so only from the crown passage).
    // Light: the glows have no shadows, so each one's range stops short of every outside face that points at it. Only two
    //   spill on purpose: the root-passage ember onto the bank in front of the hedge (a hint) and the crown-passage
    //   ember onto the grove straight out of the passage mouth. The small mushroom glow at the foot of the middle hedge
    //   (also a hint) sits outside on the bank and only lights the bush and the bank round it.
    // ======================================================================================
    static readonly Color Forest2_SafeColor = new Color(0.45f, 0.8f, 1f);    // blue = easy
    static readonly Color Forest2_FastColor = new Color(1f, 0.45f, 0.35f);   // red = hard
    static readonly Color Forest2_MushroomGlow = new Color(0.45f, 1f, 0.82f);
    static readonly Color Forest2_EmberGlow = new Color(1f, 0.7f, 0.42f);

    static string BuildForest2()
    {
        BeginScene("Level_Forest_2_HollowGrove", "AllSkyFree/Epic_GloriousPink/Epic_GloriousPink.mat", new Color(0.76f, 0.64f, 0.68f));
        Forest2_Sunset();

        // ================= WEST BANK (spawn). You face east at the root ball: hard goes left (north), easy right (south).
        Island("West Bank", -52f, 0f, 20f, 26f, 0f, 4f, G.Shared);   // x -62..-42, z -13..13

        // ================= ROOT BALL (x -42..-34): a wall of roots round the trunk's open end, 9.6 high.
        // The slot under the cap (5 wide, 2.3 tall) is hidden behind the middle hedge: the secret entrance.
        Barrier("Root Ball N", -38f, 6.25f, 8f, 7.5f, 9.6f, 14f, G.Shared);   // z 2.5..10
        Barrier("Root Ball S", -38f, -6.25f, 8f, 7.5f, 9.6f, 14f, G.Shared);  // z -10..-2.5
        Barrier("Root Ball Cap", -38f, 0f, 8f, 5f, 9.6f, 7.3f, G.Shared);     // y 2.3..9.6: you bonk if you jump in the slot
        Column("Root Passage Floor", -38f, 0f, 8f, 5f, 0f, 4.4f, G.Secret);   // level with the bank

        // ================= THE TRUNK, LOW SECTION (x -34..0). Walls z 2.5..4 each side, tunnel z -2.5..2.5 inside.
        Barrier("Trunk Wall N W", -17f, 3.25f, 34f, 1.5f, 4.7f, 6.2f, G.Shared);
        Barrier("Trunk Wall S W", -17f, -3.25f, 34f, 1.5f, 4.7f, 6.2f, G.Shared);
        Column("Log Roof W (Mossy Bark)", -17f, 0f, 34f, 8f, 5.7f, 1f, G.Hard);       // y 4.7..5.7 (hard route on top;
                                                                                       // grass tiles, so grass footsteps)

        // ================= THE TRUNK, HIGH SECTION (x 0..36), 2.4 higher inside and out.
        Barrier("Trunk Wall N E", 18f, 3.25f, 36f, 1.5f, 7.1f, 8.6f, G.Shared);
        Barrier("Trunk Wall S E", 18f, -3.25f, 36f, 1.5f, 7.1f, 8.6f, G.Shared);
        Column("Log Roof E (Mossy Bark)", 18f, 0f, 36f, 8f, 8.1f, 1f, G.Hard);        // y 7.1..8.1 (hard route on top)
        Barrier("Log Step Rim", 0.25f, 0f, 0.5f, 5f, 7.1f, 1.4f, G.Shared);           // seals the step in the roof line (y 5.7..7.1)

        // ================= THE FALLEN CROWN (x 36..46), 12.5 high, sitting on the grove. The tunnel runs on through it.
        Barrier("Crown N", 41f, 6.25f, 10f, 7.5f, 12.5f, 15f, G.Shared);    // z 2.5..10
        Barrier("Crown S", 41f, -8.25f, 10f, 11.5f, 12.5f, 15f, G.Shared);  // z -14..-2.5
        Barrier("Crown Cap", 41f, 0f, 10f, 5f, 12.5f, 5.4f, G.Shared);      // y 7.1..12.5, over the crown passage

        // ================= EAST GROVE (goal)
        Island("East Grove", 55f, 0f, 22f, 44f, 2.4f, 5f, G.Shared);   // x 44..66, z -22..22

        // ================= SECRET: through the hollow trunk (straight line from the spawn to the portal, ~102 m).
        // Low section floor (top 0) with two rotten holes. Each hole sits under a "sag" (ceiling 3.0: with the 0.08 skin your
        // feet top out 0.84 above the floor and you bonk) that starts 1.5 m before the hole, so you can't arc over from
        // further back. Bonk-jump max over a hole with a kill zone 0.1 under the floor line: 10.7 m to the far floor
        // (11.06 m of travel before your feet reach the kill line), with a late DJ just before your feet touch the kill zone.
        Column("Trunk Floor W1", -31.3f, 0f, 5.4f, 5f, -0.3f, 1.2f, G.Secret);
        Plank("Trunk Boardwalk W1", -31.3f, 0f, 5.4f, 5f, 0f, G.Secret);       // x -34..-28.6 (14 m run-up from the hedge)
        Barrier("Trunk Sag A", -24.3f, 0f, 11.6f, 5f, 4.7f, 1.7f, G.Secret);   // x -30.1..-18.5, ceiling 3.0
        KillZone("Pit A (kill)", -24.3f, 0f, 8.6f, 5f, -0.1f);                 // PIT A x -28.6..-20: gap 8.6 flat under the sag
                                                                               // (sprint, take off x -30.0..-28.6, late DJ, 78-80%,
                                                                               // DJ window 0.05-0.12 s; land x -20.3..-17.9)
        Column("Trunk Floor W2", -17.6f, 0f, 4.8f, 5f, -0.3f, 1.2f, G.Secret);
        Plank("Trunk Boardwalk W2", -17.6f, 0f, 4.8f, 5f, 0f, G.Secret);       // x -20..-15.2 (checkpoint between the pits)
        Barrier("Trunk Sag B", -11.05f, 0f, 11.3f, 5f, 4.7f, 1.7f, G.Secret);  // x -16.7..-5.4, ceiling 3.0 (ends 1 m past the pit,
                                                                               // so the step's run-up is free)
        KillZone("Pit B (kill)", -10.8f, 0f, 8.8f, 5f, -0.1f);                 // PIT B x -15.2..-6.4: gap 8.8 flat under the sag
                                                                               // (sprint, take off x -17.0..-15.2, late DJ, 79-82%,
                                                                               // DJ window 0.03-0.11 s; land x -6.7..-4.5): hardest jump
        Column("Trunk Floor W3", -3.2f, 0f, 6.4f, 5f, -0.3f, 1.2f, G.Secret);
        Plank("Trunk Boardwalk W3", -3.2f, 0f, 6.4f, 5f, 0f, G.Secret);        // x -6.4..0, then STEP up 2.4 under the 4.7 ceiling:
                                                                               // your feet must pass the lip at 2.48-2.62 (0.14 m head
                                                                               // clearance). Sprint: jump anywhere from x -6.4 to -5.0
                                                                               // (a held jump fires on the Pit B landing and works), DJ
                                                                               // window 0.08-0.28 s (narrowest for the latest takeoffs).
                                                                               // Walk: x -6.0..-3.1 (easiest x -4.6..-3.5, window up to
                                                                               // 0.35 s)

        // High section floor (top 2.4): checkpoint, then the crumble hole under a third sag.
        Column("Trunk Floor E1", 4f, 0f, 8f, 5f, 2.1f, 3.6f, G.Secret);
        Plank("Trunk Boardwalk E1", 4f, 0f, 8f, 5f, 2.4f, G.Secret);           // x 0..8 (checkpoint)
        Barrier("Trunk Sag C", 15f, 0f, 17f, 5f, 7.1f, 1.7f, G.Secret);        // x 6.5..23.5, ceiling 5.4 (1.0 above the floor)
        Vanish("Crumble Block", 15f, 0f, 2f, 5f, 2.4f, G.Secret);              // x 14..16: gap 6 onto a 2 m plank under the sag
                                                                               // (late DJ, window 0.13-0.17 s, 0.3 m edge tolerance)
        KillZone("Crumble Pit (kill)", 15f, 0f, 14f, 5f, 2.3f);                // x 8..22
        Column("Trunk Floor E2", 29f, 0f, 14f, 5f, 2.1f, 3.6f, G.Secret);
        Plank("Trunk Boardwalk E2", 29f, 0f, 14f, 5f, 2.4f, G.Secret);         // x 22..36: gap 6 off the plank (DJ needed: a single
                                                                               // bonk jump reaches 5.3 m; window 0.15-0.29 s)
        Column("Crown Root Floor", 40f, 0f, 8f, 5f, 2.1f, 3.6f, G.Secret);
        Plank("Crown Boardwalk", 40f, 0f, 8f, 5f, 2.4f, G.Secret);             // x 36..44 through the crown, out onto the grove at 2.4

        // ================= HARD: north round the root ball, onto the trunk and along its top.
        Hex("H1 Root Knot", -30.5f, 12.5f, 3f, 2.2f, 5f, G.Hard);    // off the bank's NE corner: gap 10.1, up 2.2 (sprint + DJ, 68%)
        Hex("H2 Root Knot", -20f, 9.5f, 3f, 4.2f, 5f, G.Hard);       // gap 7.9, up 2.0 (DJ, 51%), then up 1.5 onto the low roof
                                                                     // (a single sprint jump is enough)
        Spikes("Thorn Bed", -5f, 0f, 10f, 8f, 5.7f);                 // THORN LEAP: x -10..0 over the whole roof width. Its kill box
                                                                     // sits 0.45 above the roof: take off x -14.3..-10.4, 10.4-10.8 m
                                                                     // up 2.4 onto the high roof (sprint + DJ, 72-75%, DJ window up
                                                                     // to 0.38 s; impossible at walk)
        Spikes("Bramble Bed", 12.5f, 0f, 7f, 8f, 8.1f);              // x 9..16, right in front of the stub (you see both on approach)
        Barrier("Bark Stub", 16.5f, 0f, 1f, 20f, 10.5f, 3.4f, G.Hard);   // x 16..17, z -10..10 (6 m past each side of the roof),
                                                                     // y 7.1..10.5 = 2.4 above the roof: BRAMBLE STUB vault. Feet
                                                                     // must clear 2.48 of the 3.28 a DJ gives (75.6%, the thorn
                                                                     // leap's rise; a single jump tops out at 1.68). Sprint line
                                                                     // (a walker can only land on the stub top, not clear it): take off x ~4..8.3, DJ window 0.25-0.34 s
                                                                     // (widest from x 6.5-7.5), land x ~20.6-25.7
        Column("Crown Bough", 38f, 13.5f, 4f, 3f, 6.4f, 1.5f, G.Hard);   // x 36..40, z 12..15: off the roof's north edge ~12 m, down 1.7
                                                                     // (sprint + DJ, 56%), then gap 4, down 4 into the grove north of the crown

        // ================= EASY: south, down into the ravine and back up the crown's roots.
        Island("E1 Fern Ledge", -48f, -17.5f, 8f, 4f, -1.2f, 3f, G.Easy);      // gap 2.5, down 1.2
        Island("E2 Root Step", -46f, -25f, 6f, 6f, -3.4f, 3f, G.Easy);         // gap 2.5, down 2.2
        Plank("E3 Root Bridge", -46f, -34.5f, 3f, 11f, -3.4f, G.Easy);         // gap 1 (z -40..-29)
        Island("E4 Mushroom Hollow", -40f, -46f, 10f, 10f, -5.6f, 3f, G.Easy); // gap 1, down 2.2 (checkpoint)
        Hex("E5 Hollow Stump", -30.5f, -47f, 3f, -5.6f, 4f, G.Easy);           // gap 3 (or skip it: gap 8 straight to the bridge)
        Plank("E6 Log Bridge", -20.5f, -47f, 13f, 3f, -5.6f, G.Easy);          // gap 2 (x -27..-14)
        Island("E7 Fern Isle", 1f, -46f, 8f, 8f, -5.6f, 3f, G.Easy);           // gap 11 flat off the bridge end (sprint + DJ, 57%;
                                                                               // a single sprint jump reaches 10.1) (checkpoint)
        Hex("E8 Stump A", 9.5f, -44f, 3f, -5.6f, 4f, G.Easy);                  // gap 3
        Hex("E8 Stump B", 15.5f, -42.5f, 3f, -5.6f, 4f, G.Easy);               // gap 3
        Island("E9 Moss Island", 24f, -40f, 8f, 8f, -3.4f, 3f, G.Easy);        // gap 3, up 2.2 (double jump) (checkpoint)
        Island("E10 Root Stair", 32f, -32f, 6f, 6f, -1.2f, 3f, G.Easy);        // gap 1.4 (corner), up 2.2 (double jump)
        Island("E11 Crown Root", 38.5f, -25.5f, 6f, 6f, 1f, 3f, G.Easy);       // gap 0.7 (corner), up 2.2 (double jump),
                                                                               // then gap 2.6, up 1.4 onto the grove south of the crown

        // ================= Gameplay
        PlayerStart(-52f, 0f, 0f, 90f);   // facing east, at the root ball
        // ~34 deg either side of the view axis, so both are on screen at the start; they flank the hedgerow
        Sign("<-- HARD\n(QUICK)", -46f, 4f, 0f, 90f, Forest2_FastColor);
        Sign("EASY\n(LONG) -->", -46f, -4f, 0f, 90f, Forest2_SafeColor);
        // Every trigger (w-1 x 3 x d-1, centred on the pole) matches or sits inside its own platform, so fast lines can't
        // miss it and no other route can touch it.
        CheckpointAt(-40f, -46f, -5.6f, 11f, 11f, 90f);     // easy (E4 Mushroom Hollow, trigger = the island), facing the stump and bridge
        CheckpointAt(1f, -46f, -5.6f, 9f, 9f, 90f);         // easy (E7 Fern Isle, trigger = the island), facing the stumps
        CheckpointAt(24f, -40f, -3.4f, 9f, 9f, 45f);        // easy (E9 Moss Island, trigger = the island), facing the root stairs
        CheckpointAt(-15f, 0f, 5.7f, 10f, 8f, 90f);         // hard (low roof, trigger x -19.5..-10.5, z -3.5..3.5: every H2 landing
                                                            // before the thorns), respawn (-15, 0.8) facing the thorn leap
        CheckpointAt(3f, 0f, 8.1f, 6f, 8f, 90f);            // hard (high roof, trigger x 0.5..5.5, z -3.5..3.5: between every thorn
                                                            // landing and the stub takeoff), respawn (3, 0.8): full sprint by x 4.5,
                                                            // inside the vault's x 4..8.3 takeoff band
        CheckpointAt(-17.8f, -1f, 0f, 4.8f, 6f, 90f);       // secret (W2, between the two pits): trigger x -19.7..-15.9, z -3.5..1.5,
                                                            // y 0..3, sealed by the south wall (z -4..-2.5), the sags and the low
                                                            // roof; covers every centre line you can run (|z| <= 2). Pole off the
                                                            // run line, clear of the Pit B mushrooms. Respawn (-17.8, -0.2) between
                                                            // the sags (ceiling 4.7), 2.6 m from the lip: full sprint by x -16.4,
                                                            // inside Pit B's x -17.0..-15.2 takeoff band. A Pit B miss no longer
                                                            // sends you back through Pit A
        CheckpointAt(3f, -1f, 2.4f, 8f, 6f, 90f);           // secret (inside the trunk, after the step): trigger x -0.5..6.5,
                                                            // z -3.5..1.5, y 2.4..5.4, sealed by the south wall (z -4..-2.5), the
                                                            // low roof (y 4.7..5.7) and the high roof (y 7.1); covers the whole
                                                            // tunnel width you can run in. Respawn (3, -0.2) on E1, facing the crumble lip
        PortalGate(51f, -0.5f, 2.4f, 144f, "Forest_3");     // gate plane runs at 54/234 deg; it faces the hard approach (heading
                                                            // ~157 from the north grove, ~13 deg off square) and splits the
                                                            // glancing angle evenly between the secret (heading 90) and easy
                                                            // (heading ~17 from the crown's SE corner), ~54 deg each. Runners on z ~0
                                                            // touch the trigger at x ~50.6, 1.1 m+ from both posts (a secret line drifting past z 0.5 scrapes post B)
                                                            // (the gate sits 0.5 m south so the passage's centre line z 0 runs down
                                                            // its middle), easy 0.65 m (aim ~0.5 m right of the gate's centre),
                                                            // hard 1.13 m. The grove is open, so easy and hard can line up freely.

        // ================= Decoration
        // the hedgerow along the root ball; the middle bush hides the slot (walk through it). Hints: a clump of the
        // hollow's glowing mushrooms at its foot (the same teal glow as inside), ember light leaking out from the
        // passage behind it.
        Prop("hedge", -43f, 0f, 0f, 6f, 90f);
        Prop("hedge", -43f, 5.5f, 0f, 5f, 90f);
        Prop("hedge", -43f, -5.5f, 0f, 5f, 90f);
        Prop("mushrooms", -44.3f, 1.4f, 0f, 1.3f, 25f);
        Forest2_Glow("Glow - Hedge Mushrooms", -44.3f, 0.6f, 1.4f, Forest2_MushroomGlow, 2.5f, 1.8f);   // r 2.5: lights the middle
                                                                                           // bush and the bank at its foot only
        Prop("mushrooms", -36f, -1.9f, 0f, 1.3f, 160f);                 // inside the passage, by the south wall
        Forest2_Glow("Glow - Root Passage", -38f, 1.8f, 0f, Forest2_EmberGlow, 7f, 1.6f);

        // spawn bank (all behind or beside the spawn, off both takeoff corners)
        Tree("tree", -58f, -9f, 0f, 2.8f, 0f);
        Tree("tree-pine", -58.5f, 9f, 0f, 2.6f, 90f);
        Tree("tree-pine-small", -60f, 1.5f, 0f, 2.2f, 0f);
        Prop("character-oodi", -55.5f, -4f, 0f, 1.2f, 60f);
        Prop("flowers", -56f, -7f, 0f, 1.5f, 0f);
        Prop("flowers-tall", -57f, 6f, 0f, 1.3f, 30f);
        Prop("mushrooms", -60f, -11f, 0f, 1.8f, 0f);
        Prop("fence-rope", -61.3f, -4.275f, 0f, 3f, 90f);
        Prop("fence-rope", -61.3f, -1.425f, 0f, 3f, 90f);
        Prop("fence-rope", -61.3f, 1.425f, 0f, 3f, 90f);
        Prop("fence-rope", -61.3f, 4.275f, 0f, 3f, 90f);

        // root ball top (out of reach)
        Prop("tree-pine-small", -39f, 7f, 9.6f, 3f, 0f);
        Prop("plant", -36f, -6f, 9.6f, 2.2f, 40f);
        Prop("grass", -40f, -3f, 9.6f, 2f, 0f);
        Prop("mushrooms", -36.5f, 3f, 9.6f, 2f, 0f);

        // inside the hollow: glowing mushroom clumps against the walls (off the centre line, away from every edge)
        Prop("mushrooms", -32.5f, 1.9f, 0f, 1.6f, 30f);
        Forest2_Glow("Glow - Pit A", -29.5f, 1.2f, 1.9f, Forest2_MushroomGlow, 4.5f, 2.2f);   // r 4.5: stops short of the root
                                                                                           // ball's outer east face (4.97 m)
        Prop("mushrooms", -17.6f, -1.9f, 0f, 1.6f, 200f);
        Forest2_Glow("Glow - Pit B", -17.6f, 1.2f, -1.9f, Forest2_MushroomGlow, 7f, 2.2f);
        Prop("mushrooms", -2.5f, 1.9f, 0f, 1.6f, 90f);
        Forest2_Glow("Glow - Step", -2.5f, 1.4f, 1.9f, Forest2_EmberGlow, 4.2f, 2f);          // r 4.2: stops short of the face
                                                                                           // between the roofs (4.97 m) and
                                                                                           // the thorn bed's base (4.33 m)
        Prop("mushrooms", 5.5f, 1.9f, 2.4f, 1.5f, 0f);
        Forest2_Glow("Glow - Hollow", 5.5f, 3.6f, 1.9f, Forest2_MushroomGlow, 5.5f, 2f);      // r 5.5: stops short of the
                                                                                           // bramble bed's west edge (5.7 m)
        Forest2_Glow("Glow - Crumble", 15f, 3.8f, 0f, new Color(0.62f, 0.66f, 1f), 4.2f, 2.5f); // r 4.2: lights the plank
                                                                                           // (1.4 m below) and the sag above,
                                                                                           // but not the stub's west face over
                                                                                           // the roof (4.41 m), its underside
                                                                                           // (5.3 m) or the bramble bed (4.3 m)
        Prop("mushrooms", 30f, 1.9f, 2.4f, 1.6f, 120f);
        Prop("mushrooms", 33f, -1.9f, 2.4f, 1.3f, 0f);
        Forest2_Glow("Glow - Far Hollow", 30f, 3.6f, 1.9f, Forest2_MushroomGlow, 6f, 2f);     // r 6: stops short of the crown's
                                                                                           // outer west face (6.36 m)
        // the secret's reward, in the crown passage, with a quiet music-box jingle you only hear in there
        Prop("chest", 40f, -1.9f, 2.4f, 1.6f, 0f);
        Forest2_Glow("Glow - Crown Passage", 41f, 4.6f, 0f, Forest2_EmberGlow, 6f, 2.2f);     // r 6: spills only onto the grove
                                                                                           // straight out of the passage mouth
        Forest2_Chime("Chime - Secret Chest", "Assets/Audio/Kenney Music Jingles/Pizzicato jingles/jingles_PIZZI07.ogg",
                      40f, 3.4f, -1.9f, 0.35f, 6f);

        // the hollow echoes: reverb zones along the tunnel (r 3.4, so they stay inside the trunk's walls and roofs and
        // nobody on the roof, the knots or the grove hears them)
        Forest2_EchoRow(-38f, -2f, 2f);      // root passage + low section (floor 0, ceiling 4.7, roof top 5.7)
        Forest2_EchoRow(3f, 42f, 4.4f);      // high section + crown passage (floor 2.4, ceiling 7.1, roof top 8.1)

        // trunk top: south edge only (the hard line runs along the north side), clear of the beds and the landings
        Prop("mushrooms", -30f, -3.4f, 5.7f, 1.4f, 0f);
        Prop("grass", -24f, -3.4f, 5.7f, 1.6f, 90f);
        Prop("plant", 28f, -3.4f, 8.1f, 1.6f, 0f);
        Prop("mushrooms", 33f, -3.3f, 8.1f, 1.5f, 45f);
        Prop("mushrooms", 16.5f, 6.5f, 10.5f, 1.4f, 0f);              // on the stub's top (10.5), past the roof's edge

        // the fallen crown's foliage (out of reach, well above every jump arc)
        Prop("tree", 41f, 6.5f, 12.5f, 4.5f, 0f);
        Prop("tree", 40f, -9f, 12.5f, 5f, 40f);
        Prop("tree", 44f, 0f, 12.5f, 4f, 120f);

        // easy route (corners away from the landings and the line)
        Prop("mushrooms", -43.5f, -49.5f, -5.6f, 3f, 0f);
        Prop("mushrooms", -36.5f, -49.8f, -5.6f, 2.4f, 90f);
        Forest2_Glow("Glow - Mushroom Hollow", -40f, -4f, -49.8f, Forest2_MushroomGlow, 8f, 1.5f);
        Prop("plant", -1.5f, -49f, -5.6f, 2.2f, 0f);
        Prop("grass", 3.5f, -49.2f, -5.6f, 2f, 45f);
        Prop("mushrooms", 26.5f, -43f, -3.4f, 2.2f, 0f);
        Prop("flowers-tall", 41f, -28f, 1f, 1.2f, 0f);

        // goal grove (trees and props kept off the three approaches to the portal, which all come from the west half)
        Tree("tree", 58f, 14f, 2.4f, 3f, 0f);
        Tree("tree-pine", 61f, -13f, 2.4f, 3f, 90f);
        Tree("tree", 63f, 3f, 2.4f, 3.2f, 45f);
        Tree("tree-pine-small", 52f, 18f, 2.4f, 2.5f, 0f);
        Tree("tree-pine-small", 53f, -18f, 2.4f, 2.5f, 0f);
        Prop("character-oobi", 55.5f, 3.5f, 2.4f, 1.2f, -90f);
        Prop("character-ooli", 55.5f, -3.5f, 2.4f, 1.2f, -90f);
        Prop("flowers", 56f, 9f, 2.4f, 1.5f, 0f);
        Prop("flowers", 57f, -6f, 2.4f, 1.4f, 60f);
        Prop("flowers-tall", 47f, 19f, 2.4f, 1.3f, 0f);
        Prop("flowers-tall", 51f, -21f, 2.4f, 1.3f, 0f);
        Prop("mushrooms", 60f, 18f, 2.4f, 1.8f, 0f);
        Prop("rocks", 61.5f, -9.5f, 2.4f, 1.6f, 20f);                  // by the pine, behind the portal
        Prop("stones", 59f, 10.5f, 2.4f, 1.4f, 0f);

        // the forest floor far below. FloorTree tops reach about -11 to -11.5: 5.4 m+ under the lowest easy platform
        // (-5.6) and a little above the death line (-14). They have no colliders, so a fall passes through them.
        ForestFloor(-85f, 85f, -70f, 40f);
        FloorTree("tree", -55f, -38f, 7f, 0f);
        FloorTree("tree-pine", -25f, -30f, 7.5f, 90f);
        FloorTree("tree", 8f, -30f, 7f, 30f);
        FloorTree("tree-pine", 30f, -55f, 7f, 0f);
        FloorTree("tree", -10f, 20f, 7.5f, 0f);
        FloorTree("tree-pine", 20f, 18f, 7f, 60f);
        FloorTree("tree", 72f, -32f, 7f, 0f);
        FloorTree("tree-pine", -70f, 22f, 7.5f, 0f);
        FloorTree("tree", -10f, -62f, 7f, 0f);
        FloorProp("rocks", -15f, -20f, 6f, 0f);
        FloorProp("mushrooms", 15f, -12f, 8f, 0f);

        return EndScene("Forest_2");
    }

    /// Low pink-gold sunset: the sun comes in low from the north (where the Epic_GloriousPink sky glows), warm
    /// ambient. Overrides the daytime light BeginScene sets; LevelPolish doesn't touch either.
    static void Forest2_Sunset()
    {
        var sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(22f, 160f, 0f);
            var l = sun.GetComponent<Light>();
            if (l != null)
            {
                l.color = new Color(1f, 0.75f, 0.56f);
                l.intensity = 1.05f;
            }
        }
        RenderSettings.ambientSkyColor = new Color(0.74f, 0.6f, 0.72f);
        RenderSettings.ambientEquatorColor = new Color(0.64f, 0.5f, 0.46f);
        RenderSettings.ambientGroundColor = new Color(0.26f, 0.2f, 0.18f);
    }

    /// Small point light (no shadows) for glowing mushrooms and embers. Decoration only.
    static void Forest2_Glow(string name, float x, float y, float z, Color color, float range, float intensity)
    {
        var go = new GameObject(name);
        go.transform.SetParent(decorGroup, false);
        go.transform.position = new Vector3(x, y, z);
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = range;
        light.intensity = intensity;
        light.shadows = LightShadows.None;
    }

    /// Hollow-log echo (a Unity AudioReverbZone, no extra asset): the Kenney footsteps and landing thuds that LevelPolish
    /// adds ring inside the trunk. Full effect within 0.75 r of the centre, fading out at r. Decoration only.
    static void Forest2_Echo(float x, float y, float z, float r)
    {
        var go = new GameObject($"Echo - Hollow ({x:0.#}, {y:0.#})");   // unique per position
        go.transform.SetParent(decorGroup, false);
        go.transform.position = new Vector3(x, y, z);
        var zone = go.AddComponent<AudioReverbZone>();
        zone.reverbPreset = AudioReverbPreset.Hallway;
        zone.minDistance = 0.75f * r;
        zone.maxDistance = r;
    }

    /// A row of echo zones along the trunk's centre line (z 0) from x0 to x1, at most 5 m apart, at height y, radius 3.4
    /// (neighbours overlap inside their full-effect cores, so the echo never drops out while you run through).
    static void Forest2_EchoRow(float x0, float x1, float y)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((x1 - x0) / 5f)) + 1;
        for (int i = 0; i < n; i++)
            Forest2_Echo(Mathf.Lerp(x0, x1, i / (float)(n - 1)), y, 0f, 3.4f);
    }

    /// A quiet looping 3D sound at one spot (linear fall-off to silence at `range` m), on the Effects volume slider.
    /// Decoration only: there is no trigger, you simply hear it when you get close.
    static void Forest2_Chime(string name, string clipPath, float x, float y, float z, float volume, float range)
    {
        var clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
        if (clip == null) { Debug.LogWarning("Forest_2: sound not found at " + clipPath); return; }
        var go = new GameObject(name);
        go.transform.SetParent(decorGroup, false);
        go.transform.position = new Vector3(x, y, z);
        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.loop = true;
        src.playOnAwake = true;
        src.volume = volume;
        src.spatialBlend = 1f;                          // 3D: only heard near the chest
        src.rolloffMode = AudioRolloffMode.Linear;
        src.minDistance = 1.5f;
        src.maxDistance = range;
        src.dopplerLevel = 0f;
    }

    // ======================================================================================
    // Forest_3 - Ancient Heights (cold sunset). The last and hardest Forest level. Three giant trees stand in a row,
    // west to east: the ELDER TREE (its trunk rises out of the spawn glade), the HEART TREE in the middle and the
    // CROWN TREE (the goal). Abilities: Sprint + Double Jump (the LevelLoadout). No shrine at the spawn any more.
    //
    // THE GOAL: on the Crown a 0.8 m hex stump stands 4-5 m south of the portal (x 47, z 3), between the two lines
    // everyone runs to it. The Dash shrine (the Cliffs world's ability) sits on it with a "DASH / PRESS E" board
    // behind it, read walking north, and a warm glow. Hard and medium run up its west side, easy its east side, both
    // 1.7 m from the shrine in plan (1.8 m from the eye), so it is in reach of the 3 m interact ray on the way in. The
    // secret lands 6-7 m north-west of it and runs past 5.5 m north of it, in plain view, before the portal.
    // The portal to Cliffs_1 is at (48, 8), on the secret's line.
    //
    // Reach used for every number below (sprint 12 m/s + a double jump timed for distance, edge to edge, incl. the
    // ~0.5 m capsule catch): flat 19.7 m | up 1.6: 16.9 | up 2.0: 16.0 | up 2.2: 15.5 | up 2.4: 14.9 | down 1.2: 21.4
    // | down 2.0: 22.3. Sprint single jump: 10.1 m flat, 11.65 m down 1.2; apex 1.6 m. Highest climb 3.2 m.
    // "share" = gap / reach (and rise / 3.2 on climbs). Times: shortest legal line at 12 m/s + 0.12 s start-up.
    //
    //   EASY   (blue sign)  south and round the long way, DOWN through the forest on wide islands and two wooden
    //                       bridges (the Root Bridge, the Bough Bridge), then four +2.2 m double-jump climbs back up
    //                       (E7-E10) and a 0.4 m drop onto the Crown. Jumps <= 40% wide on the intended line, the
    //                       climbs are 69% of the double-jump height (the Double Jump gate: a single jump tops out at
    //                       1.6 m, 1.9 m even if the 0.3 m step offset worked in the air). 2 checkpoints (E4 Knot,
    //                       E6 Oak). Intended line ~168 m = ~14.1 s; the best line with void cuts <= 65%: 157.3 m = 13.2 s.
    //   HARD   (red sign)   straight-ish through the middle, dipping south round the Heart Tree: five long sprint +
    //                       double-jump leaps from stump to stump, with a crumbling block and a blinking block.
    //                       glade -> H1 16.2 down 1.2 (76%), H1 -> H2 crumble 15.68 flat (80%; 81-82% on the straight
    //                       line through H2, whose chord takes 0.37 s, under the 0.5 s crumble warning), H2 -> H3 15.49
    //                       (79%), H3 -> H4 blink 11.6 up 2.0 (72.5%), H4 -> Crown 12.45 up 1.6 (74%). Checkpoint on H3.
    //                       Line with every jump <= 80%: 117.3 m = 9.90 s (9.79 s with 85% cuts), incl. the swerve
    //                       round the shrine stump (+0.2 m). 25% faster than easy's cut line, 30% than its intended line.
    //   SECRET (no signs)   dead straight along z = 8, from the strip behind the Elder Trunk to the portal: three
    //                       narrow (1.2 m) branch planks over the void and four leaps of 86-87% (12.9 up 2.4, 17.0 flat,
    //                       13.9 up 2.0, 19.4 down 2.0), each landing on a 1.2 m plank (or the Crown) at full speed;
    //                       the double-jump window is ~0.32 s on the +2.4 leap. The hardest jumps in the level and the
    //                       fastest way: 96.7 m = 8.18 s (~8.4 s real), 17% faster than hard (16% against hard with
    //                       85% cuts). No checkpoint (risk for reward; a respawn can't be placed on a 1.2 m plank): a
    //                       miss = back to the spawn, 14 m from the first leap.
    //                       Way in: walk round the Elder Trunk's north-west corner onto the strip behind it. The trunk
    //                       hides the strip from the whole glade and every plank from the spawn point. The planks are
    //                       visible from further on (S1 from the glade's south-east corner and H1, S2/S3 from the glade's
    //                       south half and E1), but only as planks in the distance: nothing shows the way onto them.
    //                       The hint: a warm glow on the strip leaks round the trunk's north-west corner onto the
    //                       glade, with a mushroom clump at the corner and a row of plants along the strip's north
    //                       edge; a chest waits where it lands.
    //   MEDIUM (unsigned)   from the Bough Bridge's north edge up onto the X1 Knot (+2.4) and up again onto H3 (+2.4),
    //                       then hard's last two (gentler, 72-74%) jumps. Max share 75% (the height on the two climbs):
    //                       it skips hard's three 76-80% leaps. 141.5 m = 11.9 s, ~12.5 s with the usual blink wait
    //                       (it reaches H4 while it is gone, 8.8-9.8 s): between easy and hard in time AND difficulty.
    //
    // Old problems fixed: the Double Jump shrine at the spawn is gone (LevelLoadout). The E7 Rail and E6 Wall E
    // easy->hard crossovers no longer exist: easy runs low and far from hard and the only way across is the unsigned X1
    // medium. The secret is straight, fastest and hardest; the start and portal moved onto its line.
    // Skips and crossovers checked (sprint + double jump, hexes measured as hexes, flats facing +-x):
    //   E1->H1 116%, E3->H2 117%, E3->H1 120%, X1->H2 107%, E7->H3 135%, E7->H4 +4.6 (impossible), E8->H4 111%,
    //   E9->H4 84% and E10->H4 81% (both backwards: slower than going on to the Crown), E9->Crown 85% (jumps over
    //   E10 on the same line, saves ~0.1 s and is harder than any hard jump), H2->H4 165%, H1->H3 and H3->Crown (+3.6)
    //   impossible, glade->H2 impossible, S-planks -> hard pieces 61-98% (backwards), H1/H4 -> planks +3.6 (impossible),
    //   glade south of the trunk -> S1 ~101%, strip->S2 / S1->S3 / S2->Crown impossible.
    //   Mixed lines: glade -> E3 cut 76% = 13.2 s; H1 -> E3 bridge -> X1 at up to 78% = 11.9 s. The fastest line with no
    //   jump above 80% other than hard itself is 11.9 s, so nothing is both easier and faster than hard.
    // All barriers (trunks, portal posts) are off the Ground layer; the trunk tops are 25 m+ above any take-off or buried
    // under their islands.
    //
    // H4 Blink runs on the level stopwatch (starts on the first key): solid 3 s, gone 1 s, offset 2.2, so it is solid
    // from 5.8 to 8.8 s, gone 8.8-9.8 s, solid again 9.8-12.8 s, ... A perfect hard run reaches H3 at ~6.0 s and H4 at
    // ~7.2 s (~1.1 s before it starts to shake at 8.35 s), so it never waits. A sloppy run waits for it; respawned
    // players learn the 4 s cycle from H3.
    //
    // Sound and looks: the planks are named "...Plank" / "...Bridge" so Footsteps plays wood on them (grass on the
    // islands and stumps); LevelPolish adds the Forest music, fireflies, post-processing and grass/flower props on the
    // big islands. The light matches the Cold Sunset sky (its sun is low in the north; raised to 26 deg so the tops stay
    // readable) and the fog matches its blue-grey horizon. Giant tree crowns stand on the Elder and Heart trunks, earth
    // trunks hold up the easy islands and the Crown, rope rails line the bridges, young pines grow on the easy steps, an
    // NPC with a little camp greets you at the spawn and another waits by the portal, a warm glow marks the Dash
    // shrine (another leaks round the Elder Trunk from the secret strip), and a forest of floor trees fills the void below.
    //
    // Target times (perfect runs, shortest legal line / real): secret 8.18 / ~8.4 s < hard 9.90 / ~10.2 s <
    // medium 11.9 / ~12.5 s < easy 13.2-14.1 / ~14.5 s.
    // ======================================================================================
    static string BuildForest3()
    {
        BeginScene("Level_Forest_3_AncientHeights", "AllSkyFree/Cold Sunset/Cold Sunset.mat", new Color(0.64f, 0.67f, 0.72f));
        Forest3_ColdSunset();
        Color easyBlue = new Color(0.45f, 0.8f, 1f);     // blue = safe and slow
        Color hardRed = new Color(1f, 0.45f, 0.35f);     // red = risky and fast
        Color dashOrange = new Color(1f, 0.55f, 0.2f);   // the Dash colour (Practice level)

        // ================= SPAWN GLADE and the ELDER TREE. The trunk stands on the glade's east edge and splits it:
        // the open south part (EASY off the south edge, HARD off the east edge) and the narrow north strip behind the
        // trunk (SECRET). The trunk is 6 m wide and 32 m tall, off the Ground layer, and runs 0.5 m past the glade's
        // east edge, so you can't walk round its east side: the only way onto the strip is round the north-west corner.
        Island("Spawn Glade", -43f, 1f, 16f, 18f, 0f, 4f, G.Shared);           // x -51..-35, z -8..10
        Barrier("Elder Trunk", -37.5f, 3.25f, 6f, 6f, 32f, 58f, G.Shared);     // x -40.5..-34.5, z 0.25..6.25, down to the floor

        // ================= SECRET (no signs): straight east along z = 8. Narrow branch planks (1.2 m wide, 5 m long).
        // From the strip's east edge (x -35): 12.9 m gap, up 2.4 (86.6%, and 75% of the double-jump height).
        Plank("S1 Branch Plank", -19.6f, 8f, 5f, 1.2f, 2.4f, G.Secret);       // x -22.1..-17.1
        Plank("S2 Branch Plank", 2.4f, 8f, 5f, 1.2f, 2.4f, G.Secret);         // x -0.1..4.9: gap 17.0, flat (86.3%)
        Plank("S3 Branch Plank", 21.3f, 8f, 5f, 1.2f, 4.4f, G.Secret);        // x 18.8..23.8: gap 13.9, up 2.0 (87.0%)
        // then gap 19.4, down 2.0 (86.8%) onto the Crown Tree's west edge (x 43.2) and straight east through the portal

        // ================= HARD (red sign): five sprint + double-jump leaps, dipping south round the Heart Tree.
        Barrier("Heart Trunk", 10f, -8f, 8f, 8f, 30f, 56f, G.Shared);         // x 6..14, z -12..-4: the landmark in the middle
        Hex("H1 Stump", -17.3f, -8.8f, 3f, -1.2f, 4f, G.Hard);                // from the glade's east edge: gap 16.2, down 1.2 (76%)
        Vanish("H2 Crumble", 0.45f, -18.2f, 4f, 4f, -1.2f, G.Hard);           // gap 15.68, flat (80%, 81-82% straight through: the hardest hard jump). Crumbles 0.5 s after you land: keep moving
        Hex("H3 Stump", 18.3f, -26.9f, 3f, -1.2f, 4f, G.Hard);                // gap 15.49, flat (79%). Checkpoint (hard + medium)
        Blink("H4 Blink", 30.9f, -17f, 4f, 4f, 0.8f, 3f, 1f, 2.2f, G.Hard);   // gap 11.6, up 2.0 (72.5%). Solid 5.8-8.8 s on the stopwatch (see the top)
        // then gap 12.45, up 1.6 (74%) onto the Crown Tree's south-west corner, and up the shrine stump's west side

        // ================= EASY (blue sign): south and down through the forest, then four double-jump climbs.
        Island("E1 Step", -44f, -15f, 8f, 6f, -2f, 3f, G.Easy);               // off the glade's south edge: gap 4, down 2
        Island("E2 Hollow", -44f, -28f, 8f, 8f, -4f, 3f, G.Easy);             // gap 6, down 2. x -48..-40, z -32..-24
        Barrier("E2 Hollow Trunk", -44f, -28f, 2.6f, 2.6f, -6.5f, 19.5f, G.Shared);
        Plank("E3 Root Bridge", -28f, -28f, 24f, 3f, -4f, G.Easy);            // x -40..-16 (butts onto E2)
        Island("E4 Knot", -10f, -42f, 8f, 8f, -6f, 3f, G.Easy);               // from the bridge's end: gap 8.7, down 2 (39%). Checkpoint (easy 1)
        Barrier("E4 Knot Trunk", -10f, -42f, 2.6f, 2.6f, -8.5f, 17.5f, G.Shared);
        Plank("E5 Bough Bridge", 10f, -44f, 32f, 3f, -6f, G.Easy);            // x -6..26, z -45.5..-42.5 (butts onto E4 and E6)
        Island("E6 Oak", 30f, -44f, 8f, 8f, -6f, 3f, G.Easy);                 // x 26..34, z -48..-40. Checkpoint (easy 2)
        Barrier("E6 Oak Trunk", 30f, -44f, 2.6f, 2.6f, -8.5f, 17.5f, G.Shared);
        Island("E7 Step", 40f, -39f, 6f, 6f, -3.8f, 3f, G.Easy);              // x 37..43, z -42..-36: gap 3, up 2.2 (double jump: 69% of its height)
        Island("E8 Step", 49f, -32f, 6f, 6f, -1.6f, 3f, G.Easy);              // x 46..52, z -35..-29: gap 3.2, up 2.2 (double jump). 16.5 m from H4 (+2.4, 111%)
        Island("E9 Step", 52f, -25f, 6f, 6f, 0.6f, 3f, G.Easy);               // x 49..55, z -28..-22: gap 1, up 2.2 (double jump)
        Island("E10 Step", 54f, -17f, 6f, 6f, 2.8f, 3f, G.Easy);              // x 51..57, z -20..-14: gap 2, up 2.2 (double jump)
        // then gap 6, down 0.4 onto the Crown Tree's south edge, and up the shrine stump's east side
        // Earth trunks under the climbing steps (like E2/E4/E6): off the Ground layer, tops 2.5 m under each step's top,
        // inside its underside (which reaches 3 m down), 1.7 m in from every edge, down to the floor. Looks only.
        Barrier("E7 Step Trunk", 40f, -39f, 2.6f, 2.6f, -6.3f, 19.7f, G.Shared);
        Barrier("E8 Step Trunk", 49f, -32f, 2.6f, 2.6f, -4.1f, 21.9f, G.Shared);
        Barrier("E9 Step Trunk", 52f, -25f, 2.6f, 2.6f, -1.9f, 24.1f, G.Shared);
        Barrier("E10 Step Trunk", 54f, -17f, 2.6f, 2.6f, 0.3f, 26.3f, G.Shared);

        // ================= MEDIUM crossover (unsigned): Bough Bridge -> X1 -> H3, then hard's last two jumps.
        Hex("X1 Knot", 10f, -36f, 3f, -3.6f, 4f, G.Easy);                     // from the bridge's north edge: gap 4.8, up 2.4 (75% of the height); then gap 9.25, up 2.4 (62%) onto H3

        // ================= THE CROWN TREE (goal): the Dash shrine on a stump between the run lines, then the portal.
        Island("Crown Tree", 50.2f, 1f, 14f, 18f, 2.4f, 2f, G.Shared);        // x 43.2..57.2, z -8..10
        Barrier("Crown Tree Trunk", 50.2f, 1f, 5f, 5f, 0.9f, 26.9f, G.Shared); // top buried in the island's underside (below the stump's bottom, 1.2)
        Hex("Shrine Stump", 47f, 3f, 2.4f, 3.2f, 2f, G.Shared);               // x 45.8..48.2, z 1.6..4.4, 0.8 m up: the hard line swerves round its west side (+0.2 m), easy its east side

        // ================= Gameplay
        PlayerStart(-47f, 1f, 0f, 128f);                                       // facing south-east: HARD sign half-left, EASY sign half-right
        Sign("HARD\n(QUICK)", -38f, -2.5f, 0f, 115f, hardRed);                  // near the glade's east edge, beside (not on) the hard take-off line
        Sign("EASY\n(LONG)", -41.6f, -6.6f, 0f, 175f, easyBlue);               // by the south edge, 2 m east of the spawn -> E1 line and 4 m from the hard line
        CheckpointAt(-10f, -42f, -6f, 8f, 8f, 90f);                            // easy 1 (E4 Knot), facing the Bough Bridge
        CheckpointAt(30f, -44f, -6f, 8f, 8f, 60f);                             // easy 2 (E6 Oak), facing the climb
        CheckpointAt(18.3f, -26.9f, -1.2f, 4f, 4f, 50f);                       // hard + medium (H3 Stump): 3 x 3 trigger covers the whole stump (the fast line cuts its north corner); respawn 0.8 m from the centre, facing H4
        Shrine(DashShrinePrefab, 47f, 2.5f, 3.2f, 200f);                       // Dash: on the stump's south half, 1.5-2 m from both run lines (interact ray 3 m)
        Sign("DASH\nPRESS E", 47f, 3.45f, 3.2f, 0f, dashOrange);               // on the stump right behind the shrine, read walking north; board x 45.9..48.1, z 3.25..3.65, 4.2-5.6 m up: inside the stump's outline
        PortalGate(48f, 8f, 2.4f, 90f, "Cliffs_1");                            // on the secret's line (z 8): it runs straight in. Posts z 6.2..6.9 / 9.1..9.8, 1.8 m clear of the stump

        // ================= Decoration (props have no colliders; trees keep clear of every jump and run line)
        // Spawn glade
        Tree("tree-pine", -49.8f, -6.8f, 0f, 2.6f, 0f);
        Tree("tree", -49.8f, 8.6f, 0f, 2.8f, 90f);
        Prop("hedge", -50.5f, -3.2f, 0f, 2.6f, 90f);
        Prop("hedge", -50.5f, 4.6f, 0f, 2.6f, 90f);
        Prop("character-oodi", -49.6f, 1.2f, 0f, 1.2f, 85f);                   // a friendly face beside the spawn...
        Prop("crate", -49.9f, -0.9f, 0f, 1.4f, 20f);                           // ...with a little traveller's camp (behind the spawn, off every line)
        Prop("barrel", -49f, -1.8f, 0f, 1.3f, 0f);
        Prop("flowers-tall", -50.3f, 6.7f, 0f, 1.3f, 0f);
        Prop("mushrooms", -40.95f, 4.4f, 0f, 1.6f, 30f);                       // at the foot of the Elder Trunk
        Prop("rocks", -38.4f, -7.4f, 0f, 1.5f, 20f);
        Prop("mushrooms", -42.6f, 9.3f, 0f, 1.4f, 20f);                        // secret hint at the trunk's north-west corner...
        Prop("flowers", -40.2f, 9.55f, 0f, 1.3f, 90f);                         // ...plants along the strip's north edge behind it
        Prop("grass", -38.4f, 9.55f, 0f, 1.3f, 0f);                            // (1.55 m off the z 8 run line)...
        Prop("flowers", -36.8f, 9.55f, 0f, 1.2f, 180f);                        // ...the last 1.8 m short of the take-off edge (x -35)
        Forest3_Glow("Secret Strip Glow", -39f, 1f, 8.4f, new Color(1f, 0.75f, 0.45f), 5f, 1.6f);   // ...and a warm glow on the strip:
                                                                               // it lights the strip and the trunk's north face and spills
                                                                               // round the north-west corner onto the glade (not the trunk's
                                                                               // west face, which faces away; 10 m+ from the spawn)
        Prop("tree", -37.5f, 3.25f, 31.5f, 13f, 30f);                          // the Elder Tree's crown, 32 m up
        Prop("tree", 10f, -8f, 29.5f, 14f, 75f);                               // the Heart Tree's crown, 30 m up

        // Easy route
        Tree("tree-pine-small", -47.2f, -17.3f, -2f, 2.2f, 0f);                // E1's south-west corner, 2 m+ off the E1 -> E2 lines
        Tree("tree", -46.6f, -30.6f, -4f, 2.4f, 0f);                           // E2 Hollow
        Forest3_RopeRail(-38f, -26f, -29.25f, -4f);                            // Root Bridge, south side (east end left open)
        Forest3_RopeRail(-24f, -17f, -26.75f, -4f);                            // Root Bridge, north side (west end left open)
        Tree("tree-pine", -12.6f, -44.6f, -6f, 2.4f, 0f);                      // E4 Knot
        Forest3_RopeRail(-3f, 23f, -45.25f, -6f);                              // Bough Bridge, south side (north side open for the X1 hop)
        Tree("tree", 31.6f, -46.4f, -6f, 2.6f, 0f);                            // E6 Oak
        Prop("mushrooms", 27f, -47.2f, -6f, 1.3f, 0f);
        Prop("mushrooms", 42.2f, -41.3f, -3.8f, 1.3f, 90f);                    // E7 Step
        Tree("tree-pine-small", 54.3f, -27.3f, 0.6f, 2f, 30f);                 // E9's south-east corner, 3 m off the centre line

        // Crown Tree
        Tree("tree", 55.4f, 8.4f, 2.4f, 3f, 0f);
        Tree("tree-pine", 56f, -3.2f, 2.4f, 2.6f, 0f);
        Prop("hedge", 54.4f, 9.55f, 2.4f, 2.4f, 0f);
        Prop("character-oopi", 51.9f, 9.2f, 2.4f, 1.2f, 240f);                 // waiting by the portal
        Prop("chest", 44.4f, 9.6f, 2.4f, 1.5f, 200f);                          // the secret's reward, beside where it lands
        Prop("flag", 46.8f, 9.75f, 2.4f, 1.6f, 0f);
        Prop("mushrooms", 55.4f, 1.3f, 2.4f, 1.3f, 0f);
        Prop("flowers", 56.2f, 5.6f, 2.4f, 1.4f, 0f);
        Forest3_Glow("Dash Shrine Glow", 47f, 4.6f, 2.5f, dashOrange, 4.5f, 1.6f);   // warm light on the shrine against the cold sky

        // Forest floor, 26 m below: tree tops stay 4 m+ under the route and clear of every jump
        ForestFloor(-70f, 74f, -66f, 30f);
        FloorTree("tree-pine", -28f, 20f, 10f, 0f);
        FloorTree("tree", -60f, -18f, 10f, 90f);
        FloorTree("tree-pine", -62f, 16f, 10f, 180f);
        FloorTree("tree-pine", -28f, -44f, 9f, 45f);
        FloorTree("tree", -2f, -28f, 9f, 0f);
        FloorTree("tree-pine", 22f, -36f, 8f, 90f);
        FloorTree("tree", 24f, 0f, 9f, 270f);
        FloorTree("tree", 4f, 26f, 11f, 180f);
        FloorTree("tree-pine", 36f, 24f, 11f, 0f);
        FloorTree("tree", 40f, 0f, 10f, 45f);
        FloorTree("tree", 66f, 8f, 9f, 90f);
        FloorTree("tree-pine", 66f, -28f, 10f, 0f);
        FloorTree("tree", -4f, -62f, 10f, 0f);
        FloorTree("tree-pine", 44f, -58f, 10f, 270f);
        FloorTree("tree-pine", -50f, -52f, 9f, 30f);                           // more floor forest where the void looked bare
        FloorTree("tree", 14f, -60f, 9.5f, 120f);
        FloorTree("tree-pine", 60f, -50f, 9f, 200f);
        FloorTree("tree", -14f, 20f, 10f, 60f);
        FloorTree("tree-pine", 52f, 24f, 10f, 0f);
        FloorTree("tree", -46f, 26f, 9f, 300f);
        FloorTree("tree-pine", -6f, -4f, 9f, 150f);
        FloorProp("rocks", -40f, -12f, 7f, 0f);
        FloorProp("mushrooms", -16f, -20f, 7f, 30f);
        FloorProp("rocks", 30f, -30f, 6f, 90f);
        FloorProp("mushrooms", 62f, -10f, 6f, 0f);

        return EndScene("Forest_3");
    }

    /// Forest_3: a low rope rail along one side of a wooden bridge, from x0 to x1 at z. Collider-free props, so it
    /// never blocks a jump or a landing; it only makes the bridge read as a bridge. Pieces never overlap (no z-fighting).
    static void Forest3_RopeRail(float x0, float x1, float z, float top)
    {
        const float piece = 1.9f;                                   // fence-rope is 0.95 m long at scale 1
        int n = Mathf.Max(1, Mathf.FloorToInt((x1 - x0) / piece));
        float step = (x1 - x0) / n;
        for (int i = 0; i < n; i++)
            Prop("fence-rope", x0 + step * (i + 0.5f), z, top, 2f, 0f);
    }

    /// Forest_3: light that matches the Cold Sunset sky. Its sun sits low in the north (azimuth ~-5 deg, 15 deg up, from
    /// the AllSkyFree demo scene and the panorama), so the light comes from there, raised to 26 deg so platform tops stay
    /// readable; near-white warm sun, cool blue ambient. Overrides the daytime light BeginScene sets; LevelPolish
    /// doesn't touch either.
    static void Forest3_ColdSunset()
    {
        var sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(26f, 176f, 0f);
            var l = sun.GetComponent<Light>();
            if (l != null)
            {
                l.color = new Color(1f, 0.89f, 0.78f);
                l.intensity = 1.1f;
            }
        }
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.48f, 0.52f, 0.62f);
        RenderSettings.ambientGroundColor = new Color(0.24f, 0.24f, 0.3f);
    }

    /// Forest_3: small point light (no shadows), decoration only.
    static void Forest3_Glow(string name, float x, float y, float z, Color color, float range, float intensity)
    {
        var go = new GameObject(name);
        go.transform.SetParent(decorGroup, false);
        go.transform.position = new Vector3(x, y, z);
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = range;
        light.intensity = intensity;
        light.shadows = LightShadows.None;
    }
}
#endif
