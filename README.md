# Strike Arena 3D

A mobile-first 3D arena social game prototype.

## Project direction
- Android-first, landscape orientation.
- First-person camera presentation and a polished 3D warehouse arena environment.
- Main menu with a slowly rotating arena backdrop.
- Private room creation and join-by-code flow.
- Friends list, player IDs, invitations, and lobby chat.
- Settings for graphics, audio, and camera sensitivity.
- Character outfits, gloves, profile cards, banners, and menu themes as cosmetic customization.
- Opening credit: **DEVELOPED BY BAYNIYAZOV**.

## Initial milestone
Build and validate the non-combat foundation first:
1. Main menu and settings UI.
2. Warehouse arena environment and camera presentation.
3. Private room/lobby flow and join codes.
4. Friends/invitation UI and lobby chat.
5. Android build and device testing.

## Multiplayer architecture
Use Unity Multiplayer Services with Lobby/Relay and Netcode for GameObjects when the Unity project is created. Keep room creation, room membership, and player identity behind service interfaces so they can be tested independently.

## Prototype files added
- `Assets/Scripts/UI/MainMenuController.cs`: main menu and settings UI foundation.
- `Assets/Scripts/Rooms/RoomLobbyController.cs`: private-room UI preview with sample code generation; it does not connect players online yet.
- `Assets/Scripts/Social/FriendsPanelController.cs`: friends/player-ID UI preview; search and friend requests need backend integration.
- `Assets/Scripts/Environment/WarehouseArenaBuilder.cs`: procedural warehouse environment blockout.

## Build status
These are source foundations, not a finished Unity project or APK. The Unity scene, project configuration, Unity Gaming Services setup, online session integration, device build, and device testing are still outstanding.
