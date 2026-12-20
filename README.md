<div align="center">

# HidePacks | PC Port (1.40.8)

<img alt="HidePacks Banner" src=HidePacks/Resources/banner.png />

<p>
 <img alt="Beat Saber 1.40.8" src="https://img.shields.io/badge/Beat%20Saber-1.40.8-blue">
  <img alt="Platform" src="https://img.shields.io/badge/Platform-PC-blue">
  <img alt="License GPL-3.0" src="https://img.shields.io/badge/license-GPL--3.0-green">
</p>

  Hide the packs you will never play
  
</div>


## Whats new in the PC Port

- Standalone **HidePacks** main-menu button and BSML panel (no Quest `CategoryTabs` dependency)
- Live DLC ownership tags (`[OWNED]`, `[NOT OWNED]`, `[CHECKING]`) with color-coded subtitles and a 15-minute session cache
- **Hide Unowned** / **Show Unowned** toggle derived from current hidden selections, plus scroll-position preservation
- `Applied: X hidden` status message and a red `Keep 1 visible` guard

## What it does

- Turn a pack off, press **Apply**, and it is gone from the pack list
- Your choice is saved and kept between sessions
- Custom songs, custom packs and playlists are never touched

<p align="center">
  <img src="https://github.com/user-attachments/assets/8ed6abce-a4e6-41f4-b282-65b78141182f" width="75%" alt="User Interface">
</p>

## How to use

| Button | What it does |
|---|---|
| **All** / **Only DLC** | Filters the list you see, switches stay as they are |
| **Hide Unowned** / **Show Unowned** | Toggles hiding all unowned DLC packs based on current state |
| **Reset** | Clears pending hidden selections |
| **Cancel** | Goes back to what is saved and closes the panel |
| **Apply** | Saves and takes effect right away (shows `Applied: X hidden` for 3 seconds) |

At least one pack has to stay visible.

## Install

Add `HidePacks.dll` from the [releases](../../releases) to `Beat Saber/Plugins`.

## Versions

- [Releases](../../releases) with the download of each version
- [Changelog](CHANGELOG.md) with what changed in each one

## Config

Hidden packs are saved in `/UserData/HidePacks.json`:

```json
{
  "Hidden": [
    "OstVol1",
    "Camellia"
  ]
}
```

You can edit it by hand. Ids for 1.40.8 are `OstVol1` to `OstVol7`, `Extras`, `Camellia` and the DLC ones such as `Monstercat`, `LinkinPark`, `LinkinPark2` or `ShockDrop`.


## Problems

Errors start with `HIDEPACKS ERROR`.

## Credits

Made by **S4lezardv**

Original Quest Mod by [**ThiagoAnd**](https://github.com/ThiagoAnd/Quest.HidePacks)

## License

GPL-3.0, see [LICENSE](LICENSE)

## AI Usage Disclaimer
*Made with AI assistance; manually reviewed and tested on Beat Saber 1.40.8.*
