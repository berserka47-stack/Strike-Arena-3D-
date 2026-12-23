# Strike Arena 3D

A mobile-first 3D arena social game prototype.

## Project direction
- Android-first, landscape orientation.
- First-person camera presentation and a 3D warehouse arena blockout.
- Main menu with PLAY ONLINE, FRIENDS, and SETTINGS screens.
- Private room creation and join-by-code flow (currently UI preview only).
- Friends list, player IDs, invitations, and lobby chat (backend still required).
- Settings for graphics, audio, and camera sensitivity.
- Character outfits, gloves, profile cards, banners, and menu themes as safe cosmetic customization.
- Opening credit: **DEVELOPED BY BAYNIYAZOV**.

## Current prototype files
- `Assets/Scripts/Bootstrap/WarehouseSceneBootstrap.cs`: creates a camera, warehouse builder, and main menu at runtime.
- `Assets/Scripts/UI/MainMenuController.cs`: main menu, room-code entry preview, friends screen, and settings screen.
- `Assets/Scripts/Rooms/RoomLobbyController.cs`: separate private-room UI preview with sample code generation; not an online session.
- `Assets/Scripts/Social/FriendsPanelController.cs`: separate friends/player-ID UI preview; no backend connection.
- `Assets/Scripts/Environment/WarehouseArenaBuilder.cs`: procedural warehouse environment blockout.

## Unity Editor quick start
1. Create a new **3D** Unity project.
2. Copy the repository's `Assets/Scripts` folder into the new project's `Assets` folder.
3. In the Unity Editor, create an empty scene and an empty GameObject named `PrototypeBootstrap`.
4. Add the `WarehouseSceneBootstrap` component to that GameObject.
5. Press Play. The prototype should create the warehouse blockout, camera, and menu at runtime.
6. Check the Console for compile errors before attempting an Android build.

The repository is currently a source-code prototype, not a complete Unity project. It does not yet include a validated Unity scene, ProjectSettings, Android build configuration, or a tested APK. The package manifest lists Multiplayer Services and Netcode dependencies, but actual package resolution and API compatibility still need to be checked in the Unity Editor.

## Multiplayer and build status
The room code shown in the current menu is a local sample only. It does not create or join an internet session. Real online rooms require Unity Multiplayer Services/Lobby/Relay and Netcode integration, service configuration, and testing with multiple clients.

No APK has been built or device-tested yet. Do not treat this prototype as a finished playable online game.
