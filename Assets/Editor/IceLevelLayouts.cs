#if UNITY_EDITOR
using UnityEngine;

// Layouts for the three Icy Kingdom levels. Distances are in metres, edge to edge.
// Every jump was checked against PlayerMovement (jumpForce 8, gravity -20, walk 7, sprint 12).
// Sprint is required: every gap is wider than a walking jump (~5.2 m flat).
//   easy routes ~60% of a full sprint jump, main route ~70%, hard routes ~90% (keep sprinting, no slowing down)
// Each level: Sprint shrine at the start, 3 checkpoints, two forks with an easy and a hard way round.
public static partial class IceLevelBuilder
{
    // Ice_1 - Frozen Steps: learn Sprint and ice, two forks (easy / main / hard)
    static string BuildIce1()
    {
        BeginScene("Level_Ice_1_FrozenSteps", "AllSkyFree/Overcast Low/AllSky_Overcast4_Low.mat", new Color(0.8f, 0.86f, 0.92f));

        // Main route
        Island("Start", 0f, 0f, 14f, 14f, 0f, 4f, G.Main);
        Island("Step1", 0f, 15.28f, 5f, 5f, 0.5f, 3f, G.Main);
        Island("Step2", 2f, 26.63f, 5f, 5f, 0.5f, 3f, G.Main);
        Island("Step3", 0f, 37.91f, 6f, 6f, 1f, 3f, G.Main);
        Island("SprintPad", 0f, 51.26f, 8f, 8f, 1f, 3f, G.Main);
        Ice("FirstIce", 0f, 62.26f, 7f, 14f, 1f, 2.5f, G.Main);
        Island("IceExit", 0f, 72.76f, 10f, 7f, 1f, 3f, G.Main);
        Island("Ridge1", 13.28f, 72.76f, 5f, 5f, 1.5f, 3f, G.Main);
        Island("Ridge2", 24.06f, 71.26f, 5f, 5f, 2f, 3f, G.Main);
        Island("Fork1", 37.91f, 72.76f, 10f, 12f, 2f, 3f, G.Main);
        Island("M1a", 51.26f, 72.76f, 4f, 4f, 2f, 3f, G.Main);
        Island("M1b", 61.04f, 74.26f, 4f, 4f, 2.5f, 3f, G.Main);
        Ice("M1Ice", 76.37f, 72.76f, 13f, 6f, 2f, 2.5f, G.Main);
        Island("M1IceExit", 85.37f, 72.76f, 5f, 6f, 2f, 3f, G.Main);
        Island("M1c", 95.65f, 72.76f, 4f, 4f, 2.5f, 3f, G.Main);
        Island("M1d", 106f, 74.76f, 4f, 4f, 2.5f, 3f, G.Main);
        Island("Merge1", 120.35f, 72.76f, 12f, 12f, 2.5f, 3f, G.Main);
        Ice("Glide", 120.35f, 89.76f, 6f, 22f, 2.5f, 2.5f, G.Main);
        Island("GlideEnd", 120.35f, 103.76f, 9f, 6f, 2.5f, 3f, G.Main);
        Ledge("Climb1", 118.35f, 113.32f, 5f, 3f, 3.5f, G.Main);
        Ledge("Climb2", 121.35f, 121.38f, 5f, 3f, 4.5f, G.Main);
        Ledge("Climb3", 118.35f, 129.44f, 5f, 3f, 5.5f, G.Main);
        Cliff("HighRidge", 120.35f, 140.5f, 12f, 9f, 6.5f, 14f, G.Main);
        Island("S2a", 120.35f, 154.26f, 4f, 4f, 5.5f, 3f, G.Main);
        Ice("S2Ice", 120.35f, 168.61f, 5f, 12f, 5.5f, 2.5f, G.Main);
        Island("S2b", 120.35f, 182.16f, 4f, 4f, 5.5f, 3f, G.Main);
        Island("S2c", 122.35f, 191.94f, 4f, 4f, 6f, 3f, G.Main);
        Island("PortalIsland", 120.35f, 206.29f, 12f, 12f, 6f, 3f, G.Main);

        // Easy route (longer, walking-size jumps)
        Island("E1Turn", 44.91f, 96.76f, 7f, 7f, 2.5f, 3f, G.Easy);
        Island("E1_1_1", 41.77f, 86.01f, 3.6f, 3.6f, 2.25f, 3f, G.Easy);
        Island("E1Bend", 98.35f, 98.76f, 7f, 7f, 2.5f, 3f, G.Easy);
        Island("E1_2_1", 56.35f, 97.19f, 4.5f, 4.5f, 2.5f, 3f, G.Easy);
        Island("E1_2_2", 66.54f, 97.57f, 4.5f, 4.5f, 2.5f, 3f, G.Easy);
        Island("E1_2_3", 76.72f, 97.95f, 4.5f, 4.5f, 2.5f, 3f, G.Easy);
        Island("E1_2_4", 86.91f, 98.33f, 4.5f, 4.5f, 2.5f, 3f, G.Easy);
        Island("E1_3_1", 108.23f, 87.09f, 6.75f, 6.75f, 2.5f, 3f, G.Easy);
        Island("E2Turn", 94.35f, 145.5f, 7f, 7f, 6f, 3f, G.Easy);
        Island("E2_1_1", 106.1f, 143.24f, 4.95f, 4.95f, 6.25f, 3f, G.Easy);
        Island("E2Top", 96.35f, 206.29f, 7f, 7f, 6f, 3f, G.Easy);
        Island("E2_2_1", 94.76f, 157.87f, 6.3f, 6.3f, 6f, 3f, G.Easy);
        Island("E2_2_2", 95.15f, 169.89f, 6.3f, 6.3f, 6f, 3f, G.Easy);
        Island("E2_2_3", 95.55f, 181.9f, 6.3f, 6.3f, 6f, 3f, G.Easy);
        Island("E2_2_4", 95.94f, 193.92f, 6.3f, 6.3f, 6f, 3f, G.Easy);
        Island("E2_3_1", 107.1f, 206.29f, 3.15f, 3.15f, 6f, 3f, G.Easy);

        // Hard route (sprint jumps near the limit)
        Pillar("H1Low", 45.91f, 46.76f, 2f, 2f, 10f, G.Hard);
        Pillar("H1_1_1", 42.69f, 57.23f, 2.52f, 2f, 10f, G.Hard);
        ThinIce("H1Mid", 85.13f, 51.76f, 3f, 3f, 2.5f, G.Hard);
        Pillar("H1_2_1", 55.73f, 48.01f, 1.44f, 2.12f, 10f, G.Hard);
        Pillar("H1_2_2", 65.27f, 49.23f, 1.44f, 2.25f, 10f, G.Hard);
        Pillar("H1_2_3", 74.81f, 50.44f, 1.44f, 2.38f, 10f, G.Hard);
        Pillar("H1_3_1", 95.32f, 57.84f, 2.34f, 2.5f, 10f, G.Hard);
        Pillar("H1_3_2", 105.14f, 63.69f, 2.34f, 2.5f, 10f, G.Hard);
        ThinIce("H2Low", 146.35f, 148.5f, 3f, 3f, 6f, G.Hard);
        Pillar("H2_1_1", 135.62f, 145.2f, 1.98f, 6.25f, 10f, G.Hard);
        ThinIce("H2Far", 146.35f, 199.29f, 3f, 3f, 6f, G.Hard);
        Pillar("H2_2_1", 146.35f, 159.07f, 1.62f, 6f, 10f, G.Hard);
        Pillar("H2_2_2", 146.35f, 168.95f, 1.62f, 6f, 10f, G.Hard);
        Pillar("H2_2_3", 146.35f, 178.84f, 1.62f, 6f, 10f, G.Hard);
        Pillar("H2_2_4", 146.35f, 188.72f, 1.62f, 6f, 10f, G.Hard);
        Pillar("H2_3_1", 135.6f, 202.18f, 1.98f, 6f, 10f, G.Hard);

        // Snowbanks (walls)
        Wall("FirstIce_leftWall", -4f, 62.26f, 1f, 14f, 3f, 4f);
        Wall("FirstIce_rightWall", 4f, 62.26f, 1f, 14f, 3f, 4f);
        Wall("M1Ice_leftWall", 76.37f, 76.26f, 13f, 1f, 4f, 4f);
        Wall("M1Ice_rightWall", 76.37f, 69.26f, 13f, 1f, 4f, 4f);
        Wall("Glide_leftWall", 116.85f, 89.76f, 1f, 22f, 4.5f, 4f);
        Wall("Glide_rightWall", 123.85f, 89.76f, 1f, 22f, 4.5f, 4f);

        // Gameplay
        PlayerStart(0f, -4f, 0.0f);
        Shrine(SprintShrinePrefab, -4f, 2f, 0.0f, 180f);
        CheckpointAt(37.910000000000004f, 72.76f, 2.0f);
        CheckpointAt(120.35f, 72.76f, 2.5f);
        CheckpointAt(120.35f, 140.5f, 6.5f);
        PortalGate(120.35f, 209.29f, 6.0f, 0f, "Ice_2");

        // Decoration
        Tree("tree-snow", -5.40f, 5.40f, 0.0f, 2.99f, 0f);
        Tree("tree-pine-snow", 5.40f, -5.40f, 0.0f, 2.97f, 270f);
        Prop("rocks", 3.50f, 28.13f, 0.5f, 1.4f, 90f);
        Prop("stones", 25.56f, 72.76f, 2.0f, 1.4f, 180f);
        Tree("tree-snow", 34.51f, 77.16f, 2.0f, 2.97f, 180f);
        Tree("tree-pine-snow", 41.31f, 68.36f, 2.0f, 2.89f, 270f);
        Tree("tree-pine-snow", 115.95f, 77.16f, 2.5f, 2.90f, 0f);
        Tree("tree-pine-snow", 124.75f, 68.36f, 2.5f, 2.71f, 180f);
        Prop("rocks", 125.15f, 77.56f, 2.5f, 1.6f, 180f);
        Prop("stones", 75.47f, 96.70f, 2.5f, 1.4f, 90f);
        Prop("rocks", 88.16f, 99.58f, 2.5f, 1.4f, 0f);
        Prop("rocks", 110.61f, 84.72f, 2.5f, 1.4f, 0f);
        Tree("tree-pine-snow", 115.95f, 143.40f, 6.5f, 3.36f, 270f);
        Tree("tree-snow", 124.75f, 137.60f, 6.5f, 2.96f, 180f);
        Prop("rocks", 125.15f, 143.80f, 6.5f, 1.6f, 0f);
        Tree("tree-snow", 115.95f, 201.89f, 6.0f, 2.73f, 90f);
        Tree("tree-pine-snow", 124.75f, 210.69f, 6.0f, 2.98f, 180f);
        Prop("rocks", 125.15f, 201.49f, 6.0f, 1.6f, 0f);
        Prop("rocks", 107.57f, 141.77f, 6.25f, 1.4f, 180f);

        FrozenLake(-47f, 187.85f, -47f, 252.29f, -12f);

        return EndScene("Ice_1");
    }

    // Ice_2 - Glacier Run: ice chute corner, narrow ice lanes, thin ice
    static string BuildIce2()
    {
        BeginScene("Level_Ice_2_GlacierRun", "AllSkyFree/Cold Sunset/Cold Sunset.mat", new Color(0.82f, 0.8f, 0.86f));

        // Main route
        Island("Start", 0f, 0f, 14f, 14f, 0f, 4f, G.Main);
        Ice("ChuteIn", 0f, 15f, 6f, 16f, 0f, 2.5f, G.Main);
        Ice("ChuteCorner", 0f, 26f, 6f, 6f, 0f, 2.5f, G.Main);
        Ice("ChuteOut", 10f, 26f, 14f, 6f, 0f, 2.5f, G.Main);
        Island("Bank", 20f, 26f, 6f, 9f, 0f, 3f, G.Main);
        Island("G1", 30.78f, 26f, 4f, 4f, 0.5f, 3f, G.Main);
        Island("G2", 40.56f, 28f, 4f, 4f, 1f, 3f, G.Main);
        Island("G3", 51.41f, 26f, 5f, 5f, 1f, 3f, G.Main);
        Island("Fork1", 66.26f, 26f, 12f, 12f, 1f, 3f, G.Main);
        Ice("Lane1", 85.09f, 26f, 12f, 4f, 0.5f, 2.5f, G.Main);
        Island("Lane1Exit", 93.09f, 26f, 4f, 6f, 0.5f, 3f, G.Main);
        Island("G4", 102.87f, 26f, 4f, 4f, 1f, 3f, G.Main);
        ThinIce("Thin1", 112.72f, 27.5f, 3f, 3f, 1f, G.Main);
        Island("G5", 122.57f, 26f, 4f, 4f, 1f, 3f, G.Main);
        Island("G5b", 132.35f, 26f, 4f, 4f, 1.5f, 3f, G.Main);
        Island("Merge1", 146.7f, 26f, 12f, 12f, 1.5f, 3f, G.Main);
        Ledge("Climb1", 143.7f, 38.56f, 5f, 3f, 2.5f, G.Main);
        Ledge("Climb2", 146.7f, 46.62f, 5f, 3f, 3.5f, G.Main);
        Ledge("Climb3", 143.7f, 54.68f, 5f, 3f, 4.5f, G.Main);
        Ledge("Climb4", 146.7f, 62.74f, 5f, 3f, 5.5f, G.Main);
        Cliff("Plateau", 146.7f, 74.52f, 12f, 9f, 6f, 14f, G.Main);
        Ice("LongIce", 146.7f, 91.02f, 5f, 24f, 6f, 2.5f, G.Main);
        Island("IceEnd", 146.7f, 106.02f, 8f, 6f, 6f, 3f, G.Main);
        Island("G6", 148.7f, 117.37f, 4f, 4f, 6f, 3f, G.Main);
        Island("Fork2", 148.7f, 131.72f, 12f, 12f, 6f, 3f, G.Main);
        Island("G7", 148.7f, 146.98f, 4f, 4f, 5f, 3f, G.Main);
        ThinIce("Thin2", 150.7f, 156.83f, 3f, 3f, 5f, G.Main);
        Island("G8", 148.7f, 166.11f, 4f, 4f, 5.5f, 3f, G.Main);
        Ice("IceLeap", 148.7f, 178.96f, 5f, 9f, 5.5f, 2.5f, G.Main);
        Island("G9", 148.7f, 191.01f, 4f, 4f, 5.5f, 3f, G.Main);
        Island("G10", 150.7f, 200.79f, 4f, 4f, 6f, 3f, G.Main);
        Island("PortalIsland", 148.7f, 215.14f, 12f, 12f, 6f, 3f, G.Main);

        // Easy route (longer, walking-size jumps)
        Island("E1Turn", 69.26f, 50f, 7f, 7f, 1.5f, 3f, G.Easy);
        Island("E1_1_1", 67.92f, 39.25f, 3.6f, 3.6f, 1.25f, 3f, G.Easy);
        Ice("E1Ice", 106.48f, 61f, 8f, 8f, 1.5f, 2.5f, G.Easy);
        Island("E1_2_1", 81.62f, 53.65f, 6.3f, 6.3f, 1.5f, 3f, G.Easy);
        Island("E1_2_2", 93.62f, 57.2f, 6.3f, 6.3f, 1.5f, 3f, G.Easy);
        Island("E1Bend", 122.7f, 40f, 7f, 7f, 1.5f, 3f, G.Easy);
        Island("E1_3_1", 114.8f, 50.23f, 3.6f, 3.6f, 1.5f, 3f, G.Easy);
        Island("E1_4_1", 133.39f, 33.76f, 3.15f, 3.15f, 1.5f, 3f, G.Easy);
        Island("E2Turn", 122.7f, 137.72f, 7f, 7f, 5.5f, 3f, G.Easy);
        Island("E2_1_1", 134.45f, 135.01f, 4.95f, 4.95f, 5.75f, 3f, G.Easy);
        Island("E2Top", 124.7f, 215.14f, 7f, 7f, 6f, 3f, G.Easy);
        Island("E2_2_1", 122.98f, 148.67f, 3.6f, 3.6f, 5.56f, 3f, G.Easy);
        Island("E2_2_2", 123.22f, 157.92f, 3.6f, 3.6f, 5.62f, 3f, G.Easy);
        Island("E2_2_3", 123.46f, 167.18f, 3.6f, 3.6f, 5.69f, 3f, G.Easy);
        Island("E2_2_4", 123.7f, 176.43f, 3.6f, 3.6f, 5.75f, 3f, G.Easy);
        Island("E2_2_5", 123.94f, 185.68f, 3.6f, 3.6f, 5.81f, 3f, G.Easy);
        Island("E2_2_6", 124.18f, 194.93f, 3.6f, 3.6f, 5.88f, 3f, G.Easy);
        Island("E2_2_7", 124.42f, 204.19f, 3.6f, 3.6f, 5.94f, 3f, G.Easy);
        Island("E2_3_1", 135.45f, 215.14f, 3.15f, 3.15f, 6f, 3f, G.Easy);

        // Hard route (sprint jumps near the limit)
        ThinIce("H1Low", 73.26f, 0f, 3f, 3f, 1f, G.Hard);
        Pillar("H1_1_1", 70.37f, 10.74f, 1.92f, 1f, 10f, G.Hard);
        ThinIce("H1Mid", 112.48f, 2f, 3f, 3f, 1.5f, G.Hard);
        Pillar("H1_2_1", 83.49f, 0.52f, 1.28f, 1.12f, 10f, G.Hard);
        Pillar("H1_2_2", 92.87f, 1f, 1.28f, 1.25f, 10f, G.Hard);
        Pillar("H1_2_3", 102.24f, 1.48f, 1.28f, 1.38f, 10f, G.Hard);
        Pillar("H1_3_1", 122.33f, 8.91f, 2.4f, 1.5f, 10f, G.Hard);
        Pillar("H1_3_2", 131.85f, 15.58f, 2.4f, 1.5f, 10f, G.Hard);
        ThinIce("H2Low", 174.7f, 139.72f, 3f, 3f, 5.5f, G.Hard);
        ThinIce("H2_1_1", 163.97f, 136.42f, 2f, 2f, 5.75f, G.Hard);
        ThinIce("H2Far", 174.7f, 209.14f, 3f, 3f, 6f, G.Hard);
        ThinIce("H2_2_1", 174.7f, 151.12f, 3.5f, 3.5f, 5.58f, G.Hard);
        ThinIce("H2_2_2", 174.7f, 162.78f, 3.5f, 3.5f, 5.67f, G.Hard);
        ThinIce("H2_2_3", 174.7f, 174.43f, 3.5f, 3.5f, 5.75f, G.Hard);
        ThinIce("H2_2_4", 174.7f, 186.08f, 3.5f, 3.5f, 5.83f, G.Hard);
        ThinIce("H2_2_5", 174.7f, 197.74f, 3.5f, 3.5f, 5.92f, G.Hard);
        ThinIce("H2_3_1", 163.95f, 211.62f, 2f, 2f, 6f, G.Hard);

        // Snowbanks (walls)
        Wall("ChuteIn_leftWall", -3.5f, 15f, 1f, 16f, 2f, 4f);
        Wall("ChuteIn_rightWall", 3.5f, 15f, 1f, 16f, 2f, 4f);
        Wall("ChuteCorner_leftWall", -3.5f, 26f, 1f, 6f, 2f, 4f);
        Wall("ChuteCorner_EndWall", 0f, 29.5f, 8f, 1f, 2f, 4f);
        Wall("ChuteOut_leftWall", 10f, 29.5f, 14f, 1f, 2f, 4f);
        Wall("ChuteOut_rightWall", 10f, 22.5f, 14f, 1f, 2f, 4f);
        Wall("LongIce_leftWall", 143.7f, 91.02f, 1f, 24f, 8f, 4f);

        // Gameplay
        PlayerStart(0f, -4f, 0.0f);
        Shrine(SprintShrinePrefab, -4f, -2f, 0.0f, 90f);
        CheckpointAt(66.26f, 26.0f, 1.0f);
        CheckpointAt(146.7f, 26.0f, 1.5f);
        CheckpointAt(148.7f, 131.72f, 6.0f);
        PortalGate(148.7f, 218.14f, 6.0f, 0f, "Ice_3");

        // Decoration
        Tree("tree-pine-snow", -5.40f, -5.40f, 0.0f, 3.29f, 270f);
        Tree("tree-snow", 5.40f, 5.40f, 0.0f, 3.01f, 90f);
        Prop("stones", 5.80f, -5.80f, 0.0f, 1.6f, 90f);
        Prop("rocks", 22.00f, 22.50f, 0.0f, 1.4f, 0f);
        Tree("tree-snow", 61.86f, 21.60f, 1.0f, 3.12f, 90f);
        Tree("tree-pine-snow", 70.66f, 30.40f, 1.0f, 2.61f, 0f);
        Prop("rocks", 71.06f, 21.20f, 1.0f, 1.6f, 90f);
        Tree("tree-snow", 142.30f, 30.40f, 1.5f, 2.86f, 90f);
        Tree("tree-pine-snow", 151.10f, 21.60f, 1.5f, 2.79f, 180f);
        Prop("rocks", 151.50f, 30.80f, 1.5f, 1.6f, 270f);
        Tree("tree-snow", 142.30f, 71.62f, 6.0f, 2.85f, 90f);
        Tree("tree-pine-snow", 151.10f, 77.42f, 6.0f, 2.83f, 0f);
        Prop("rocks", 151.50f, 71.22f, 6.0f, 1.6f, 270f);
        Prop("rocks", 149.70f, 108.02f, 6.0f, 1.4f, 0f);
        Tree("tree-pine-snow", 144.30f, 136.12f, 6.0f, 2.77f, 0f);
        Tree("tree-snow", 153.10f, 127.32f, 6.0f, 2.90f, 270f);
        Prop("rocks", 153.50f, 136.52f, 6.0f, 1.6f, 180f);
        Tree("tree-snow", 144.30f, 210.74f, 6.0f, 2.87f, 270f);
        Tree("tree-pine-snow", 153.10f, 219.54f, 6.0f, 2.71f, 0f);
        Prop("stones", 153.50f, 210.34f, 6.0f, 1.6f, 270f);
        Prop("rocks", 120.20f, 140.22f, 5.5f, 1.4f, 90f);

        FrozenLake(-47f, 216.45f, -47f, 261.14f, -12f);

        return EndScene("Ice_2");
    }

    // Ice_3 - Ice Palace: icy staircase, ice bridge, spiral climb up the spire
    static string BuildIce3()
    {
        BeginScene("Level_Ice_3_IcePalace", "AllSkyFree/Epic_BlueSunset/Epic_BlueSunset.mat", new Color(0.72f, 0.78f, 0.9f));

        // Main route
        Island("Start", 0f, 0f, 14f, 14f, 0f, 4f, G.Main);
        Island("G1", 0f, 15.28f, 5f, 5f, 0.5f, 3f, G.Main);
        Island("G2", 2f, 26.06f, 5f, 5f, 1f, 3f, G.Main);
        Island("StairBase", 0f, 37.91f, 8f, 6f, 1f, 3f, G.Main);
        Ice("IceStair1", 0f, 42.91f, 6f, 4f, 1.8f, 2f, G.Main);
        Ice("IceStair2", 0f, 46.91f, 6f, 4f, 2.6f, 2.8f, G.Main);
        Ice("IceStair3", 0f, 50.91f, 6f, 4f, 3.4f, 3.6f, G.Main);
        Ice("IceStair4", 0f, 54.91f, 6f, 4f, 4.2f, 4.4f, G.Main);
        Ice("IceStair5", 0f, 58.91f, 6f, 4f, 5f, 5.2f, G.Main);
        Island("StairTop", 0f, 63.91f, 8f, 6f, 5f, 3f, G.Main);
        Island("Fork1", 0f, 79.26f, 12f, 12f, 5f, 3f, G.Main);
        Ice("IceBridge", 0f, 101.09f, 4f, 18f, 4.5f, 2.5f, G.Main);
        Island("BridgeEnd", 0f, 112.59f, 6f, 5f, 4.5f, 3f, G.Main);
        Island("G3", 2f, 122.87f, 4f, 4f, 5f, 3f, G.Main);
        ThinIce("Thin1", 0f, 132.72f, 3f, 3f, 5f, G.Main);
        Island("G4", 0f, 142.57f, 4f, 4f, 5f, 3f, G.Main);
        Island("Merge1", 0f, 157.92f, 14f, 14f, 5f, 3f, G.Main);
        Cliff("Spire", 0f, 182.02f, 18f, 18f, 14f, 34f, G.Main);
        Ledge("SpireLedge1", -4.05f, 171.52f, 3f, 3f, 6f, G.Main);
        Ledge("SpireLedge2", 4.05f, 171.52f, 3f, 3f, 7f, G.Main);
        Ledge("SpireLedge3", 10.5f, 177.97f, 3f, 3f, 8f, G.Main);
        Ledge("SpireLedge4", 10.5f, 186.07f, 3f, 3f, 9f, G.Main);
        Ledge("SpireLedge5", 4.05f, 192.52f, 3f, 3f, 10f, G.Main);
        Ledge("SpireLedge6", -4.05f, 192.52f, 3f, 3f, 11f, G.Main);
        Ledge("SpireLedge7", -10.5f, 186.07f, 3f, 3f, 12f, G.Main);
        Ledge("SpireLedge8", -10.5f, 177.97f, 3f, 3f, 13f, G.Main);
        Ice("SkyIce", 0f, 207.02f, 5f, 16f, 12f, 2.5f, G.Main);
        Island("G5", 0f, 222.57f, 4f, 4f, 12f, 3f, G.Main);
        ThinIce("Thin2", 2f, 232.42f, 3f, 3f, 12f, G.Main);
        Island("G6", 0f, 241.7f, 4f, 4f, 12.5f, 3f, G.Main);
        Island("G7", 0f, 252.53f, 4f, 4f, 12f, 3f, G.Main);
        Island("G8", 2f, 262.81f, 5f, 5f, 12.5f, 3f, G.Main);
        Island("PortalIsland", 0f, 278.66f, 14f, 14f, 12.5f, 3f, G.Main);

        // Easy route (longer, walking-size jumps)
        Island("E1Turn", -25f, 86.26f, 7f, 7f, 5f, 3f, G.Easy);
        Island("E1_1_1", -13.75f, 83.11f, 4.05f, 4.05f, 5f, 3f, G.Easy);
        Island("E1Top", -26f, 151.92f, 7f, 7f, 5f, 3f, G.Easy);
        Island("E1_2_1", -25.16f, 97.01f, 3.15f, 3.15f, 5f, 3f, G.Easy);
        Island("E1_2_2", -25.3f, 105.84f, 3.15f, 3.15f, 5f, 3f, G.Easy);
        Island("E1_2_3", -25.43f, 114.67f, 3.15f, 3.15f, 5f, 3f, G.Easy);
        Island("E1_2_4", -25.57f, 123.5f, 3.15f, 3.15f, 5f, 3f, G.Easy);
        Island("E1_2_5", -25.7f, 132.33f, 3.15f, 3.15f, 5f, 3f, G.Easy);
        Island("E1_2_6", -25.84f, 141.16f, 3.15f, 3.15f, 5f, 3f, G.Easy);
        Island("E1_3_1", -14.75f, 154.52f, 4.05f, 4.05f, 5f, 3f, G.Easy);
        Island("E2Turn", -26f, 206.02f, 7f, 7f, 13f, 3f, G.Easy);
        Island("E2_1_1", -15.85f, 196.65f, 4.05f, 4.05f, 13.5f, 3f, G.Easy);
        Island("E2Top", -26f, 276.66f, 7f, 7f, 12.5f, 3f, G.Easy);
        Island("E2_2_1", -26f, 218.18f, 5.85f, 5.85f, 12.92f, 3f, G.Easy);
        Island("E2_2_2", -26f, 229.76f, 5.85f, 5.85f, 12.83f, 3f, G.Easy);
        Island("E2_2_3", -26f, 241.34f, 5.85f, 5.85f, 12.75f, 3f, G.Easy);
        Island("E2_2_4", -26f, 252.92f, 5.85f, 5.85f, 12.67f, 3f, G.Easy);
        Island("E2_2_5", -26f, 264.5f, 5.85f, 5.85f, 12.58f, 3f, G.Easy);
        Island("E2_3_1", -14.75f, 277.53f, 4.05f, 4.05f, 12.5f, 3f, G.Easy);

        // Hard route (sprint jumps near the limit)
        Pillar("H1Low", 24f, 87.26f, 2f, 5.5f, 10f, G.Hard);
        Pillar("H1_1_1", 14.57f, 84.12f, 1.28f, 5.25f, 10f, G.Hard);
        Pillar("H1Far", 26f, 150.92f, 2f, 5.5f, 10f, G.Hard);
        Pillar("H1_2_1", 24.33f, 97.74f, 2.4f, 5.5f, 10f, G.Hard);
        Pillar("H1_2_2", 24.66f, 108.41f, 2.4f, 5.5f, 10f, G.Hard);
        Pillar("H1_2_3", 25f, 119.09f, 2.4f, 5.5f, 10f, G.Hard);
        Pillar("H1_2_4", 25.34f, 129.77f, 2.4f, 5.5f, 10f, G.Hard);
        Pillar("H1_2_5", 25.67f, 140.44f, 2.4f, 5.5f, 10f, G.Hard);
        Pillar("H1_3_1", 16.03f, 153.6f, 1.44f, 5.25f, 10f, G.Hard);
        Pillar("H2Low", 26f, 202.02f, 2f, 12.5f, 14f, G.Hard);
        Pillar("H2_1_1", 17.37f, 195.38f, 1.76f, 13.25f, 10f, G.Hard);
        ThinIce("H2Far", 27f, 272.66f, 3f, 3f, 12.5f, G.Hard);
        Pillar("H2_2_1", 26.14f, 212.13f, 1.76f, 12.5f, 10f, G.Hard);
        Pillar("H2_2_2", 26.28f, 222.11f, 1.76f, 12.5f, 10f, G.Hard);
        Pillar("H2_2_3", 26.43f, 232.1f, 1.76f, 12.5f, 10f, G.Hard);
        Pillar("H2_2_4", 26.57f, 242.08f, 1.76f, 12.5f, 10f, G.Hard);
        Pillar("H2_2_5", 26.71f, 252.07f, 1.76f, 12.5f, 10f, G.Hard);
        Pillar("H2_2_6", 26.85f, 262.05f, 1.76f, 12.5f, 10f, G.Hard);
        Pillar("H2_3_1", 16.25f, 275.05f, 1.92f, 12.5f, 10f, G.Hard);

        // Snowbanks (walls)
        Wall("StairTop_leftWall", -4.5f, 63.91f, 1f, 6f, 7f, 4f);
        Wall("StairTop_rightWall", 4.5f, 63.91f, 1f, 6f, 7f, 4f);

        // Gameplay
        PlayerStart(0f, -4f, 0.0f);
        Shrine(SprintShrinePrefab, -4f, -2f, 0.0f, 90f);
        CheckpointAt(0.0f, 79.26f, 5.0f);
        CheckpointAt(0.0f, 157.92f, 5.0f);
        CheckpointAt(0.0f, 182.01999999999998f, 14.0f);
        PortalGate(0.0f, 281.66f, 12.5f, 0f, "Forest_1");

        // Decoration
        Tree("tree-pine-snow", -5.40f, -5.40f, 0.0f, 3.02f, 180f);
        Tree("tree-pine-snow", 5.40f, 5.40f, 0.0f, 2.91f, 180f);
        Prop("stones", 5.80f, -5.80f, 0.0f, 1.6f, 90f);
        Prop("rocks", 3.00f, 39.91f, 1.0f, 1.4f, 180f);
        Tree("tree-pine-snow", -4.40f, 74.86f, 5.0f, 2.66f, 180f);
        Tree("tree-pine-snow", 4.40f, 83.66f, 5.0f, 2.92f, 0f);
        Prop("rocks", 4.80f, 74.46f, 5.0f, 1.6f, 90f);
        Prop("rocks", 2.00f, 114.09f, 4.5f, 1.4f, 270f);
        Tree("tree-pine-snow", -5.40f, 163.32f, 5.0f, 2.85f, 90f);
        Tree("tree-pine-snow", 5.40f, 152.52f, 5.0f, 3.31f, 90f);
        Prop("rocks", 5.80f, 163.72f, 5.0f, 1.6f, 270f);
        Tree("tree-pine-snow", -7.40f, 174.62f, 14.0f, 2.91f, 0f);
        Tree("tree-pine-snow", 7.40f, 189.42f, 14.0f, 3.18f, 90f);
        Tree("tree-snow", -5.40f, 273.26f, 12.5f, 3.29f, 270f);
        Tree("tree-pine-snow", 5.40f, 284.06f, 12.5f, 2.85f, 180f);
        Prop("stones", 5.80f, 272.86f, 12.5f, 1.6f, 180f);
        Prop("rocks", -24.07f, 227.83f, 12.83f, 1.4f, 90f);
        Prop("rocks", -27.93f, 250.99f, 12.67f, 1.4f, 90f);
        Prop("stones", -24.07f, 262.57f, 12.58f, 1.4f, 180f);

        FrozenLake(-69.5f, 68.5f, -47f, 325.66f, -12f);

        return EndScene("Ice_3");
    }
}
#endif
