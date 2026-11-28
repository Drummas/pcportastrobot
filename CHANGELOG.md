# Changelog

The Auto Release workflow (`.github/workflows/auto-release.yml`) uses the marketplace action
"Auto Release", which takes the body of a release from the heading of this file that contains the version
being released. Add the section for a version **before** pushing the `Release: x.y.z` commit, for example:

```markdown
## 1.2.31

### Changed
- Something players will notice.
```

A release fails with "Could not find an entry for … in the CHANGELOG" when the section is missing.

## 1.2.35

### Fixed

- When the dump path in the settings cannot be worked out after a rename (the dump was renamed as well, or it
  sits outside the AstroHybrid folder), the launcher now looks for the dump itself instead of asking for the
  folder straight away. It reads the folder every `app0` link still stores, the folder the alias lines name, and
  scans up to two levels of the AstroHybrid folder for a folder that holds `eboot.bin` plus `data` or
  `app0.zar`, then points `app0` at the folder that has all of its entries. A folder that only has some of them
  is never linked to.
- The dump that was found is written back to the settings, so the dump path, Repair and the next start all use
  the folder the links point at. Only when no dump can be found anywhere does the launcher ask for the folder.

## 1.2.34

### Fixed

- Renaming the folder no longer leaves the Installation page at "Not Ready" with an unknown size. The data
  folder inside `Build/RunHybrid/app0` is a link into the dump as well, so a rename made the install look
  incomplete, which disabled Play, and the link repair that runs before a launch therefore never got a chance.
  The links are now pointed at the dump before the installation is checked, so a renamed install comes back as
  ready on its own.
- An installation whose own build files (the compiled game, the runtime, the libraries) are there is reported as
  installed even while a link into the dump still has to be repaired, so Play is reachable and can repair it.
  When the dump really moved away, Play names the link and the dump it looked for and offers to choose the dump
  again.

## 1.2.33

### Fixed

- Renaming the AstroHybrid folder no longer breaks an installed game. `Build/RunHybrid/app0` is made of
  junctions, which store an absolute target, so after a rename they still pointed at the old folder name and the
  game stopped with "param.json or param.sfo not found". Every start now points the links, and the `app0` alias
  lines that moved with them, at the dump where it is now, before the launcher's own check falls back to the
  repair dialog.
- A settings file written before the rename still loads: a stored absolute path whose folders no longer exist is
  looked for again below the current folder, so the installation path, the dump path and the installation
  manifest keep working when the folder above them is renamed. A path that really is missing (an unplugged
  drive, a deleted dump) is still reported as missing.
- The dump path in `Build/astrohybrid-settings.json` is stored relative to the folder like every other path when
  the dump sits inside it (1.2.32 kept it absolute); an absolute path that RecompLauncher writes still loads.
- The Linux launcher's settings apply the same renamed-path lookup, so a moved or renamed install keeps its
  dump there too.

## 1.2.32

### Changed

- The launcher is portable: paths inside the AstroHybrid folder are stored relative to it in
  `Build/astrohybrid-settings.json` and in the Linux launcher's settings, so the whole folder can be moved or
  copied and keeps working. Absolute paths from older settings files are still read. The game dump path that
  RecompLauncher owns stays absolute, which is the only form that tool writes it in.
- `recomplauncher.json` hands the dump a player picks to the file the install actually has: `gameDumpPath` in
  `Build/astrohybrid-settings.json` for the Windows launcher, `GamePath` in
  `Build/astrohybrid-linux-settings.json` for the Linux one, so a dump chosen in RecompLauncher reaches either.
- The launcher no longer writes outside its own folder: the Linux launcher keeps its settings in `Build/`
  instead of `~/.config/astrohybrid`, the Linux updater downloads into `Build/launcher` instead of the system
  temp directory, and setup no longer creates a Desktop shortcut.
- `Auto Release` workflow: pushing a commit whose message is `Release: x.y.z` (or running the workflow by hand
  with the `release` input on) creates the GitHub Release and publishes
  `AstroBotPC-AstroHybrid-x.y.z-Windows-x64.zip` and `AstroBotPC-AstroHybrid-x.y.z-Linux-x64.tar.gz`, each with
  its `.sha256`.
- The release jobs take the Windows runtime from this repository's newest Windows package, or, when it has none
  of its own, from the upstream project's newest one, so a fork publishes a complete package; the `Source/`
  check still refuses a runtime that does not match the commit, and `windows_runtime_repo` names another
  repository by hand.

### Fixed

- Carries the upstream 1.2.31 fixes: vSync no longer swings between 60 and 40 fps, and hold-to-tilt works with
  motion controls off.
