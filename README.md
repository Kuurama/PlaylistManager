# <img src="PlaylistManager/Icons/Logo.png" width="40" alt=""> PlaylistManager

Create and edit playlists in Beat Saber, download missing songs, and sync supported playlists. This fork adds folders and adjustable columns to the song selection grid.

## Download and install

1. [Download the latest release](https://github.com/Kuurama/PlaylistManager/releases/latest). Choose the ZIP for your Beat Saber version.
2. Install BSIPA, SongCore, BeatSaverSharp, BeatSaberMarkupLanguage (BSML), SiraUtil and their dependencies for your game version.
3. Extract the ZIP into your Beat Saber folder so that `Plugins` and `Libs` merge with the existing folders. The ZIP includes BeatSaberPlaylistsLib.

## Folders and covers

Select a folder to see its playlists. Use **Back** to go up one level. The grid stays open until you point outside it.

For a custom folder icon, save an image as `cover.png` inside the folder. For example, use `Playlists/Jumps/cover.png` for **Jumps**.

<img src="img/folderCovers.png" width="56.9%" alt="Back arrow and custom covers for the Jumps, Misc, Streams and Tech folders">
<img src="img/playlistGrid.png" width="40.6%" alt="Numbered playlists inside the Jumps folder with the first playlist highlighted">

### Create and delete

Select **+**, choose **Playlist** or **Folder**, then enter a name.

Open a folder and select the trash icon. **Delete Folder** removes the folder and all its contents.

<img src="img/createMenu.png" width="53.1%" alt="The plus menu with Playlist and Folder options">
<img src="img/deleteFolder.png" width="44.4%" alt="Confirmation to delete the Jumps folder and its contents or cancel">

## Playlist columns

Select the list icon beside the trash icon to open the **PlaylistManager Menu**. Set **Playlist Columns** below the maximum to scroll vertically through large collections. The example shows five columns.

<img src="img/playlistColumns.png" width="55.5%" alt="PlaylistManager settings with Playlist Columns set to 5">
<img src="img/scrollingGrid.png" width="42%" alt="Five columns of playlists with a vertical scrollbar on the right">

## Editing playlists

* Add custom songs or songs from the original soundtrack and choose specific difficulties.
* Remove individual songs or delete a playlist.
* View the song list, suggested difficulties and playlist description.
* Change the title, author or cover image.

The [original guide](Guides/GettingStarted.md) shows how to edit playlists. Its screenshots show an older version of the folder controls.

## Support and contributions

For help with Beat Saber mods on PC, ask in the BSMG Discord. Pull requests are welcome.

## Credits

PixelBoom created PlaylistManager. Auros helped rewrite the mod with Zenject, Zingabopp created BeatSaberPlaylistsLib, and Interz designed the logo.
