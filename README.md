# Hardcore Parkour

A first-person 3D parkour time-trial game made in Unity. Run, jump, sprint, double jump and dash through three
worlds (Ice, Forest and Cliffs) and beat your best time on every level.

Every level has more than one way through:

- **Easy** (signed): longer, with safer jumps.
- **Hard** (signed): shorter, with harder jumps.
- **Secret** (unsigned): the fastest and hardest route. Look for small clues near the start, such as a warm light,
  a patch of mushrooms or a pile of stones.

## Team

- Dylan Meyer
- Reese Sprenger
- Fletcher Johnson

## Controls

| Action | Key |
| --- | --- |
| Move | W A S D or the arrow keys |
| Look | Mouse |
| Jump | Space |
| Sprint | Hold Left Shift |
| Double jump | Space again in the air |
| Dash | Q |
| Use a shrine | E |
| Pause | Esc |

Abilities are added one world at a time:

| Level | Abilities |
| --- | --- |
| Practice | None. Signs teach the controls, and the Sprint shrine is at the end. |
| Ice 1-3 | Sprint. The Double Jump shrine is at the end of Ice 3. |
| Forest 1-3 | Sprint and Double Jump. The Dash shrine is at the end of Forest 3. |
| Cliffs 1-3 | Sprint, Double Jump and Dash |

Each level always gives exactly these abilities, including when you replay it from Level Select. A shrine unlocks its
ability for the rest of that level.

## Levels

Main Menu → Practice → Ice 1, 2, 3 → Forest 1, 2, 3 → Cliffs 1, 2, 3 → a "You win" screen (shows your Cliffs 3
time, and the total of your best times once every level has one) → back to the Main Menu.

- Flags are checkpoints. If you fall or touch spikes, you go back to the last flag you touched (or the start of the
  level if you haven't touched one yet).
- Ice is slippery: you keep sliding when you let go or change direction.
- Thin ice and crumbling blocks shake and break a moment after you land on them, then come back a few seconds later.
- Blinking blocks appear and disappear on a timer.
- The timer (top right) starts the first time you move, jump or dash, and stops while the game is paused. Practice
  is not timed. Your best time for each level is saved and shown under that level in Level Select.
- Levels unlock in order: a level opens in Level Select once you have finished the one before it. Open Level Select
  with Continue on the main menu (available once you have started a game) or from the pause menu.
- New Game (it asks first if you already have a save) starts you again from Practice and locks the levels again.
  Your best times are kept.
- Settings (from the main menu or the pause menu) has Master Volume, Mouse Sensitivity and Field of View. Changes
  are saved, and Reset puts them back to the defaults.

## Opening the project

1. Install **Git LFS** before you clone: run `git lfs install`. The 3D models, textures, skyboxes, fonts and audio
   are stored with LFS. Without it the levels are missing their models and textures and there is no sound. If you
   already cloned without it, run `git lfs pull` in the repository folder.
2. Clone the repository.
3. Open the project folder in **Unity 6000.3.24f1** (Unity 6.3). Other Unity versions may work but have not been
   tested.
4. Open `Assets/Scenes/MainMenu.unity` and press Play.

To make a build, open **File > Build Profiles**. The scenes are already in play order in the scene list.

## How the levels are made

The main menu, Practice and the nine levels were laid out by editor scripts and then saved as normal Unity
scenes. Those scripts have since been removed, so the scenes in `Assets/Scenes` are now the only copy: to change a
level, open its scene and edit it directly. The abilities a level gives you are set on the `LevelLoadout` component
in that level's scene (Practice has none, so you start it with no abilities). The per-world look assets
(post-processing profiles, ground, backdrop and particle materials, and backdrop meshes) are in
`Assets/Settings/Polish`.

## Project layout

| Folder | Contents |
| --- | --- |
| `Assets/Scenes` | Main menu, Practice and the Ice, Forest and Cliffs levels |
| `Assets/Scripts` | Gameplay: player movement, camera, abilities, checkpoints, platforms, timer, menus, settings |
| `Assets/Player` | The player prefab |
| `Assets/Prefabs` | Checkpoint flag and ability shrines (the HUD is built in code by `GameUI`) |
| `Assets/Textures/Models` | The Kenney 3D models (FBX) the levels use |
| `Assets/Textures/Materials` | Portal, rock and ice materials, plus the flagpole and shrine colours |
| `Assets/Textures/UI` | The main menu's side gradient image |
| `Assets/Settings` | Render pipeline settings. `Polish` holds the per-world look assets |
| `Assets/Audio` | The music and sound effects the game uses |
| `Assets/AllSkyFree` | The six skyboxes the levels use |
| `Assets/TextMesh Pro` | The font, text shaders and settings used by all menu and HUD text |
| `Assets` (root) | Input System settings files |

## Credits

- **3D models:** [Kenney](https://kenney.nl) Platformer Kit (CC0)
- **Sound effects:** Kenney Impact Sounds, Interface Sounds and Music Jingles (CC0). Licences are in `Assets/Audio`.
- **Music:** NotJam Music Pack (CC0). The licence is in `Assets/Audio/NotJamMusicPack`.
- **Skyboxes:** [AllSky Free - 10 Sky / Skybox Set](https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014)
  by Distant Lantern, from the Unity Asset Store (Standard Unity Asset Store EULA)
- **Text:** TextMesh Pro (Unity)
- **Font:** Liberation Sans (SIL Open Font License 1.1), included with TextMesh Pro. The licence is in
  `Assets/TextMesh Pro/Fonts`.
- **Emoji sprites:** EmojiOne sample sprites (https://www.emojione.com/), included with TextMesh Pro. The attribution
  is in `Assets/TextMesh Pro/Sprites`.

Only the asset-pack files the game uses are included; unused models, sounds, music and skies were removed.
