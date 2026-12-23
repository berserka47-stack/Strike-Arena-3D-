# Strike Arena 3D

An Android-first, landscape 3D outdoor village-world team challenge prototype.

## Current direction
- Android-first landscape layout.
- Outdoor village map foundation with residential streets, individual homes, shops, a community hall, central square, fountain, park, pond, gardens, trees, street furniture, bus stop, playground, traditional well, farmers market, community notice board, outdoor festival stage, and distant green hills.
- Slow orbiting 3D camera for the title/menu backdrop.
- Village environment is visual scenery for 1v1 and 4v4 match spaces; no parkour, race, collection, or checkpoint objectives.
- Main menu: PLAY ONLINE, FRIENDS, SETTINGS.
- Private-room UI choices for 1v1 and 4v4 room sizes.
- Room lobby preview with 1v1/4v4 team slots and a local ready toggle.
- Room-code entry preview, player ID and friend-search preview.
- Friends UI previews: player search, invitations, and lobby chat.
- Local settings: graphics quality selection, audio on/off, and camera sensitivity saved with PlayerPrefs on the device.
- Player profile and cosmetic selection: outfits, gloves, profile cards, banners, and menu themes; selected item indices are saved locally with PlayerPrefs.
- Mobile input foundation: left-side touch movement, right-side camera-look swipe, jump/interact touch zones, and optional keyboard/mouse fallback.
- Mobile touch HUD: visible movement-zone ring, camera-look hint, and jump/use touch-zone labels; the overlay ignores raycasts so the underlying touch input remains available.
- Opening credit: **DEVELOPED BY BAYNIYAZOV**.

The 1v1 and 4v4 selections currently describe room sizes only. The village is visual scenery, not a task, parkour, race, or collection map.

## Prototype files
- `Assets/Scripts/Bootstrap/WarehouseSceneBootstrap.cs`: creates the runtime camera, village environment, menu, and mobile defaults.
- `Assets/Scripts/Bootstrap/MobileRuntimeSettings.cs`: locks landscape orientation and sets a 60 FPS target.
- `Assets/Scripts/Input/MobileArenaInput.cs`: reads touch movement, camera-look, jump, and interact input; attached to the menu camera by the bootstrap.
- `Assets/Scripts/UI/MobileTouchHud.cs`: displays the mobile touch-zone guide on the overlay canvas.
- `Assets/Scripts/Player/FirstPersonExploreController.cs`: first-person movement and camera-look foundation for a separate gameplay player object; it is not wired into the menu scene yet.
- `Assets/Scripts/UI/MainMenuController.cs`: main menu, 1v1/4v4 room-format choices, room-code entry preview, player profile/cosmetic preview screens, friends search/invitation and lobby chat previews, plus graphics/audio/sensitivity settings.
- `Assets/Scripts/Environment/VillageArenaBuilder.cs`: procedural outdoor village with homes, public buildings, streets, plaza, park, pond, gardens, trees, lamps, bus stop, playground, well, market stalls, notice board, festival stage, as visual scenery only.
- `Assets/Scripts/Environment/WarehouseArenaBuilder.cs`: retained earlier indoor blockout; it is no longer the default environment.
- `Assets/Scripts/Environment/ArenaBackdropOrbit.cs`: slow orbit camera for the title screen.
- `Assets/Scripts/Rooms/RoomLobbyController.cs`: earlier standalone private-room UI preview; no online session.
- `Assets/Scripts/Social/FriendsPanelController.cs`: earlier standalone friends/player-ID UI preview; no backend.

## Unity Editor setup
1. Create a new 3D Unity project.
2. Copy the repository's `Assets/Scripts` folder into the new project's `Assets` folder.
3. Create an empty scene and an empty GameObject named `PrototypeBootstrap`.
4. Add the `WarehouseSceneBootstrap` component to it.
5. Press Play to generate the village blockout, menu, and camera at runtime.
6. Review the Unity Console for errors before building.

## Honest build status
This repository is still source code, not a complete Unity project. It does not include validated scenes, ProjectSettings, Android build configuration, or a tested APK. Package resolution, visual quality, performance, and script compatibility have not been validated in Unity. The village is a visual-only procedural blockout made from primitive shapes; it still needs custom art assets, terrain shaping, material polish, and optimization before it can be called a finished map.

The 1v1/4v4 room choices, team slots, ready toggle, and room codes are interface previews only. They do not create real online sessions. Player ID is a sample only; cosmetic selection and graphics/audio/sensitivity settings are saved locally on the device, but are not synchronized to an account. Friend search, invitations, and chat remain previews and are not sent to other players. The first-person controller reads the saved camera sensitivity, but it is not yet wired into the runtime scene. A visible touch HUD now marks the movement, look, jump, and use zones; actual touch response still needs device testing. Real rooms, friends, invitations, chat, and player identity require backend services and multi-client testing.

No APK has been built or device-tested yet.


## Latest interface milestone

- The 1v1 and 4v4 room screens show blue/orange team roster slots and a local Ready / Cancel Ready preview.
- Added a first-person movement/camera-look foundation that reads the saved camera sensitivity; it is not yet connected to the runtime scene.
- Cosmetic item selections and local graphics/audio/sensitivity settings now persist on the device.
- The village remains scenery only. No parkour, races, collection tasks, checkpoints, weapons, or combat mechanics are included.
- Room codes, player slots, and ready status are still local UI previews; real online matchmaking, accounts, invites, and synchronized readiness are not connected.


## First-person village exploration integration

- The main menu now includes an **EXPLORE VILLAGE** entry.
- Selecting it creates a local CharacterController player at the village square, reparents the existing camera, and connects the existing MobileArenaInput to FirstPersonExploreController.
- The existing mobile touch HUD remains visible; a Back to Menu button restores the menu camera.
- This is peaceful environment exploration only. It does not add weapons, combat, damage, or attack functionality.
- This integration is source-code complete but has not been compiled or device-tested in Unity. Touch behavior, camera transitions, collision, and Android compatibility still require validation.


## Online friend-room milestone

- Added `OnlineVillageSessionController.cs` using Unity Multiplayer Services SDK 1.1.2.
- The Play Online menu now opens real private session creation/join flows rather than generating fake local room codes.
- Players can create a 2-player or 8-player private room, join with a friend's service-generated code, copy the invite code, leave, and see live session membership counts/player IDs.
- Sessions use anonymous Unity Authentication and Relay networking through `WithRelayNetwork()`.
- This milestone supports private online room membership and invitations for peaceful village co-exploration only. It does not implement combat.
- **Not yet complete:** networked player avatars and synchronized movement in the village have not been implemented. A room code and member list alone do not mean players can yet see or move around together in the 3D world.
- **Required external setup:** the Unity project must be linked to a Unity Gaming Services project with Multiplayer/Relay services enabled and the package dependencies resolved. The repository still lacks a validated Unity project configuration and has not been compiled or tested on Android.


## Unity project preparation and Android APK

The repository now includes an Editor helper:
- `Assets/Editor/StrikeArenaProjectSetup.cs`
- In Unity Editor, open **Tools > Strike Arena > Prepare Project**. It creates `Assets/Scenes/StrikeArena.unity`, adds the runtime bootstrap, registers the scene for builds, and applies Android package/orientation/ARM64 settings.
- To build, install Unity's **Android Build Support** (including SDK/NDK and OpenJDK), open the project in Unity, resolve packages, then choose **Tools > Strike Arena > Build Android APK**.
- The output path is `Builds/Android/StrikeArena.apk`.

## Current implementation and verification limits

- The runtime bootstrap connects the village scene, mobile controls, first-person peaceful exploration, and online-session/network-avatar setup.
- The online room controller creates private 2-player or 8-player Unity Multiplayer Services sessions and joins by code.
- Network avatar and client-authoritative transform scripts provide the player-spawn/movement synchronization foundation.
- **Not verified yet:** this repository has not been opened or compiled in a Unity Editor in this environment. Package compatibility, Unity Gaming Services project linkage/Relay configuration, two-device movement synchronization, touch controls, performance, and Android APK installation still require real Unity/device testing.
- The editor helper prepares the project and invokes Unity's Android build pipeline; it does not itself run Unity or produce an APK on GitHub.
- The village remains a procedural visual blockout, not final polished 3D art.

## GitHub Actions Android APK build

A manual GitHub Actions workflow is available at **Actions > Android APK > Run workflow**. It builds with Unity in GitHub's cloud runner and uploads `StrikeArena-Android-APK` as a downloadable artifact.

Before running it:
1. Add a repository Actions secret named `UNITY_LICENSE` containing a valid Unity license file for the Unity account that is authorized to use the Editor in CI. Never paste license contents, account passwords, or other credentials into chat or commit them to the repository.
2. Enter the exact Unity Editor version you intend to use (the same version should be used when opening the project locally), for example the full version string shown in Unity Hub.
3. Run the workflow. If the build succeeds, open the completed run and download the `StrikeArena-Android-APK` artifact.

The workflow creates the missing `ProjectSettings/ProjectVersion.txt` from the version entered at dispatch and calls the batch-mode build method. This workflow has been added but has **not yet been executed**; license validity, package resolution, compilation, and APK installation are not verified until a real run completes successfully.

