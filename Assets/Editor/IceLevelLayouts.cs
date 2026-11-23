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
// Every level has the same shape:
//   Start (Sprint Shrine) -> shared section -> FORK 1 (checkpoint) -> three routes -> MERGE (checkpoint)
//   -> shared climb -> FORK 2 (checkpoint) -> three routes -> portal
// The three routes at each fork:
//   FAST route (red sign)    straight ahead, the shortest line, big jumps on pillars and thin ice
//   MAIN route (yellow sign) swings out to the right, medium jumps, about 30% longer than fast
//   SAFE route (blue sign)   swings out to the left, bridges and small jumps, about 50-60% longer than fast
// Ice_1 only has FAST and SAFE, to keep the first level simple.
//
// Difficulty goes up each level (biggest flat gap as a share of a full sprint jump):
//            safe        main        fast
//   Ice_1    ~50%        -           ~73%
//   Ice_2    ~52%        ~65%        ~80%
//   Ice_3    ~57%        ~70%        ~85%
public static partial class IceLevelBuilder
{
    // ======================================================================================
    // Ice_1 - Frozen Fjord: learn to sprint-jump and slide on ice. Two routes per fork.
    // Fast: ~5.6 s per fork. Safe: ~9 s per fork (at full sprint).
    // ======================================================================================
    static string BuildIce1()
    {
        BeginScene("Level_Ice_1_FrozenFjord", "AllSkyFree/Overcast Low/AllSky_Overcast4_Low.mat", new Color(0.8f, 0.86f, 0.92f));

        // ---------------- Opening: short hops, then a gap you can only clear by sprinting
        Mesa("Start", 0f, 0f, 14f, 14f, 0f, G.Shared);
        Mesa("Hop1", 0f, 14f, 6f, 6f, 0f, G.Shared);              // gap 4
        Mesa("Hop2", 1f, 25f, 6f, 6f, 0.5f, G.Shared);            // gap 5, up 0.5
        Mesa("SprintRun", 0f, 52f, 8f, 36f, 0.5f, G.Shared);      // gap 6: too far to walk, easy when sprinting
        IcePatch("FirstIce", 0f, 57f, 8f, 14f, 0.5f, G.Shared);   // first taste of ice, with walls so you can't slide off
        Wall("FirstIce Wall L", -3.5f, 57f, 1f, 14f, 1.9f);
        Wall("FirstIce Wall R", 3.5f, 57f, 1f, 14f, 1.9f);
        Mesa("Fork1", 0f, 83f, 14f, 14f, 0.5f, G.Shared);         // gap 6 (6 m of snow after the ice to get your grip back)

        // ---------------- Fork 1 FAST: straight ahead over five pillars (gaps 7 = 73%)
        Pillar("Fast1_Pillar1", 0f, 98.3f, 2.6f, 0.5f, G.Hard);   // gap 7
        Pillar("Fast1_Pillar2", 1f, 107.9f, 2.6f, 0.5f, G.Hard);  // gap 7
        Pillar("Fast1_Pillar3", -1f, 117.5f, 2.6f, 0.5f, G.Hard); // gap 7
        Pillar("Fast1_Pillar4", 0.5f, 127.1f, 2.6f, 0.5f, G.Hard);// gap 7
        Pillar("Fast1_Pillar5", 0f, 136.7f, 2.6f, 0.5f, G.Hard);  // gap 7, then gap 5 up 0.5 to Merge1

        // ---------------- Fork 1 SAFE: out to the right on a bridge, small hops, bridge back in
        Bridge("Safe1_Bridge1", 7f, 83f, 18f, 83f, 0.5f, 3f, G.Easy);
        Mesa("Safe1_A", 22f, 83f, 8f, 8f, 0.5f, G.Easy);
        Mesa("Safe1_B", 22f, 95f, 7f, 7f, 0.5f, G.Easy);          // gap 4.5
        Mesa("Safe1_C", 22f, 107f, 7f, 7f, 0.75f, G.Easy);        // gap 5, up 0.25
        Bridge("Safe1_Bridge2", 22f, 110.5f, 22f, 130f, 0.75f, 3f, G.Easy);
        Mesa("Safe1_D", 22f, 134f, 8f, 8f, 0.75f, G.Easy);
        Mesa("Safe1_E", 22f, 146f, 8f, 7f, 1f, G.Easy);           // gap 4.5, up 0.25
        Bridge("Safe1_Bridge3", 18f, 146f, 7f, 146f, 1f, 3f, G.Easy);

        // ---------------- Merge 1, then a ramp and a ledge climb up the ice wall
        Mesa("Merge1", 0f, 150f, 14f, 14f, 1f, G.Shared);
        Ramp("ClimbRamp", 0f, 157f, 1f, 0f, 167f, 4f, 5f, false, false, G.Shared);
        Mesa("UpperShelf", 0f, 175f, 10f, 16f, 4f, G.Shared);
        Mesa("IceWall", 0f, 195f, 14f, 12f, 8.8f, G.Shared);      // the cliff you climb; its top is Fork 2
        Ledge("Climb1", -4.5f, 187.5f, 3f, 3f, 5.2f, G.Shared);   // gap 3, up 1.2 (ledges stick out of the wall face)
        Ledge("Climb2", 0f, 187.5f, 3f, 3f, 6.4f, G.Shared);      // gap 1.5, up 1.2
        Ledge("Climb3", 4.5f, 187.5f, 3f, 3f, 7.6f, G.Shared);    // gap 1.5, up 1.2, then up 1.2 onto the top

        // ---------------- Fork 2 FAST: pillars, then a crevasse with a thin-ice bridge (jump it or sprint over)
        Pillar("Fast2_Pillar1", 0f, 209.3f, 2.6f, 8.8f, G.Hard);  // gap 7
        Pillar("Fast2_Pillar2", 0f, 218.9f, 2.6f, 8.8f, G.Hard);  // gap 7
        Mesa("Fast2_Lip", 0f, 228f, 5f, 5f, 8.8f, G.Hard);        // gap 5.3
        ThinIce("Fast2_ThinBridge", 0f, 232.5f, 3f, 4f, 8.8f, false, G.Hard);
        Mesa("Fast2_FarLip", 0f, 237.5f, 5f, 6f, 8.8f, G.Hard);
        Pillar("Fast2_Pillar3", 0f, 248.8f, 2.6f, 8.8f, G.Hard);  // gap 7, then gap 3 to the portal

        // ---------------- Fork 2 SAFE: out to the left on a bridge, small hops, a long bridge, bridge back in
        Bridge("Safe2_Bridge1", -7f, 195f, -18f, 195f, 8.8f, 3f, G.Easy);
        Mesa("Safe2_A", -22f, 195f, 8f, 8f, 8.8f, G.Easy);
        Mesa("Safe2_B", -22f, 207.5f, 7f, 7f, 8.8f, G.Easy);      // gap 5
        Mesa("Safe2_C", -22f, 219.5f, 7f, 7f, 8.8f, G.Easy);      // gap 5
        Bridge("Safe2_Bridge2", -22f, 223f, -22f, 247f, 8.8f, 3f, G.Easy);
        Mesa("Safe2_D", -22f, 252f, 8f, 10f, 8.8f, G.Easy);
        Bridge("Safe2_Bridge3", -18f, 255f, -7f, 255f, 8.8f, 3f, G.Easy);

        Mesa("PortalIsland", 0f, 260f, 14f, 14f, 8.8f, G.Shared);

        // ---------------- Gameplay
        PlayerStart(0f, -4f, 0f);
        Shrine(SprintShrinePrefab, -4f, 2f, 0f, 180f);
        Sign("HOLD SHIFT\nTO SPRINT", 4f, 3f, 0f, 0f, Color.white);
        CheckpointAt(0f, 83f, 0.5f, 14f, 14f);     // Fork 1
        CheckpointAt(0f, 150f, 1f, 14f, 14f);      // Merge 1
        CheckpointAt(0f, 195f, 8.8f, 14f, 12f);    // Fork 2 (top of the ice wall)
        PortalGate(0f, 263f, 8.8f, 0f, "Ice_2");

        // Fork signs (face the player arriving from the south)
        Sign("FAST\nROUTE", -2.5f, 88.5f, 0.5f, 0f, FastColor);
        Sign("SAFE ROUTE\n-->", 5f, 86.5f, 0.5f, 0f, SafeColor);
        Sign("FAST\nROUTE", 2.5f, 199.5f, 8.8f, 0f, FastColor);
        Sign("<--\nSAFE ROUTE", -5f, 198.5f, 8.8f, 0f, SafeColor);

        // ---------------- Decoration
        Tree("tree-snow", -5.5f, -5.5f, 0f, 3f, 0f);
        Tree("tree-pine-snow", 5.5f, -5.5f, 0f, 3f, 270f);
        Prop("rocks", 2.5f, 26.5f, 0.5f, 1.4f, 90f);
        Tree("tree-pine-snow", -5.5f, 77.5f, 0.5f, 2.9f, 0f);
        Tree("tree-snow", 5.5f, 77.5f, 0.5f, 2.8f, 90f);
        Tree("tree-pine-snow", 25f, 136.5f, 0.75f, 2.6f, 180f);
        Prop("stones", 24.5f, 80.5f, 0.5f, 1.4f, 0f);
        Tree("tree-pine-snow", -5.5f, 155.5f, 1f, 2.9f, 90f);
        Tree("tree-snow", 5.5f, 155.5f, 1f, 2.7f, 0f);
        Tree("tree-pine-snow", -3.5f, 170f, 4f, 2.6f, 0f);
        Prop("rocks", 3.5f, 180f, 4f, 1.6f, 180f);
        Tree("tree-pine-snow", -5.5f, 190.5f, 8.8f, 3f, 270f);
        Tree("tree-pine-snow", -25f, 249f, 8.8f, 2.6f, 90f);
        Tree("tree-snow", -5.5f, 265.5f, 8.8f, 3f, 0f);
        Tree("tree-pine-snow", 5.5f, 265.5f, 8.8f, 3f, 180f);

        return EndScene("Ice_1");
    }

    // ======================================================================================
    // Ice_2 - Glacier Pass: ice chute, crevasses, thin ice, terrace climb, long ice run. Three routes per fork.
    // Fast: ~7 s per fork. Main: ~9 s. Safe: ~10.5-11 s (at full sprint).
    // ======================================================================================
    static string BuildIce2()
    {
        BeginScene("Level_Ice_2_GlacierPass", "AllSkyFree/Cold Sunset/Cold Sunset.mat", new Color(0.82f, 0.8f, 0.86f));

        // ---------------- Opening: slide down a walled ice chute, then jump two crevasses
        Mesa("Start", 0f, 0f, 14f, 14f, 4f, G.Shared);
        Ramp("IceChute", 0f, 7f, 4f, 0f, 31f, 1f, 6f, true, true, G.Shared);
        Mesa("ChuteEnd", 0f, 37f, 10f, 12f, 1f, G.Shared);
        Mesa("Crevasse1", 0f, 52f, 10f, 6f, 1f, G.Shared);        // gap 6
        Mesa("Crevasse2", 0f, 66f, 10f, 10f, 1.5f, G.Shared);     // gap 6, up 0.5
        Mesa("Fork1", 0f, 82f, 14f, 14f, 1.5f, G.Shared);         // gap 4

        // ---------------- Fork 1 FAST: pillars (gaps ~7.7 = 80%), a thin-ice crevasse run, more pillars
        Pillar("Fast1_Pillar1", 0f, 97.8f, 2.2f, 1.5f, G.Hard);   // gap 7.7
        Pillar("Fast1_Pillar2", 0f, 107.6f, 2.2f, 1.5f, G.Hard);  // gap 7.6
        Mesa("Fast1_IceRunA", 0f, 117f, 4f, 4f, 1.5f, G.Hard);    // gap 6.3
        ThinIce("Fast1_Thin1", 0f, 121f, 3f, 4f, 1.5f, false, G.Hard);
        Mesa("Fast1_IceRunB", 0f, 125f, 4f, 4f, 1.5f, G.Hard);
        ThinIce("Fast1_Thin2", 0f, 129f, 3f, 4f, 1.5f, false, G.Hard);
        Mesa("Fast1_IceRunC", 0f, 133f, 4f, 4f, 1.5f, G.Hard);
        Pillar("Fast1_Pillar3", 0f, 143.8f, 2.2f, 1.5f, G.Hard);  // gap 7.7
        Pillar("Fast1_Pillar4", 0f, 153.6f, 2.2f, 1.5f, G.Hard);  // gap 7.6, then gap 5.3 up 0.5 to Merge1

        // ---------------- Fork 1 MAIN: out to the right, medium jumps, an ice shelf and a short thin-ice bridge
        Mesa("Main1_A", 14.5f, 84f, 5f, 6f, 1.5f, G.Main);        // gap 5
        Mesa("Main1_B", 16f, 96.2f, 5f, 6f, 1.5f, G.Main);        // gap 6.2
        IceMesa("Main1_IceShelf", 16f, 113f, 6f, 16f, 1.5f, G.Main); // gap 5.8
        Mesa("Main1_C", 16f, 130f, 5f, 5f, 1.5f, G.Main);         // gap 6.5 (jumping off ice)
        Mesa("Main1_D", 16f, 141.5f, 5f, 5f, 1.5f, G.Main);       // gap 6.5
        Mesa("Main1_E", 16f, 150.5f, 5f, 5f, 1.5f, G.Main);       // gap 4
        ThinIce("Main1_ThinBridge", 16f, 154.5f, 3f, 3f, 1.5f, false, G.Main);
        Mesa("Main1_F", 16f, 161f, 6f, 10f, 1.5f, G.Main);        // then gap 6 up 0.5 west to Merge1

        // ---------------- Fork 1 SAFE: out to the left, bridges, a walled ice patch, a ramp back in
        Bridge("Safe1_Bridge1", -7f, 82f, -22f, 82f, 1.5f, 3f, G.Easy);
        Mesa("Safe1_A", -26f, 82f, 8f, 8f, 1.5f, G.Easy);
        Mesa("Safe1_B", -26f, 95f, 8f, 8f, 1.5f, G.Easy);         // gap 5
        Bridge("Safe1_Bridge2", -26f, 99f, -26f, 115f, 1.5f, 3f, G.Easy);
        IceMesa("Safe1_Ice", -26f, 120f, 8f, 10f, 1.5f, G.Easy);
        Wall("Safe1_Ice Wall L", -29.5f, 120f, 1f, 10f, 2.9f);
        Wall("Safe1_Ice Wall R", -22.5f, 120f, 1f, 10f, 2.9f);
        Mesa("Safe1_C", -26f, 134f, 8f, 8f, 1.5f, G.Easy);        // gap 5
        Bridge("Safe1_Bridge3", -26f, 138f, -26f, 148f, 1.5f, 3f, G.Easy);
        Mesa("Safe1_D", -26f, 156f, 8f, 16f, 1.5f, G.Easy);
        Ramp("Safe1_Ramp", -22f, 162f, 1.5f, -7f, 162f, 2f, 3f, false, false, G.Easy);

        // ---------------- Merge 1, then climb the glacier terraces and slide down the long ice run
        Mesa("Merge1", 0f, 167f, 14f, 14f, 2f, G.Shared);
        Mesa("Terrace1", 0f, 177.5f, 12f, 7f, 3.2f, G.Shared);    // step up 1.2
        Mesa("Terrace2", 0f, 184f, 12f, 6f, 4.4f, G.Shared);      // step up 1.2
        Mesa("Terrace3", 0f, 190f, 12f, 6f, 5.6f, G.Shared);      // step up 1.2
        Mesa("Terrace4", 0f, 203f, 12f, 10f, 6.8f, G.Shared);     // gap 5, up 1.2 (a crevasse in the glacier)
        Ramp("IceRun", 0f, 208f, 6.8f, 0f, 238f, 4.8f, 6f, true, true, G.Shared);
        Mesa("Fork2", 0f, 245f, 14f, 14f, 4.8f, G.Shared);

        // ---------------- Fork 2 FAST: pillars, a double thin-ice crevasse run, pillars
        Pillar("Fast2_Pillar1", 0f, 260.7f, 2.2f, 4.8f, G.Hard);  // gap 7.6
        Pillar("Fast2_Pillar2", 0f, 270.5f, 2.2f, 4.8f, G.Hard);  // gap 7.6
        Mesa("Fast2_IceRunA", 0f, 276f, 4f, 4f, 4.8f, G.Hard);    // gap 2.4
        ThinIce("Fast2_Thin1", 0f, 280f, 3f, 4f, 4.8f, false, G.Hard);
        Mesa("Fast2_IceRunB", 0f, 284f, 4f, 4f, 4.8f, G.Hard);
        ThinIce("Fast2_Thin2", 0f, 288f, 3f, 4f, 4.8f, false, G.Hard);
        Mesa("Fast2_IceRunC", 0f, 292f, 4f, 4f, 4.8f, G.Hard);
        Pillar("Fast2_Pillar3", 0f, 302.8f, 2.2f, 4.8f, G.Hard);  // gap 7.7
        Pillar("Fast2_Pillar4", 0f, 312.6f, 2.2f, 4.8f, G.Hard);  // gap 7.6, then gap 5.3 up 0.2 to the portal

        // ---------------- Fork 2 MAIN: out to the right, medium jumps and a narrow ice shelf
        Mesa("Main2_A", 14.5f, 245f, 5f, 6f, 4.8f, G.Main);       // gap 5
        Mesa("Main2_B", 16f, 257f, 5f, 5f, 4.8f, G.Main);         // gap 6.5
        Mesa("Main2_C", 16f, 268.4f, 5f, 5f, 4.8f, G.Main);       // gap 6.4
        IceMesa("Main2_IceShelf", 16f, 283f, 5f, 14f, 4.8f, G.Main); // gap 5.1
        Mesa("Main2_D", 16f, 299f, 5f, 5f, 4.8f, G.Main);         // gap 6.5 (jumping off ice)
        Mesa("Main2_E", 16f, 310.5f, 5f, 5f, 5f, G.Main);         // gap 6.5, up 0.2
        Mesa("Main2_F", 16f, 322f, 6f, 8f, 5f, G.Main);           // gap 5, then gap 6 west to the portal

        // ---------------- Fork 2 SAFE: out to the left, bridges and small hops, bridge back in
        Bridge("Safe2_Bridge1", -7f, 245f, -22f, 245f, 4.8f, 3f, G.Easy);
        Mesa("Safe2_A", -26f, 245f, 8f, 8f, 4.8f, G.Easy);
        Mesa("Safe2_B", -26f, 258f, 8f, 8f, 4.8f, G.Easy);        // gap 5
        Bridge("Safe2_Bridge2", -26f, 262f, -26f, 277f, 4.8f, 3f, G.Easy);
        Mesa("Safe2_C", -26f, 282f, 8f, 10f, 4.8f, G.Easy);
        Mesa("Safe2_D", -26f, 296f, 8f, 8f, 5f, G.Easy);          // gap 5, up 0.2
        Mesa("Safe2_E", -26f, 309f, 8f, 8f, 5f, G.Easy);          // gap 5
        Bridge("Safe2_Bridge3", -26f, 313f, -26f, 321f, 5f, 3f, G.Easy);
        Mesa("Safe2_F", -26f, 326f, 8f, 10f, 5f, G.Easy);
        Bridge("Safe2_Bridge4", -22f, 326f, -7f, 326f, 5f, 3f, G.Easy);

        Mesa("PortalIsland", 0f, 326f, 14f, 14f, 5f, G.Shared);

        // ---------------- Gameplay
        PlayerStart(0f, -4f, 4f);
        Shrine(SprintShrinePrefab, -4f, -2f, 4f, 90f);
        CheckpointAt(0f, 82f, 1.5f, 14f, 14f);     // Fork 1
        CheckpointAt(0f, 167f, 2f, 14f, 14f);      // Merge 1
        CheckpointAt(0f, 245f, 4.8f, 14f, 14f);    // Fork 2
        PortalGate(0f, 329f, 5f, 0f, "Ice_3");

        Sign("FAST\nROUTE", -2.5f, 87.5f, 1.5f, 0f, FastColor);
        Sign("MAIN ROUTE\n-->", 5f, 86.5f, 1.5f, 0f, MainColor);
        Sign("<--\nSAFE ROUTE", -5f, 85.5f, 1.5f, 0f, SafeColor);
        Sign("FAST\nROUTE", -2.5f, 250.5f, 4.8f, 0f, FastColor);
        Sign("MAIN ROUTE\n-->", 5f, 249.5f, 4.8f, 0f, MainColor);
        Sign("<--\nSAFE ROUTE", -5f, 248.5f, 4.8f, 0f, SafeColor);

        // ---------------- Decoration
        Tree("tree-pine-snow", -5.5f, 5.5f, 4f, 3.2f, 270f);
        Tree("tree-snow", 5.5f, 5.5f, 4f, 3f, 90f);
        Prop("stones", 5.8f, -5.8f, 4f, 1.6f, 90f);
        Prop("rocks", 3.5f, 41f, 1f, 1.4f, 0f);
        Tree("tree-snow", -5.5f, 76.5f, 1.5f, 3f, 90f);
        Tree("tree-pine-snow", 5.5f, 76.5f, 1.5f, 2.7f, 0f);
        Tree("tree-pine-snow", -28.5f, 159f, 1.5f, 2.6f, 0f);
        Prop("rocks", -23.5f, 152f, 1.5f, 1.4f, 90f);
        Tree("tree-snow", 5.5f, 172f, 2f, 2.9f, 90f);
        Tree("tree-pine-snow", -5f, 205f, 6.8f, 2.8f, 0f);
        Prop("rocks", 4.5f, 200f, 6.8f, 1.6f, 270f);
        Tree("tree-pine-snow", -5.5f, 239.5f, 4.8f, 2.8f, 0f);
        Tree("tree-snow", 5.5f, 239.5f, 4.8f, 2.9f, 270f);
        Tree("tree-pine-snow", -28.5f, 284f, 4.8f, 2.6f, 90f);
        Tree("tree-snow", -5.5f, 331.5f, 5f, 2.9f, 270f);
        Tree("tree-pine-snow", 5.5f, 331.5f, 5f, 2.7f, 0f);

        return EndScene("Ice_2");
    }

    // ======================================================================================
    // Ice_3 - Frozen Citadel: icy staircase, rampart walk, spiral climb up the spire, leap of faith.
    // Three routes per fork. Fast: ~7-8 s per fork. Main: ~9.5 s. Safe: ~11-12 s (at full sprint).
    // ======================================================================================
    static string BuildIce3()
    {
        BeginScene("Level_Ice_3_FrozenCitadel", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.72f, 0.78f, 0.9f));

        // ---------------- Opening: icy staircase up a gorge, a rampart walkway, two crevasses
        Mesa("Start", 0f, 0f, 14f, 14f, 0f, G.Shared);
        IceMesa("IceStep1", 0f, 9f, 8f, 4f, 1f, G.Shared);        // each icy step is 1 m higher
        IceMesa("IceStep2", 0f, 13f, 8f, 4f, 2f, G.Shared);
        IceMesa("IceStep3", 0f, 17f, 8f, 4f, 3f, G.Shared);
        IceMesa("IceStep4", 0f, 21f, 8f, 4f, 4f, G.Shared);
        Mesa("StairTop", 0f, 26f, 8f, 6f, 5f, G.Shared);
        Wall("Gorge Wall L", -4.5f, 18f, 1f, 22f, 6.2f);
        Wall("Gorge Wall R", 4.5f, 18f, 1f, 22f, 6.2f);
        Bridge("Rampart", 0f, 29f, 0f, 45f, 5f, 3f, G.Shared);
        Mesa("GateTower", 0f, 50f, 10f, 10f, 5f, G.Shared);
        Mesa("Crevasse1", 0f, 63.5f, 5f, 5f, 5f, G.Shared);       // gap 6
        Mesa("Crevasse2", 0f, 74.5f, 5f, 5f, 5.5f, G.Shared);     // gap 6, up 0.5
        Mesa("Fork1", 0f, 88f, 14f, 14f, 5.5f, G.Shared);         // gap 4

        // ---------------- Fork 1 FAST: narrow pillars (gaps ~8 = 85%) and a thin-ice plate you must jump straight off
        Pillar("Fast1_Pillar1", 0f, 104.1f, 2f, 5.5f, G.Hard);    // gap 8.1
        Pillar("Fast1_Pillar2", 0f, 113.6f, 2f, 5f, G.Hard);      // gap 7.5, down 0.5
        Pillar("Fast1_Pillar3", 0f, 123.4f, 2f, 5f, G.Hard);      // gap 7.8
        ThinIce("Fast1_ThinPlate", 0f, 133.4f, 3f, 3f, 5f, true, G.Hard); // gap 7.5
        Pillar("Fast1_Pillar4", 0f, 143.7f, 2f, 5f, G.Hard);      // gap 7.8
        Pillar("Fast1_Pillar5", 0f, 153.5f, 2f, 5f, G.Hard);      // gap 7.8
        Mesa("Fast1_Step", 0f, 159.5f, 3f, 3f, 5.5f, G.Hard);     // gap 3.5, up 0.5, then gap 4 up 0.5 to Merge1

        // ---------------- Fork 1 MAIN: out to the right, a narrow ice beam, a thin-ice bridge
        Mesa("Main1_A", 14.5f, 88f, 5f, 6f, 5.5f, G.Main);        // gap 5
        IceMesa("Main1_IceBeam", 16f, 104f, 4f, 16f, 5.5f, G.Main); // gap 5 onto a 4 m wide ice beam
        Mesa("Main1_B", 16f, 121f, 5f, 5f, 5.5f, G.Main);         // gap 6.5 (jumping off ice)
        Mesa("Main1_C", 16f, 132f, 4f, 4f, 5.5f, G.Main);         // gap 6.5
        Mesa("Main1_D", 16f, 140f, 4f, 4f, 5.5f, G.Main);         // gap 4
        ThinIce("Main1_ThinBridge", 16f, 144f, 3f, 4f, 5.5f, false, G.Main);
        Mesa("Main1_E", 16f, 149f, 4f, 6f, 5.5f, G.Main);
        Mesa("Main1_F", 16f, 160f, 5f, 5f, 6f, G.Main);           // gap 5.5, up 0.5
        Mesa("Main1_G", 16f, 171.5f, 5f, 6f, 6f, G.Main);         // gap 6, then gap 6.5 west to Merge1

        // ---------------- Fork 1 SAFE: out to the left, bridges, hops, a ramp
        Bridge("Safe1_Bridge1", -7f, 88f, -22f, 88f, 5.5f, 3f, G.Easy);
        Mesa("Safe1_A", -26f, 88f, 8f, 8f, 5.5f, G.Easy);
        Bridge("Safe1_Bridge2", -26f, 92f, -26f, 108f, 5.5f, 3f, G.Easy);
        Mesa("Safe1_B", -26f, 113f, 8f, 10f, 5.5f, G.Easy);
        Mesa("Safe1_C", -26f, 127.5f, 8f, 8f, 5.5f, G.Easy);      // gap 5.5
        Mesa("Safe1_D", -26f, 141f, 8f, 8f, 5.5f, G.Easy);        // gap 5.5
        Ramp("Safe1_Ramp", -26f, 145f, 5.5f, -26f, 157f, 6f, 3f, false, false, G.Easy);
        Mesa("Safe1_E", -26f, 165f, 8f, 16f, 6f, G.Easy);
        Bridge("Safe1_Bridge3", -22f, 170f, -7f, 170f, 6f, 3f, G.Easy);

        // ---------------- Merge 1, then the spiral climb up the spire (ledges stuck to its walls)
        Mesa("Merge1", 0f, 172f, 14f, 14f, 6f, G.Shared);
        Mesa("Spire", 0f, 197f, 16f, 16f, 18f, G.Shared);         // its top is Fork 2
        Bridge("SpireBridge", -4.5f, 179f, -4.5f, 186f, 6f, 3f, G.Shared);
        Ledge("Spire1", -4.5f, 187.5f, 3f, 3f, 7.2f, G.Shared);   // south face, each ledge up 1.2
        Ledge("Spire2", 0f, 187.5f, 3f, 3f, 8.4f, G.Shared);      // gap 1.5
        Ledge("Spire3", 4.5f, 187.5f, 3f, 3f, 9.6f, G.Shared);    // gap 1.5
        Ledge("Spire4", 9.5f, 190.5f, 3f, 3f, 10.8f, G.Shared);   // east face, gap 2
        Ledge("Spire5", 9.5f, 196f, 3f, 3f, 12f, G.Shared);       // gap 2.5
        Ledge("Spire6", 9.5f, 201.5f, 3f, 3f, 13.2f, G.Shared);   // gap 2.5
        Ledge("Spire7", 5f, 206.5f, 3f, 3f, 14.4f, G.Shared);     // north face, gap 2.5
        Ledge("Spire8", 0.5f, 206.5f, 3f, 3f, 15.6f, G.Shared);   // gap 1.5
        Ledge("Spire9", -4f, 206.5f, 3f, 3f, 16.8f, G.Shared);    // gap 1.5, then up 1.2 onto the top

        // ---------------- Fork 2 FAST: leap off the spire down to the pillars, two thin-ice plates, climb back up
        Pillar("Fast2_Pillar1", 0f, 215.6f, 2.2f, 16.5f, G.Hard); // gap 9.5, DOWN 1.5 (the leap of faith)
        Pillar("Fast2_Pillar2", 0f, 225.2f, 2.2f, 16.5f, G.Hard); // gap 7.4
        ThinIce("Fast2_ThinPlate1", 0f, 235f, 3f, 3f, 16.5f, true, G.Hard);  // gap 7.2
        Pillar("Fast2_Pillar3", 0f, 244.9f, 2.2f, 16.5f, G.Hard); // gap 7.3
        ThinIce("Fast2_ThinPlate2", 0f, 254.5f, 3f, 3f, 16.5f, true, G.Hard);// gap 7
        Pillar("Fast2_Pillar4", 0f, 264.2f, 2.2f, 17f, G.Hard);   // gap 7.1, up 0.5
        Pillar("Fast2_Pillar5", 0f, 273.5f, 2.2f, 17.5f, G.Hard); // gap 7.1, up 0.5
        Mesa("Fast2_Step", 0f, 280.6f, 3f, 3f, 18f, G.Hard);      // gap 4.5, up 0.5, then gap 3.4 to the portal

        // ---------------- Fork 2 MAIN: off the north-east corner, an ice beam, a thin-ice bridge
        Mesa("Main2_A", 13f, 209f, 5f, 5f, 18f, G.Main);          // gap 2.9 (diagonal hop off the corner)
        Mesa("Main2_B", 16f, 220f, 5f, 5f, 18f, G.Main);          // gap 6
        IceMesa("Main2_IceBeam", 16f, 234.5f, 4f, 14f, 18f, G.Main); // gap 5
        Mesa("Main2_C", 16f, 249f, 4f, 4f, 18f, G.Main);          // gap 5.5 (jumping off ice)
        Mesa("Main2_D", 16f, 260.7f, 4f, 6f, 18f, G.Main);        // gap 6.7
        ThinIce("Main2_ThinBridge", 16f, 265.7f, 3f, 4f, 18f, false, G.Main);
        Mesa("Main2_E", 16f, 270.7f, 4f, 6f, 18f, G.Main);
        Mesa("Main2_F", 16f, 285.4f, 6f, 10f, 18f, G.Main);       // gap 6.7, then gap 6 west to the portal

        // ---------------- Fork 2 SAFE: out to the left along rampart bridges, a walled ice patch
        Bridge("Safe2_Bridge1", -8f, 197f, -22f, 197f, 18f, 3f, G.Easy);
        Mesa("Safe2_A", -26f, 197f, 8f, 8f, 18f, G.Easy);
        Bridge("Safe2_Bridge2", -26f, 201f, -26f, 216f, 18f, 3f, G.Easy);
        Mesa("Safe2_B", -26f, 221f, 8f, 10f, 18f, G.Easy);
        Mesa("Safe2_C", -26f, 235.5f, 8f, 8f, 18f, G.Easy);       // gap 5.5
        Mesa("Safe2_D", -26f, 249f, 8f, 8f, 18f, G.Easy);         // gap 5.5
        Bridge("Safe2_Bridge3", -26f, 253f, -26f, 268f, 18f, 3f, G.Easy);
        IceMesa("Safe2_Ice", -26f, 274f, 8f, 12f, 18f, G.Easy);
        Wall("Safe2_Ice Wall L", -29.5f, 274f, 1f, 12f, 19.4f);
        Wall("Safe2_Ice Wall R", -22.5f, 274f, 1f, 12f, 19.4f);
        Mesa("Safe2_E", -26f, 289.5f, 8f, 8f, 18f, G.Easy);       // gap 5.5
        Bridge("Safe2_Bridge4", -22f, 290f, -7f, 290f, 18f, 3f, G.Easy);

        Mesa("PortalIsland", 0f, 292.5f, 14f, 14f, 18f, G.Shared);

        // ---------------- Gameplay
        PlayerStart(0f, -4f, 0f);
        Shrine(SprintShrinePrefab, -4f, -2f, 0f, 90f);
        CheckpointAt(0f, 88f, 5.5f, 14f, 14f);     // Fork 1
        CheckpointAt(0f, 172f, 6f, 14f, 14f);      // Merge 1
        CheckpointAt(0f, 197f, 18f, 16f, 16f);     // Fork 2 (top of the spire)
        PortalGate(0f, 296f, 18f, 0f, "Forest_1");
        DoubleJumpSpot(4f, 295f, 18f);

        Sign("FAST\nROUTE", -2.5f, 93.5f, 5.5f, 0f, FastColor);
        Sign("MAIN ROUTE\n-->", 5f, 92.5f, 5.5f, 0f, MainColor);
        Sign("<--\nSAFE ROUTE", -5f, 91.5f, 5.5f, 0f, SafeColor);
        Sign("FAST\nROUTE", 2.5f, 203f, 18f, 0f, FastColor);           // kept clear of where the spiral climb arrives
        Sign("MAIN ROUTE\n-->", 6.5f, 199f, 18f, 0f, MainColor);       // kept clear of the run to the north-east corner
        Sign("<--\nSAFE ROUTE", -6f, 200.5f, 18f, 0f, SafeColor);

        // ---------------- Decoration
        Tree("tree-pine-snow", -5.5f, -5.5f, 0f, 3f, 180f);
        Tree("tree-pine-snow", 5.5f, -5.5f, 0f, 2.9f, 90f);
        Prop("stones", 5.8f, 5.8f, 0f, 1.6f, 90f);
        Tree("tree-pine-snow", -3.5f, 47f, 5f, 2.7f, 0f);
        Tree("tree-pine-snow", 3.5f, 53f, 5f, 2.6f, 90f);
        Tree("tree-pine-snow", -5.5f, 82.5f, 5.5f, 2.7f, 180f);
        Tree("tree-snow", 5.5f, 82.5f, 5.5f, 2.9f, 0f);
        Tree("tree-pine-snow", -28.5f, 170f, 6f, 2.6f, 90f);
        Tree("tree-pine-snow", 5.5f, 177.5f, 6f, 2.8f, 0f);
        Prop("rocks", 4.5f, 167f, 6f, 1.6f, 270f);
        Tree("tree-pine-snow", -6f, 191f, 18f, 3.2f, 0f);
        Tree("tree-pine-snow", 6f, 191f, 18f, 3f, 90f);
        Prop("rocks", -29f, 221f, 18f, 1.4f, 90f);
        Tree("tree-snow", -5.5f, 298f, 18f, 3.2f, 270f);
        Tree("tree-pine-snow", 5.5f, 298.5f, 18f, 2.9f, 180f);

        return EndScene("Ice_3");
    }
}
#endif
