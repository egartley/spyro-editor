# Spyro Editor

----------------------------------------
### ⚠️ Work in Progress ⚠️
----------------------------------------

<img width="1423" height="760" alt="image" src="https://github.com/user-attachments/assets/f01a8b0d-ceff-4f44-8c55-38ee1ad58f62" />

WAD resource viewer and editor for the Spyro trilogy on PlayStation 1.

This is meant to be a spiritual successor to "Spyro World Viewer," and is heavily based on its source code as well as my own work from adding the Spyro games to the [noclip.website](https://github.com/magcius/noclip.website/tree/main/src/Spyro) project. It can be used for ROM hacks and will also serve to visually document the contents and format of the WAD subfiles. More technical documentation can be found [here](https://github.com/egartley/game-formats/blob/master/Spyro%20(Original%20Trilogy)/README.md).

Only Windows 11 is supported. Newer versions of Windows 10 may also work, but this has not been tested.

As stated above, this is a work in progress. The focus is on getting everything parsed and ready in a "read-only" state. After that, edit functionality will be added.

## Building

Visual Studio is required. Make sure "WinUI application development" and ".NET desktop development" are selected in the installer. A recent version of the Windows 11 SDK is also needed.

Open the `Spyro Editor/Spyro Editor.slnx` file. Build and run the "Spyro Editor" project to start the program.

Releases will be available here once the project progresses further.

## Development Files

Some files used for development are git ignored.

Copies of each game's WAD file are kept in `/wads` for running some of the tests. They are named as `s1.WAD`, `s2.WAD`, and `s3.WAD`.

A copy of the [reference documentation](https://github.com/egartley/game-formats/blob/master/Spyro%20(Original%20Trilogy)/README.md) is kept at `/ref` as well.
