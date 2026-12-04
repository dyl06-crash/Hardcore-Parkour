#if UNITY_EDITOR
using UnityEngine;

// Layouts for the three Cliffs levels (World 3). Built by CliffLevelBuilder.cs
// (Tools > Hardcore Parkour > Build Cliff Levels). Change the designs here, not in the scenes.
//
// Numbers: x = left/right, z = forward, "top" = height of the walking surface. All in metres.
// Gaps in the comments are edge to edge.
//
// Abilities: the Cliffs world's LevelLoadout gives Sprint + Double Jump + Dash (no shrines in this world).
//
// TEAM RULE: CLIFFS levels must REQUIRE DASH (DashAbility, Q). With Sprint and Double Jump a plain gap in the open
// reaches ~19 m, so a long gap can't force a dash. Instead every route (easy, hard and secret) has a DASH GATE: a pit
// (often spiked) under a low rock roof. The roof stops you jumping high, so only a dash carries you across.
// Each level's header has its own reach numbers (frame-simulated from PlayerMovement + DashAbility).
//
// THEME: you are on the side of a cliff: a full rock wall on one side the whole way, the open canyon drop on the
// other. Lamps light every tunnel and cave.
//
// Like the Ice and Forest levels, every Cliffs level has three ways to the goal, and the harder the way, the faster it is:
//   EASY    (blue sign) long and twisty: ledges, rope bridges and switchback tiers, the gentlest dash gate.
//   HARD    (red sign)  shorter: rock pillars and sea stacks, crumbling and blinking blocks, a wider dash pit.
//   SECRET  (no signs)  the fastest and the hardest: a cave behind a hidden opening in the cliff face.
// Unsigned MEDIUM crossovers (where a level has them) sit between easy and hard in time and difficulty.
// Each level has its own shape:
//   Cliffs_1  THE HEADLAND: the face runs the whole level on your left; a headland and a rock fin cut across the
//             outside routes. The secret cave mouth hides behind a fallen slab by the spawn.
//   Cliffs_2  THE CLIFF FACE: a 28 m face at dusk with a rock rib (the Rib) jutting out halfway. Easy climbs switchback
//             tiers, hard hops sea stacks out over the canyon, the secret runs behind the face from Door W.
//   Cliffs_3  THE SUMMIT, the finale: easy and hard both go out through tunnels in the Prow, a rock rib running into
//             the canyon; the secret climbs straight up INSIDE the mountain. The portal goes back to the main menu.
public static partial class CliffLevelBuilder
{
    // ======================================================================================
    // Cliffs_1 - THE HEADLAND. World 3, level 1: the gentlest Cliffs level, and the first one that needs DASH (Q).
    //
    // THEME: you are on the side of a cliff. The sandstone cliff face (x = 0, 18-20 m tall, standing on the canyon
    // floor) runs the WHOLE level on your left; the open canyon drop is on your right (+x). Halfway along, a big headland
    // (x 0..20, 14 m tall) juts out of the face, and a rock fin (x 20..52, 14 m tall) sticks out of the headland across
    // both outside routes. North of the fin the East Buttress (x 29..31) walls easy's last leg on its left.
    // Spawn ledge in the south bay (y 0, rope fence on its open rims), goal ledge in the north bay (y 4.8), portal to
    // Cliffs_2. No shrines: the world's LevelLoadout gives Sprint + Double Jump + Dash. One "DASH = Q" reminder sign.
    //
    // THE DASH GATE. Every route has one, so every route needs Dash:
    //   run-up (Ground) -> 2.4 m rock face -> APRON -> low roof -> spike pit -> landing (Ground)
    //   * A 2.4 m face can only be climbed with the double jump: a single jump plus the 0.3 m step offset reaches about
    //     1.9-2.0 m. So you always arrive on the apron with NO jumps left.
    //   * The apron is a Wall (layer 0): you can run on it, but you can't jump from it and landing on it doesn't
    //     give the double jump back.
    //   * A roof 2.2 m above the apron starts 1.5 m before the pit and ends 1.5 m after it, so no jump arc can go
    //     over the pit. The double-jump climb under a 4 m+ open apron still clears the roof front at full sprint.
    //   * Spikes fill the pit, with the kill trigger 0.25 m below the lip (the spike bed is the visible floor).
    //     Walking off the lip at 12 m/s clears 1.4 m at most (about 1.55 m skimming in under the roof front), so the
    //     2.5-4.0 m pits need a dash. Press Q at, or just before, the lip.
    //   The longest pit a 60 fps dash (8 frames, 3.33 m) clears from a no-jump lip is about 5.0 m (4.4 m in the
    //   stricter model), so the pits are easy 50% / hard 64% / secret 72% and 80% of it (57 / 73 / 82 / 91% strict).
    //   Q windows at 60 fps, sprint / walk:
    //     easy 2.5 m: 267 / 417 ms | hard 3.2 m: 217 / 317 ms | secret 3.6 m: 183 / 267 ms, then 4.0 m: about 150 / 200 ms.
    //   No apron can be reached with the double jump unused: the best try (H2 -> round the rib's south end -> ET apron)
    //   is a 21.8 m path, and a single jump down 2.4 m plus a dash only reaches about 18 m. The Gully Rib walls the
    //   hard gully off from the easy gate.
    //
    // ROUTES (skilled, sprinting, no dash spam; time = path / 12 m/s + stalls - 0.13 s per mandatory ground dash):
    //   EASY   (blue sign) 124.7 m signed, about 118.6 m on its best line, about 10.15-10.95 s. Step down onto the
    //          rope bridges at y -2.4 and go out round the headland on the canyon side. 4 m hops (42% of a sprint jump),
    //          the easy gate in the fin (2.5 m pit), rope bridges north along the East Buttress, then two double-jump
    //          step-ups (E8, a 3.5 m tread, then the goal ledge) to y 4.8. E8 costs a 0.25-0.5 s stall.
    //   HARD   (red sign) about 91 m, about 7.5-7.65 s, 25-30% faster than easy. Double-jump up onto H1 (y 2.4; a
    //          skilled runner skips it: spawn edge (16, 11.8) -> H2 is 8.3 m up 2.4, 58% of the double-jump reach), then
    //          6 m and 7 m gaps up the gully between the headland and the Gully Rib. Then the hard gate (3.2 m pit), and
    //          a 13 m double-jump leap from H3 Rim to the goal ledge (68% of the 19.2 m sprint + double-jump reach;
    //          land in the lane x 20.5..24).
    //   SECRET (no signs) about 80.2 m, about 6.6 s, 12-14% faster than hard (about 6.12 vs 6.9 s, 11%, with optimal
    //          dash spam). The cave mouth in the inside corner by the spawn (x 0..3) is hidden behind the Cave Screen, a
    //          fallen slab that leaves a 1.5 m crack against the cliff face (the crack costs about 0.85 m, 0.07 s). From
    //          the spawn you only see the western 0.9 m of the mouth, as a dark crack beside the cliff, and two coins on
    //          the ground leading to it; from the east (H1, H2, E1-E3) the slab hides it completely (ray-checked).
    //          Inside, a lamp-lit cave runs north INSIDE the headland with two dash gates back to back (4 m aprons,
    //          3.6 m and 4.0 m pits: the level's hardest moves). It climbs 0 -> 2.4 -> 4.8 and comes straight out onto
    //          the goal ledge next to a chest.
    //   MEDIUM (unsigned, for players to find): hard can drop down to easy in two places. Both are between easy
    //          and hard in time and difficulty:
    //          - M1: H2 -> round the south end of the rib -> E4, then easy's gate and finish: about 111 m, 9.5-10.1 s.
    //          - M2: H3 Rim (after the hard gate) -> E5 -> E6 -> E7 -> E8, skipping the 13 m leap: about 110-112 m,
    //            9.6-10.2 s (the East Buttress blocks the old H3 -> E6 and E6 -> E8 diagonals).
    //          Easy can't climb up to hard (4.8 m lower) until the goal ledge. No line is easier and faster than hard.
    // SPEEDRUN CHECKS: every wall top is far above anything you can jump from (rib 9 vs the gully's 2.4; fin, headland
    // and buttress 14 vs 4.8; cave screen 6.5 vs the spawn's 0; cliff 18-20; overhangs 10.6+). Flying round the fin's
    // east end (x 52) is a 39 m path; sprint + double jump + dash reaches 24-28 m. The headland corners are solid 14 m
    // rock and the cave is sealed (cliff 20, headland 14, cave roofs 14). A dash used to reach an apron early is still
    // on cooldown at its pit.
    // Sound: LevelPolish plays the Cliffs music, and wood footsteps on the rope bridges and the hard boardwalk (pieces
    // named "Bridge" / "Boardwalk"); the rock is stone. Props: rope fences and poles from the Kenney kit, no colliders.
    // ======================================================================================
    static string BuildCliffs1()
    {
        BeginScene("Level_Cliffs_1_TheHeadland", "AllSkyFree/Epic_GloriousPink/Epic_GloriousPink.mat", new Color(0.86f, 0.72f, 0.66f));

        // ================= THE CLIFF. The face runs along x = 0 for the whole level, on your left all the way, and stands
        // on the canyon floor (y -30) so it never floats when you look down.
        Wall("Cliff Face South", -5f, 2f, 10f, 28f, 18f, 48f, G.Shared);       // z -12..16
        Wall("Cliff Face Middle", -5f, 42f, 10f, 52f, 20f, 50f, G.Shared);     // z 16..68, stands 6 m above the headland behind it
        Wall("Cliff Face North", -5f, 82f, 10f, 28f, 18f, 48f, G.Shared);      // z 68..96
        Wall("Goal Overhang", 1.5f, 78f, 3f, 8f, 12.6f, 1f, G.Shared);         // slab over the goal ledge, 6.8 m up (out of reach)

        // Spawn in the south bay (y 0), goal in the north bay (y 4.8).
        Rock("Spawn Ledge", 8f, 5f, 16f, 22f, 0f, 20f, G.Shared);              // x 0..16, z -6..16
        Rock("Goal Ledge", 12f, 77f, 24f, 18f, 4.8f, 24.8f, G.Shared);         // x 0..24, z 68..86

        // The headland: x 3..20 is solid rock; the secret cave runs through x 0..3 (between it and the cliff face).
        Wall("Headland Rock", 11.5f, 42f, 17f, 52f, 14f, 34f, G.Shared);       // x 3..20, z 16..68, top 14
        Wall("Gully Overhang", 21.75f, 26f, 3.5f, 10f, 11.6f, 1f, G.Shared);   // ledge of rock over the hard gully, 8 m above it

        // The Gully Rib and the Fin. The rib (top 9, 6.6 m above the gully) splits the hard gully (x 20..27) from the
        // easy side until the fin. The fin closes every outside route; each one has its own tunnel through it.
        Wall("Gully Rib", 28f, 29f, 2f, 22f, 9f, 29f, G.Shared);               // x 27..29, z 18..40
        Wall("Fin West Jamb", 21f, 44f, 2f, 8f, 14f, 34f, G.Shared);           // x 20..22, z 40..48 (joins the headland)
        Wall("Fin Middle", 29.15f, 44f, 8.3f, 8f, 14f, 34f, G.Shared);         // x 25..33.3
        Wall("Fin East", 44.35f, 44f, 15.3f, 8f, 14f, 34f, G.Shared);          // x 36.7..52: too far out to fly round
        // North of the fin a buttress of the headland walls easy's north leg on its left (top 14, out of reach). It leaves
        // H3 -> E5 open (z 48..55) and blocks the H3 -> E6 and E6 -> E8 diagonals, which only slows easy and M2.
        Wall("East Buttress", 30f, 64f, 2f, 18f, 14f, 34f, G.Shared);          // x 29..31, z 55..73 (corner-touches E7)

        // ================= EASY: down onto the rope bridges, out round the headland on the canyon side, through the
        // easy gate in the fin, north over the last bridge, then two double-jump step-ups onto the goal ledge.
        Bridge("E1 Rope Bridge", 23f, 3.5f, 12f, 3f, -2.4f, G.Easy);           // gap 1, down 2.4 off the spawn ledge (walk off)
        Rock("E2 Outcrop", 36f, 4f, 6f, 8f, -2.4f, 17.6f, G.Easy);             // gap 4 (42% of a sprint jump, 71% walking)
        Bridge("E3 Rope Bridge", 36f, 17f, 3f, 10f, -2.4f, G.Easy);            // gap 4, turn north
        Rock("E4 Runway", 35f, 30f, 6f, 8f, -2.4f, 17.6f, G.Easy);             // gap 4. 8 m run-up to the gate. Checkpoint (easy)
        // EASY GATE (x 33.3..36.7, lip y 0)
        Wall("ET Apron", 35f, 37f, 6f, 6f, 0f, 20f, G.Easy);                  // up 2.4 (double jump), 6 m open apron, no jumping from it
        Wall("ET Lip", 35f, 40.75f, 3.4f, 1.5f, 0f, 20f, G.Easy);              // 1.5 m under the roof before the pit
        Wall("ET Pit Floor", 35f, 42.75f, 3.4f, 2.5f, -0.7f, 19.3f, G.Easy);
        Spikes("ET Spikes", 35f, 42.75f, 3.4f, 2.5f, -0.7f);                   // DASH PIT 2.5 m (50%): kill 0.25 m below the lip. Q window 267 / 417 ms
        Rock("ET Landing", 35f, 46f, 3.4f, 4f, 0f, 20f, G.Easy);
        Wall("ET Roof Low", 35f, 42.75f, 3.4f, 5.5f, 14f, 11.8f, G.Shared);    // 2.2 m above the lip, z 40..45.5: no jumping over the pit
        Wall("ET Roof High", 35f, 46.75f, 3.4f, 2.5f, 14f, 9.2f, G.Shared);
        Lamp(35f, 42.75f, 1.9f);
        Rock("E5 Outcrop", 35f, 50.5f, 6f, 5f, 0f, 20f, G.Easy);               // out of the fin. Checkpoint (easy)
        Bridge("E6 Rope Bridge", 35f, 63f, 3f, 12f, 0f, G.Easy);               // gap 4, along the East Buttress
        Rock("E7 Outcrop", 34.5f, 76f, 7f, 6f, 0f, 20f, G.Easy);               // gap 4, turn west. Checkpoint (easy)
        Rock("E8 Step", 27.25f, 76f, 3.5f, 4f, 2.4f, 22.4f, G.Easy);           // gap 2, up 2.4 (double jump) onto a 3.5 m tread, then gap 1.5, up 2.4 onto the goal ledge

        // ================= HARD: up onto the pillars, up the gully between the headland and the rib, through the hard
        // gate, then one long leap to the goal ledge.
        Rock("H1 Pillar", 21.2f, 9f, 3.4f, 4f, 2.4f, 22.4f, G.Hard);           // gap 3.5, up 2.4 (double jump). Skippable: spawn edge -> H2 is 8.3 m up 2.4
        Rock("H2 Pillar", 23.5f, 18.5f, 3f, 3f, 2.4f, 22.4f, G.Hard);          // gap 6 north (63% of a sprint jump)
        Plank("HG Boardwalk", 23.5f, 31f, 7f, 8f, 2.4f, G.Hard);               // gap 7 (73% of a sprint jump). 8 m run-up. Checkpoint (hard)
        // HARD GATE (x 22..25, lip y 4.8)
        Wall("HG Apron", 23.5f, 37.5f, 7f, 5f, 4.8f, 24.8f, G.Hard);           // up 2.4 (double jump), 5 m open apron
        Wall("HT Lip", 23.5f, 40.75f, 3f, 1.5f, 4.8f, 24.8f, G.Hard);
        Wall("HT Pit Floor", 23.5f, 43.1f, 3f, 3.2f, 4.1f, 24.1f, G.Hard);
        Spikes("HT Spikes", 23.5f, 43.1f, 3f, 3.2f, 4.1f);                     // DASH PIT 3.2 m (64%). Q window 217 / 317 ms
        Rock("HT Landing", 23.5f, 46.35f, 3f, 3.3f, 4.8f, 24.8f, G.Hard);
        Wall("HT Roof Low", 23.5f, 43.1f, 3f, 6.2f, 14f, 7f, G.Shared);        // 2.2 m above the lip, z 40..46.2
        Wall("HT Roof High", 23.5f, 47.1f, 3f, 1.8f, 14f, 4.4f, G.Shared);
        Lamp(23.5f, 43.1f, 6.4f);
        Rock("H3 Rim", 23f, 51.5f, 6f, 7f, 4.8f, 24.8f, G.Hard);               // out of the fin. Checkpoint (hard)
        // H3 Rim -> Goal Ledge: gap 13, flat (sprint + double jump, 68% of 19.2 m). Keep right of x 20.5 (the headland) until z 68.

        // ================= SECRET: the cave mouth in the headland's south face, in the corner by the cliff (x 0..3), is a
        // cave running straight north inside the headland. Two dash gates back to back, then straight out onto the goal ledge.
        // The entrance: a fallen slab stands in front of the mouth and leaves a 1.5 m crack against the cliff face. Its
        // back touches the headland, so nothing shows from the east; from the spawn only the western ~1 m of the mouth
        // shows, as a dark crack beside the cliff.
        Wall("Cave Screen", 3f, 15.1f, 3f, 1.8f, 6.5f, 6.5f, G.Shared);        // x 1.5..4.5, z 14.2..16, top 6.5 (3.3 m above any double jump)
        Rock("S1 Cave Floor", 1.5f, 20f, 3f, 8f, 0f, 20f, G.Secret);           // z 16..24: through the crack (x 0..1.5), then run in
        Wall("S1 Apron", 1.5f, 26.75f, 3f, 5.5f, 2.4f, 22.4f, G.Secret);       // up 2.4 (double jump) onto a 4 m open apron
        Wall("S1 Pit Floor", 1.5f, 31.3f, 3f, 3.6f, 1.7f, 21.7f, G.Secret);
        Spikes("S1 Spikes", 1.5f, 31.3f, 3f, 3.6f, 1.7f);                      // DASH PIT 3.6 m (72%). Q window 183 / 267 ms
        Rock("S2 Cave Floor", 1.5f, 38.55f, 3f, 10.9f, 2.4f, 22.4f, G.Secret); // 10.9 m run-up. Checkpoint (secret)
        Wall("S2 Apron", 1.5f, 46.75f, 3f, 5.5f, 4.8f, 24.8f, G.Secret);       // up 2.4 (double jump) onto a 4 m open apron
        Wall("S2 Pit Floor", 1.5f, 51.5f, 3f, 4f, 4.1f, 24.1f, G.Secret);      // z 49.5..53.5
        Spikes("S2 Spikes", 1.5f, 51.5f, 3f, 4f, 4.1f);                        // DASH PIT 4.0 m (80%): the level's hardest. Q window about 150 / 200 ms
        Rock("S3 Cave Floor", 1.5f, 60.75f, 3f, 14.5f, 4.8f, 24.8f, G.Secret); // z 53.5..68: straight out onto the goal ledge
        // Cave roofs: high over the run-ups (the double-jump climb peaks 3.07 m up, so heads clear), 2.2 m over the pits.
        Wall("Cave Roof Mouth", 1.5f, 22f, 3f, 12f, 14f, 8f, G.Shared);       // bottom 6.0, z 16..28
        Wall("Cave Roof S1 Low", 1.5f, 31.3f, 3f, 6.6f, 14f, 9.4f, G.Shared); // bottom 4.6, z 28..34.6
        Wall("Cave Roof Middle", 1.5f, 41.3f, 3f, 13.4f, 14f, 5.8f, G.Shared); // bottom 8.2, z 34.6..48
        Wall("Cave Roof S2 Low", 1.5f, 51.5f, 3f, 7f, 14f, 7f, G.Shared);     // bottom 7.0, z 48..55
        Wall("Cave Roof Exit", 1.5f, 61.5f, 3f, 13f, 14f, 4.4f, G.Shared);    // bottom 9.6, z 55..68
        Lamp(1.5f, 20.5f, 4.8f);      // deep enough in that the spawn sees no lit doorway
        Lamp(1.5f, 31.3f, 4f);
        Lamp(1.5f, 39.5f, 6.6f);
        Lamp(1.5f, 51.5f, 6.4f);
        Lamp(1.5f, 61f, 8.2f);

        // ================= Gameplay
        PlayerStart(5f, 3f, 0f, 72f);                                          // facing H1 (hard) with the E1 bridge (easy) just to the right
        Sign("DASH = Q\n(OVER SPIKES)", 7.5f, 7.8f, 0f, 35f, new Color(1f, 0.55f, 0.2f));   // the one reminder sign, 1.1 m clear of the spawn -> H2 line
        Sign("HARD\n(QUICK)", 13.5f, 12f, 0f, 50f, new Color(1f, 0.45f, 0.35f));
        Sign("EASY\n(LONG)", 12.5f, 0.3f, 0f, 100f, new Color(0.45f, 0.8f, 1f));
        CheckpointAt(24.3f, 29f, 2.4f, 8f, 3f, 0f);     // hard: HG Boardwalk, before its gate (respawn 23.5, 29)
        CheckpointAt(23.8f, 50.5f, 4.8f, 7f, 4f, 0f);   // hard: H3 Rim, before the 13 m leap (respawn 23, 50.5)
        CheckpointAt(35.8f, 28f, -2.4f, 7f, 4f, 0f);    // easy: E4 Runway, before its gate (respawn 35, 28)
        CheckpointAt(35.8f, 50.5f, 0f, 7f, 4f, 0f);     // easy: E5 Outcrop, after its gate (respawn 35, 50.5)
        CheckpointAt(34f, 76.8f, 0f, 7f, 6f, 270f);     // easy: E7 Outcrop, facing the step-ups (respawn 34, 76)
        CheckpointAt(1.9f, 39.5f, 2.4f, 5f, 6f, 0f);    // secret: between its two pits, under the high roof (respawn 1.1, 39.5; flag clear of the wall)
        PortalGate(8f, 82f, 4.8f, 345f, "Cliffs_2");

        // ================= Decoration (all off the jump lines; Kenney props have no colliders)
        // Spawn bay. The Cave Screen hides the cave mouth; two coins on the ground lead to the crack beside the cliff,
        // and the silver coin and the star wait just inside, out of sight from the spawn.
        Prop("character-oobi", 2.2f, -3.2f, 0f, 1.4f, 60f);
        Tree("tree-pine", 6.2f, 13f, 0f, 2.4f, 0f);
        Prop("rocks", 5.6f, 15f, 0f, 2.6f, 0f);
        Prop("stones", 3.4f, 11.8f, 0f, 2.2f, 0f);
        Prop("coin-gold", 1.6f, 11f, 0f, 1.2f, 30f);
        Prop("coin-gold", 0.9f, 13.8f, 0f, 1.2f, 60f);
        Prop("coin-silver", 1.2f, 17f, 0f, 1.2f, 90f);
        Prop("star", 2.5f, 17.6f, 0f, 1.6f, 0f);
        Tree("tree-pine-small", 14.4f, -4.6f, 0f, 2.6f, 0f);
        Prop("flag", 15.2f, 14.8f, 0f, 1.6f, 0f);
        Prop("flowers", 0.8f, -1.5f, 0f, 1.6f, 0f);
        Prop("plant", 0.7f, 5.5f, 0f, 2f, 90f);
        Prop("grass", 0.8f, 9.5f, 0f, 1.8f, 0f);
        // Rope fence along the spawn ledge's open south rim and the east rim south of E1 (clear of every takeoff: E1 is
        // walked onto at z 2.75..4.25, H1 / H2 are jumped to from x 16 at z 6..13).
        Prop("fence-rope", 1.5f, -5.55f, 0f, 2.4f, 0f);
        Prop("fence-rope", 3.8f, -5.55f, 0f, 2.4f, 0f);
        Prop("fence-rope", 6.1f, -5.55f, 0f, 2.4f, 0f);
        Prop("fence-rope", 8.4f, -5.55f, 0f, 2.4f, 0f);
        Prop("fence-rope", 10.7f, -5.55f, 0f, 2.4f, 0f);
        Prop("fence-rope", 15.6f, -4.6f, 0f, 2.4f, 90f);
        Prop("fence-rope", 15.6f, -2.3f, 0f, 2.4f, 90f);
        Prop("fence-rope", 15.6f, 0f, 0f, 2.4f, 90f);
        // Secret cave
        Prop("mushrooms", 2.55f, 17.2f, 0f, 1.6f, 0f);
        Prop("mushrooms", 0.55f, 38.5f, 2.4f, 1.6f, 90f);
        Prop("coin-silver", 0.4f, 41.8f, 2.4f, 1.2f, 90f);
        Prop("mushrooms", 0.65f, 57.5f, 4.8f, 1.6f, 180f);
        Prop("jewel", 2.6f, 63.5f, 4.8f, 1.6f, 0f);
        Prop("chest", 0.65f, 71.3f, 4.8f, 1.6f, 90f);   // the secret's reward, just outside the cave exit
        Prop("jewel", 0.65f, 71.3f, 5.53f, 1.4f, 0f);
        Prop("coin-gold", 1.2f, 72.6f, 4.8f, 1.2f, 20f);
        Prop("coin-gold", 0.5f, 70.1f, 4.8f, 1.2f, 70f);
        // Hard
        Prop("flag", 22.2f, 7.7f, 2.4f, 1.5f, 0f);
        Prop("flag", 26.2f, 34.2f, 2.4f, 1.5f, 0f);
        Prop("plant", 20.8f, 48.9f, 4.8f, 1.8f, 0f);
        // Easy
        Tree("tree-pine-small", 38f, 0.8f, -2.4f, 2.4f, 0f);
        Prop("barrel", 38.3f, 7.2f, -2.4f, 1.6f, 0f);
        Prop("barrel", 38.45f, 5.3f, -2.4f, 1.5f, 40f);
        Prop("crate", 38.4f, 6.3f, -2.4f, 1.6f, 15f);
        Prop("plant", 37.4f, 52.4f, 0f, 1.6f, 0f);
        Prop("crate-strong", 37.3f, 73.7f, 0f, 1.4f, 0f);
        Tree("tree-pine-small", 37.4f, 78.4f, 0f, 2.4f, 0f);
        // Rope-bridge posts: a cluster of poles at each corner, just inside the railing line (outside the walking lane).
        Prop("poles", 17.65f, 2.2f, -2.4f, 1.1f, 0f);
        Prop("poles", 17.65f, 4.8f, -2.4f, 1.1f, 0f);
        Prop("poles", 28.35f, 2.2f, -2.4f, 1.1f, 0f);
        Prop("poles", 28.35f, 4.8f, -2.4f, 1.1f, 0f);
        Prop("poles", 34.7f, 12.65f, -2.4f, 1.1f, 90f);
        Prop("poles", 37.3f, 12.65f, -2.4f, 1.1f, 90f);
        Prop("poles", 34.7f, 21.35f, -2.4f, 1.1f, 90f);
        Prop("poles", 37.3f, 21.35f, -2.4f, 1.1f, 90f);
        Prop("poles", 33.7f, 57.65f, 0f, 1.1f, 90f);
        Prop("poles", 36.3f, 57.65f, 0f, 1.1f, 90f);
        Prop("poles", 33.7f, 68.35f, 0f, 1.1f, 90f);
        Prop("poles", 36.3f, 68.35f, 0f, 1.1f, 90f);
        // Goal ledge
        Prop("character-ooli", 12.4f, 84.8f, 4.8f, 1.4f, 200f);
        Prop("flag", 11.2f, 83.4f, 4.8f, 1.8f, 0f);
        Tree("tree", 21.2f, 84.4f, 4.8f, 2.4f, 0f);
        Prop("crate-strong", 16.6f, 85.2f, 4.8f, 1.4f, 10f);
        Prop("barrel", 17.6f, 85.3f, 4.8f, 1.5f, 0f);
        Prop("crate", 15.7f, 85.4f, 4.8f, 1.5f, 30f);
        Prop("flowers", 0.75f, 78f, 4.8f, 1.6f, 0f);
        Prop("grass", 0.7f, 83.5f, 4.8f, 1.8f, 0f);
        // Rope fence along the goal ledge's north rim (behind the portal) and the east rim north of every landing
        // (hard lands at z 68..70, easy climbs on at z 74..78).
        Prop("fence-rope", 1.5f, 85.55f, 4.8f, 2.4f, 0f);
        Prop("fence-rope", 3.8f, 85.55f, 4.8f, 2.4f, 0f);
        Prop("fence-rope", 6.1f, 85.55f, 4.8f, 2.4f, 0f);
        Prop("fence-rope", 8.4f, 85.55f, 4.8f, 2.4f, 0f);
        Prop("fence-rope", 10.7f, 85.55f, 4.8f, 2.4f, 0f);
        Prop("fence-rope", 23.55f, 81.4f, 4.8f, 2.4f, 90f);
        Prop("fence-rope", 23.55f, 83.7f, 4.8f, 2.4f, 90f);
        CanyonFloor(-10f, 52f, -12f, 96f);

        return EndScene("Cliffs_1");
    }

    // =====================================================================================================
    // CLIFFS 2 - THE CLIFF FACE  (redesign, revision 3)
    // Dusk on a 28 m sandstone face. You start on a beach shelf at its foot (y 0) and finish on the High Ledge
    // (y 15.4), where the portal to Cliffs_3 stands IN Door E, a doorway in the face (P2). A continuous layer-0
    // wall (Cliff W / Door W Lintel / Cliff Skin / Door E Lintel / Cliff E, 12.6-28 m above every route) runs
    // the whole length of the level (x -68..64) on the north side (z 0); the south side is the open drop to the
    // canyon. A rock fin, THE RIB (x -6..2, z -36..0, top 28), juts out of the face halfway along. Every route has
    // to get through the Rib, and each has exactly one way through: a low-roofed passage over a spiked pit.
    // No shrine anywhere (the Cliffs LevelLoadout gives Sprint + Double Jump + Dash); the spawn Shrines row is gone.
    //
    //   EASY   (signed, blue)  three switchback tiers up the face west of the Rib (band A against the face,
    //          band B 4 m out), small hops and 2.2 m double-jump steps, through THE GALLERY (a tunnel in the
    //          Rib's root, 9 m dash pit), then rope bridges east to the High Ledge.  ~159-168 m, ~14.5-15.4 s
    //   HARD   (signed, red)   out over the canyon on sea stacks (8.2 / 7.4 / 7 m hops, each up 2.6), a timed
    //          blink, a pier into THE ARCH (a tunnel through the Rib's far end, 12 m dash pit), then three stacks
    //          and a 12 m diagonal leap up to the High Ledge's SW corner.     ~115.5 m, ~9.75 s (9.15-9.3 s with
    //                                                                          dash-spam): about 33-37% faster than easy
    //   SECRET (unsigned)      Door W, a 3 m slot in the face tucked behind a rock fin (the Door W Fin) 9 m from
    //          the spawn. From the spawn the fin hides the slot completely; two gold coins lead to the fin's
    //          corner, and from there (or from the easy line, which passes the fin's south end) you see the slot
    //          and the warm glow of the cave wall behind it. Inside, a lamp-lit cave INSIDE the wall: an 11 m
    //          run-up, two 2.6 m steps, THE DROP (13 m, the longest dash pit, under the longest roof), then a
    //          5 m run-up (P3) into four 2.5-2.6 m steps 7 m apart, and you run out through the back of the portal
    //          in Door E.                                                      ~99.8 m, ~8.4 s (8.0-8.3 s with
    //                                                                          dash-spam): about 11-14% faster than hard
    //   MEDIUM "The Leap" (unsigned)  easy tier 1 to the top of E5 (the Rib's root, 6.6), then a 12 m leap
    //          (up 1.2: 74% of sprint + double jump, 58% with a dash) south onto the hard pier, and the hard route
    //          from there. ~131 m, ~11.4 s: slower than hard, faster than easy; no blink and none of the beach
    //          stacks, but its crux is still hard's Arch.
    //
    // DASH IS NEEDED ON EVERY ROUTE (team rule). The three gates are the same shape: a floor running under a
    // roof 2.2 m above it (so you can't jump: the roof zeroes your rise), a pit whose kill trigger sits 0.25 m
    // under the lip (spikes on a trench 0.7 m down, so you can't drop in and double jump back out), and the roof
    // carries on past the lip before opening to the sky. Frame simulation of PlayerMovement + Dash + Double Jump
    // (60 / 30 fps, landing 0.5 m short of an edge allowed, kill trigger 0.25 m under the lip):
    //   no dash: best attempt (jump at the lip, bonk the roof, double jump under it, bonk again) 5.65 m
    //            (4.85 m at 30 fps); walking off plus a late double jump 4.7 m
    //   dash:    jump at the lip, bonk, dash ~0.167 s after takeoff, fall to just above the kill trigger, double
    //            jump at ~0.47 s: ~15.0 m at 60 fps (14.8 m at 30 fps), the same for all three gates
    //     EASY   Gallery  pit  9 m, roof 3.6 m past the lip   60% of dash reach (61% at 30 fps), 159% of no-dash, 166 frame pairs
    //     HARD   Arch     pit 12 m, roof 4.5 m past the lip   80% (81% at 30 fps), 212%,                           130 pairs
    //     SECRET The Drop pit 13 m, roof 5.0 m past the lip   87% (88% at 30 fps), 230%, the level's hardest jump,  109 pairs
    // The open south side of the Gallery and the Arch past x 2 doesn't help without a dash: the double jump has to
    // be spent under the roof (you die 1.8-2.8 m past the lip otherwise).
    //
    // HARD HOPS (sprint + double jump reach 13.0 m at +2.6, 17.0 m with a dash; 13.6 / 17.8 m at +2.4):
    //   Beach -> H1 8.2 up 2.6 (63%) | H1 -> H2 7.4 (57%, onto a 2x2 blink) | H2 -> pier 7.0 (54%) | HE1 -> HE2 7.65 (59%)
    //   HE2 -> HE3 6.0 up 2.6 (46%, onto a 2x2) | HE3 -> High Ledge SW corner 12.04 up 2.4 (86% of sprint + double
    //   jump, 66% with a dash). None can be skipped: every skip needs a rise of 5.0 m or more. H2 is solid 2.2-4.7 s on
    //   the stopwatch; a perfect hard run lands on it at ~2.7-3.1 s.
    // SECRET STEPS S4 -> S7 (up 2.6 / 2.5 / 2.5 on 7 m treads): at 12 m/s each one only works with the double jump
    // 155-167 ms after the ground jump (150-167 ms on the +2.5 steps) and a landing within ~0.1-0.6 m of S4's edge:
    // nearly frame-perfect, on purpose (top tier). A human loses ~0-0.25 s here.
    //
    // Checked (layout model + reachability graph, frame-simulated gates, wall blocking):
    //  - Without dash, nothing past any of the three gates (E12.., HE1.., S3.., High Ledge) is reachable.
    //  - The Rib can't be skipped: its top is 28 (highest floor 15.4), it closes the gallery and the arch on
    //    both sides, and flying round its south end (z -36) is a ~34 m path against ~25 m of air reach.
    //  - Easy tiers can't be skipped: tier skips E2->E6, E3->E5, E6->E8 and E7->E9 are all up 4.4. The gallery is
    //    a tunnel in 28 m rock (no roof skip over E7-E9). E10 and E11 are railed boardwalks (NP1): nothing to fall
    //    off on tier 3. A mistake under band A (E7 north into E9's underside, off E8's south edge) falls into the
    //    Band A Fall Kill and respawns on E5 instead of landing alive on E1. The E5 checkpoint's trigger spans
    //    the whole E4 -> E5/E6 crossing, so the diagonal from E4's west end onto E6's corner still sets it.
    //  - Cross-route hops all lose time: E6/E11/E12/E13 -> hard, HE2/HE3 -> E13/E14, E4/E5 corner cuts. HE3 sits at
    //    z -21..-19, so hard's finish is a dog-leg (HE2 east, then a 12 m diagonal NE), not a straight line at the
    //    portal: that is what keeps the secret >= 10% ahead.
    //  - Wall tops: every layer-0 top is 28, an out-of-reach overhang (19-25), the 3.8 m Door W Fin (+3.8 from the
    //    beach, over the 3.5 m double-jump-plus-step cap), a 1 m bridge railing or a trench inside a kill zone.
    //  - Door W is hidden: every sight line from the spawn eye (-55,-2) to the slot crosses x -47.5 at z -0.9..0
    //    or x -46 inside the jamb, i.e. through the fin. The slot is kept 3 m wide: the fastest secret line rounds
    //    the fin's SE corner and hugs the slot's east side; a 2 m slot would bend it round the jamb (+0.4 m).
    //  - Door E: the portal slot (centre x 42.87-44.13) is entered from the High Ledge (south) by easy and hard
    //    and from inside the cave (north) by the secret.
    //
    // LOOK AND SOUND (installed assets): Deep Dusk sky, the builder's sandstone, Kenney spikes over every dash pit,
    // rope bridges and boardwalks, pines growing out of the three overhangs, plants, grass, flowers and mushrooms on
    // the ledges, a smugglers' stash (crates, barrel, chest, coins, jewel, star) in the cave, NPC climbers at both
    // ends, rope fences and a camp on the beach. The cave and both Rib tunnels are lit by short-range warm lamps
    // (Cliffs2_CaveLamp) whose light stops inside the rock, so nothing outside the face glows. LevelPolish adds the
    // dusk post-processing, dust, backdrop, the Cliffs music (NotJam "Descend") and Kenney footsteps (wood on every
    // Bridge/Boardwalk, stone elsewhere). The Beach and the High Ledge are named "... Rim" (LevelPolish's scatter
    // skip list) so no random prop lands on hard's takeoff or landing corners; they get hand-placed props instead.
    // Unity reverb zones (StoneCorridor) make the footsteps and landings echo inside the cave and the two Rib
    // tunnels; no zone reaches past the cliff face, so the open routes stay dry.
    // =====================================================================================================
    static string BuildCliffs2()
    {
        BeginScene("Level_Cliffs_2_TheCliffFace", "AllSkyFree/Deep Dusk/Deep Dusk.mat", new Color(0.74f, 0.64f, 0.64f));

        // ================= THE FACE: one continuous wall along z 0 from x -68 to 64 (layer 0: you can't jump off it).
        // Two doorways: Door W (a 3 m slot, x -44..-41, 2.6 m tall, the secret's entrance, behind the Door W Fin) and
        // Door E (x 42..45, the portal). The cave runs between them inside the rock (z 1.5..4.5); the Cliff Skin is
        // its 1.5 m outer wall.
        Wall("Cliff W", -57f, 2.25f, 22f, 4.5f, 28f, 46f, G.Shared);                                            // x[-68,-46] z[0,4.5]  west end of the face (closes the cave)
        Wall("Door W Lintel", -43.5f, 0.75f, 5f, 1.5f, 28f, 25.4f, G.Shared);                                   // x[-46,-41] z[0,1.5]  over the secret door (bottom 2.6)
        Wall("Door W Jamb", -45f, 0.75f, 2f, 1.5f, 2.6f, 2.6f, G.Shared);                                       // x[-46,-44] z[0,1.5]  narrows the door to a 3 m slot (x -44..-41)
        Wall("Door W Fin", -46.75f, -1f, 1.5f, 2f, 3.8f, 3.8f, G.Shared);                                       // x[-47.5,-46] z[-2,0] y[0,3.8]  rock fin hiding the slot from the spawn
        Wall("Cliff Skin", 0.5f, 0.75f, 83f, 1.5f, 28f, 46f, G.Shared);                                         // x[-41,42] z[0,1.5]  the face itself: 1.5 m of rock in front of the cave
        Wall("Door E Lintel", 43.5f, 0.75f, 3f, 1.5f, 28f, 8.4f, G.Shared);                                     // x[42,45] z[0,1.5]  sits on the portal gate lintel (y 19.0-19.6)
        Wall("Cliff E", 54.5f, 2.25f, 19f, 4.5f, 28f, 46f, G.Shared);                                           // x[45,64] z[0,4.5]  east end of the face
        Wall("Cliff Back", -2f, 12.25f, 132f, 15.5f, 28f, 46f, G.Shared);                                       // x[-68,64] z[4.5,20]  the mountain behind the cave
        Rock("Door W Floor", -43.5f, 0.75f, 5f, 1.5f, 0f, 18f, G.Secret);                                       // x[-46,-41] z[0,1.5]  the threshold of the secret door
        Rock("Door E Floor", 43.5f, 0.75f, 3f, 1.5f, 15.4f, 33.4f, G.Shared);                                   // x[42,45] z[0,1.5]  the portal stands here (P2)

        // Overhangs: slabs jutting out of the face high over the route (look, don't touch: tops 19-25 are out of
        // reach and the bottoms clear every jump apex under them). A pine grows out of each one.
        Wall("Overhang Beach", -58f, -2f, 16f, 4f, 19f, 3f, G.Shared);                                          // x[-66,-50] z[-4,0]  16 m over the beach
        Wall("Overhang Tier3", -22f, -2f, 12f, 4f, 23f, 3f, G.Shared);                                          // x[-28,-16] z[-4,0]  6.8 m over E10 (apex head height 18.6)
        Wall("Overhang Goal", 53.5f, -2.5f, 13f, 5f, 25f, 3f, G.Shared);                                        // x[47,60] z[-5,0]  6.6 m over the High Ledge

        // ================= SPAWN AND GOAL ("Rim" keeps LevelPolish's random scatter off them: props are hand-placed)
        Rock("Beach Rim", -54f, -5f, 28f, 10f, 0f, 18f, G.Shared);                                              // x[-68,-40] z[-10,0]  spawn; Door W behind the fin, easy along the face, hard off the SE corner
        Rock("High Ledge Rim", 51f, -5f, 22f, 10f, 15.4f, 33.4f, G.Shared);                                     // x[40,62] z[-10,0]  goal: walk north into the portal in Door E

        // ================= THE RIB: a rock fin out of the face. The Gallery (easy) is a tunnel through its root
        // (z -3..0, floor 13.2, roof 15.4); the Arch (hard) is a tunnel through its far end (z -25..-22, floor 7.8,
        // roof 10). Everything else is solid from the canyon to 28.
        Wall("Rib Gallery Roof", -2f, -1.5f, 8f, 3f, 28f, 12.6f, G.Shared);                                     // x[-6,2] z[-3,0]  roof 2.2 m over the gallery floor, 3.6 m past the lip
        Wall("Rib Mid", -2f, -12.5f, 8f, 19f, 28f, 46f, G.Shared);                                              // x[-6,2] z[-22,-3]  between the gallery and the arch
        Wall("Rib Arch Roof", -2f, -23.5f, 8f, 3f, 28f, 18f, G.Shared);                                         // x[-6,2] z[-25,-22]  roof 2.2 m over the arch floor
        Wall("Rib S", -2f, -30.5f, 8f, 11f, 28f, 46f, G.Shared);                                                // x[-6,2] z[-36,-25]  out to z -36: no flying round the end

        // ================= EASY: three switchback tiers up the face west of the Rib. Band A hugs the face (z -3..0),
        // band B is 4 m out (z -7..-4) so no tier sits right over the one below (no head bonks on the climbs).
        // Tier 1 eastbound (y 0 -> 6.6), tier 2 westbound (6.6 -> 8.8), tier 3 eastbound (13.2) into the Gallery.
        Ledge("E1 Ledge", -34f, -1.5f, 8f, 3f, 0f, G.Easy);                                                     // x[-38,-30] z[-3,0]  gap 2 off the beach (a jump)
        Ledge("E2 Ledge", -22f, -1.5f, 10f, 3f, 2.2f, G.Easy);                                                  // x[-27,-17] z[-3,0]  gap 3, up 2.2 (double jump)
        Bridge("E3 Boardwalk", -14.5f, -1.5f, 5f, 3f, 2.2f, G.Easy);                                            // x[-17,-12] z[-3,0]  walk
        Ledge("E4 Ledge", -8.5f, -1.5f, 5f, 3f, 4.4f, G.Easy);                                                  // x[-11,-6] z[-3,0]  gap 1, up 2.2 (double jump), against the Rib
        Rock("E5 Rib Root", -9f, -7f, 6f, 6f, 6.6f, 24.6f, G.Easy);                                             // x[-12,-6] z[-10,-4]  gap 1 south, up 2.2 (double jump); turn west. Checkpoint. The Leap goes off its south edge
        Bridge("E6 Rope Bridge", -20f, -5.5f, 16f, 3f, 6.6f, G.Easy);                                           // x[-28,-12] z[-7,-4]  tier 2, westbound (railings both sides)
        Rock("E7 Outcrop", -33f, -5.5f, 6f, 3f, 8.8f, 26.8f, G.Easy);                                           // x[-36,-30] z[-7,-4]  gap 2, up 2.2 (double jump)
        Ledge("E8 Ledge", -39.5f, -1.5f, 9f, 3f, 11f, G.Easy);                                                  // x[-44,-35] z[-3,0]  gap 1, up 2.2 (double jump) off the west end of E7 (E9 overhangs band A east of x -35)
        Ledge("E9 Ledge", -32f, -1.5f, 6f, 3f, 13.2f, G.Easy);                                                  // x[-35,-29] z[-3,0]  reverse on E8, up 2.2 (double jump): tier 3, eastbound
        Bridge("E10 Rope Bridge", -21.5f, -1.5f, 15f, 3f, 13.2f, G.Easy);                                       // x[-29,-14] z[-3,0]  railings (NP1): no roof skip, nothing to fall off
        Bridge("E11 Boardwalk", -10f, -1.5f, 8f, 3f, 13.2f, G.Easy);                                            // x[-14,-6] z[-3,0]  railed too: a slip can't drop you alive onto E5/E6. Checkpoint (before the gallery)
        Rock("EG Floor", -3.8f, -1.5f, 4.4f, 3f, 13.2f, 31.2f, G.Easy);                                         // x[-6,-1.6] z[-3,0]  GALLERY: roof 2.2 m over you from x -6 (4.4 m before the lip)
        Wall("EG Spike Trench", 2.9f, -1.5f, 9f, 3f, 12.5f, 30.5f, G.Easy);                                     // x[-1.6,7.4] z[-3,0]  the pit: 0.7 m down, spiked, kill trigger 0.25 m under the lip
        Ledge("E12 Ledge", 10.2f, -1.5f, 5.6f, 3f, 13.2f, G.Easy);                                              // x[7.4,13] z[-3,0]  EASY DASH GATE: gap 9, level (60% of dash reach, 61% at 30 fps); roof runs 3.6 m past the lip. Checkpoint
        Bridge("E13 Rope Bridge", 19f, -1.5f, 12f, 3f, 13.2f, G.Easy);                                          // x[13,25] z[-3,0]  walk (an overshoot of the pit lands here)
        Ledge("E14 Ledge", 30f, -1.5f, 6f, 3f, 15.4f, G.Easy);                                                  // x[27,33] z[-3,0]  gap 2, up 2.2 (double jump)
        Bridge("E15 Rope Bridge", 36.5f, -1.5f, 7f, 3f, 15.4f, G.Easy);                                         // x[33,40] z[-3,0]  onto the High Ledge

        // ================= HARD: out over the canyon. Sea stacks up from the beach's SE corner, a blink, a pier into
        // the Arch, then stacks back up to the High Ledge. Every stack hop is a sprint + double jump up 2.4-2.6.
        Rock("H1 Stack", -33.5f, -18f, 3f, 3f, 2.6f, 20.6f, G.Hard);                                            // x[-35,-32] z[-19.5,-16.5]  gap 8.2 off the beach SE corner, up 2.6 (sprint + double jump, 63%)
        Blink("H2 Blink", -24f, -23f, 2f, 2f, 5.2f, 2.5f, 1.5f, 1.8f, G.Hard);                                  // x[-25,-23] z[-24,-22]  gap 7.4, up 2.6 (57%) onto 2x2; solid 2.2-4.7 s on the stopwatch (perfect run lands ~2.7-3.1 s)
        Rock("HA Floor", -9.25f, -23.5f, 13.5f, 3f, 7.8f, 25.8f, G.Hard);                                       // x[-16,-2.5] z[-25,-22]  gap 7, up 2.6 (54%). The pier: 10 m open, then the Arch roof from x -6 (3.5 m before the lip). Checkpoint
        Wall("HA Spike Trench", 3.5f, -23.5f, 12f, 3f, 7.1f, 25.1f, G.Hard);                                    // x[-2.5,9.5] z[-25,-22]  the pit: spiked, kill trigger 0.25 m under the lip
        Rock("HE1 Stack", 11.5f, -23.5f, 4f, 3f, 7.8f, 25.8f, G.Hard);                                          // x[9.5,13.5] z[-25,-22]  HARD DASH GATE: gap 12, level (75% of dash reach, 78% at 30 fps); roof runs 4.5 m past the lip. Checkpoint
        Rock("HE2 Stack", 22.5f, -19f, 3f, 3f, 10.4f, 28.4f, G.Hard);                                           // x[21,24] z[-20.5,-17.5]  gap 7.65, up 2.6 (59%)
        Rock("HE3 Pillar", 31f, -20f, 2f, 2f, 13f, 31f, G.Hard);                                                // x[30,32] z[-21,-19]  gap 6.0, up 2.6 (46%) onto a 2x2 pillar, still heading east

        // High Ledge from HE3: 12.04 m diagonal (NE) to its SW corner (40,-10), up 2.4: 86% of sprint + double jump,
        // 66% with a dash. Steer north in the air. Straight at the portal would be 21.9 m: out of reach even with a dash.

        // ================= SECRET: the cave inside the face. Door W -> S0 (y 0) -> two 2.6 m steps -> THE DROP (dash
        // pit under a 5 m-long low roof) -> 5 m run-up -> four 2.5-2.6 m steps 7 m apart (jump the moment you land,
        // double jump 155-167 ms later to keep 12 m/s) -> out through the back of the portal in Door E.
        Rock("S0 Cave Floor", -38.5f, 3f, 15f, 3f, 0f, 18f, G.Secret);                                          // x[-46,-31] z[1.5,4.5]  in through the slot, turn east (the run-up: 11 m to the first step)
        Rock("S1 Cave Floor", -26f, 3f, 10f, 3f, 2.6f, 20.6f, G.Secret);                                        // x[-31,-21] z[1.5,4.5]  up 2.6, no gap (double jump; 5.8 m headroom)
        Rock("S2 Cave Floor", -15f, 3f, 12f, 3f, 5.2f, 23.2f, G.Secret);                                        // x[-21,-9] z[1.5,4.5]  up 2.6, no gap (double jump). Checkpoint. Low roof from x -13 (4 m before the lip)
        Wall("SD Spike Trench", -2.5f, 3f, 13f, 3f, 4.5f, 22.5f, G.Secret);                                     // x[-9,4] z[1.5,4.5]  THE DROP: spiked, kill trigger 0.25 m under the lip
        Rock("S3 Cave Floor", 9f, 3f, 10f, 3f, 5.2f, 23.2f, G.Secret);                                          // x[4,14] z[1.5,4.5]  SECRET DASH GATE: gap 13, level (81% of dash reach, 85% at 30 fps: the level's hardest); low roof runs 5 m past the lip. Checkpoint
        Rock("S4 Cave Floor", 17.5f, 3f, 7f, 3f, 7.8f, 25.8f, G.Secret);                                        // x[14,21] z[1.5,4.5]  up 2.6 (double jump 155-167 ms after the jump; P3 run-up: the roof opens 5 m before this step)
        Rock("S5 Cave Floor", 24.5f, 3f, 7f, 3f, 10.4f, 28.4f, G.Secret);                                       // x[21,28] z[1.5,4.5]  up 2.6, 7 m on (jump on landing, double jump 155-167 ms later)
        Rock("S6 Cave Floor", 31.5f, 3f, 7f, 3f, 12.9f, 30.9f, G.Secret);                                       // x[28,35] z[1.5,4.5]  up 2.5, 7 m on (double jump 150-167 ms later)
        Rock("S7 Cave Floor", 40f, 3f, 10f, 3f, 15.4f, 33.4f, G.Secret);                                        // x[35,45] z[1.5,4.5]  up 2.5, then south into the back of the portal

        // cave roofs: 5.8 m headroom over each floor except the low roof over the drop
        Wall("S0 Cave Roof", -38.5f, 3f, 15f, 3f, 28f, 22.2f, G.Shared);                                        // x[-46,-31] z[1.5,4.5]
        Wall("S1 Cave Roof", -26f, 3f, 10f, 3f, 28f, 19.6f, G.Shared);                                          // x[-31,-21] z[1.5,4.5]
        Wall("S2 Cave Roof", -17f, 3f, 8f, 3f, 28f, 17f, G.Shared);                                             // x[-21,-13] z[1.5,4.5]
        Wall("SD Low Roof", -8.5f, 3f, 9f, 3f, 28f, 20.6f, G.Shared);                                           // x[-13,-4] z[1.5,4.5]  2.2 m over S2: no jumping under it
        Wall("SD Chamber Roof", 5f, 3f, 18f, 3f, 28f, 11f, G.Shared);                                           // x[-4,14] z[1.5,4.5]  the tall chamber over the far half of the pit and S3
        Wall("S4 Cave Roof", 17.5f, 3f, 7f, 3f, 28f, 14.4f, G.Shared);                                          // x[14,21] z[1.5,4.5]
        Wall("S5 Cave Roof", 24.5f, 3f, 7f, 3f, 28f, 11.8f, G.Shared);                                          // x[21,28] z[1.5,4.5]
        Wall("S6 Cave Roof", 31.5f, 3f, 7f, 3f, 28f, 9.3f, G.Shared);                                           // x[28,35] z[1.5,4.5]
        Wall("S7 Cave Roof", 40f, 3f, 10f, 3f, 28f, 8f, G.Shared);                                              // x[35,45] z[1.5,4.5]

        // ================= DASH GATE PITS: spikes on each trench (their trigger top is 0.25 m under the lip) plus a
        // kill box over the whole pit, so a missed dash is a miss at once: no falling in and double jumping out (P1).
        Spikes("EG Spikes", 2.9f, -1.5f, 9f, 3f, 12.5f);
        KillZone("EG Pit Kill", 2.9f, -1.5f, 9f, 3f, 12.95f, 4f);
        Spikes("HA Spikes", 3.5f, -23.5f, 12f, 3f, 7.1f);
        KillZone("HA Pit Kill", 3.5f, -23.5f, 12f, 3f, 7.55f, 4f);
        Spikes("SD Spikes", -2.5f, 3f, 13f, 3f, 4.5f);
        KillZone("SD Pit Kill", -2.5f, 3f, 13f, 3f, 4.95f, 4f);

        // Band A under tier 2/3 (x -44..-30, z -3.6..0, y 6-8): a jump north from the middle of E7 bonks E9's
        // underside and a slip off E8's south edge falls here, so you respawn on E5 (tier 2) instead of landing alive
        // on E1 or the beach and redoing tier 1. Out of reach from below (beach/E1 head height <= 5.2) and 0.8 m
        // under E7, so a clean E7 -> E8 jump never touches it.
        KillZone("Band A Fall Kill", -37f, -1.8f, 14f, 3.6f, 8f, 2f);

        // ================= LAMPS: short-range (4 m) warm lamps against the cave's back wall (z 4.1), 2-2.6 m over
        // each floor, every 6-7 m; the Cliff Skin's outer face (z 0) is out of their reach, so no light leaks onto
        // the beach or the easy ledges and the slot only shows the glow on the cave wall behind it.
        Cliffs2_CaveLamp(-40f, 4.1f, 2.6f, 4f);                                                  // S0, seen through the slot from the fin's corner
        Cliffs2_CaveLamp(-33.5f, 4.1f, 2.6f, 4f);                                                // S0, at the foot of the first step
        Cliffs2_CaveLamp(-26f, 4.1f, 5.2f, 4f);                                                  // S1
        Cliffs2_CaveLamp(-17f, 4.1f, 7.8f, 4f);                                                  // S2 (checkpoint)
        Cliffs2_CaveLamp(-10.5f, 4.1f, 7f, 4f);                                                  // under the low roof, lights the lip
        Cliffs2_CaveLamp(-3.5f, 4.1f, 6.8f, 4f);                                                 // over the drop: the spikes are always in view
        Cliffs2_CaveLamp(2f, 4.1f, 6.8f, 4f);
        Cliffs2_CaveLamp(9f, 4.1f, 7.8f, 4f);                                                    // S3 (checkpoint)
        Cliffs2_CaveLamp(17.5f, 4.1f, 10.4f, 4f);                                                // S4 - S7: one per tread, lighting each step face
        Cliffs2_CaveLamp(24.5f, 4.1f, 13f, 4f);
        Cliffs2_CaveLamp(31.5f, 4.1f, 15.5f, 4f);
        Cliffs2_CaveLamp(38.5f, 4.1f, 18f, 4f);
        Cliffs2_CaveLamp(43f, 4.1f, 18f, 4f);                                                    // over the chest by the exit (4.9 m from the High Ledge: stays inside)
        Cliffs2_CaveLamp(-2f, -2.2f, 14.6f, 3.4f);                                               // the Gallery (3.7 m from the cave: no glow through the skin)
        Cliffs2_CaveLamp(-2f, -23.5f, 9.4f, 3.5f);                                               // the Arch (4.3 m from the Rib's outer faces)

        // ================= ECHO: StoneCorridor reverb along the cave (centre z 3, 2 m over each floor) and in both
        // Rib tunnels. Radius 3.4 in the cave: anyone outside the face is at z <= -0.5, i.e. >= 3.5 m away.
        Cliffs2_EchoRow(-43f, -32.5f, 2f);                                                       // S0 (from just inside the slot)
        Cliffs2_EchoRow(-29.5f, -22.5f, 4.6f);                                                   // S1
        Cliffs2_EchoRow(-19.5f, -10f, 7.2f);                                                     // S2, under the low roof
        Cliffs2_EchoRow(-8f, 3f, 7.2f);                                                          // over the drop
        Cliffs2_EchoRow(5.5f, 12.5f, 7.2f);                                                      // S3
        Cliffs2_EchoRow(15f, 20f, 9.8f);                                                         // S4
        Cliffs2_EchoRow(22f, 27f, 12.4f);                                                        // S5
        Cliffs2_EchoRow(29f, 34f, 14.9f);                                                        // S6
        Cliffs2_EchoRow(36.5f, 40.5f, 17.4f);                                                    // S7 (stops 3.8 m short of the portal's front)
        Cliffs2_Echo(-4f, -1.5f, 14.8f, 3f);                                                     // the Gallery
        Cliffs2_Echo(0f, -1.5f, 14.8f, 3f);
        Cliffs2_Echo(-4f, -23.5f, 9.4f, 3f);                                                     // the Arch
        Cliffs2_Echo(0f, -23.5f, 9.4f, 3f);

        // ================= CHECKPOINTS (P4). The respawn lands 0.8 m to the facing's left of the pole, so each pole
        // is offset to put the respawn on the platform's centre line. Triggers are deeper than the 3 m pieces so
        // nobody can run past one.
        CheckpointAt(-9f, -6.2f, 6.6f, 8f, 6.2f, 270f);                                          // easy 1 (E5), respawn (-9,-7) facing E6; trigger x -12.5..-5.5, z -8.8..-3.6 catches the E4 -> E6 corner cut too
        CheckpointAt(-10f, -2.3f, 13.2f, 8f, 5f, 90f);                                           // easy 2 (E11), respawn (-10,-1.5) facing the Gallery
        CheckpointAt(10.2f, -2.3f, 13.2f, 5.6f, 5f, 90f);                                        // easy 3 (E12), respawn (10.2,-1.5) facing E13
        CheckpointAt(-10f, -24.3f, 7.8f, 11f, 5f, 90f);                                          // hard 1 (pier), respawn (-10,-23.5), 7.5 m run-up to the Arch lip; trigger x -15..-5 catches every Leap landing (x <= -6)
        CheckpointAt(11.5f, -24.3f, 7.8f, 4f, 5f, 90f);                                          // hard 2 (HE1), respawn (11.5,-23.5)
        CheckpointAt(-17f, 2.2f, 5.2f, 8f, 4f, 90f);                                             // secret 1 (S2), respawn (-17,3)
        CheckpointAt(7f, 2.2f, 5.2f, 6f, 4f, 90f);                                               // secret 2 (S3), respawn (7,3)

        // ================= SPAWN, SIGNS, PORTAL
        PlayerStart(-55f, -2f, 0f, 90f);                                                         // 4 m nearer the face than the old z -6 (NP2): the fin 7.5 m ahead-left hides Door W
        Sign("<-- EASY\n(LONG)", -42f, -4.4f, 0f, 90f, new Color(0.45f, 0.8f, 1f));               // left = along the face (board z -5.5..-3.3, easy line at z ~-2.5)
        Sign("HARD -->\n(QUICK)", -42f, -6.8f, 0f, 90f, new Color(1f, 0.45f, 0.35f));             // right = out to the stacks (board z -7.9..-5.7, hard line at z ~-8.9)
        PortalGate(43.5f, 0.75f, 15.4f, 0f, "Cliffs_3");                                         // in Door E (P2): posts sink into the face, slot x 42.87-44.13

        // ================= DECORATION (Prop = no collider; Tree trunks are solid, so trees stay off every line)
        // Beach: a boulder pile against the face behind the spawn, a gold-coin trail to the fin's corner, pebbles in
        // the corner between fin and jamb (1.7 m off the secret line), a camp at the west end, scrub on the south rim
        // (west of x -46, 2.7 m or more off hard's run to the SE corner).
        Prop("rocks", -59.5f, -0.9f, 0f, 2.4f, 0f);
        Prop("stones", -45.5f, -0.5f, 0f, 1.6f, 90f);
        Prop("coin-gold", -48.5f, -1.8f, 0.7f, 1.2f, 0f);                                        // breadcrumbs: dead ahead of the spawn, west of the fin...
        Prop("coin-gold", -45.6f, -2.9f, 0.7f, 1.2f, 30f);                                       // ...at its corner, where the slot comes into view
        Prop("character-oobi", -58.5f, -5.5f, 0f, 1.2f, 60f);                                    // a climber seeing you off
        Prop("barrel", -65.5f, -8.5f, 0f, 1f, 0f);
        Prop("barrel", -64.6f, -9.1f, 0f, 1f, 40f);
        Prop("crate", -66.6f, -7.4f, 0f, 1f, 15f);
        Prop("crate-strong", -66.4f, -8.9f, 0f, 1f, 0f);
        Prop("fence-rope", -61f, -9.6f, 0f, 1f, 0f);
        Prop("fence-rope", -58f, -9.6f, 0f, 1f, 0f);
        Prop("stones", -54f, -9.4f, 0f, 1.2f, 0f);
        Prop("grass", -52.5f, -9.5f, 0f, 1.1f, 30f);
        Prop("grass", -47f, -9.5f, 0f, 1f, 0f);
        Prop("plant", -52f, -0.5f, 0f, 1.2f, 0f);
        Prop("flowers", -50.5f, -0.5f, 0f, 1f, 0f);
        Tree("tree-pine", -63f, -1.6f, 0f, 2.6f, 0f);                                            // behind the spawn
        Tree("tree-pine", -66.5f, -4.5f, 0f, 2.8f, 180f);
        Tree("tree-pine-small", -50f, -9f, 0f, 2.4f, 90f);                                       // ~2.6 m off hard's line to the SE corner
        // Pines growing out of the overhangs (tops 19-25: out of reach, off every line)
        Tree("tree-pine-small", -52.5f, -3.2f, 19f, 2.2f, 30f);                                  // Overhang Beach
        Tree("tree-pine-small", -17f, -3.3f, 23f, 2.2f, 0f);                                     // Overhang Tier3, seen from E6 and E10
        Tree("tree-pine-small", 48.5f, -4.2f, 25f, 2f, 120f);                                    // Overhang Goal
        // Easy tiers: plants in the face's corner, rope-bridge anchor poles, a broken rail by the Gallery mouth.
        // Nothing on E5 (the Leap can take off anywhere on its south edge) or on any landing end.
        Prop("grass", -31f, -0.4f, 0f, 1.1f, 0f);
        Prop("plant", -19f, -0.4f, 2.2f, 1.1f, 0f);                                              // east end of E2, clear of the E1 -> E2 landing
        Prop("flowers", -6.6f, -0.5f, 4.4f, 1f, 0f);                                             // E4's NE corner, against the Rib
        Prop("plant", -35.6f, -6.6f, 8.8f, 1.1f, 0f);                                            // E7's SW corner: off the landing (east end) and the takeoff (NW corner)
        Prop("grass", -43.3f, -0.4f, 11f, 1.1f, 0f);
        Prop("poles", -29.3f, -2.75f, 13.2f, 1f, 0f);                                            // E10 anchor (E9 -> E10 is a level walk)
        Prop("fence-broken", -32f, -2.8f, 13.2f, 1f, 0f);                                        // E9's open south edge: an old rail that gave way (off the E8 -> E9 landing at x -35..-33)
        Prop("mushrooms", -13.4f, -0.4f, 13.2f, 1f, 0f);
        Prop("plant", 12.5f, -0.3f, 13.2f, 1f, 0f);                                              // E12's far end, past the landing
        Prop("poles", 32.7f, -2.8f, 15.4f, 1f, 0f);                                              // E15 anchor on E14's far end (E14 -> E15 is a level walk; the E13 -> E14 landing is at x 27-29)
        Prop("plant", 32.4f, -0.4f, 15.4f, 1.1f, 0f);
        // Secret cave: a smugglers' stash in the nook behind the jamb, coins and a jewel against the back wall
        // (z >= 3.9, off the wall-hugging line at z 2.1), the chest (and a star) past the exit turn
        Prop("crate", -45.2f, 3.7f, 0f, 1f, 15f);                                                // nook x -46..-44, behind the jamb: nobody runs through it
        Prop("crate-strong", -45.3f, 2.5f, 0f, 0.9f, 0f);
        Prop("barrel", -44.4f, 4f, 0f, 1f, 0f);
        Prop("mushrooms", -38f, 4.1f, 0f, 1f, 0f);
        Prop("jewel", -26f, 4.1f, 3.3f, 1f, 0f);
        Prop("coin-silver", -15f, 4.1f, 5.9f, 1.2f, 0f);
        Prop("stones", -11f, 4f, 5.2f, 1.6f, 0f);
        Prop("coin-gold", 10f, 4.1f, 5.9f, 1.2f, 0f);                                            // a reward for making the drop
        Prop("mushrooms", 18f, 4.1f, 7.8f, 0.9f, 90f);
        Prop("coin-silver", 31.5f, 4.1f, 13.6f, 1.2f, 0f);
        Prop("chest", 44.2f, 3.9f, 15.4f, 1.1f, 270f);                                           // the reward, in the corner past the turn into the portal
        Prop("star", 44.2f, 3.9f, 17.2f, 0.9f, 0f);
        // Goal: flag by the door, a climber waiting, rope fence and scrub on the far rim, pines on the far end
        // (everything east of x 46: hard lands at the SW corner (40,-10), easy comes in at x 40, z -3..0).
        Prop("flag", 46.5f, -1.2f, 15.4f, 1.6f, 0f);
        Prop("character-oozi", 50f, -2.5f, 15.4f, 1.2f, 250f);
        Prop("barrel", 48.6f, -0.7f, 15.4f, 1f, 0f);
        Prop("crate", 47.4f, -0.6f, 15.4f, 1f, 20f);
        Prop("rocks", 53.5f, -8.6f, 15.4f, 1.4f, 0f);
        Prop("fence-rope", 49f, -9.6f, 15.4f, 1f, 0f);                                           // x >= 48.5: well east of hard's landing at the SW corner
        Prop("fence-rope", 51f, -9.6f, 15.4f, 1f, 0f);
        Prop("grass", 55.5f, -9.4f, 15.4f, 1.1f, 0f);
        Prop("stones", 59f, -9.3f, 15.4f, 1.2f, 0f);
        Prop("mushrooms", 61.3f, -8.8f, 15.4f, 1f, 0f);
        Prop("plant", 61.3f, -5f, 15.4f, 1.1f, 0f);
        Tree("tree-pine", 57f, -7f, 15.4f, 2.8f, 0f);
        Tree("tree-pine-small", 60f, -2f, 15.4f, 2.4f, 90f);

        CanyonFloor(-68f, 64f, -36f, 20f);
        return EndScene("Cliffs_2");
    }

    // Short-range warm lamp (same colour family as Lamp(), no shadows) for caves and tunnels. Lamp() has a 10 m
    // range and no shadows, so it shines straight through rock; this one is placed so its range ends inside the
    // rock: from z 4.1 with range 4, the Cliff Skin's outer face (z 0) gets no light at all. Unique name per position.
    static void Cliffs2_CaveLamp(float x, float z, float y, float range)
    {
        var l = new GameObject($"Cave Lamp ({x:0.#}, {y:0.#}, {z:0.#})").AddComponent<Light>();
        l.transform.SetParent(decorGroup, false);
        l.transform.position = new Vector3(x, y, z);
        l.type = LightType.Point;
        l.color = new Color(1f, 0.74f, 0.45f);
        l.range = range;
        l.intensity = 3.2f;   // a bit above Lamp()'s 2.4: the short range trims the far falloff
        l.shadows = LightShadows.None;
    }

    // Stone-corridor echo (a Unity AudioReverbZone, no extra asset): the Kenney footsteps and landing thuds that
    // LevelPolish adds ring off the rock while you're inside. Full effect within 0.75 r, fading out at r.
    static void Cliffs2_Echo(float x, float z, float y, float r)
    {
        var go = new GameObject($"Echo ({x:0.#}, {y:0.#}, {z:0.#})");   // unique per position
        go.transform.SetParent(decorGroup, false);
        go.transform.position = new Vector3(x, y, z);
        var zone = go.AddComponent<AudioReverbZone>();
        zone.reverbPreset = AudioReverbPreset.StoneCorridor;
        zone.minDistance = 0.75f * r;
        zone.maxDistance = r;
    }

    // A row of echo zones along the cave (centre z 3) from x0 to x1, at most 5 m apart, at height y, radius 3.4.
    static void Cliffs2_EchoRow(float x0, float x1, float y)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((x1 - x0) / 5f)) + 1;
        for (int i = 0; i < n; i++)
            Cliffs2_Echo(Mathf.Lerp(x0, x1, i / (float)(n - 1)), 3f, y, 3.4f);
    }

    // =====================================================================================================
    // CLIFFS 3: THE SUMMIT (World 3, level 3: the hardest level and the finale; the portal goes back to the MainMenu)
    //
    // Theme: you climb the side of one huge cliff face. The face is the plane x = 0 and the mountain is x < 0: a full
    // wall on your left the whole way (top 26 up to z 92, then 16 behind the summit, 4 m above it). Open canyon to
    // the east. Halfway up, THE PROW, a giant rock rib (z 40..52), runs 78 m out from the face into the canyon. It has
    // two tunnels with dash pits in them: THE EYE (x 48.25..51.75, hard) and THE LOW EYE further out (x 58.25..61.75,
    // easy), so the easy and hard routes both have to go out through the Prow and come back. The secret goes straight
    // up INSIDE the mountain and never goes out to the Prow, which is why it is the fastest.
    // Spawn shelf at top 0 (z -14..2). Summit shelf at top 12 (x 0..12, z 96..116) with the portal to the MainMenu,
    // a big summit flag, corner flags, a treasure chest, a camp and three characters. The secret comes out of the face
    // right beside the portal.
    //
    // Physics (frame sim of PlayerMovement + DashAbility; "gen" includes the 0.3 m step-up / edge catch, "str" is the
    // centre over the edge). Open air, 60 fps, str / gen:
    //   flat: DJ 18.8 / 19.7, DJ + dash 23.2 / 24.1, two dashes 27.3 / 28.3
    //   +2:   DJ 15.0 / 16.1, DJ + dash 18.9 / 20.0 (19.3 gen at 30 fps, 20.6 at 144)
    //   +2.4: DJ 14.0 / 15.1, DJ + dash 17.6 / 18.85
    // DASH PITS (every route has one): a tunnel roof that starts 2.2-2.4 m before the pit and ends 1.2-4.4 m after it,
    // a KillZone 0.1 m below floor level over the pit, visible spikes 0.6 m down. Max reach (30 / 60 / 144 / 240 fps):
    //   roof 2.5: no dash 6.76 / 7.21 / 7.24 / 7.27 (7.41-7.52 if the kill trigger is only sampled at 50 Hz);
    //             jump + DJ + dash 10.39 / 11.32 / 11.29 / 11.31 (str 9.77-10.56)
    //   roof 2.2: no dash 3.5-4.4 (4.4-4.62 at 50 Hz); dash 7.37 / 8.19 / 8.09 / 8.24
    //   Low Eye (easy) 5.2 m, roof 2.2: 113% of the no-dash max; 64% of dash (60+ fps), 71% at 30 fps.
    //   Eye (hard)     8.4 m, roof 2.5: 112% of the no-dash max; 74% of dash (60+ fps), 81% at 30 fps.
    //   T1 (secret)    9.4 m, roof 2.5: 125%; 83% of dash (60+ fps), 90% at 30 fps.
    //   T2 (secret)    9.6 m, roof 2.5: 128%; 85% of dash (60+ fps), 92% at 30 fps (98% strict): the level's hardest.
    // The pits are the dash gates. The 14.8-15 m leaps of hard and secret can also be made with a double jump alone
    // by catching the lip with the step-up (92-100% of the DJ reach for hard's, 99% for the secret's), so they are
    // not dash-only: the dash makes them clean.
    // None of the pits can be bypassed: around the Prow's tip is 37.5 m+ of flight (two dashes reach ~28), over it
    // is +9 m or more, the tunnels' walls are the solid Prow, and the cave is sealed.
    //
    // EASY (blue signs, ~207 m skilled line, perfect run ~17.3 s, ~15.5-15.7 s with dash spam): north along the face
    //   on shelves and rope bridges, the corner, east along the Prow's south side to the South Camp, out past the Eye
    //   to the LOW EYE (blue sign; dash pit 5.2 m), west along the Prow's north side, north along the face to the
    //   summit. Biggest normal jumps: 11 m flat (56-59% of DJ) and 9 m at +2 (56-60% of DJ).
    // HARD (red sign, ~149 m skilled diagonal line / ~154 m corner to corner, perfect run ~12.0 s / ~12.5 s, ~11.6-12.2 s
    //   with spam): six rock pinnacles (2.5 m caprocks on thin stems) straight across the canyon: spawn -> H1 -> H2 ->
    //   South Camp, the EYE (dash pit 8.4 m), North Camp -> H3 -> H4 -> summit. Every leap is 14.8-15.0 m at +2: 74-79%
    //   of jump + DJ + dash (92-100% of a double jump alone); the skilled diagonals over the caps are 15.1-16.6 m (76-86%).
    //   Hard is 30% faster than easy (25% with dash spam on both; 22% for the corner-to-corner line with spam).
    // SECRET (no signs, ~124 m, perfect run ~10.1-10.2 s, ~9.5-9.7 s with spam, 16-18% faster than hard): a slot in
    //   the face beside the spawn, hidden behind a pine (the trunk stands right on the line from the spawn, so you
    //   step round it: +0.1 m). A cave runs dead straight north INSIDE the cliff, lit by lamps, with stone echo: the T1
    //   dash pit 9.4 m, a spiked chasm crossed on two thin rock spans with back-to-back 14.9 m leaps at +2.4 (79-85% of
    //   DJ + dash, 99% of a double jump alone), the T2 dash pit 9.6 m, two step-ups over a second spiked chasm, then
    //   out of the mouth in the face straight through the portal. A chest waits at the end of the cave; you can see it
    //   through the mouth from the summit, so the way in is fair to look for.
    // MEDIUM crossovers (unsigned; each is slower than the skilled hard line and no harder than hard):
    //   Easy + the hard Eye (skip the Low Eye detour): ~190 m, ~15.9 s (~14.3-14.5 s with spam), one 8.4 m pit (74-81%).
    //   H2 -> E5 Ledge (15.9-16.5 m flat, 66-71% of DJ + dash), then the easy hop to the South Camp: ~154 m, ~12.5 s,
    //   0.4 s behind the skilled hard line and still with 5 of hard's 6 leaps and the Eye.
    //   E6 Ledge -> H3 (15.95 m flat, 66-69%): easy's first half + the Low Eye + hard's last 3 leaps, ~191 m, ~15.7 s.
    //   Hard + the Low Eye: ~168 m (+14 m), same leaps as hard, easier pit, ~1.1 s slower.
    //   Corner cuts E2 Bridge -> E4 Bridge and E7 Bridge -> E9 Bridge save 1-3 m on the easy route only.
    // Checked and closed: nothing goes round or over the Prow (above); every rock wall top is out of reach (double jump
    //   + step-up tops out at ~3.5 m): the Prow is 9 m+ above the camps, the face 4 m above the summit and 10 m+ above
    //   every other shelf, the overhangs 5 m+ above anything you can stand on; no pinnacle can be skipped (next-but-one
    //   is 25 m+ away and +4); no route skips a pit; the secret cave is sealed between the slot and the mouth.
    //
    // LOOK AND SOUND (installed assets): Epic Blue Sunset sky (Cliffs 1 pink, Cliffs 2 dusk), the builder's sandstone,
    // Kenney spikes in every pit, rope bridges, pines and plants growing on the shelves, lamps in the tunnels and all
    // the way up the cave, a camp on the Prow, and the summit finale (flags, chest, coins, jewel, star, characters).
    // Unity reverb zones (StoneCorridor, no extra asset) make the Kenney footsteps and landings echo inside the cave
    // and the two Prow tunnels; no cave zone reaches anyone standing outside the face, and the tunnel zones end within
    // 0.2 m of the mouths.
    // LevelPolish adds the post-processing, dust, backdrop, Cliffs music and footsteps (wood only on "Bridge" pieces,
    // so the secret's rock spans sound like stone). Finale music: NotJam "VictoryLap" (set at the top of BuildCliffs3).
    // =====================================================================================================
    static string BuildCliffs3()
    {
        music = "VictoryLap_Loopable.wav";   // the game's finale gets its own track (NotJam pack); EndScene resets it
        BeginScene("Level_Cliffs_3_TheSummit", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.84f, 0.72f, 0.62f));
        Color easyBlue = new Color(0.45f, 0.8f, 1f);
        Color hardRed = new Color(1f, 0.45f, 0.35f);

        // ================= THE CLIFF FACE. Face at x = 0, mountain behind it (x -14..0). The skin (x -1.5..0) is
        // the wall you climb along. The secret cave runs behind it (x -5..-1.5) from the slot by the spawn to the
        // mouth by the portal. North of z 92 the face steps down to 16, 4 m above the summit (out of double-jump reach).
        Wall("Cliff South", -7f, -13.5f, 14f, 13f, 26f, 56f, G.Shared);              // x -14..0, z -20..-7
        Wall("Cliff Slot Lintel", -0.75f, -5.5f, 1.5f, 3f, 26f, 23.2f, G.Shared);    // over the secret slot (z -7..-4, 2.8 m tall)
        Wall("Cliff Skin A", -0.75f, 44f, 1.5f, 96f, 26f, 56f, G.Shared);           // z -4..92
        Wall("Cliff Skin B", -0.75f, 97.25f, 1.5f, 10.5f, 16f, 46f, G.Shared);      // z 92..102.5, beside the summit
        Wall("Cliff Mouth Lintel", -0.75f, 104f, 1.5f, 3f, 16f, 1.2f, G.Shared);    // over the cave mouth (z 102.5..105.5, 2.8 m tall)
        Wall("Cliff Skin C", -0.75f, 106.25f, 1.5f, 1.5f, 16f, 46f, G.Shared);      // z 105.5..107
        Wall("Cliff North", -7f, 113.5f, 14f, 13f, 16f, 46f, G.Shared);             // x -14..0, z 107..120
        Wall("Cliff Mass S", -9.5f, 42.5f, 9f, 99f, 26f, 56f, G.Shared);            // x -14..-5, z -7..92
        Wall("Cliff Mass N", -9.5f, 99.5f, 9f, 15f, 16f, 46f, G.Shared);            // z 92..107

        // ================= THE PROW: a rock rib from the face out over the canyon (z 40..52), stepping down to its
        // tip, with two tunnels through it: the EYE (hard, x 48.25..51.75, roof 2.5 m) and the LOW EYE (easy,
        // x 58.25..61.75, roof 2.2 m). The tip runs 16.5 m past the Low Eye, so nobody can fly around it (37.5 m+),
        // and every part is 9 m+ above the camps beside it.
        Wall("Prow Root", 10f, 46f, 20f, 12f, 26f, 56f, G.Shared);                  // x 0..20
        Wall("Prow Mid", 34.125f, 46f, 28.25f, 12f, 20f, 50f, G.Shared);            // x 20..48.25
        Wall("Prow Arch", 50f, 46f, 3.5f, 12f, 20f, 11.5f, G.Shared);               // the Eye's roof: bottom 8.5 = 2.5 m above its floor
        Wall("Prow Tip A", 55f, 46f, 6.5f, 12f, 15f, 45f, G.Shared);                // x 51.75..58.25, between the two tunnels
        Wall("Prow Low Arch", 60f, 46f, 3.5f, 12f, 15f, 6.8f, G.Shared);            // the Low Eye's roof: bottom 8.2 = 2.2 m above its floor
        Wall("Prow Tip B", 70f, 46f, 16.5f, 12f, 15f, 45f, G.Shared);               // x 61.75..78.25
        Rock("South Camp", 54f, 36.5f, 24f, 7f, 6f, 36f, G.Shared);                 // x 42..66, z 33..40: easy and hard meet here
        Rock("North Camp", 54f, 55.5f, 24f, 7f, 6f, 36f, G.Shared);                 // x 42..66, z 52..59: the routes split again
        // THE EYE (hard). Floors are named "Rim" so LevelPolish scatters no props on the takeoff and landing edges.
        Rock("Eye Rim S", 50f, 41.2f, 3.5f, 2.4f, 6f, 36f, G.Hard);                 // z 40..42.4: 2.4 m of run-in under the roof
        Cliffs3_DashPit("Eye Pit", 50f, 46.6f, 3.5f, 8.4f, 6f, G.Hard);             // DASH PIT 8.4 m (z 42.4..50.8): 112% of no-dash, 74% of dash (81% at 30 fps)
        Rock("Eye Rim N", 50f, 51.4f, 3.5f, 1.2f, 6f, 36f, G.Hard);                 // z 50.8..52, then the North Camp
        Lamp(50f, 46.6f, 8.2f);
        // THE LOW EYE (easy): 10 m further out, a gentler pit under a lower roof.
        Rock("Low Eye Rim S", 60f, 41.2f, 3.5f, 2.4f, 6f, 36f, G.Easy);             // z 40..42.4
        Cliffs3_DashPit("Low Eye Pit", 60f, 45f, 3.5f, 5.2f, 6f, G.Easy);           // DASH PIT 5.2 m (z 42.4..47.6): 113% of no-dash, 64% of dash (71% at 30 fps)
        Rock("Low Eye Rim N", 60f, 49.8f, 3.5f, 4.4f, 6f, 36f, G.Easy);             // z 47.6..52
        Lamp(60f, 45f, 7.9f);

        // ================= SPAWN shelf (top 0) against the face.
        Rock("Spawn Ledge", 7f, -6f, 14f, 16f, 0f, 30f, G.Shared);                  // x 0..14, z -14..2

        // ================= EASY: shelves and rope bridges along the face, east along the Prow to the Low Eye, back
        // west, then north along the face to the summit.
        Ledge("E1 Ledge", 3f, 16f, 6f, 6f, 0f, G.Easy);                             // gap 11, flat (double jump, 56-59%)
        Bridge("E2 Bridge", 2f, 22.5f, 4f, 7f, 0f, G.Easy);                         // walk on
        Ledge("E3 Corner Ledge", 3.5f, 37f, 7f, 6f, 2f, G.Easy);                    // gap 8, up 2 (double jump, 50-53%)
        Bridge("E4 Bridge", 12.5f, 37f, 11f, 4f, 2f, G.Easy);                       // walk on, east along the Prow
        Ledge("E5 Ledge", 31.5f, 37f, 9f, 6f, 4f, G.Easy);                          // gap 9, up 2 (double jump, 56-60%); then gap 6, up 2 onto the South Camp (37-40%)
        // (the South Camp, then the Low Eye: dash pit 5.2 m)
        Ledge("E6 Ledge", 33f, 55f, 6f, 6f, 8f, G.Easy);                            // from the North Camp: gap 6, up 2 (double jump, 37-40%)
        Bridge("E7 Bridge", 23f, 55f, 14f, 3f, 8f, G.Easy);                         // walk on, west along the Prow
        Ledge("E8 Corner Ledge", 4f, 55f, 8f, 6f, 10f, G.Easy);                     // gap 8, up 2 (double jump, 50-53%)
        Bridge("E9 Bridge", 1.75f, 64.5f, 3.5f, 13f, 10f, G.Easy);                  // walk on, north along the face
        Ledge("E10 Ledge", 3f, 85f, 6f, 6f, 10f, G.Easy);                           // gap 11, flat (double jump, 56-59%); then gap 8, up 2 onto the summit (50-53%)
        // Overhangs jutting out of the rock over the easy route (5.8 m+ above the walkway: no head bonks, no standing on them)
        Wall("Overhang E2", 1.5f, 22.5f, 3f, 5f, 7f, 1.2f, G.Easy);                 // bottom 5.8 over the E2 Bridge (top 0)
        Wall("Overhang E4", 12.5f, 38.75f, 6f, 2.5f, 9.2f, 1.2f, G.Easy);           // bottom 8.0 over the E4 Bridge (top 2), out of the Prow
        Wall("Overhang E9", 1.5f, 64.5f, 3f, 6f, 17f, 1.2f, G.Easy);                // bottom 15.8 over the E9 Bridge (top 10)

        // ================= HARD: rock pinnacles straight across the canyon. 2.5 m caprocks on thin stems (fall short
        // and you go under the lip, so there is no sliding up the face). Every leap is ~14.9 m at +2: 74-79% of jump +
        // double jump + dash (92-100% of a double jump alone, which only makes it by catching the lip).
        Cliffs3_Pinnacle("H1 Pinnacle", 30.25f, 1.25f, 2f);                         // from the spawn's east edge: gap 15.0, up 2 (DJ + dash, 75-79%)
        Cliffs3_Pinnacle("H2 Pinnacle", 39.5f, 17f, 4f);                            // gap 14.9, up 2 (75-79%); then gap 14.8, up 2 onto the South Camp (74-78%)
        // (the Eye: dash pit 8.4 m)
        Cliffs3_Pinnacle("H3 Pinnacle", 39.75f, 75f, 8f);                           // from the North Camp: gap 14.8, up 2 (74-78%)
        Cliffs3_Pinnacle("H4 Pinnacle", 26f, 87.25f, 10f);                          // gap 14.9, up 2 (75-79%); then gap 14.8, up 2 onto the summit (74-78%)

        // ================= SECRET: the slot beside the spawn, then a cave dead straight north inside the cliff
        // (x -5..-1.5, centre -3.25), lit by lamps, out of the mouth at the summit right into the portal. The cave
        // floors are named "Rim" so LevelPolish scatters no props on the pit and chasm edges.
        Rock("K0 Slot Sill", -0.75f, -5.5f, 1.5f, 3f, 0f, 30f, G.Secret);           // through the face (z -7..-4)
        Rock("K0 Cave Rim", -3.25f, -0.5f, 3.5f, 13f, 0f, 30f, G.Secret);           // z -7..6
        Wall("K0 Cave Roof", -3.25f, -1.6f, 3.5f, 10.8f, 26f, 21f, G.Shared);       // bottom 5
        Wall("T1 Roof", -3.25f, 10.7f, 3.5f, 13.8f, 26f, 23.5f, G.Shared);          // z 3.8..17.6, bottom 2.5: 2.2 m before and after the pit
        Cliffs3_DashPit("T1 Pit", -3.25f, 10.7f, 3.5f, 9.4f, 0f, G.Secret);         // DASH PIT 9.4 m (z 6..15.4): 83% of dash (90% at 30 fps)
        Rock("K1 Cave Rim", -3.25f, 17.9f, 3.5f, 5f, 0f, 30f, G.Secret);            // z 15.4..20.4. Checkpoint (secret)
        Wall("C1 Cave Roof", -3.25f, 30.95f, 3.5f, 26.7f, 26f, 17.5f, G.Shared);    // z 17.6..44.3, bottom 8.5 (DJ head height from S1 is 7.6)
        Wall("Chasm A Floor", -3.25f, 41.3f, 3.5f, 41.8f, -3f, 27f, G.Secret);      // z 20.4..62.2: a spiked chasm under the rock spans
        Spikes("Chasm A Spikes", -3.25f, 41.3f, 3.5f, 41.8f, -3f);
        Rock("S1 Rock Span", -3.25f, 27.9f, 3.5f, 3f, 2.4f, 0.8f, G.Secret);        // gap 6, up 2.4 (double jump, 40-43%)
        KillZone("L1 Kill", -3.25f, 38.35f, 3.5f, 11.9f, 1.2f, 0.5f);               // a short leap is a miss straight away
        Rock("S2 Rock Span", -3.25f, 45.8f, 3.5f, 3f, 4.8f, 0.8f, G.Secret);        // gap 14.9, up 2.4 (DJ + dash 79-85%; a double jump alone needs a perfect lip catch, 99%)
        Wall("C2 Cave Roof", -3.25f, 56.15f, 3.5f, 23.7f, 26f, 15f, G.Shared);      // z 44.3..68, bottom 11 (DJ head height from S2 is 10)
        KillZone("L2 Kill", -3.25f, 56.25f, 3.5f, 11.9f, 3.6f, 0.5f);
        Rock("K2 Cave Rim", -3.25f, 66.2f, 3.5f, 8f, 7.2f, 37.2f, G.Secret);        // gap 14.9, up 2.4 (79-85%), straight after the last one. z 62.2..70.2. Checkpoint (secret)
        Wall("T2 Roof", -3.25f, 75f, 3.5f, 14f, 26f, 16.3f, G.Shared);              // z 68..82, bottom 9.7: 2.2 m before and after the pit
        Cliffs3_DashPit("T2 Pit", -3.25f, 75f, 3.5f, 9.6f, 7.2f, G.Secret);         // DASH PIT 9.6 m (z 70.2..79.8): 85% of dash (92% at 30 fps), the level's hardest
        Rock("K3 Cave Rim", -3.25f, 82.2f, 3.5f, 4.8f, 7.2f, 37.2f, G.Secret);      // z 79.8..84.6
        Wall("C3 Cave Roof", -3.25f, 87f, 3.5f, 10f, 26f, 10.5f, G.Shared);         // z 82..92, bottom 15.5
        Wall("C4 Cave Roof", -3.25f, 99.5f, 3.5f, 15f, 16f, 0.5f, G.Shared);        // z 92..107, a slab 15.5..16 (DJ head height from S4 is 14.8)
        Wall("Chasm B Floor", -3.25f, 92.85f, 3.5f, 16.5f, 4.2f, 34.2f, G.Secret);  // z 84.6..101.1
        Spikes("Chasm B Spikes", -3.25f, 92.85f, 3.5f, 16.5f, 4.2f);
        Rock("S4 Rock Span", -3.25f, 92.85f, 3.5f, 2.5f, 9.6f, 0.8f, G.Secret);     // gap 7, up 2.4 (double jump, 46-50%)
        Rock("K4 Cave Rim", -3.25f, 104.05f, 3.5f, 5.9f, 12f, 42f, G.Secret);       // gap 7, up 2.4 (double jump, 46-50%). z 101.1..107
        Rock("K4 Mouth Sill", -0.75f, 104f, 1.5f, 3f, 12f, 42f, G.Secret);         // out through the face (z 102.5..105.5) onto the summit
        // lamps all the way up the cave (none in the slot itself: the first one is 6.5 m in, so the gap only glows faintly)
        Lamp(-3.25f, 1f, 4f);
        Lamp(-3.25f, 10.7f, 2.2f);
        Lamp(-3.25f, 22f, 5.5f);
        Lamp(-3.25f, 33f, 6.5f);
        Lamp(-3.25f, 45.8f, 8.5f);
        Lamp(-3.25f, 57f, 9.5f);
        Lamp(-3.25f, 66.2f, 9.8f);
        Lamp(-3.25f, 75f, 9.4f);
        Lamp(-3.25f, 87f, 11.5f);
        Lamp(-3.25f, 96f, 13.5f);
        Lamp(-3.25f, 105f, 14.5f);
        // stone echo along the cave (radius 3.6 round x -3.25: it stops short of anyone standing outside the face)
        Cliffs3_EchoRow("Cave Echo A", -5.5f, 20f, 1.7f, 1.7f);                       // slot, K0, T1, K1
        Cliffs3_EchoRow("Cave Echo B", 20f, 62f, 2.2f, 8.9f);                         // over the first chasm
        Cliffs3_EchoRow("Cave Echo C", 62f, 84f, 8.9f, 8.9f);                         // K2, T2, K3
        Cliffs3_EchoRow("Cave Echo D", 84f, 105f, 10f, 13.7f);                        // over the second chasm to the mouth
        // and inside the two Prow tunnels (the Prow rock is all round them; they reach at most 0.2 m past a mouth)
        Cliffs3_Echo("Eye Echo S", 50f, 43.5f, 7.7f, 3.2f);
        Cliffs3_Echo("Eye Echo N", 50f, 49f, 7.7f, 3.2f);
        Cliffs3_Echo("Low Eye Echo S", 60f, 43.5f, 7.6f, 3.2f);
        Cliffs3_Echo("Low Eye Echo N", 60f, 49f, 7.6f, 3.2f);

        // ================= THE SUMMIT (top 12): the end of the game.
        Rock("Summit", 6f, 106f, 12f, 20f, 12f, 42f, G.Shared);                     // x 0..12, z 96..116

        // ================= Gameplay
        PlayerStart(8f, -10f, 0f, 15f);                                             // EASY sign 40 deg left, HARD sign 7 deg left, H2 34 deg right; the slot is 68-84 deg left (out of view)
        Sign("<-- EASY\n(LONG)", 4.2f, -1.84f, 0f, 335f, easyBlue);                  // faces the start, left of the run to E1 (board 1.3 m clear of it)
        Sign("HARD -->\n(QUICK)", 9.2f, -3.1f, 0f, 10f, hardRed);                    // faces the start, in the gap between the easy run and every hard
                                                                                     // takeoff line (east edge z -6.5..2): board 0.9 m+ clear of both
        Sign("<-- EASY", 63.3f, 38.6f, 6f, 90f, easyBlue);                           // South Camp, just past the Low Eye, read by easy runners coming east
        // South Camp: two checkpoints, each respawning you facing its own tunnel with ~6 m of run-up.
        CheckpointAt(50.8f, 36.5f, 6f, 11.6f, 7f, 0f);                               // west half (x 45.5..56.1): hard + medium, respawn (50, 36.5) facing the Eye
        CheckpointAt(60.8f, 36.5f, 6f, 10.4f, 7f, 0f);                               // east half (x 56.1..65.5): easy passes it last, respawn (60, 36.5) facing the Low Eye
        CheckpointAt(54f, 55.5f, 6f, 24f, 7f, 285f);                                 // North Camp (everyone), respawn (53.8, 54.7) facing WNW (H3 and E6)
        CheckpointAt(2.8f, 55f, 10f, 5.6f, 6f, 0f);                                  // E8 Corner Ledge (easy), respawn (2.0, 55) facing up the E9 Bridge lane
        CheckpointAt(-3f, 18.4f, 0f, 3.5f, 4f, 0f);                                  // K1 (secret, after T1), respawn 2 m from the chasm edge
        CheckpointAt(-3f, 65.2f, 7.2f, 3.5f, 5f, 0f);                                // K2 (secret, before T2), respawn 3 m from the chasm, 5 m from the pit
        PortalGate(4f, 104f, 12f, 90f, "MainMenu");                                 // straight out of the cave mouth (pass through along x)

        // ================= Decoration
        // the secret slot: a pine right on the line of sight from the spawn (it screens the slot at eye level),
        // boulders beside it, a star just inside the cave (props have no colliders)
        Tree("tree-pine", 1.7f, -6.6f, 0f, 2.6f, 0f);
        Prop("rocks", 0.9f, -3.4f, 0f, 2.2f, 90f);
        Prop("stones", 2.4f, -4.4f, 0f, 1.4f, 0f);
        Prop("star", -4.4f, -1f, 0f, 0.8f, 0f);
        Prop("mushrooms", -4.5f, -6.3f, 0f, 1.2f, 0f);
        // spawn
        Tree("tree-pine-small", 1.3f, -12.8f, 0f, 2.2f, 0f);
        Prop("character-ooli", 11.8f, -12.8f, 0f, 1.2f, 330f);
        Prop("barrel", 13.2f, -13.3f, 0f, 1.1f, 0f);
        Prop("crate", 13.2f, -11.6f, 0f, 1.2f, 20f);
        // easy shelves (all off the run, takeoff and landing lines)
        Prop("plant", 5.4f, 18.3f, 0f, 1.1f, 0f);                                    // E1, east of the run into the E2 lane
        Tree("tree-pine-small", 1.4f, 38.5f, 2f, 2.2f, 0f);                          // E3, in the corner
        Tree("tree-pine-small", 31f, 34.6f, 4f, 2f, 90f);                            // E5, south side
        Prop("mushrooms", 29.6f, 34.5f, 4f, 1f, 0f);                                 // E5, south side
        Prop("plant", 30.6f, 57.4f, 8f, 1f, 0f);                                     // E6, north of the E7 lane
        Tree("tree-pine-small", 1.5f, 53.3f, 10f, 2.2f, 0f);                         // E8, in the corner
        Prop("flowers", 0.8f, 87.2f, 10f, 1f, 0f);                                   // E10, against the face
        // South Camp and North Camp: the camp sits east of the Low Eye (x 62.5-65.5), clear of every run
        Prop("barrel", 65.3f, 39.3f, 6f, 1.1f, 0f);
        Prop("crate", 65.3f, 33.9f, 6f, 1.2f, 15f);
        Prop("crate-strong", 64f, 33.7f, 6f, 1f, 0f);
        Prop("flag", 65.5f, 36.6f, 6f, 1.4f, 270f);
        Prop("character-oozi", 64.6f, 35.4f, 6f, 1.2f, 290f);
        Tree("tree-pine", 64.6f, 57.6f, 6f, 2.4f, 0f);
        Prop("barrel", 65.3f, 53f, 6f, 1.1f, 0f);
        Prop("crate", 63.4f, 58.4f, 6f, 1.2f, 0f);
        Prop("poles", 65.4f, 55.6f, 6f, 1.2f, 0f);
        // the secret's reward at the end of the cave, beside the mouth (visible from the summit through it)
        Prop("chest", -4.1f, 106.2f, 12f, 1.3f, 180f);
        Prop("coin-gold", -2.5f, 106.3f, 12f, 1f, 0f);
        Prop("coin-gold", -3.2f, 105.8f, 12f, 1f, 40f);
        Prop("jewel", -4.4f, 105.6f, 12f, 0.9f, 0f);
        Prop("mushrooms", -4.55f, 66f, 7.2f, 1f, 90f);
        // the summit: a big summit flag, corner flags, the game's treasure chest, a little camp, characters by the portal
        // (everything north of the gate or on the east side, clear of the landings and the runs to the portal)
        Prop("flag", 8f, 112f, 12f, 2.2f, 0f);
        Prop("flag", 11.2f, 106f, 12f, 1.6f, 0f);
        Prop("flag", 11.2f, 115.2f, 12f, 1.6f, 0f);
        Prop("flag", 1.2f, 115.2f, 12f, 1.6f, 0f);
        Prop("chest", 5.6f, 111.4f, 12f, 1.6f, 180f);
        Prop("coin-gold", 6.5f, 108.5f, 12f, 1f, 0f);
        Prop("coin-silver", 7.4f, 109.4f, 12f, 1f, 30f);
        Prop("coin-bronze", 6.2f, 110.2f, 12f, 1f, 60f);
        Prop("jewel", 7.5f, 113.5f, 12f, 1f, 0f);
        Prop("star", 5f, 113f, 12.6f, 1.2f, 0f);
        Prop("character-oodi", 8.5f, 109f, 12f, 1.2f, 200f);
        Prop("character-oopi", 10.2f, 103f, 12f, 1.2f, 250f);
        Prop("character-oobi", 3f, 109.2f, 12f, 1.2f, 160f);
        Prop("crate", 10.8f, 113.8f, 12f, 1.2f, 10f);
        Prop("barrel", 9.4f, 114.6f, 12f, 1.1f, 0f);
        Tree("tree", 1.4f, 112.6f, 12f, 1.6f, 0f);
        CanyonFloor(-14f, 80f, -20f, 120f);

        return EndScene("Cliffs_3");
    }

    // Hard-route pinnacle: a 2.5 x 2.5 caprock you land on (Ground) on a thin 1.2 m stem (not Ground) that goes
    // down to the canyon floor. The cap overhangs the stem by 0.65 m, so if you fall short you pass under the lip
    // and can't double-jump up the stem face.
    static void Cliffs3_Pinnacle(string name, float x, float z, float top)
    {
        Rock(name, x, z, 2.5f, 2.5f, top, 0.8f, G.Hard);
        Wall(name + " Stem", x, z, 1.2f, 1.2f, top - 0.8f, top - 0.8f + 30f, G.Hard);
    }

    // Dash pit inside a tunnel: rock trench base 0.6 m below floor level with a bed of spikes on it (tips at the
    // kill line) and a KillZone 0.1 m below floor level, so any drop below the floor is a miss straight away.
    // w x d is the pit itself (between the two floor pieces); the tunnel roof is placed separately.
    static void Cliffs3_DashPit(string name, float x, float z, float w, float d, float floorTop, G g)
    {
        Wall(name + " Trench", x, z, w, d, floorTop - 0.6f, floorTop - 0.6f + 30f, g);
        Spikes(name + " Spikes", x, z, w, d, floorTop - 0.6f);
        KillZone(name + " Kill", x, z, w, d, floorTop - 0.1f, 0.5f);
    }

    // Stone echo (a Unity AudioReverbZone, no extra asset): the Kenney footsteps and landing thuds that LevelPolish
    // adds ring off the rock while you're inside. Full effect within 0.75 r, fading out at r.
    static void Cliffs3_Echo(string name, float x, float z, float y, float r)
    {
        var go = new GameObject(name);
        go.transform.SetParent(decorGroup, false);
        go.transform.position = new Vector3(x, y, z);
        var zone = go.AddComponent<AudioReverbZone>();
        zone.reverbPreset = AudioReverbPreset.StoneCorridor;
        zone.minDistance = 0.75f * r;
        zone.maxDistance = r;
    }

    // A row of echo zones along the secret cave (centre x -3.25) from z0 to z1, at most 5 m apart, their height
    // going from y0 to y1 (about eye height on the line), radius 3.6 (the face's outside is 3.75 m+ from the centre).
    static void Cliffs3_EchoRow(string name, float z0, float z1, float y0, float y1)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((z1 - z0) / 5f)) + 1;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)(n - 1);
            Cliffs3_Echo(name + " " + (i + 1), -3.25f, Mathf.Lerp(z0, z1, t), Mathf.Lerp(y0, y1, t), 3.6f);
        }
    }
}
#endif
