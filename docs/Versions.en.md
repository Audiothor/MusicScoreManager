# 📋 Version History — Music Score Manager

This document contains the official changelog of all versions of **Music Score Manager**, their release dates, and an indexed summary of modifications.

---

## Versions Index

- [v3.5.0 — 06/12/2026](#v350-06122026)
- [v3.4.11 — 02/12/2026](#v3411-02122026)
- [v3.4.10 — 01/12/2026](#v3410-01122026)
- [v3.4.9 — 01/12/2026](#v349-01122026)
- [v3.4.8 — 30/11/2026](#v348-30112026)
- [v3.4.7 — 29/11/2026](#v347-29112026)
- [v3.4.6 — 29/11/2026](#v346-29112026)
- [v3.4.5 — 29/11/2026](#v345-29112026)
- [v3.4.4 — 29/11/2026](#v344-29112026)
- [v3.4.3 — 29/11/2026](#v343-29112026)
- [v3.4.2 — 27/11/2026](#v342-27112026)
- [v3.4.1 — 27/11/2026](#v341-27112026)
- [v3.4.0 — 27/11/2026](#v340-27112026)
- [v3.3.2 — 26/11/2026](#v332-26112026)
- [v3.3.1 — 22/11/2026](#v331-22112026)
- [v3.3.0 — 22/11/2026](#v330-22112026)
- [v3.2.16 — 19/11/2026](#v3216-19112026)
- [v3.2.15 — 18/11/2026](#v3215-18112026)
- [v3.2.14 — 18/11/2026](#v3214-18112026)
- [v3.2.13 — 17/11/2026](#v3213-17112026)
- [v3.2.12 — 16/11/2026](#v3212-16112026)
- [v3.2.11 — 15/11/2026](#v3211-15112026)
- [v3.2.10 — 15/11/2026](#v3210-15112026)
- [v3.2.9 — 14/11/2026](#v329-14112026)
- [v3.2.8 — 11/11/2026](#v328-11112026)
- [v3.2.7 — 09/11/2026](#v327-09112026)
- [v3.2.6 — 04/11/2026](#v326-04112026)
- [v3.2.5 — 03/11/2026](#v325-03112026)
- [v3.2.4 — 03/11/2026](#v324-03112026)
- [v3.2.3 — 03/11/2026](#v323-03112026)
- [v3.2.2 — 03/11/2026](#v322-03112026)
- [v3.2.1 — 03/11/2026](#v321-03112026)
- [v3.2.0 — 03/11/2026](#v320-03112026)
- [v3.1.13 — 02/11/2026](#v3113-02112026)
- [v3.1.12 — 02/11/2026](#v3112-02112026)
- [v3.1.11 — 11/01/2026](#v3111-11012026)
- [v3.1.10 — 11/01/2026](#v3110-11012026)
- [v3.1.9 — 11/01/2026](#v319-11012026)
- [v3.1.8 — 11/01/2026](#v318-11012026)
- [v3.1.7 — 10/31/2026](#v317-10312026)
- [v3.1.6 — 10/31/2026](#v316-10312026)
- [v3.1.5 — 28/10/2026](#v315-28102026)
- [v3.1.4 — 26/10/2026](#v314-26102026)
- [v3.1.3 — 26/10/2026](#v313-26102026)
- [v3.1.2 — 26/10/2026](#v312-26102026)
- [v3.1.1 — 26/10/2026](#v311-26102026)
- [v3.1.0 — 24/10/2026](#v310-24102026)
- [v3.0.3 — 22/10/2026](#v303-22102026)
- [v3.0.2 — 21/10/2026](#v302-21102026)
- [v3.0.1 — 21/10/2026](#v301-21102026)
- [v3.0.0 — 21/10/2026](#v300-21102026)
- [v2.8.4 — 18/10/2026](#v284-18102026)
- [v2.8.3 — 18/10/2026](#v283-18102026)
- [v2.8.2 — 18/10/2026](#v282-18102026)
- [v2.8.1 — 18/10/2026](#v281-18102026)
- [v2.8.0 — 16/10/2026](#v280-16102026)
- [v2.7.2 — 15/10/2026](#v272-15102026)
- [v2.7.1 — 15/10/2026](#v271-15102026)
- [v2.7.0 — 15/10/2026](#v270-15102026)
- [v2.6.5 — 15/10/2026](#v265-15102026)
- [v2.6.4 — 15/10/2026](#v264-15102026)
- [v2.6.3 — 15/10/2026](#v263-15102026)
- [v2.6.2 — 14/10/2026](#v262-14102026)
- [v2.6.1 — 14/10/2026](#v261-14102026)
- [v2.6.0 — 14/10/2026](#v260-14102026)
- [v2.5.8 — 13/10/2026](#v258-13102026)
- [v2.5.7 — 13/10/2026](#v257-13102026)
- [v2.5.6 — 12/10/2026](#v256-12102026)
- [v2.5.5 — 11/10/2026](#v255-11102026)
- [v2.5.4 — 10/10/2026](#v254-10102026)
- [v2.5.3 — 09/10/2026](#v253-09102026)
- [v2.5.2 — 07/10/2026](#v252-07102026)
- [v2.5.1 — 07/10/2026](#v251-07102026)
- [v2.5.0 — 07/10/2026](#v250-07102026)

---

## v3.5.0 — 06/12/2026

### 1. Enhanced Paper Score Scanner (`ScoreScannerPage`)
- **1.1. Post-capture 4-corner / 4-edge crop overlay:**
  - After taking a photo (or picking a single image), a full-screen crop view opens with 4 corner and 4 edge handles to frame the score cleanly.
  - Leaving the handles untouched and tapping **Validate** adds the full image as before.
- **1.2. Full-screen page preview & tools from thumbnails:**
  - Tapping a scanned page thumbnail in the bottom list opens it full-screen.
  - A floating tools button (`🛠️`) at the bottom-right provides **Crop (4 edges)**, **Rotate (+90°)**, **Page number** (direct reordering via inline `➖`/`➕` picker), and **Delete**, with **Cancel** and **Validate** actions.
- **1.3. Edge-crop touch reliability & processing overlay:**
  - Added lateral margin (`24 dp`) and Android touch interception lock on left/right crop edges to prevent system edge-back gesture conflicts.
  - Added a **"Processing..."** modal overlay during capture normalization, rotation, cropping, filter changes, and PDF generation.

### 2. Score Display Modes (Settings, Setlists, Viewer & Pedals)
- **2.1. 5 zero-latency visual modes (`ScoreDisplayMode`):**
  - **Normal** (original white), **Soft paper** (anti-glare), **Sepia / Cream paper**, **Night (Inverted B&W)**, and **Night Amber (Orchestra pit)**.
  - Instant GPU `ColorMatrixColorFilter` on Android and matching rendering on Windows.
- **2.2. Global, per-Setlist, and live switching:**
  - Default setting under **Score Settings → Viewer Display**.
  - Optional per-**Setlist** override in *Advanced Options* (defaults to Settings value).
  - Properly aligned quick picker in the viewer central menu (populated on open and menu display) + full implementation of the **`Toggle night mode`** pedal action.

### 3. Tuner Accuracy & Empty Library Onboarding
- **3.1. Major Pitch Detection Fix & Tuner UI Refinement (`TunerService` & `ViewerPage.Tuner.cs`):**
  - Removed the cascading `2x` then `3x` sub-harmonic multiplier that divided detected frequencies by `6` on pure tones (e.g., transverse flute A4 detected as D2, C5 as F2, G4 as C2...).
  - Continuous `4096`-sample sliding window using actual hardware sample rate (`AudioSource.VoiceRecognition` to bypass Android speech noise-gating), DC-offset removal, unbiased parabolic interpolation on $d(\tau)$, extended upper range up to `2400 Hz` (flute 3rd octave), and dynamic target frequency scaling for `440`, `442`, `415`, and `432 Hz` references.
  - **Cleaner Tuner UI**: hides the *Octave* selector in Universal Chromatic mode while *Auto Detect* is active (shown only when a specific note is manually selected), displays the exact reference pitch on the listen button (*"Listen to reference note A4 (442 Hz)"*), and replaces the dropdown with direct single-select pill buttons (`Auto` + instrument notes) whenever an instrument is selected.
- **3.2. Translucent First-Import Watermark When Library Is Empty (`ScoresPage`):**
  - Displays a subtle translucent onboarding message guiding users to import their first PDF scores using the top-right **`+`** button whenever no scores have been imported yet (localized in all 8 languages).

---

## v3.4.11 — 02/12/2026

### 1. Google Play Policy Compliance (Android)
- **1.1. Complete Removal of `FOREGROUND_SERVICE_MEDIA_PLAYBACK` Permissions & Service (`MauiProgram.cs` & `AndroidManifest.xml`):**
  - Switched to `.UseMauiCommunityToolkitMediaElement(false)` to disable the unnecessary Android background media foreground service (backing tracks are played in the foreground while viewing the score).
  - Explicitly stripped `FOREGROUND_SERVICE`, `FOREGROUND_SERVICE_MEDIA_PLAYBACK`, `MEDIA_CONTENT_CONTROL`, `POST_NOTIFICATIONS`, and `communityToolkit.maui.media.services` from the merged Android manifest via `tools:node="remove"`.
  - Resolves Google Play's Foreground Service policy rejection with zero impact on foreground audio playback.

---

## v3.4.10 — 01/12/2026

### 1. Critical Stability & Bug Fixes
- **1.1. Fixed Android Crash When Switching Between Tools / Settings Tabs (`AppShell.xaml.cs`):**
  - Removed synchronous `PopToRootAsync()` calls inside `OnNavigating` and `OnNavigated`, which collided with Android's active `FragmentManager` tab-switch transaction (e.g., Tools → Duplicates → Settings → Tools).
  - Replaced with a deferred, re-entrancy-guarded root reset (`ScheduleTabResetToRoot` using `Dispatcher.Dispatch` + stabilization delay) so clicking Tools or Settings always returns cleanly to the tab root without crashing.
  - Guarded lifecycle `async void` overrides (`WifiTransferPage.OnDisappearing`, `WifiTransferPage.OnBackClicked`, `ScoreScannerPage.OnAppearing`) with `try/catch`.
- **1.2. Restored Tag Display in the Scores List (`ScoresPage.xaml`):**
  - Restored `ItemSizingStrategy="MeasureAllItems"` on `ScoresCollectionView` (while keeping `LinearItemsLayout` and Android native click handling for smooth scrolling), preventing tag rows from being clipped when the first score has no tags.

### 2. UX & Direct Navigation
- **2.1. Direct PDF Assembler Launch from Score Edit & Score Menu (`ScoreEditPage.xaml.cs` & `ScoresPage.xaml.cs`):**
  - Clicking "Modify pages" from score editing (or the list `⋮` menu) now opens `PdfAssemblerPage` directly without routing through the Tools tab, and Back returns directly to the previous page.
- **2.2. Clearer Rotation Scope Toggle in Viewer Central Menu (`ViewerPage`):**
  - Inverted the rotation scope switch: OFF (default) rotates the **entire score**, ON rotates **only the current page**.
  - Fixed, unambiguous label *"Rotate this page only"* localized in all 8 languages.
- **2.3. More Flexible Score Search (`DatabaseService.SearchScoresAsync`):**
  - Search is now **case-insensitive**, **accent-insensitive**, trims extra spaces, and supports **multi-word** partial matching across title, composer, and folder (e.g., typing `noc` reliably finds `Nocturne`).

---

## v3.4.9 — 01/12/2026

### 1. Critical Performance & Smoothness Fixes
- **1.1. Smooth Score List Scrolling Without Accidental Taps (`ScoresPage`):**
  - Switched `ScoresCollectionView` to `LinearItemsLayout` (keeping `ItemSizingStrategy="MeasureAllItems"` so variable-height cards with tags are never clipped).
  - Replaced `SetOnTouchListener` (which hijacked `RecyclerView` fling/scroll gestures and caused accidental score launches) with Android native `SetOnClickListener` + post-scroll tap guard (`220 ms`).
- **1.2. Flicker-Free 60 FPS Pinch-to-Zoom (`ViewerPage.Touch.cs`):**
  - Transformed touch coordinates into unscaled `ImageContainer` space to eliminate the coordinate feedback loop between `AnnotationsContainer` and `ZoomLayout.Scale`, and disabled conflicting XAML pinch/pan recognizers on Android.
  - Exact focal-point zoom math + smooth pointer-up transition.
- **1.3. Global Library Load & Sort Speedup (`DatabaseService` & `PdfService`):**
  - Replaced hundreds of synchronous `File.Exists()` FUSE syscalls during library load with a single local directory `HashSet` scan.
  - Rewrote `NaturalStringComparer.Compare` with zero-allocation character-by-character comparison (~50× faster on large libraries).

### 2. PDF Assembler, Navigation & UX Fixes
- **2.1. Direct Access to "Modify PDF Assembly" from Viewer (`ViewerPage`):** opens `PdfAssemblerPage` directly without flashing Scores or Tools tabs.
- **2.2. PDF Assembler (`PdfAssemblerPage`):**
  - Added a modal processing overlay (`PdfLoadingOverlay`) during both "Save as new copy" and "Save & overwrite" (localized in all 8 languages).
  - Fixed overwrite rotation bug: automatically invalidates cached PDF bitmaps (`PdfService.InvalidateCacheForFile`) and resets stored SQLite rotations (`Rotation = 0` + deletes `ScorePageRotation`) after overwriting so rotated pages display properly and "Rotation 0°" stays consistent.
- **2.3. "Go to Page" Modal (`ViewerPage.Pdf.cs`):** auto-focuses and selects the numeric input, supports keyboard Go/Enter submission, clamps out-of-range values, resets active zoom, and handles 2-page mode cleanly.
- **2.4. Auto-Reset Tools & Settings Tabs to Root (`AppShell`):** tapping **Tools** or **Settings** automatically closes any open subpage (e.g. *Duplicates*) and returns directly to the main tab root page.

---

## v3.4.8 — 30/11/2026

### 1. Google Play Compliance — R8 DEX Optimization & Obfuscation (Feb 2027 Deadline)
- **1.1. Effective R8 DEX Obfuscation on Android (`.NET 10`):**
  - Removed the default `-dontobfuscate` directive injected by `proguard_xamarin.cfg` via a dedicated `EnableR8Obfuscation` MSBuild target in `MusicScoreManager.csproj`, while automatically emitting `mapping.txt` for Google Play Console (`--pg-map-output`).
  - **DEX obfuscation rate increased from 1% → 62.7%** (`7,971 / 12,707` classes — more than 2.5× Google Play's 25% threshold) and **uncompressed DEX size reduced from 14.64 MB → 10.65 MB (-27%)**.
- **1.2. Exact JNI Bridge Protection for `.NET MAUI` / `AndroidX`:**
  - Added `Platforms/Android/proguard-jni.cfg` explicitly protecting all **725 Java classes and their members** (`{ *; }`) bound via JNI in linked `.NET` assemblies (`Lifecycle$State`, `AppCompat`, `Media3` / `ExoPlayer`, `Material`, etc.), while allowing R8 to obfuscate internal Java/Kotlin code.
  - Preserves full **16 KB page-size alignment** (294/294 64-bit `.so` libraries compliant) with zero impact on Windows.

---

## v3.4.7 — 29/11/2026

### 1. Windows UX Clarity & Documentation (0% Android Impact)
- **1.1. Explicit UI Guards for the 2 Android-Only Hardware Features (`#if WINDOWS`):**
  - **Tuner (`ViewerPage.Tuner.cs`):** disables and greys out the live mic button on Windows with a clear *"🎙️ Tuner Mic (Android only)"* label while keeping the reference pitch tone generator (`🔊`) fully functional.
  - **Bluetooth HID / MIDI Pedals (`SettingsPage`):** greys out the menu row on Windows with an *"Android only"* badge to eliminate any ambiguity.
  - Translated across all **8 languages** (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`).
- **1.2. Updated Windows Compatibility Documentation:**
  - Added clear Windows compatibility notes in `docs/guide/installation.md` / `.en.md`, `README.md` / `README.fr.md`, and `docs/guide/ROADMAP.md` / `.en.md`.

---

## v3.4.6 — 29/11/2026

### 1. Critical Windows Desktop UI Fix (Zero Android Impact)
- **1.1. Restored Import Modals, Context Menus & Toolbars on Windows:**
  - Added `Desktop=...` (matching `Tablet=...`) to all **154 `{OnIdiom}` XAML expressions** across `ScoresPage.xaml` (70), `SetlistsPage.xaml` (26), `SetlistEditPage.xaml` (14), and `ViewerPage.xaml` (44).
  - Fixes the issue where `WidthRequest` / `MaximumWidthRequest` evaluated to `0 px` on Windows (`DeviceIdiom.Desktop`), collapsing the import choice modal (*Copy / Link file*), context menus, and annotation bar to zero width.
  - **Zero impact** on Android Phone and Android Tablet builds.

---

## v3.4.5 — 29/11/2026

### 1. Saved Page Rotations (`ViewerPage` & Export / Wi-Fi Direct)
- **1.1. Immediate Application of Saved Per-Page Rotations on Open:**
  - Fixed a startup race condition in `ViewerPage.LoadPageAndContentImmediatelyAsync()` (`await LoadPageRotationsAsync()` before `LoadContentAsync()`): pages with saved rotations (e.g. 180°) now render right-side up immediately on the very first frame in both portrait and 2-page landscape modes, without needing to turn away and back.
- **1.2. Per-Page Rotation Preservation in Exports & Wi-Fi Direct Shares:**
  - Added `PageRotations` to `ScoreTransferMetadata` (`IWifiDirectTransferService`) and wired export/import in `ExportImportService` (`.msmscore`, `.msmsetlist`, and Wi-Fi Direct) so recipients automatically receive pages already oriented properly.

---

## v3.4.4 — 29/11/2026

### 1. Android Stage Stability (`MainActivity`)
- **1.1. Prevent Unexpected Score/Setlist Closure When Bluetooth Pedals Sleep or Reconnect:**
  - Added `ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation` to `[Activity]` in `Platforms/Android/MainActivity.cs`.
  - Prevents Android from destroying and recreating the activity (which previously reset navigation back to Home) whenever a Bluetooth HID page-turner pedal or hardware keyboard enters sleep mode, disconnects, or reconnects during live performance.

---

## v3.4.3 — 29/11/2026

### 1. Bug Fixes (`ViewerPage`)
- **1.1. Removed Grey Backdrop Behind Quick Tools Drawer:**
  - Replaced `BoxView Color="Transparent"` (`ToolsDrawerBackdrop`) with `Grid BackgroundColor="#01000000"`, completely eliminating the grey veil that obscured the score when opening the Tools Drawer.
- **1.2. Smooth Simultaneous Dragging of Audio Player & Recorder:**
  - Auto-staggers initial vertical position when both overlays are open so they never stack directly on top of each other.
  - Added dynamic bring-to-front (`BringOverlayToFront`), dedicated header `PanGestureRecognizer` handles on both overlays, and full-screen bounds clamping on the Recorder.
- **1.3. Protection Against Accidental Score Exit in Setlists (`OnBackButtonPressed`):**
  - Intercepts Android system Back / edge-swipe gestures during score reading: closes open modals/drawers first, and otherwise opens the Central Menu instead of abruptly closing the active score or setlist.

---

## v3.4.2 — 27/11/2026

### 1. Bug Fixes (`ViewerPage`)
- **1.1. Keep Quick Tools Drawer Open When Toggling Audio Player:**
  - Tapping the `🎧 Audio Player` tile (OFF → ON) now shows the centered audio player without closing the Quick Tools Drawer, matching all other drawer tiles.
- **1.2. Sample-Accurate Pre-Count Timing (Zero Jitter):**
  - Replaced repeated per-beat audio triggers (which suffered from variable OS audio pipeline latency) with a single in-memory 44.1 kHz PCM `.wav` sequence synthesized with sample-exact beat spacing matching the score's BPM (`0 ms` inter-beat jitter on both Windows and Android).
  - Keeps high-priority visual LED synchronization and instant cancellation when tapping `⏸`.

---

## v3.4.1 — 27/11/2026

### 1. Floating Audio Player Fixes & Upgrades (`ViewerPage`)
- **1.1. Clear Placement & Unrestricted Full-Screen Dragging:**
  - Centered initial placement (`HorizontalOptions="Center"`, `ZIndex="1202"`) and automatic closure of the Tools Drawer on open, eliminating overlap underneath the drawer.
  - Fixed pan clamping math (`OnAudioPlayerPanUpdated`) that previously blocked dragging leftward; the audio player can now be moved freely anywhere across the entire screen.
- **1.2. Multi-Track Dropdown, Prev/Next Track, Volume Control & Auto-Rewind:**
  - When a score has **more than 1 audio track**, displays a compact **`☰ ▾`** dropdown toggle to pick any track (auto-collapsing upon selection) plus **Previous Track (`⏮`)** and **Next Track (`⏭`)** buttons.
  - Keeps the dedicated **Return to Start (`↺`)** button and **automatically rewinds the playback cursor to `0:00` when playback ends** on the same track (never auto-advancing to the next track).
  - Added a **Volume bar** (`🔊`/`🔇` mute toggle + `0–100%` slider, persisted across sessions).

### 2. Direct Audio Preview in Score Editor (`ScoreEditPage`)
- **2.1. Inline Play / Stop (`▶` / `⏹`) Button per Track:**
  - Added a preview button between the reorder arrows (`▲`/`▼`) and the rename icon (`✏️`).
  - Toggles cleanly between **`▶`** and **`⏹`** while playing, with automatic stop on deletion or page exit.

---

## v3.4.0 — 27/11/2026

### 1. Practice Audio Recorder (`ViewerPage`, Optional)
- **1.1. New Floating `🎙️ Recorder` Tool in the Quick Tools Drawer:**
  - Optional on-demand overlay accessible from the viewer's tools drawer without cluttering normal reading mode.
  - Draggable floating panel with `⏺`/`⏹` toggle, pulsing status indicator, and live timer (`00:00`).
  - Saves multiple `.wav` takes per score in `<Audio>/Recordings/`, automatically linked to the score (`ScoreAudioFile.IsRecording = true`).
  - Instant preview playback (`▶`/`⏹`), renaming (`✏️`), and permanent deletion (`🗑️` with physical `.wav` cleanup) directly from the overlay.
- **1.2. Smart Mutual Exclusion with the Tuner:**
  - Opening the recorder automatically stops and closes the tuner to release the microphone.
  - Opening the tuner automatically closes an idle recorder, while blocking access with an alert if a recording is actively in progress to protect the live take.

### 2. Enhanced Audio Track Management (`ScoreEditPage`)
- **2.1. Visual Badges, Reordering & Renaming:**
  - Clear visual distinction: `🎙️` badge for mic recordings vs `🎵` for standard backing tracks.
  - **`▲` / `▼`** buttons to reorder audio files freely (persisted in SQLite via `ScoreAudioFile.SortOrder`).
  - **`✏️`** button to rename any audio track or recording.
  - Automatic physical `.wav` file cleanup on disk when deleting an internal recording.

### 3. Privacy-First Export & Wi-Fi Direct Sharing
- **3.1. Conditional "Include my mic recordings (private)" Option:**
  - Personal recordings are excluded by default from file exports (`.msmscores`, `.msmsetlist`) and Wi-Fi Direct / Group QR transfers.
  - A 3rd checkbox (unchecked by default) appears dynamically in `ScoresPage` and `SetlistsPage` export/share modals **only when** at least one selected score contains mic recordings.
  - Preserves `IsRecording` status on import (`ScoreTransferMetadata.RecordingAudioFiles`).

### 4. Localization & Automated Tests
- **4.1. Complete 8-Language Localization (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`):**
  - Added and test-verified 18 new localization keys across all 8 languages.
- **4.2. Expanded xUnit Test Suite (`MusicScoreManager.Tests`):**
  - Added JSON round-trip and SQLite tests for `RecordingAudioFiles`, `IsRecording`, and `SortOrder` (13 automated tests total).

---

## v3.3.2 — 26/11/2026

### 1. Modular Architecture & Maintainability (`ViewerPage`)
- **1.1. Split `ViewerPage.xaml.cs` (~8,200 lines) into 8 dedicated partial classes:**
  - `ViewerPage.xaml.cs` (lifecycle, initialization, loading, menus, layout).
  - `ViewerPage.Pdf.cs` (1/2-page PDF rendering, preloading, navigation, setlist progress, bookmarks).
  - `ViewerPage.Annotations.cs` (highlighter, pencil, text, stickers, eraser, undo/redo, rendering).
  - `ViewerPage.Touch.cs` (pinch/pan, gestures, native Android touch handler).
  - `ViewerPage.Metronome.cs` (metronome engine & settings modal).
  - `ViewerPage.Audio.cs` (audio player, pre-count, backing tracks).
  - `ViewerPage.Tuner.cs` (floating multi-instrument tuner).
  - `ViewerPage.Pedals.cs` (Bluetooth HID pedals & MIDI controllers).
- **1.2. Pure Geometry Helper (`Services/AnnotationGeometryHelper.cs`):**
  - Centralized canvas bounds, page/screen coordinate conversions, and point-to-segment distance calculations into a UI-independent, unit-testable helper.

### 2. Automated Unit Tests & Localization Reliability (`MusicScoreManager.Tests`)
- **2.1. Added xUnit Test Suite (11 fast tests running in ~200 ms via `dotnet test`):**
  - Automated validation across all 8 language JSON files (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`) for valid JSON, missing keys, and exact `{0}`/`{1}`/`{2}` format placeholder parity.
  - Geometry tests covering 1-page portrait, 2-page landscape, Option C white-margin clamping, and eraser `DistanceToSegment`.
  - JSON (`AnnotationMetadata`) and SQLite (`Annotation`) round-trip tests locking in `Opacity` and `BorderColor` preservation.
- **2.2. Fixed 8 localization placeholder mismatches caught by the new test suite:**
  - Fixed a potential French `FormatException` in `DuplicatesPage` (`Duplicates_Group_Header`) and aligned format placeholders across all 8 languages for `Duplicates_Used_In_Setlists`, `Duplicates_Delete_Warning_Setlist`, `Duplicates_Deleted_Success_Msg`, `Setlist_Duplicate_Copy_Suffix`, `Setlist_Export_Success_Msg`, `Wifi_Setlist_Failed_Msg`, and `Wifi_Setlist_Qr_Start_Error`.

---

## v3.3.1 — 22/11/2026

### 1. Annotations — Free Margins, Live Drawing & Precision Eraser (`ViewerPage`)
- **1.1. Free placement in white margins + subtle dashed guide (Option C):**
  - Removed the invisible top/bottom clamping barrier in Portrait mode for PDFs/Images with wider aspect ratios.
  - Added a subtle dashed guide showing the true page boundary **only** while the annotation bar is open (keeping a clean 100% uniform white background in reading mode).
  - Automatic viewport edge clamping in Landscape mode so annotations placed in Portrait margins remain visible at the screen edge without ever going off-screen.
- **1.2. Unclipped Real-Time Pencil & Highlighter Drawing:**
  - Set full-container `AbsoluteLayoutFlags.All` / `Rect(0, 0, 1, 1)` bounds on active and saved polylines, completely fixing stroke clipping/disappearing mid-drag for both pencil and highlighter.
- **1.3. Dedicated Vector Eraser Icon & Precision Hit-Testing:**
  - Replaced `⌫` with a crisp two-tone vector eraser icon.
  - Added `_isEraserMode` to `InputTransparent` on all rendered annotations so touches pass directly to the eraser.
  - Implemented point-to-segment distance (`DistanceToSegment`) for pencil/highlighter strokes and full bounding-box hit-testing for text/stickers.

### 2. Wi-Fi Direct — Smoothness, Formatting & Annotation Sync
- **2.1. Setlist Transfer Success Message Formatting:**
  - Applied `string.Format` with setlist name and score count in `SetlistsPage` and aligned placeholders across all 8 languages.
- **2.2. Fixed UI Lag/Stuttering After Wi-Fi Direct Reception:**
  - Automatically stops UDP/TCP listeners (`StopListeningAsync`) after reception completes.
  - Throttled transfer progress notifications (100 ms interval) to prevent MainThread flooding.
  - Offloaded heavy import work to `Task.Run`, properly unsubscribed `TransferProgressChanged` in `WifiTransferPage`, and released payload byte buffers.
- **2.3. Annotation Sync on Existing Scores:**
  - When receiving a setlist containing scores already present on the receiver, incoming annotations are now imported/merged instead of being skipped.

---

## v3.3.0 — 22/11/2026

### 1. Major Annotation Improvements (`ViewerPage`)
- **1.1. Dynamic Eraser Tool (`EraserBtn`):**
  - Replaced the trash icon with an interactive eraser tool (`⌫`) directly accessible from the annotation toolbar.
  - Continuous touch erasing: dragging a finger over any element (highlight, pencil stroke, text, sticker) erases it instantly as soon as any part is intersected.
  - Instant deletion of the currently selected element upon tapping the eraser button.
  - Fully integrated with the `Undo`/`Redo` history stack.
- **1.2. Real-Time Drawing Stroke Preview:**
  - Real-time stroke preview under the user's finger while drawing with the pencil or highlighter, without having to wait until releasing screen contact.
  - Dynamic re-assignment and continuous invalidation of the native polyline on both Android and Windows.

### 2. Critical Bug Fixes (Annotations)
- **2.1. Annotation Opacity & Border Preservation in Exports and Wi-Fi Transfers:**
  - Added `Opacity` and `BorderColor` properties to `AnnotationMetadata` (`IWifiDirectTransferService`).
  - Restores exact opacity levels and borders across file export/import archives (`.msmscores`, `.msmsetlist`) and Wi-Fi Direct transfers.
- **2.2. Text Annotation Alignment Consistency Across Portrait and Landscape 2-Pages:**
  - Fixed text repositioning drifts during orientation transitions via dynamic page display scale calculation and synchronized font size (`FontSize`).
- **2.3. Resolved Disappearing Annotations Between Portrait and Landscape:**
  - Persistent tracking of the last active/annotated page (`_lastSinglePageNumber`), preventing unintended resets to page 1 upon switching back to portrait mode.
  - Ensured annotations on the right-hand page in 2-page mode are consistently rendered (`_rightPageNumber <= _maxPages`).
  - Added native dimension detection and accurate aspect ratio canvas bounds for image scores (`ScoreType.Image`).

### 3. Google Play Store Compatibility & Localization
- **3.1. Non-Essential Hardware Features Declaration:**
  - Added `android:required="false"` for `android.hardware.wifi`, `wifi.direct`, `touchscreen`, `screen.portrait`, `screen.landscape` in `AndroidManifest.xml` to broaden device availability.
- **3.2. Complete 8-Language Localization:**
  - Added all new localization keys across all 8 supported languages (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`).

---

## v3.2.16 — 19/11/2026

### 1. Setlist Edit Adaptive Layout (`SetlistEditPage`)
- Responsive multi-column layout for setlist editing in landscape orientation, with independent vertical scrolling for both the form and the score collection.

---

## v3.2.15 — 18/11/2026

### 1. Google Play Hardware Eligibility & Compliance (`AndroidManifest.xml`)
- **1.1. Explicit optional Wi-Fi feature declaration:**
  - Added `<uses-feature android:name="android.hardware.wifi" android:required="false" />` in AndroidManifest.
  - Technical note: Network permissions `ACCESS_WIFI_STATE` and `CHANGE_WIFI_STATE` implicitly inferred strict hardware requirement for Wi-Fi. Declaring it optional guarantees universal device compatibility across Google Play (tablets, phones, Desktop/Chromebook, and Android XR).

---

## v3.2.14 — 18/11/2026

### 1. Internationalization & Dialogs: Complete Resolution of Untranslated Strings
- **1.1. Import confirmation modal (`ScoresPage`):**
  - Translated primary action buttons "🎵 Open score" (`Score_Open_Btn`) and "✓ View library" (`Score_View_Library_Btn`) across all 8 official languages.
  - Localized dynamic page count (`Score_Pages_Single`, `Score_Pages_Plural`, `Score_Format_Pdf`), eliminating all hardcoded fallback labels.
- **1.2. Comprehensive audit and injection of 57 missing keys:**
  - Systematically resolved all 57 localization keys used across message boxes, alerts (`DisplayAlertAsync`), export modals, sticker management, Wi-Fi direct transfers, and stage viewer/PDF assembler error messages.
  - Synchronously populated in all 8 JSON language dictionaries (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`) and in-memory fallback dictionaries in `LocalizationService`.

---

## v3.2.13 — 17/11/2026

### 1. Handwritten Annotations: Elimination of Concurrent Duplicate Strokes (`ViewerPage`)
- **1.1. Resolution of concurrent gesture handling (Highlighter and Pencil):**
  - On Android, the native touch listener (`OnNativeAnnotationsContainerTouch`), MAUI `PointerGestureRecognizer`, and MAUI `PanGestureRecognizer` were all triggering concurrently on a single finger swipe.
  - Each stroke was recorded 3 times in SQLite and created 3 separate Undo history entries, making the highlighter appear artificially dark (~63% instead of 28%).
  - Disabled `PointerGestureRecognizer` on Android (`#if ANDROID return; #endif`), removed redundant `PanGestureRecognizer`, and introduced a re-entrancy lock (`_isFinishingStroke`) to guarantee strictly one stroke per physical swipe.

### 2. Opacity Selector for Highlighter and Pencil (`ViewerPage` & `Models`)
- **2.1. Configurable opacity presets:**
  - **Highlighter**: Select between Light (**28% default**), Medium (50%), and Dark (75%).
  - **Pencil**: Select between Light (40%), Medium (70%), and Opaque (**100% default**).
  - Persistent preference storage via `Preferences` and retroactive application when selecting an existing annotation.
- **2.2. Full 8-language localization:**
  - Translated all opacity labels and presets across all 8 supported languages (FR, EN, DE, ES, IT, NL, PL, PT).
- **2.3. Database persistence:**
  - Added `Opacity` field on `Annotation` model with SQLite automatic schema migration.

---

## v3.2.12 — 16/11/2026

### 1. Library: Critical Fix for Tag Display Loss after Score Import (`ScoresPage` & `DatabaseService`)
- **1.1. Resolution of tag clipping caused by `MeasureFirstItem` in CollectionView:**
  - Switched from `ItemSizingStrategy="MeasureFirstItem"` to `ItemSizingStrategy="MeasureAllItems"` on `ScoresCollectionView` in `ScoresPage.xaml` and `ScoreSelectionPage.xaml`.
  - Technical explanation: when importing a score, the new untagged score is placed at the top of the list (descending date order). With `MeasureFirstItem`, the `CollectionView` forced the compact height of this first untagged score onto all other cards, clipping the tags row across the library. Switching to `MeasureAllItems` guarantees that every card dynamically and accurately adapts its height to its metadata.
- **1.2. Reliability of details and database join table loading:**
  - In `DatabaseService.LoadDetailsForScoresAsync`, removed LINQ `Where(st => ids.Contains(st.ScoreId))` queries and switched to direct in-memory loading of lightweight tables `ScoreTags`, `Tags`, and `ScoreAudioFiles` via `ToListAsync()`.
  - Eliminated any risk of failure from empty SQL `IN ()` clauses in SQLite-net-pcl, guaranteeing an instantaneous and robust mapping of `AppliedTags` across all library scores.
- **1.3. Immediate tag synchronization upon import:**
  - Automatic refresh of the global tags cache (`_allTags`) in `ScoresPage.xaml.cs` prior to refreshing scores.

### 2. Multilingual Documentation & High-Definition Screenshots (`docs/`)
- **2.1. Full English documentation update:**
  - Updated and fully translated guide pages: scores (`scores.en.md`), setlists (`setlists.en.md`), settings (`settings.en.md`), tools (`tools.en.md`), roadmap (`ROADMAP.en.md`), and homepage (`index.en.md`).
- **2.2. Integration of new high-definition screenshots:**
  - Added localized screenshots in English and French for scores, folders, settings, tools, and setlist editor in `docs/images/`.

---

## v3.2.11 — 15/11/2026

### 1. Android Score Viewer: Critical Fix for `PdfRenderer.Page.Close()` in 2-Page Landscape Mode (`PdfService` & `ViewerPage`)
- **1.1. Fixed native `IllegalStateException: Current page not closed` on multi-page PDF scores:**
  - In .NET for Android (`Mono.Android`), `using (var lPage = renderer.OpenPage(leftIdx))` only calls C# `Dispose()` and does not invoke Java's `lPage.Close()`. When opening the right-hand page (`renderer.OpenPage(rightIdx)`), Android's native `PdfRenderer` deterministically threw `Java.Lang.IllegalStateException: Current page not closed` for any PDF with more than 1 page.
  - Added explicit `lPage?.Close()`, `rPage?.Close()`, `singlePage?.Close()`, `page?.Close()`, `renderer?.Close()`, and `fd?.Close()` calls inside `finally` blocks across `RenderPdfTwoPagesAsync`, `RenderPdfPageAsync`, `GetPdfPageCountAsync`, and `ExtractPdfPagesAsync`.
- **1.2. Full resolution of direct landscape opening and Portrait ↔ Landscape rotation:**
  - Multi-page PDF scores opened directly in landscape mode now immediately display two pages side by side (no blank screen).
  - Rotating the screen from portrait to landscape immediately switches to 2-page display and allows turning forward and backward across all spreads.
- **1.3. Zero-latency `NativeBitmap` rendering and memory cache validation:**
  - Restored direct hardware `nativeImageView.SetImageBitmap(rendered.NativeBitmap)` display without redundant JPEG compression, with `!IsRecycled` verification in the memory cache and automatic single-page fallback.

---

## v3.2.10 — 15/11/2026

### 1. Score Viewer: Complete Fix for 2-Page Landscape Mode, Device Rotation & Page Navigation (`ViewerPage` & `PdfService`)
- **1.1. Eliminated blank white screen when opening multi-page scores directly in landscape mode:**
  - Guaranteed `ImageBytes` (JPEG) stream generation alongside hardware `NativeBitmap` in `RenderPdfTwoPagesAsync`, systematically assigning `ScoreImage.Source` so the MAUI layout engine accurately measures image bounds and never resets or nullifies native image drawables during view attachment.
  - Bulletproof Android bitmap composition in `RenderPdfTwoPagesAsync`: direct coordinate-based positioning onto the native `Canvas` without passing null source rectangles, preventing native graphics engine exceptions.
- **1.2. Instant dynamic rotation support (Portrait ↔ Landscape):**
  - Synchronous configuration orientation checking (`Configuration.Orientation`) in both `OnSizeAllocated` and `GetEffectiveViewportInfo`, enabling immediate transition into 2-page landscape mode upon screen rotation without getting stuck on a single page.
  - Automatic target left page calculation upon rotating (if viewing an even page, rotation into 2-page mode automatically shifts to the corresponding preceding odd page).
- **1.3. Robust page turning in 2-page mode (taps, swipes, Bluetooth/MIDI pedals):**
  - Added fallback calculation for `_leftPageNumber` in `OnNextTapped` and `OnPrevTapped` derived from `_currentPage` if uninitialized, ensuring uninterrupted page turns.
  - Smooth handling of odd-paged scores (cleanly displaying the final page on the left slot with vertical divider and blank right slot).
- **1.4. Zero impact on load times and visual alignment:**
  - Preserved ultra-fast hardware-accelerated `NativeBitmap` rendering (zero latency) on Android and maintained exact pixel-perfect centering of score and setlist loading dialogs.

---

## v3.2.9 — 14/11/2026

### 1. Score Viewer: Reliable 2-Page Landscape Display & Swipe Navigation (`ViewerPage` & `PdfService`)
- **1.1. Fixed 2-page landscape mode on smartphones and tablets:**
  - Multi-layer native landscape orientation detection (`DecorView`, Android configuration, and `OnSizeAllocated` dimensions) with automatic synchronization at the end of initial rendering if the device rotates during score opening, with zero impact on opening speed (< 0.5s).
  - Eliminated false single-page locking caused by stale or uninitialized `PageCount = 1` values in SQLite that previously prevented 2-page rendering and blocked page turning.
  - Strict 50% / 50% geometric normalization of dual-page spreads in `RenderPdfTwoPagesAsync` and systematic `UpdateCanvasBounds` synchronization before every coordinate conversion to guarantee pixel-accurate annotation positioning in 2-page landscape mode.
- **1.2. Reliable left/right swipe page turning across all phones and tablets:**
  - Kept the `AnnotationsContainer` touch surface permanently active (`IsVisible = true`, `InputTransparent = false` on Android) even when annotations are hidden or locked.
  - Added `RequestDisallowInterceptTouchEvent(true)` on `ACTION_DOWN` and `ACTION_MOVE` to prevent parent Android containers (`Shell` / `DrawerLayout`) from intercepting horizontal swipes in landscape mode.

### 2. Score Settings: Display Sections Restructuring (`SettingsScoresPage`)
- **2.1. Clear separation between « General Display » and « Viewer Display »:**
  - Renamed the *« Display »* section to **« General Display »** containing: *Information below score title*, *Quick alphabetical index (A-Z)*, and *Floating Scroll-to-Top button*.
  - Added a new **« Viewer Display »** section grouping all score viewer display settings (from *Current page number display* down to *Current page number display size*), followed by the unchanged *« Ergonomics »* section.

### 3. Localization & Translations (8 Languages)
- **3.1. Translated « None » label in Score Edit page (`ScoreEditPage`):**
  - Added `"Common_None"` (*Aucune*, *None*, *Keine*, *Ninguna*, *Nessuna*, *Geen*, *Brak*, *Nenhuma*) and the new section header keys across all 8 language files (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`).

---

## v3.2.8 — 11/11/2026

### 1. Central Action Menu Ergonomics in Score Reading (`ViewerPage`)
- **1.1. Full piece title display under top action bar:**
  - Pinned the score title (`MenuTitleLabel`) directly below the two top action buttons (`🏠 Return to Home` and `✕`) spanning the full modal width (up to 2 lines), eliminating any title truncation between buttons.
- **1.2. Complete button label readability on smartphones and tablets:**
  - Full-width vertical stacking of **« ✏️ Edit score »** and **« 📑 Modify PDF assembly »** buttons and eliminated duplicate `📑` icon, ensuring translated labels in all 8 languages are fully visible and untruncated even on narrow phone screens.
  - Dynamic height calculation for header and content in `UpdateCentralMenuSize` preventing any vertical clipping.

### 2. Score Import: « Don't ask again » Checkbox (`ScoresPage` & `ImportService`)
- **2.1. Direct memorization of import choice:**
  - When the default import mode is set to *« Always ask on each import »* (default setting on fresh install), the library organization dialog now includes a checkbox **« Don't ask again and remember my choice »**.
  - If the user checks this option before choosing *Copy* or *Link*, their choice is automatically saved as the default import mode for future imports, while remaining editable at any time in *Score Settings*.

### 3. Final Audit & 100% Multilingual Coverage (8 Languages)
- **3.1. Complete localization of remaining UI strings:**
  - Full translation of residual labels in `ViewerPage`, `ScoresPage`, `ImportService`, `QuitPage`, `PedalButtonConfigPage`, `TunerService`, and `WifiDirectTransferService`.
  - Strict alignment of all **1,218 translation keys** across all 8 language files (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`).

---

## v3.2.7 — 09/11/2026

### 1. Interface & Ergonomics: Absolute Visual Stability of Loading Modal
- **1.1. Elimination of vertical jump on « Loading score... » / « Loading setlist... » dialog:**
  - Pixel-perfect geometric anchoring from top edge (`LayoutOptions.Start` with `topY = (this.Height - 120.0) / 2.0`) on caller pages (`ScoresPage`, `SetlistsPage`, `SetlistEditPage`) and forwarding this exact coordinate (`initialLoadingTopY`) to `ViewerPage`.
  - Fully compensates for the disappearance of the bottom navigation tab bar (`Shell.TabBarIsVisible="False"`) upon viewer launch, preventing any vertical bounce or visual shift of the modal during transition.
- **1.2. Full preservation of v3.2.6 performance and stability:**
  - Zero impact on lightning-fast opening speed (< 0.5s via `NativeBitmap` pipeline without JPEG compression), on synchronized dismissal with hardware painting (`nativeImageView.Post`), and on memory stability.

---

## v3.2.6 — 04/11/2026

### 1. Performance, Stability & Responsiveness: Instantaneous Score Opening
- **1.1. Permanent elimination of crashes after successive score openings (`PdfService.cs`):**
  - Completely removed manual `.Recycle()` calls on cached `NativeBitmap` instances and during LRU eviction / session cleanup.
  - Prevents critical `Cannot draw a recycled bitmap` errors and SIGSEGV when recycled bitmaps were still referenced by the active view or graphic compositor.
- **1.2. Immediate tap acknowledgement and seamless loading modal continuity:**
  - **Instant display upon tap**: As soon as a score or setlist is tapped (`ScoresPage`, `SetlistsPage`, `SetlistEditPage`), the loading modal appears immediately (0 ms) to confirm user action receipt.
  - **Flicker-free visual continuity**: The overlay remains smoothly visible throughout the transition to the viewer, never disappearing prematurely nor flickering.
  - **Synchronized dismissal with physical screen painting**: The overlay is dismissed at the exact moment the Android graphic compositor has physically painted the document on screen (`nativeImageView.Post`), eliminating empty screens and residual delays.
- **1.3. Blazing opening speed & Zero-Latency NativeBitmap (`PdfService.cs`):**
  - Completely eliminated intermediate JPEG compression/decompression on Android: the native bitmap from `PdfRenderer` is passed directly to the hardware `ImageView`, dividing CPU processing time by 10.
- **1.4. Elimination of duplicate rendering on single-page scores:**
  - Forwarded actual page count directly in preload call (`PreloadFirstPageAsync`), avoiding generating and discarding a 2-page landscape view before recalculating the single page view.

---

## v3.2.5 — 03/11/2026

### 1. Score Display: Fullscreen Immersive Mode
- **1.1. Total immersion in score reading (`ViewerPage`):**
  - Complete hiding of Android system status bar (time, battery, notifications) and bottom navigation bar (white gesture bar).
  - The score occupies 100% of the physical screen area, free of visual clutter and accidental touch risks.
  - **Temporary system access preserved:** a quick swipe from the top or bottom edge reveals semi-transparent system bars for ~3 seconds before they hide automatically.
  - Instant restoration of system bars upon exiting the viewer back to the library or menus.
- **1.2. User control in Score Settings (`SettingsScoresPage`):**
  - Added **« Fullscreen immersive mode »** setting under the *Display* section.
  - Enabled by default, allowing musicians who prefer monitoring the time or battery level to disable it.
  - Explanatory note included on temporary gesture access.
  - Complete localization of setting label and description in all 8 languages.
- **1.3. Elimination of visual shift of loading dialog:**
  - Smart timing of immersive mode activation: hiding system bars is synchronized with loading overlay dismissal (`HideViewerLoadingOverlay()`) once the score is rendered.
  - The « Loading score... » modal remains rock-solid without any jump.
- **1.4. Instant PDF Display & Elimination of post-dismissal delay:**
  - **Direct Android NativeBitmap pipeline**: Direct transfer of native `Bitmap` from `PdfRenderer` to Android `ImageView`, eliminating JPEG encoding bottleneck.
  - **Eliminated duplicate concurrent renders**: Neutralized superfluous renderings in `OnSizeAllocated` and aligned landscape detection (`Width > Height`).
  - **Flawless visual sync**: The loading modal disappears only when the PDF is already rendered on screen.

---

## v3.2.4 — 03/11/2026

### 1. Ergonomics: Unified Tag Management
- **1.1. Removed redundant entry in Tools menu (`ToolsPage`):**
  - Removed "Tag Management" from Tools panel, as tag and category management logically belongs to Settings.
- **1.2. Harmonization in Settings menu (`SettingsPage`):**
  - Renamed "Manage Tag List" to **« Tag Management »** for direct consistency.
  - Aligned labels across all 8 supported languages.

---

## v3.2.3 — 03/11/2026

### 1. Application Settings: Immediate Responsiveness & Async Loading
- **1.1. Instant visual feedback on tap (`SettingsPage`):**
  - Immediate replacement (< 16 ms) of chevron `›` with a circular blue spinner (`ActivityIndicator`) upon selecting « Application Settings ».
  - Eliminates user uncertainty on tap acknowledgement.
  - Global debounce guard (`_isNavigating`) across all settings rows to prevent accidental double-taps.
- **1.2. Instant page opening & deferred statistics computation (`SettingsAppPage`):**
  - Removed constructor blocking: application settings page opens instantly.
  - Score count, disk space, and available storage calculations run in the background (`Task.Run`) in `OnAppearing` after a fluid 150 ms delay to guarantee a 60 FPS transition.
  - Discreet spinner shown in *« Library Statistics »* block during calculation, vanishing automatically once values are ready.

### 2. Development Environment & Code Quality
- **2.1. Fixed `.editorconfig` syntax & disabled cosmetic warnings:**
  - Fixed comment placement according to official EditorConfig specification (dedicated lines).
  - Cleared all 57 `IDE0028` info warnings in IDE Problems view.

---

## v3.2.2 — 03/11/2026

### 1. Score Settings: Live Subtitle & Description Preview
- **1.1. Added « Folder / Category » to live preview (`SettingsScoresPage`):**
  - Fixed missing "Folder / Category" element in real-time preview (`UpdateSubtitlePreview`).
  - Toggling or reordering the option displays the category pill (`📁 Classical`) alongside composer, page count, and date added.
- **1.2. Localized toolbox button description:**
  - Added missing `Settings_Scores_Show_Tools_Button_Desc` translation across all 8 languages.

---

## v3.2.1 — 03/11/2026

### 1. Category (A-Z) Sorting for Scores
- **1.1. Integration in Scores sort dialog (`ScoresPage`):**
  - Added **« Category (A-Z) »** (`Sort_CategoryAsc`) option to sort action menu.
  - Hierarchical ordering: alphabetical category grouping, then by score title within each category.
  - Supported in fast alphabetical index (A-Z, #) navigating directly by category initial.
- **1.2. Default launch sort configuration (`SettingsScoresPage`):**
  - Added **« Category (A-Z) »** choice to default score sort selector (*Settings > Scores*).
  - Persisted in user preferences (`DefaultScoreSort = "CategoryAsc"`).
- **1.3. Permanent `Default` folder protection:**
  - Hid 3-dots (⋮) options button on the "Default" folder card and breadcrumb bar, preventing unintended renaming or deletion.
- **1.4. Modernized folder dialogs:**
  - Replaced system action sheets with modern modal (`CategoryMenuOverlay`) with Open, Rename, and Delete actions.
  - Modern confirmation dialog (`ShowModernConfirmDialogAsync`) with `🗑️` alert badge.
- **1.5. Complete localization:**
  - Translated `Sort_CategoryAsc` and `Score_Category_Open_Folder` into all 8 languages.

---

## v3.2.0 — 03/11/2026

### 1. Tag Management in Multi-Selection (Dedicated Add & Remove Modes)
- **1.1. Ergonomic mode selector in bulk tags overlay (`BulkTagsOverlay`):**
  - Added **[➕ Add]** and **[➖ Remove]** modes with dynamic styling and actions.
  - **Remove mode**: Smart filtering displaying only tags currently assigned to at least one selected score, with live counters (`Name (n)`).
  - Targeted database removal (`RemoveTagFromScoreAsync`) for all selected scores.
  - Clear localized messaging across all 8 languages.

### 2. Text Annotation Rendering Precision (`ViewerPage`)
- **2.1. Strict transparency adherence:**
  - Corrected text annotation backgrounds: strictly applies `Colors.Transparent` when no background is selected.
  - Subtle dashed manipulation outline (`StrokeDashArray = { 3, 2 }`) during editing of borderless text boxes, vanishing on confirmation.
  - Instant pill option sync (text color, background, border) when selecting existing text.

### 3. Final Category Normalization & Permanent `Default` Folder
- Completely removed legacy "Général" category in favor of permanent `Default` directory.
- Automatic migration and alignment of physical files and database on startup.

### 4. Build Quality & Development Environment
- Windows framework prioritization in `MusicScoreManager.csproj` to eliminate IDE analyzer false positives.
- Clean build: **0 Errors, 0 Warnings, 0 Alerts** across all platforms.

---

## v3.1.13 — 02/11/2026

### 1. High-Performance Optimization of PDF Score Rendering & Opening
- **1.1. Instant pre-warming on tap:**
  - As soon as the user taps a score or setlist (`ScoresPage`, `SetlistsPage`, `SetlistEditPage`), first-page PDF decoding starts in the background via `PdfService.PreloadFirstPageAsync`.
  - The first page is ready in cache before MAUI navigation finishes, making perceived opening instant (< 50 ms).
- **1.2. Smart resolution clamping:**
  - Prevented resolution explosion on high-DPI scans (300/600 DPI): rasterization maximum dimension is clamped to 2048 px (single page) and 1536 px (dual landscape).
  - Divides CPU/GPU time and RAM footprint by 3 to 5.
- **1.3. In-flight task deduplication:**
  - Thread-safe tracking of async decoding tasks (`_inFlightTasks`): prevents double decoding or concurrent file descriptor access.
- **1.4. Optimized JPEG encoding pipeline:**
  - Fine-tuned JPEG compression to 78% across all platforms, accelerating native compression and MAUI image decoding by ~35% with no visual loss.

---

## v3.1.12 — 02/11/2026

### 1. Category Management & Physical Directory Alignment
- **1.1. Default category selector (`SettingsScoresPage`):**
  - Added **« Default Category (Folder) »** dropdown in *Settings > Scores* allowing users to choose the category assigned when importing unassigned scores (default: `"Default"`).
  - Integrated into `SettingsService.DefaultCategory` and stored in `Preferences`.
- **1.2. File physical organization in subdirectories (`Scores/{Category}/`):**
  - Unified file storage in `ImportService`: imported scores are systematically stored in their category subfolder (`Scores/{Category}/`).
  - Extended category renaming in `DatabaseService.RenameCategoryAsync`: automatically moves physical files to the new directory.
  - Physical consolidation utility (`ConsolidatePhysicalCategoriesAsync`): moves root scores into category folders with SQLite path updates.

### 2. Full Application Localization (8 Languages)
- **2.1. Audit & elimination of hardcoded strings:**
  - Identified and localized over 200 hardcoded strings across all `.xaml` and `.cs` files.
- **2.2. Complete 8-language translations:**
  - Synchronized keys across all 8 language JSON files (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`).

### 3. Code Quality & Clean Compilation
- Resolved `CS1998` async warnings in `PdfService.cs` on non-Windows platforms.
- Clean build: **0 Warnings, 0 Errors**.

---

## v3.1.11 — 11/01/2026

### 1. Score & Setlist Opening: Complete Elimination of Loading Modal Visual Shift
- **1.1. Restored and synchronized vertical anchoring (`Margin.Top` & `TabBar`):**
  - Computes the exact vertical coordinate `topY = Math.Max(0, (this.Height - 120.0) / 2.0)` prior to hiding the bottom `TabBar` (`Shell.SetTabBarIsVisible(this, false)`) across `ScoresPage`, `SetlistsPage`, and `SetlistEditPage`.
  - Locks `ScoreLoadingBorder` and `SetlistLoadingBorder` using `VerticalOptions = LayoutOptions.Start` and `Margin = new Thickness(0, topY, 0, 0)`, preventing any downward jump when page height expands upon `TabBar` collapse.
- **1.2. Pixel-perfect continuity with `ViewerPage` (`ViewerLoadingOverlay`):**
  - Unified the visual template of `ViewerLoadingOverlay` / `ViewerLoadingBorder` in `ViewerPage.xaml` to match `ScoresPage` / `SetlistsPage` (`WidthRequest="260"`, `HeightRequest="120"`, `#1E1E26` background, `#007ACC` `1.5` border, `#00B4D8` `40×40` spinner, `14pt` bold font, and identical localized text).
  - Passes `initialLoadingTopY` and `isSetlistOpening` directly to `ViewerPage` with a non-animated transition (`Navigation.PushAsync(..., false)`), keeping the loading modal 100% stationary at the exact same screen pixel from initial tap until the rendered score is displayed.
- **1.3. Full-bleed alignment in `SetlistEditPage` & PDF layout stability:**
  - Offset the root grid padding in `SetlistEditPage.xaml` on `ScoreLoadingOverlay` (`Margin="{OnIdiom Phone='-10,-8', Tablet='-15'}"`).
  - Synchronized `_isTwoPagesMode` prior to async rendering and updated canvas bounds (`UpdateCanvasBounds`) inside `AnnotationsContainer.SizeChanged`.

---

## v3.1.10 — 11/01/2026

### 1. Text Annotations: Added Background Color (`Background`)
- **Background color selector in Text Options panel (`TextOptionsOverlay`)**: Added a dedicated **Background** row (`Viewer_Text_Bg_Label` localized across all 8 languages: `Fond`, `Background`, `Hintergrund`, `Fondo`, `Sfondo`, `Achtergrond`, `Tło`, `Fundo`) alongside text color (`Color`), font size (`Size`), and border (`Border`).
- **Full palette & transparency support**: Supports transparent background (`∅ Transparent`, default) as well as 6 solid background colors (`Black #000000`, `Red #E53935`, `Blue #1E88E5`, `Green #43A047`, `Yellow #FFD600`, `White #FFFFFF`).
- **Real-time live editing & SQLite persistence**: Tapping a background color chip immediately updates any currently selected text annotation on the canvas and persists `BackgroundColor` to the database, automatically applying balanced padding (`padX` / `padY`) whenever a background or border is active.

### 2. Score & Setlist Opening: Continuous Loading Message Overlay ("Opening score...")
- **Immediate visual confirmation on tap**: Restored the loading message overlay (`ScoreLoadingOverlay` in `ScoresPage` and `SetlistEditPage`, `SetlistLoadingOverlay` in `SetlistsPage`) as soon as a user taps a score or setlist to open it, without triggering layout-blocking `Shell.SetTabBarIsVisible` calls.
- **Seamless handoff in `ViewerPage` (`ViewerLoadingOverlay`)**: Added a centered loading overlay inside `ViewerPage` that remains visible while the PDF page is being rendered and automatically hides once the score image is displayed on screen.

### 3. Code Quality: Eliminated All 5 Remaining Multi-Target Warnings (`0 Warnings` / `0 Errors`)
- **Fixed `CA1422` (`Services/PdfService.cs`)**: Replaced obsolete `NSData.Save(string, bool)` on iOS/MacCatalyst with `NSUrl.FromFilename` + `NSData.Save(NSUrl, bool)`.
- **Fixed `XC0022` XamlC compiled bindings**: Added `x:DataType="local:OrderedScore"` in `SetlistEditPage.xaml` and `x:DataType="services:StickerCategory"` / `x:DataType="services:StickerItem"` in `ViewerPage.xaml`.
- **Migrated obsolete MAUI APIs (`CS0618`)**: Replaced all remaining calls to `DisplayAlert`, `FadeTo`, `ScaleTo`, `TranslateTo`, `FillAndExpand`, and `Application.MainPage` with their modern equivalents (`DisplayAlertAsync`, `FadeToAsync`, `ScaleToAsync`, `TranslateToAsync`, `Fill`, `Windows[0].Page`) in `ScoreScannerPage.xaml.cs`, `SettingsAppPage.xaml.cs`, `ScoresPage.xaml.cs`, and `ViewerPage.xaml.cs`.
- **Automatic Android/Java SDK fallback paths in `MusicScoreManager.csproj`**: Enables plain `dotnet build` from the terminal with 0 warnings and 0 errors.

---

## v3.1.9 — 11/01/2026

### 1. PDF Score Opening: Maximum Response Time Optimization
- **Zero-latency direct navigation (`0 ms`)**: Removed `Shell.SetTabBarIsVisible(this, false)` and intermediate loading overlay toggling on `ScoresPage`, `SetlistsPage`, and `SetlistEditPage` prior to `Navigation.PushAsync(new ViewerPage(...))`, which previously forced a full layout pass of the source page's `CollectionView` on the UI thread before navigation even started (`ViewerPage` already sets `Shell.TabBarIsVisible="False"` natively).
- **Eliminated duplicate PDF open on first load**: `RenderedPdfPage` now carries `TotalPages` directly and populates a static `_pageCountCache`, avoiding opening the file descriptor and `PdfRenderer`/`PdfDocument` twice (once to count pages and a second time to render).
- **100% CPU/IO priority for Page 1**: Calibrated rasterization scale (`1.6x` single page, `1.35x` two-page landscape spread, JPEG quality `82`), cached metronome WAV assets (`click.wav`, `precount.wav`) once per session, and staggered secondary background tasks (`80 ms`) and adjacent page preloading (`150 ms`) so page 1 renders nearly twice as fast.

### 2. Text Annotations: Redesigned Options Panel & Perfect Border Centering
- **Localized row labels and removal of anomalous white line**: The text options panel (`TextOptionsOverlay`) is now structured as a clean 3-row layout where each row displays its localized label across all 8 languages (`Color`, `Size`, `Border`). Removed the vertical separator `BoxView` elements (`TextOptionsSeparator`, `TextBorderSeparator`) that caused an anomalous vertical white line below the size buttons.
- **Exact vertical and horizontal text centering inside borders**: Disabled Android's default font ascent/descent padding (`SetIncludeFontPadding(false)` and `GravityFlags.Center` on the native `TextView`), wrapped the `Label` inside a centered `Grid`, and measured bounds after attaching to `ActiveAnnotationsContainer` (`UpdateTextBorderBounds`), ensuring lowercase and mixed-case text annotations (such as `"test"`) are centered inside their colored border.

### 3. Scores Library: Long-Press Multi-Selection (`GestureDetector`)
- **Unified native tap and long-press detection**: Replaced the standalone long-click listener with a native `ScoreCardTouchListener` backed by `Android.Views.GestureDetector` (`SimpleOnGestureListener`) on score cards so MAUI's gesture manager no longer swallows long-press events. Long-pressing a score triggers haptic feedback, activates multi-selection mode with checkboxes on the left (equivalent to the top bar `☑` button), and selects the score.

### 4. Code Quality: Fixed All 7 Compiler/Build Warnings (`0 Warnings`)
- Added `x:DataType="services:BackupFile"` to the `DataTemplate` in `BackupsPage.xaml` (3 `XC0022` warnings).
- Wrapped `FolderPicker.Default.PickAsync` with `#pragma warning disable CA1416` in `BackupsPage.xaml.cs` (Android API 26 compatibility warning).
- Updated `OnPdfWebViewNavigating` and `OnPdfWebViewNavigated` signatures to `object? sender` in `ViewerPage.xaml.cs` (2 `CS8622` warnings).
- Disabled offline NuGet audit warnings (`<NuGetAudit>false</NuGetAudit>`) in `MusicScoreManager.csproj` (`NU1900`).

---

## v3.1.8 — 11/01/2026

### 1. Scores Library: Complete Elimination of ANR ("Not Responding") & Instant Score Opening
- **1.1. Fixed UI Thread Freezing (ANR) on Large Libraries:**
  - **Root Cause:** Combining `ItemSizingStrategy="MeasureAllItems"`, `SelectionMode="Single"`, `TouchBehavior` (CommunityToolkit), and `TapGestureRecognizer` on every `CollectionView` item forced Android to synchronously measure all items and created native touch interception conflicts, freezing the UI thread ("MusicScoreManager is not responding") and blocking score opening.
  - **Architectural Fix:** Switched to strict virtualization with `ItemSizingStrategy="MeasureFirstItem"` and `SelectionMode="None"` (matching the Setlists and Folders views), completely eliminating layout bottlenecks and gesture conflicts.
- **1.2. Smooth Score Opening with Loading Feedback & Native Android Long-Press:**
  - Replaced `TouchBehavior` with a lightweight native Android `View.IOnLongClickListener` attached via `HandlerChanged` to trigger multi-selection with haptic feedback on long press without interfering with single taps (`TapGestureRecognizer`).
  - Marked tag badges and inner labels as `InputTransparent="True"` so the entire score card surface responds immediately to touch.
  - Added the `ScoreLoadingOverlay` transition indicator when opening a score for instant visual feedback prior to `ViewerPage` rendering.
  - Optimized `UpdateMultiSelectUI` by batching property updates (`_isUpdatingMultiSelect`) and throttled background PDF page count checks.

---

## v3.1.7 — 10/31/2026

### 1. Scores Library: Critical Opening & Multi-Selection Fix
- **1.1. Restored Instant Score Opening:**
  - **Critical Fix:** Removed relative XAML bindings `{Binding Source={x:Reference ...}}` that silently failed in DataTemplates under .NET MAUI.
  - Implemented triple-redundant tap activation: `TouchBehavior.Command`, native `TapGestureRecognizer`, and `CollectionView.SelectionChanged`, protected with a 350 ms hardware debounce to prevent duplicate push navigation.
- **1.2. Reliable Multi-Selection & Immediate Checkbox Display:**
  - Added `IsMultiSelectActive` directly to `Score` model with `INotifyPropertyChanged` notifications.
  - Checkboxes immediately appear across all score items upon long-pressing any score or toggling the bulk selection button.
  - Long press handled via `LongPressCompleted` event with tactile haptic feedback.

### 2. Text Annotations: Border Color, Labels & Alignment
- **2.1. Clean Rendering & Alignment for Unbordered Text Labels:**
  - Dynamic sizing calculated from actual label measurements instead of exaggerated character estimates.
  - Centered alignment with `LayoutOptions.Fill` and tightened margins, eliminating excess padding and uncentered bounding boxes.
- **2.2. Functional Border Color Selection:**
  - Decoupled border stroke from selection indicator: chosen border color (black, red, blue, green, yellow, white) remains clearly displayed when text is selected, highlighted by a subtle translucent blue inner fill and reinforced stroke.
  - Immediate real-time border color application when tapping palette chips, persisted to the database.
  - Active border color in the palette dynamically syncs when selecting a text annotation on the canvas.

### 3. Categories & Folders Management
- **3.1. User Rename Freedom for Any Folder:**
  - Users can now freely rename any category including the default category according to their needs.
  - When the default category is renamed, user preferences automatically update without creating duplicate ghost folders.
  - The 3-dots button (⋮) is systematically accessible on all category folder headers.
- **3.2. Localized "Cancel" Button in New Folder Prompt:**
  - Translated the "Cancel" button in the modern prompt dialog across all languages.

### 4. Tuner: Complete Localization & Refinements
- **4.1. Localized Diapason A4 Frequencies:**
  - Dynamic localization for A4 presets: "440 Hz (International Standard)", "442 Hz (Symphony Orchestra)", "415 Hz (Baroque Music)", "432 Hz (Alternative Frequency)".
- **4.2. Localized Reference Notes and Octaves:**
  - Translated "Auto Detect" option and octave prefixes ("Octave 1" through "Octave 7").
  - Localized instrument names and chromatic notes across all 8 supported languages.

### 5. Tools & Settings Visual Polish
- **5.1. Wi-Fi Direct:**
  - Removed unwanted white bar at the bottom caused by transparent `BoxView`.
  - Hidden navigation bar and tab bar for an edge-to-edge modern look.
- **5.2. Help Page:**
  - Removed redundant quickstart rocket banner 🚀 directly under the title.
- **5.3. Pedals & MIDI Settings:**
  - Translated all profile notes and descriptions for the 11 built-in presets (PageFlip Dragonfly, Firefly, AirTurn Duo, Quad, Donner, Joyo, Harley Benton, iRig BlueTurn, STOMP, Advanced MIDI).

---

## v3.1.6 — 10/31/2026


### 1. Scores Library: Touch Gestures & Ergonomics
- **1.1. Fix score opening and press & hold (long-press) multi-selection:**
  - **Symptom Fixed:** Single tap on a score failed or was blocked from opening the viewer, and holding down did not consistently trigger multi-selection mode.
  - **Fix:** Properly initialized `ScoreTappedCommand` and `ScoreLongPressCommand` prior to `InitializeComponent()`, added `InputTransparent="True"` to inner score card containers (title, subtitle, badge stack), and stabilized selected item recalculation (`RecalculateSelectedCount`).
- **1.2. Improved touch hitbox for 3-dots menu button (⋮):**
  - Expanded hit target to 48x48 dp with `Padding="0"`, perfect center alignment, and `ZIndex="20"` to prevent card gesture interception.
- **1.3. Protection & localization of default category "Default" ("Général"):**
  - Protected root folder: prevented renaming or deleting the default category container.
  - Dynamic localization for the default category name ("Default" in English, "Général" in French, etc.).
  - Localized summary text ("{0} folders, {1} scores").

### 2. Score & Setlist Editing: Ergonomic Refresh
- **2.1. Relocated Action Buttons to Top Right:**
  - In `ScoreEditPage` and `SetlistEditPage`, "Cancel" and "Save" buttons are now located in the top-right header, eliminating the need to scroll all the way down.
- **2.2. Integrated Metronome Volume:**
  - Fixed percentage label positioning: resolved overlap with "Metronome volume" header at 100%.
  - Expanded volume slider range to 0% (full mute) with visible 0% and 100% boundary markers.
- **2.3. Toolbox Icon Default Enabled:**
  - Default value for "Show toolbox icon" (`ShowToolsButton`) is now ON (`true`) for all new scores.

### 3. Stage Viewer: Tuner, Metronome & Annotations
- **3.1. Tuner — Reference Tone Volume & Full Localization:**
  - Added dedicated volume slider (0 to 100%) below "Play reference tone" to adjust reference tone playback level.
  - Full localization of tuner strings: Concert pitch, Mic Start/Stop, Octaves, Solfège, Pitch statuses ("Waiting for signal", "Too flat", "In tune", "Too sharp", "Perfect") and tuning tips.
- **3.2. Draggable Metronome Settings (Drag & Drop) & Localization:**
  - The metronome settings modal can now be freely dragged around the screen by dragging its header.
  - Full localization of all metronome options (Tempo, Beats, Sound, Visual).
- **3.3. Text Annotations with Customizable Border Frame:**
  - Added option to wrap text in a rectangular border with selectable colors (Transparent, Black, Red, Blue, Green, Yellow, White).
  - Stored in annotation data model and migrated cleanly in SQLite database.
- **3.4. Viewer Central Menu Localization:**
  - Fully translated all buttons in the viewer central menu (Home, Page Bookmarks, Rotate, Go to Page, Edit Score, Modify Assembly).
- **3.5. Stickers & Annotation Messages:**
  - Localized practice sticker text labels ("Needs practice", "Wrong rhythm", "Intonation").
  - Localized all annotation alerts ("No annotations to clear on this score...").

### 4. Global Internationalization & Translations
- **4.1. Musical Keys (MusicalKey):**
  - Fully translated all musical keys ("Not specified", "C Major", "A Minor", etc.) in all supported languages.
- **4.2. Dialog & Alert Messages:**
  - Replaced remaining hardcoded dialog strings with localized keys.

---

## v3.1.5 — 28/10/2026

### 1. Fix Major Multi-Page Extraction Regression in PDF Assembler Studio
- **1.1. Explicit Android PdfRenderer page closing (`page.Close()`):**
  - **Symptom Fixed:** When importing or loading a PDF document into the PDF Assembler Studio (whether via manual external file picker, appending pages, or directly modifying an existing score from library), only the first page was listed with page counter displaying `Pages (1) :`, regardless of the document's actual page count.
  - **Root Cause:** In Android, `Android.Graphics.Pdf.PdfRenderer` strictly enforces that no new page can be opened until the previous page is explicitly closed via `page.close()`. C# `using var page` only executes `Dispose()`, leaving the Java peer with `mCurrentPage != null`, which triggered an immediate `java.lang.IllegalStateException: Current page not closed` upon opening page 2 (`i = 1`), aborting the extraction loop and returning solely the first page.
  - **Fix:** Added `finally { page?.Close(); page?.Dispose(); }` to guarantee immediate closure of every native page before processing subsequent pages.
  - **Memory Optimization:** Added `bitmap.Recycle()` after JPEG compression of each page to prevent excessive RAM consumption on large documents.
  - **Isolation & Resilience:** Each page render is now wrapped in its own `try / catch` block so any damaged individual page does not halt extraction of the rest of the document.
- **1.2. Dynamic page list height:**
  - `CollectionView` height in the PDF Assembler Studio now computes dynamically (`HeightRequest` between 220 and 650 pixels) matching the number of loaded pages, eliminating cramped scrolling areas.

### 2. Press & Hold (Long-Press) Multi-Selection in Scores Library
- **2.1. Fluid touch activation via long press:**
  - In the scores library (`ScoresPage`), users can now activate multi-selection mode by simply holding down their finger (~450 ms) on any score item.
  - The held score is immediately selected and marked with a checkmark upon activation.
  - An instant haptic feedback pulse (`HapticFeedback.Default.Perform(HapticFeedbackType.LongPress)`) confirms mode engagement.
- **2.2. Complementary to top-bar action button:**
  - Seamlessly complements the top action icon `☑`, allowing either global mode activation without initial selection, or fast inline gesture-driven selection directly while browsing.

---

## v3.1.4 — 26/10/2026

### 1. Fix Visual Shift of the Loading Modal (Opening Setlists & Scores)
- **1.1. Neutralize jumping effect caused by bottom TabBar collapse:**
  - When opening a setlist or score, transitioning to the full-screen score viewer initiates the hiding of the bottom navigation bar (`TabBar`). The sudden expansion of available page height caused an automatic recalculation of vertical centering, creating an abrupt downward shift of the loading indicator card (`SetlistLoadingOverlay` and `ScoreLoadingOverlay`).
  - The modal card (`SetlistLoadingBorder` and `ScoreLoadingBorder`) is now anchored and locked to its initial top coordinate (`VerticalOptions = LayoutOptions.Start` with `Margin.Top` computed before transition starts).
  - TabBar visibility is preemptively synchronized (`Shell.SetTabBarIsVisible(this, false)` upon tap, then restored in `OnAppearing` or on cancellation), ensuring the modal remains 100% rock-solid and stable on screen.

---

## v3.1.3 — 26/10/2026

### 1. Complete Localization & Translation for Adding New Setlists
- **1.1. Full 8-language support (FR, EN, DE, ES, IT, NL, PL, PT):**
  - The dialog title for adding a new setlist ("New Setlist") and the input prompt message ("Enter the name of the setlist:") are now completely localized via `Setlist_New_Title` and `Setlist_New_Prompt`.
  - Action buttons `OK` and `Cancel` wired directly into dynamic localization lookups.

### 2. Layout Stabilization & Elimination of Loading Overlay Shift
- **2.1. Fixed visual jump/shift upon opening a setlist:**
  - Corrected `SetlistLoadingOverlay` alignment in `SetlistsPage.xaml` by explicitly declaring `Grid.Row="0"`, `Grid.RowSpan="3"`, `HorizontalOptions="Fill"`, and `VerticalOptions="Fill"`.
  - Defined rigid fixed dimensions (`WidthRequest="260"`, `HeightRequest="120"`) on the inner modal card, preventing any recalculation/measure jumps as the activity spinner starts or text measures.
- **2.2. Harmonization in setlist editor:** Applied identical stabilization fixes to `ScoreLoadingOverlay` in `SetlistEditPage.xaml` for smooth and perfectly centered score loading.

---

## v3.1.2 — 26/10/2026

### 1. Comprehensive Localization & Translation Fixes (8 languages: FR, EN, DE, ES, IT, NL, PL, PT)
- **1.1. "Wi-Fi Direct Setlist Transfer" Dialog:**
  - Dialog title, detected devices header, help/instruction tip, dynamic scanning label, and Send button now fully localized based on active user language.
  - Full translation of Wi-Fi transfer system alerts (unavailable, preparing, connecting, success, failed, and error).
- **1.2. Group Broadcast Mode (QR Code & Local Network Sharing):**
  - Complete localization of broadcast modal: scan invitation title ("Scan to download the setlist"), waiting/active client count label, local Wi-Fi guidance tip, and stop broadcast button.
  - Translated local web server startup error alerts.
- **1.3. Setlist Management (Rename, Duplicate & Export):**
  - **Rename:** Setlist renaming prompt ("Enter the new name for the setlist:") and title dialog are localized in the user's language.
  - **Duplicate:** Translated duplication title, prompt, default suffix (" (Copy)", " (Copie)", " (Kopie)", etc.), and creation confirmation alert.
  - **Export:** Export modal title ("Export '{0}'") and export success/error alerts completely translated.
- **1.4. Duplicates Finder:**
  - Translated post-analysis summary label ("No duplicates detected in your library!", group count, and affected score count).
  - Duplicate group card headers and setlist usage status ("Used in: ..." / "Not used in any setlist").
  - Duplicate deletion prompt with translated warning alert if score is used in setlists.
- **1.5. Bluetooth Pedal & MIDI Settings:**
  - Action buttons translated: "Edit selected profile", "New profile", "Delete", "Reset all factory profiles".
  - Profile notes/settings header and fallback note text ("No notes.").
  - Creation prompt, profile deletion confirmation, and factory reset dialogs/alerts fully translated.

---

## v3.1.1 — 26/10/2026

### 1. Major Performance Boost for Setlist & Viewer Launch
- **1.1. Drastic database query optimization (`GetScoresForSetlistAsync`):** Replaced indiscriminate full library scanning (`GetScoresAsync()`) with targeted querying strictly constrained to the setlist's scores (`WHERE Id IN (...)`). Completely eliminated hundreds/thousands of blocking disk file existence checks (`File.Exists`) on Android storage upon each launch, dropping query time from 5–8 seconds down to under 20 milliseconds.
- **1.2. Optimized details loading threshold (`LoadDetailsForScoresAsync`):** Adjusted the junction table join threshold to target only active scores, cutting memory and CPU footprint.
- **1.3. Immediate visual feedback & debouncing (`SetlistsPage` & `SetlistEditPage`):**
  - Added an elegant loading overlay with an `ActivityIndicator` as soon as a setlist or score is tapped, providing instant user confirmation.
  - Multi-tap debounce guard preventing concurrent launch collisions.
- **1.4. Extensible viewer architecture (`ViewerPage`):** Added `UpdateSetlistScores` method allowing dynamic, asynchronous background updates of setlist score sequences.

### 2. Score Settings: Default Current Page Number Font Size
- **2.1. Default aligned to 14 px:** In *Settings > Score Settings*, the default slider value for the current page number size (`PageNumberSize`) is now set to 14 px (instead of 20 px), offering balanced and discreet presentation out of the box while strictly honoring any existing user preference.

---

## v3.1.0 — 24/10/2026

### 1. Complete Data Backup (Full Export & Restore .zip)
- **1.1. New "Complete Data Backup" section:** Added in *Tools > Backup Management* a dedicated section for comprehensive, all-inclusive software backup.
- **1.2. Complete library export (.zip):** Full backup of the SQLite database (`scores.db3`), the entire folder and PDF score directory hierarchy (`ScoresRootDirectory`), and all linked audio backing tracks (`AudioRootDirectory`), packaged and compressed into a timestamped `.zip` archive (`MusicScoreManager_FullBackup_yyyyMMdd_HHmmss.zip`).
- **1.3. Flexible destination folder selection:** Suggested by default in the device's `Download` folder with path display, freely customizable to any local folder, external SD card, or cloud-synchronized directory (Google Drive, pCloud, OneDrive, etc.).
- **1.4. Blocking modal progress dialog & safe cancellation:** Real-time progress window displaying an exact percentage and current operation step. The screen strictly blocks all concurrent application interactions or modifications during this intensive operation, while providing a safe `Cancel` button that cleans up temporary files without touching existing data.
- **1.5. Full restore (Erase / Replace) with multi-stage verification:**
  - Backup `.zip` file picker.
  - Prominent confirmation dialog with explicit red warning alerting that all current local data and files will be replaced.
  - Safe extraction to a temporary staging cache directory, verifying database and file integrity prior to any deletion.
  - Full atomic wipe and replacement of the SQLite database, scores folder tree, and audio files.
  - Final database verification check with a summary dialog displaying the exact number of restored scores and audio files.
- **1.6. Clarified backup interface:**
  - Renamed "Backup History" to "Database Backup History".
  - Updated quick backup warning notice to explicitly guide users to the complete data backup section below.

---

## v3.0.3 — 22/10/2026

### 1. Complete DSP Overhaul of the Quick Tools Tuner
- **1.1. Integration of the YIN algorithm (Global musical pitch detection benchmark):** Replaced basic autocorrelation with the cumulative mean normalized difference function $d'(\tau)$ (de Cheveigné & Kawahara). The tuner pinpoints the first periodic dip below an absolute threshold ($\theta = 0.15$), eliminating octave jumping and amplitude inaccuracies.
- **1.2. 2-Pole low-pass pre-filtering (1200 Hz):** Eliminates reed sizzle on woodwinds, air breath noise, and guitar pick transients without attenuating lower fundamental frequencies.
- **1.3. Smart octave and sub-harmonic correction:** Resolves fundamental masking ($f_0$) by strong 2nd or 3rd harmonics common to acoustic instruments (saxophones, French horn, bassoon, oboe, cello, double bass). The engine cross-checks $2\tau$ and $3\tau$ to reliably lock onto the true note played.
- **1.4. Sliding 5-frame median filter:** Eradicates momentary tracking dropouts and transient noise glitches.
- **1.5. Note hysteresis & Exponential Moving Average (EMA) needle smoothing:** Requires 2 consecutive agreeing frames before changing displayed note labels, preventing visual flicker. The cents needle uses exponential smoothing ($\alpha = 0.45$) for a fluid, natural response.
- **1.6. Zero-allocation DSP architecture:** Pre-allocated reusable buffers (`_filteredBuffer`, `_dBuffer`, `_dPrimeBuffer`) prevent Garbage Collector (GC) stalls and ensure a rock-solid 60 FPS visual rendering.

### 2. Major Expansion of Instrument Presets
- **2.1. Complete Saxophone family:**
  - 🎷 **Alto Saxophone (in E♭)** (Concert A3 / Sax F#4, Concert B♭3 / Sax C4, D4, F3, A4)
  - 🎷 **Tenor Saxophone (in B♭)** (Concert B♭3 / Sax C4, Concert A3 / Sax B3, F3, low B♭2, D4)
  - 🎷 **Baritone Saxophone (E♭) & Soprano Saxophone (B♭)** (Transposed reference notes for the complete sax quartet)
- **2.2. Brass & Orchestra Winds:**
  - 🎺 **Trumpet & Clarinet (in B♭)**
  - 📯 **French Horn (in F)**
  - 🎺 **Trombone, Euphonium & Tuba (in C - Bass Clef)**
- **2.3. Woodwinds, Strings & Folk:**
  - 🪈 **Concert Flute (in C)**
  - 🪵 **Oboe & Bassoon (in C)** (including the **Oboe A 440 Hz reference**, official pitch benchmark for symphonic orchestras)
  - 🪕 **Banjo (5-string - Open G)**
- **2.4. Vocal Ranges & Singing:**
  - 🎤 **Singing & Vocals (Ranges & Warmups)** with tailored benchmark pitches (Bass, Baritone, Tenor, Alto, Mezzo, Soprano), resilient against vowel formants and natural vibrato.

---

## v3.0.2 — 21/10/2026

### 1. Modern Folder & Category Management Dialogs
- **1.1. Modern folder/category picker:** Replaced plain Android action sheet with a dedicated modern modal card (`ModernCategoryModalOverlay`), featuring a glowing `📁` halo, active folder badge `✓ Current`, sleek scrollable list, and a prominent `[ ➕ New folder ]` button.
- **1.2. Modernized folder creation & renaming:** Replaced Android `DisplayPromptAsync` popups with customized dark modal prompts featuring autofocus and styled action buttons.
- **1.3. Context menu folder icon:** Added a matching `📁` icon prefix in front of "Change folder / category" across all 8 supported languages in the 3-dots context menu (⋮).

### 2. Bulk Actions & Context-Aware Importing
- **2.1. Bulk folder assignment:** Added `📁 Folder` action in the multi-selection bar (`MultiSelectActionBar`), enabling 1-click reassignment of multiple selected scores to an existing or newly created folder.
- **2.2. Contextual direct import:** Importing PDFs or images while viewing a category now places files directly into that category without manual sorting required. At root, imported scores default to "Général".
- **2.3. Neutral WiFi Direct & import destination:** Importing received `.msm` bundles or WiFi Direct scores now directs files to "Général", preventing pollution of the recipient's personal folder hierarchy with sender-specific categories.

### 3. Settings, Setlists & Score Scanner
- **3.1. Category display in subtitle:** Added option to show folder/category in score card subtitles with distinct badge formatting `📁 [FolderName]`, configurable in Score Settings.
- **3.2. Page count label fix:** Corrected settings translation from "Current page number" to "Page count".
- **3.3. Fast setlist score picker & folder filter:** Boosted `ScoreSelectionPage` rendering performance (`ItemSizingStrategy="MeasureFirstItem"` and eliminated closure overhead) and added a folder filter button `[📁]` next to sort.
- **3.4. Score Scanner folder picker:** Added category picker with quick category creation `[➕]` directly within the scanner metadata card before PDF generation.
- **3.5. Recursive duplicate scanning:** Guaranteed duplicate detection across all category subdirectories with category tags displayed in results `📁 [Category] Path`.

---

## v3.0.1 — 21/10/2026

### 1. Architectural Overhaul & Performance Optimization (Zero-Lag & Zero-ANR)
- **1.1. Eliminated `BindableLayout` bottleneck:** Replaced non-virtualized folder hierarchy (which synchronously inflated and measured thousands of native Android views on the main UI looper, triggering 30s freezes and ANR "Application Not Responding" crashes) with a lightning-fast *Drill-down* navigation architecture.
- **1.2. Shared native `CollectionView` virtualization:** Displaying scores within any folder now directly leverages the library's virtualized native `CollectionView`. Opening the score library with 300+ scores dropped from 30 seconds down to < 0.1s (instantaneous), scrolling remains silky-smooth at 60/120 FPS, and score tap-to-open occurs immediately.
- **1.3. Lightweight folders overview:** Clean, virtualized folder card overview (`FoldersOverviewView`) with asynchronous in-memory counts (`Task.Run`) and an intuitive navigation breadcrumb with one-click return `[ ⬅ All folders ]`.
- **1.4. Complete list mode isolation:** In List View mode, folder grouping logic is completely bypassed to ensure maximum performance.

---

## v3.0.0 — 21/10/2026

### 1. Category System & Physical Storage Directories
- **1.1. Level-1 categorization:** Introduced Categories (thematic or stylistic folders) perfectly complementing existing multi-tag classifications. Each score belongs to a unique category (defaulting to "General").
- **1.2. Physical disk synchronization:** Score PDF and audio files are physically moved and kept in a dedicated subdirectory named after their category (`[ScoresRootDirectory]/[Category]/[File.pdf]`). Renaming, moving, or deleting categories reflects immediately on storage without losing any data or breaking setlist links.
- **1.3. Streamlined editing and assignment:** Assign categories directly when creating or editing a score (`ScoreEditPage`), with instant new folder creation dialog, plus a quick "Change folder / category" action from the score context menu (⋮) in the library.

### 2. Dual Library View Modes (List View ⇄ Folder View)
- **2.1. Instant List / Folder toggle:** Added an interactive view toggle in the library header (`ScoresPage`) allowing seamless switching between classic flat List View and hierarchical Folder View.
- **2.2. Accordion folder cards & intuitive navigation:** In Folder View, scores are grouped into collapsible accordion cards showing score counts, expand/collapse chevrons, "Expand All" / "Collapse All" global controls, and direct folder creation.
- **2.3. Contextual folder management:** Dedicated folder context menu to rename, clear, or delete a category (safely returning orphaned scores to "General").
- **2.4. Configurable user preference:** Set your preferred default view mode (List View or Folder View) in Score Settings (`SettingsScoresPage`), persistently remembered.

### 3. Ecosystem Compatibility & Full Internationalization
- **3.1. Seamless backward compatibility:** Automatic database schema migration on launch with zero user intervention required.
- **3.2. Import / Export & Backup resilience:** Embedded category metadata in score export archives, zip packages, and Wi-Fi Direct peer-to-peer sharing.
- **3.3. Localization & Responsive UI:** Fully localized across all 8 supported languages (`fr`, `en`, `de`, `es`, `it`, `nl`, `pl`, `pt`) with responsive sizing for both phones and tablets (`OnIdiom`).

---

## v2.8.4 — 18/10/2026

### 1. Fix Context Menus on Smartphones (Vertical Line Glitch)
- **1.1. `WidthRequest` mobile resolution:** Fixed `WidthRequest` attributes on popups and context menus (`ScoreMenuOverlay`, `SetlistMenuOverlay`, `DuplicateModal`, `TagsModal`, `MassActionsModal`, `PdfToolsModal`, `ModernImportModalCard`). Missing `Phone` value inside `OnIdiom` evaluated to `0.0`, drawing a 1px gray vertical line instead of displaying the modal card.
- **1.2. Responsive modal width:** Set `Phone=-1` combined with `HorizontalOptions="Fill"`, `Margin="16,10"` and `MaximumWidthRequest="360"`, ensuring cards scale properly across all smartphone form factors.

### 2. Setlist Editor Layout Overhaul (SetlistEditPage)
- **2.1. Element overlap elimination:** Restructured the setlist edit layout so that components never collide or overlap, even on compact smartphone screens.
- **2.2. Streamlined status and lock controls:** Placed the lock button (`UNLOCKED 🔓`) on the status header row, giving status chips their own dedicated row with properly scaled badge chips.
- **2.3. Collapsible "Advanced options" section:** Moved secondary options (*Continuous mode*, *Pedal profile*, and *Delete Setlist*) into an accordion section collapsed by default on mobile, freeing up over 400px of height for the score list.
- **2.4. Safe bottom action bar:** Removed the delete button from the bottom bar (now safely nested in advanced options), eliminating accidental taps and resolving the overlap with the "Scores" title and "+ Add" button.
- **2.5. Date label formatting:** Replaced the unformatted literal string `{0:dd/MM/yyyy}` with the localized label "Concert date".

---

## v2.8.3 — 18/10/2026

### 1. Major Fix for Truncated Score Tags in Library
- **1.1. Adaptive `MeasureAllItems` collection strategy:** Replaced `ItemSizingStrategy="MeasureFirstItem"` with `MeasureAllItems` on the library's `CollectionView`. Previously, when the first score in the list had no tags, MAUI locked every item's height to the first item's reduced height (78px), squishing tags into flat lines without text.
- **1.2. Dynamic score card sizing:** Cards now dynamically adapt their height according to whether tags are present and the number of title lines, ensuring full visibility of tag badges, background colors, and labels.

---

## v2.8.2 — 18/10/2026

### 1. Restored Vertical Mobility for Annotation Bar
- **1.1. Dedicated drag handle `⠿` & gesture decoupling:** Added a tactile drag handle `⠿` at the leading edge of the annotation bar equipped with its own dedicated `PanGestureRecognizer`. Enables smooth, unrestricted vertical dragging without horizontal gesture interception from the tool scroll container.
- **1.2. Redundant drag surfaces:** Central empty spacing and the border itself also preserve vertical panning within display boundaries.

### 2. Tools Hub: Instant Dynamic Toggling & Layer Hierarchy
- **2.1. Real-time dynamic visual feedback:** Toggling any feature on or off (top score title, metronome, audio player, tuner, page indicator, annotations) immediately updates live on screen without waiting for the tools drawer to close.
- **2.2. Optimized layer ordering (Z-Index):** The tools drawer sits at the top foreground (`ZIndex="1100"`), while active tool components (`ZIndex="1005"`) render in front of the tap-outside backdrop (`ZIndex="998"`), ensuring immediate visibility.

### 3. Settings: Configurable "Quit" Navigation Tab
- **3.1. Navigation bar personalization:** Added an option under *Settings › Application Behavior* to toggle the visibility of the "Quit" tab in the main navigation bar (enabled by default).
- **3.2. Android gesture integration:** Users who rely on native Android back gestures can streamline their bottom navigation bar while preserving a direct one-tap exit button for users who prefer it.

---

## v2.8.1 — 18/10/2026

### 1. Fix for Score Tags Display in the Scores List
- **1.1. Restored `HorizontalStackLayout` container in score item cells:** Resolved a known .NET MAUI Android measurement issue where `FlexLayout` inside `CollectionView` item templates and `Auto` grid rows collapsed vertically, crushing tags into thin 4px strips without visible text.
- **1.2. Clean pill rendering and calibrated height:** Tags properly display with their standard 22px height, rounded corners, and centered text (`VerticalTextAlignment="Center"`).
- **1.3. Harmonized score selection list:** Applied the same reliable layout structure to the score picker (`ScoreSelectionPage`).

---

## v2.8.0 — 16/10/2026

### 1. Full Smartphone Compatibility (Zero Regressions / Zero Impact on Tablet Experience)
- **1.1. Non-Invasive Responsive Architecture via `OnIdiom`:** Systematic adoption of .NET MAUI's `OnIdiom` (`Phone` vs `Tablet`) to deliver targeted UI/UX optimizations on smartphones without modifying any dimensions, margins, font sizes, or layout alignments on tablets.
- **1.2. Annotation Toolbar in Mobile Portrait Orientation:**
  - Full restructuring of the annotation toolbar into a two-column layout (`Grid ColumnDefinitions="*, Auto"`).
  - Decoupled the `✕` close button into an outer, fixed right-aligned column: close button is always immediately visible and clickable on any phone width without requiring toolbar scrolling.
  - Sized tool buttons proportionally (`28x32` on phone vs `34x36` on tablet) and organized highlight, draw, and text palette overlays into compact 2-row palettes (`Orientation="{OnIdiom Phone=Vertical, Tablet=Horizontal}"`).
- **1.3. Screen Headers & Search Bar (`ScoresPage` & `SetlistsPage`):**
  - Compacted header buttons to `38x38` on smartphones (`50x50` on tablet) with streamlined margins and spacing, restoring over 80 pixels of horizontal width to the `SearchBar`.
- **1.4. Multi-Line Tag Chip Wrapping:**
  - Replaced rigid `HorizontalStackLayout` with an auto-wrapping `FlexLayout` (`Wrap="Wrap"`). Tag chips flow naturally onto multiple rows on small screens without horizontal clipping.
- **1.5. Lateral Alphabetical Fast-Scroller:**
  - Adjusted width (`22px` on phone vs `28px` on tablet) and score list right-margin, eliminating overlay conflicts with score text or thumbnails.
- **1.6. Responsive Modals, Overlays & Action Cards:**
  - Replaced fixed widths with fluid responsive cards (`HorizontalOptions="{OnIdiom Phone=Fill, Tablet=Center}"`, `WidthRequest="{OnIdiom Tablet=350/360/380}"`, adaptive `16px` margins).
  - Replaced fixed `HeightRequest` on modal dialog buttons with `MinimumHeightRequest` and breathing vertical padding, enabling natural word-wrapping for long action labels without ellipses or truncation.

### 2. Sheet Music Library: Rename Reliability & Reactivity
- **2.1. Property Change Notifications (INotifyPropertyChanged):** Added `OnPropertyChanged` notifications to `Title` and `Composer` on the `Score` model, ensuring instantaneous visual updates in collection views upon renaming.
- **2.2. Search Filter Synchronization on Rename:** Safely resets the active search query if the updated score title or composer no longer satisfies the filter term, preventing the score from disappearing unexpectedly after rename.

---

## v2.7.2 — 15/10/2026

### 1. Major Performance Optimization: Sheet Music Open Time (4x to 8x Faster)
- **1.1. Eliminated Cold Chromium/V8 WebView Startup Delay:** The `WebView` component (used solely as a non-native fallback) is no longer statically instantiated in `ViewerPage` XAML layout. It is now lazy-loaded on demand, completely preventing Android Chromium engine cold initialization (saving 1.5 to 2.5 seconds per score opening).
- **1.2. Bypassed Redundant PDF.js Asset Extraction:** Deprecated extraction of bundled PDF.js archives from APK to local cache during native score opening. PDF.js is now only unpacked if the native Android `PdfRenderer` is unavailable.
- **1.3. Reused Pre-indexed Page Count from SQLite:** Immediate reuse of `_score.PageCount` stored in SQLite rather than reopening and parsing the PDF file on disk, eliminating redundant blocking disk I/O (saving 200 to 400 ms).
- **1.4. Non-blocking Parallel Loading of Page Rotations & Metadata:** Individual page rotation preferences are now loaded in a background task instead of serializing and blocking the initial score view rendering.
- **1.5. In-Memory Render Cache Persistence Across Score Navigation:** Removed forced memory cache clearing (`PdfService.ClearMemoryCache()`) in `OnDisappearing()`. Rendered score pages stay in the LRU memory cache for instant (~0 to 50 ms) score reopening.

---

## v2.7.1 — 15/10/2026

### 1. Sheet Music Scanner: Rendering Mode Label Truncation Fix
- **1.1. Eliminated Vertical Text Clipping:** Removed the restrictive `HeightRequest="34"` constraint on the container border and applied proper breathing room (`Padding="10,2"`, `MinimumHeightRequest="44"`). The complete rendering filter label ("*Optimized B&W Score (High Contrast)*") now renders cleanly in full with all letter ascenders and descenders visible without cropping.
- **1.2. Tuner Dropdowns Padding & Height Optimization:** Adjusted minimum height constraints across the reference frequency (A4), target note, and register octave pickers to ensure flawless readability across all screen densities and DPI scaling factors.

---

## v2.7.0 — 15/10/2026

### 1. Sheet Music Photo Scanner (Tools Tab)
- **1.1. Full-Featured Integrated Scanning Module (`ScoreScannerPage`):** Take photos of physical sheet music directly using the camera or import images from the photo gallery/storage to immediately assemble and convert multi-page PDF scores.
- **1.2. Contrast Filter & Score Enhancement:** Real-time image processing (Optimized B&W Score mode that bleaches yellowed/shadowed paper backgrounds and sharpens musical staves for maximum readability, Grayscale mode, or Original Color).
- **1.3. Page-Level Tools:** Individual 90° clockwise page rotation, reordering via move up/down, and single-page deletion.
- **1.4. Direct Library Integration:** Title and composer entry, instant PDF compilation, SQLite storage, and prompt to immediately open the score in the sheet music viewer.

### 2. Tuner: Dropdown Selectors (ViewerPage)
- **2.1. Dropdown A4 Reference Pitch:** Replaced button row with a clean dropdown picker (`Picker`) offering 440 Hz (International Standard, default), 442 Hz (Symphonic Orchestra), 415 Hz (Baroque Music), and 432 Hz (Alternative Frequency).
- **2.2. Dropdown Reference Note:** Replaced horizontal buttons with a dropdown picker ("Auto Detection" by default, followed by all chromatic notes or instrument strings).
- **2.3. Dropdown Register (Octave):** Smooth dropdown picker (octaves 1 to 7, octave 4 selected by default).

### 3. Display Score Title at Top of Screen (ViewerPage)
- **3.1. Global Option in Settings:** Added "Show score title at the top" toggle switch under Sheet Music Settings (`SettingsScoresPage`, disabled by default).
- **3.2. Instant Control in Tools Drawer:** Added "Score Title" tile in the top-right tools drawer (`ViewerPage`) to toggle score title visibility on the fly for the current piece.
- **3.3. Discreet Floating Banner:** Displays centered at the top of the viewer with a semi-transparent dark pill background and sharp text without obstructing score reading.

### 4. Settings Menu Streamlining
- **4.1. Removed "Organization" Sub-menu:** Cleaned up intermediate section under Sheet Music Settings.
- **4.2. Direct Tag Management Access:** Moved "Manage tag list" directly to the root `SettingsPage`, immediately beneath "Sheet Music Settings".

### 5. Tag Design Harmonization
- **5.1. Unified Pill Badge Design in Tag Management (`TagsPage`):** Tags in the management screen now share the exact same rounded pill badge appearance (custom colors, bold white text) as the tags shown next to score titles in the library list.

---

## v2.6.5 — 15/10/2026

### 1. Tuner: Calibration Grid & Octave Selector Alignment Fix
- **1.1. Restored Visibility for All 4 Pitch Options:** Added explicit `Grid.Column="0"` to `"3"` for buttons and `Grid.Column="1"` for the subgrid. All 4 reference frequencies (`440 Hz`, `442 Hz`, `415 Hz`, and `432 Hz`) are now perfectly visible, aligned side-by-side to the right of the "Diapason :" label without any overlapping.
- **1.2. Octave Height Selector Alignment:** Adjusted the octave scroll container to `Grid.Column="1"` to avoid overlapping the "Hauteur :" label.

---

## v2.6.4 — 15/10/2026

### 1. Draggable Tuner Box & Touch Isolation
- **1.1. Freehand Repositioning:** Added a drag handle grip (`⠿ Move`) and complete pan gesture support (`PanGestureRecognizer`) allowing musicians to effortlessly reposition the tuner anywhere across the score during rehearsals.
- **1.2. Complete Touch Isolation (Anti Pass-Through):** Single and double taps within the tuner box are absorbed, preventing accidental sheet turns or central menu triggers while interacting with tuner controls.

### 2. A4 Reference Frequency Calibration
- **2.1. Seamless Pitch Switching:** Resolved command parameter parsing to ensure all 4 reference pitches (`440 Hz`, `442 Hz`, `415 Hz`, `432 Hz`) switch instantly with clear active visual styling.
- **2.2. Real-Time Pitch Recalculation:** Changing the reference frequency immediately recalculates all target note frequencies, cent deviations, and synthesized audio reference tones.

### 3. Note Register & Enhanced Chromatic Octave Control
- **3.1. Explicit Octave Height Display:** In Chromatic mode, the full 1 to 7 octave register selector is readily available, and each semitone button displays its concrete register (e.g., `Do 5 (C5)` or `Do 3 (C3)`).
- **3.2. Instant Visual & Audible Confirmation:** Selecting any note or octave immediately populates target labels (`C5`), solfège (`Do 5`), exact frequency (`523.3 Hz`), and synchronizes the sine wave tone generator.

### 4. Privacy Policy Update for Microphone Usage
- **4.1. Explicit `RECORD_AUDIO` Declaration:** Formally updated the privacy policy (English & French) detailing that microphone audio is processed strictly in volatile memory (RAM) for real-time fundamental pitch ($F_0$) calculation, with zero recording to storage and zero network transmission.

---

## v2.6.3 — 15/10/2026

### 1. Advanced Tuner: A4 Pitch Calibration
- **1.1. Quick Reference Frequency Selector:** Added 4 A4 reference pitch options above the gauge:
  - `440 Hz`: International standard concert pitch (default).
  - `442 Hz`: Symphony orchestra & modern ensemble frequency.
  - `415 Hz`: Baroque temperament & historical performance (half-step lower).
  - `432 Hz`: Alternative acoustic & Verdi tuning.
- **1.2. Dynamic Equal Temperament Recalculation:** Changing the reference frequency instantly updates target frequencies across all notes and strings, as well as the audio reference tone generator.

### 2. Universal Chromatic Mode: Manual Note & Octave Selection
- **2.1. Note Selection or Auto-Detection:** In Chromatic mode, users can leave `[Auto]` active or pick any of the 12 chromatic semitones (C, C♯, D, D♯, E, F, F♯, G, G♯, A, A♯, B).
- **2.2. Octave Selector (1 to 7):** When a specific chromatic note is picked, an octave bar (1 to 7) appears to lock in the exact target register (e.g. C5 at 523.25 Hz to verify instrument accuracy).
- **2.3. Synchronized Reference Tone:** The audio playback button synthesizes a pure sine wave at the exact frequency of the selected note and octave.

### 3. Visual 3-Color Gauge & Direction Advice
- **3.1. Precision Visual Feedback across 3 Distinct Zones:**
  - 🟢 **Green (≤ 4 cents):** "PERFECT! In Tune" with illuminated center mark.
  - 🟠 **Orange (5 to 15 cents):** Close pitch requiring fine adjustment ("▲ Slightly Flat - Tune Up" / "▼ Slightly Sharp - Tune Down").
  - 🔴 **Red (> 15 cents):** Noticeable deviation ("▲ Flat - Tighten / Tune Up" / "▼ Sharp - Loosen / Tune Down").
- **3.2. Stage Clarity & Immediate Reading:** The dynamic 5-zone track and moving needle provide instant, glanceable tuning advice under stage conditions.

---

## v2.6.2 — 14/10/2026

### 1. Annotation Bar: Streamlined UX & Padlock Removal
- **1.1. Padlock Removal:** Opening the annotation toolbar directly activates editing mode, while dismissing it via the close `✕` button automatically re-locks and safeguards all annotations against accidental touches.
- **1.2. Clutter-Free Toolbar:** Removing the padlock icon frees up horizontal space and simplifies the annotation experience for performing musicians.

### 2. Built-in Multi-Instrument Tuner
- **2.1. Dedicated Tools Hub Tile:** 5th interactive tile with a `🎛️` icon and live `ON` / `OFF` status badge in the floating tools drawer.
- **2.2. Support for 9 Instrument Tunings:** Universal Chromatic Tuner, Guitar (E A D G B E), 4-string Bass (E A D G), 5-string Bass (B E A D G), Violin (G D A E), Viola (C G D A), Cello (C G D A), Double Bass (E A D G), and Ukulele (G C E A).
- **2.3. Ergonomic String Selection & Auto-Detect:** Quick-tap pill buttons for targeted string tuning or automatic pitch identification.
- **2.4. Real-Time Pitch Detection:** Autocorrelation pitch algorithm calculating fundamental frequency $F_0$, cent deviation ($-50$ to $+50$), note name and solfège (Do to Si), octave, and live tuning advice (Tighten / Loosen / Perfect).
- **2.5. Explicit Microphone Control:** High-visibility toggle button ensures microphone access is only engaged when desired.
- **2.6. Reference Tone Generator:** Plays a smooth synthesized reference sine wave matching the target note's exact frequency.
- **2.7. Instant Dismiss:** Top-right `✕` button immediately closes the tuner and returns to the score without interrupting rehearsals or concerts.

---

## v2.6.1 — 14/10/2026

### 1. Tools Hub: Clarity & Page Numbers
- **1.1. Accurate Annotations Tile Renaming:** Changed "Annotations Bar" to "Annotations" across all 8 supported languages, clarifying that it toggles annotation drawing visibility on the score rather than the editing toolbar.
- **1.2. Interactive "Page Numbers" Tile:** Added a 4th action tile with a `📄` icon and dynamic `ON` / `OFF` status badge to quickly toggle the bottom-right page counter on or off.

### 2. Draggable Floating Metronome
- **2.1. Free Drag-and-Drop Positioning:** The metronome overlay can now be dragged anywhere across the screen via touch gestures (`PanGestureRecognizer`).
- **2.2. Smart Tap vs. Drag Differentiation:** A simple tap opens the tempo/volume modal, while panning smoothly glides the overlay without inadvertently opening settings.
- **2.3. Tactile Grip & High Contrast:** Includes a subtle `⠿` grip handle, a fine border, and a soft drop shadow ensuring readability over both light and dark scores.

### 3. Score Settings: Global Toolbox Icon Display Toggle
- **3.1. New Display Preference:** Added the "Show toolbox icon (top-right)" toggle in **Settings > Score Settings > Display** (disabled by default).
- **3.2. Permanent Hotspot Access:** Even when the visual icon is hidden for minimal aesthetics, the secret touch hotspot in the top-right corner remains fully functional.

---

## v2.6.0 — 14/10/2026

### 1. Tools Hub & Floating Action Drawer
- **1.1. Ergonomic Floating Drawer:** Reorganized primary tools (Metronome, Audio Player, Annotations) into a modern popover overlay with glassmorphic background, subtle drop shadow, and dismiss-on-outside-click behavior.
- **1.2. Interactive Activation Tiles with Real-Time State:** Each tool has a dedicated interactive tile with distinct visual indicators and live `ON` / `OFF` badges synchronized with the active score.
- **1.3. Dedicated Top-Right Touch Hotspot:** Permanent touch area (70×55 px) in the top-right corner to open the tools drawer instantly across all score viewports (native PDF or Images, whether zoomed or not).
- **1.4. Optional `[ 🛠️ ]` Button Display:** Per-score setting (`ShowToolsButton`) to show or hide the visual tool icon without ever disabling the top-right secret touch hotspot.
- **1.5. Balanced Score Screen Layout:** Relocated metronome overlay to the top-left corner and audio player to the top-right corner for clean, uncluttered reading.
- **1.6. Streamlined Central Menu:** Removed section 3 (tool switches) from the central menu, reducing dialog height and making core score management faster and lighter.

---

## v2.5.8 — 13/10/2026

### 1. Android 15 Edge-to-Edge Compliance & Deprecated API Resolution
- **1.1. Dedicated Android 15 Theme (`values-v35/styles.xml`):** Strict alignment with Android 15 guidelines with zero deprecated window color attributes, and native cutout display support (`android:windowLayoutInDisplayCutoutMode` set to `always`).
- **1.2. Removal of Deprecated Window Attributes:** Fully eliminated obsolete XML attributes `android:windowLightStatusBar` and `android:windowLightNavigationBar` across all themes.
- **1.3. Clean Dependency Graph (0 Warnings, 0 Errors):** Maintained broad backwards compatibility (minSdkVersion 21.0 / Android 5.0+) while resolving all NuGet transitive constraint warnings.
- **1.4. R8 Removal of Deprecated Calls:** Enforced `-assumenosideeffects` rules on `Window.setStatusBarColor` and `Window.setNavigationBarColor` to strip deprecated calls from DEX bytecode.
- **1.5. Absolute Runtime Stability Maintained:** Fully preserved the JNI bridge (.NET MAUI / Mono) with `-dontobfuscate` active, guaranteeing flawless, crash-free app startup.

---

## v2.5.7 — 13/10/2026

### 1. Runtime Stability Hotfix & JNI Bridge Restoration
- **1.1. Startup Crash Resolution:** Restored protection rules for all Java and AndroidX classes (`-dontobfuscate` active, explicit keep for `androidx.**` and `com.google.android.material.**`). The aggressive Java class renaming in v2.5.6 severed .NET MAUI's JNI resolution at runtime, causing fatal `ClassNotFoundException` errors on app startup.
- **1.2. Theme XML Hardening:** Restored `colorPrimaryDark` in `Maui.MainTheme` to guarantee stable inflation of MaterialComponents across all Android versions.
- **1.3. Regression-Free DEX Code Shrinking:** Preserved R8 code shrinking (`AndroidEnableCodeShrinking`) to strip dead classes and optimize memory without modifying essential JNI symbol names.

---

## v2.5.6 — 12/10/2026

### 1. Definitive Google Play Console & Android 15 Compliance
- **1.1. Effective R8 Obfuscation (DEX Code Shrinking):** Resolved the `-dontobfuscate` directive automatically injected by the .NET for Android SDK template (`proguard_xamarin.cfg`). Added an automated MSBuild build step (`_EnableR8Obfuscation`) to purge this flag prior to Dalvik/Dex compilation, combined with tailored R8 keep rules permitting class and member obfuscation on AndroidX and Google Material libraries (`allowobfuscation`, `allowoptimization`). Verified class renaming in `mapping.txt`, fulfilling Google Play Vitals' requirement (> 25% obfuscation threshold).
- **1.2. Complete Removal of Deprecated Window XML Attributes:** Fully eliminated `android:statusBarColor`, `android:navigationBarColor`, and `colorPrimaryDark` attributes from `styles.xml`. On Android 15 (SDK 35), edge-to-edge rendering is applied natively without conflicting with Google Play Console static linters.
- **1.3. Universal Edge-to-Edge Display & Display Cutout Handling:** Configured `android:windowLayoutInDisplayCutoutMode` to `shortEdges` in the application theme, ensuring seamless display coverage across notched, pinhole, and curved displays while preserving score reading comfort.
- **1.4. Native Crash Symbols Packaging:** Standardized generation and archiving of unstripped native shared libraries (`.so`) in `com.audiothor.musicscoremanager-v2.5.6-native-symbols.zip` for direct upload to Google Play Console native crash / ANR symbol tables.

---

## v2.5.5 — 11/10/2026

### 1. Google Play Standards & Android 15 Compliance
- **1.1. DEX Code Optimization & Obfuscation (R8):** Explicitly enabled code shrinking (`AndroidEnableCodeShrinking`) and the R8 compiler (`AndroidLinkTool=r8`) across Android Release builds (AAB/APK). Added a dedicated ProGuard/R8 configuration (`Platforms/Android/proguard.cfg`) preserving the .NET MAUI/Mono runtime, and automatically generating the `mapping.txt` obfuscation map (`AndroidCreateProguardMappingFile` / `AndroidEnableProguardMapping`), ensuring compliance well above the 25% obfuscation threshold required by Google Play Vitals.
- **1.2. Modern Edge-to-Edge Display Support:** Native invocation of `AndroidX.Activity.EdgeToEdge.Enable(this)` in `MainActivity.OnCreate()`, ensuring comprehensive edge-to-edge support on Android 15 (SDK 35+) and reliable backwards compatibility across earlier versions.
- **1.3. Deprecated Window Settings & APIs Cleanup:** Removed legacy opaque system bar configurations from `styles.xml`. Implemented transparent system bars (`android:statusBarColor` and `android:navigationBarColor` set to `@android:color/transparent`) with system contrast management (`windowLightStatusBar` and `windowLightNavigationBar`), conforming strictly to Android 15 windowing requirements.

---

## v2.5.4 — 10/10/2026

### 1. Dedicated Pedal Profiles per Setlist (`SetlistEditPage`, `ViewerPage`)
- **1.1. Pedal Profile Picker in Setlist Editor:** Added a new option under "Continuous Mode" in `SetlistEditPage`. By default, it uses the active pedal profile configured in general settings. Users can choose any configured profile (built-in factory presets or custom profiles) and save this choice for the setlist.
- **1.2. Priority Application During Performance Reading:** When reading scores from this setlist (`ViewerPage`), the specific profile configured for the setlist is automatically applied in place of the default profile. Foot pedal presses and MIDI triggers thus adapt directly to the specific repertoire.
- **1.3. Automatic Default Restoration:** Upon leaving or closing the score viewer, the temporary override profile is immediately cleared and the general settings default pedal profile is restored.
- **1.4. Seamless Database & Transfer Support:** Integrated persistent `PedalProfileId` field into the SQLite `Setlists` table (with automatic migration), full support in setlist duplication, package export/import (.msmsetlist), and Wi-Fi Direct sharing.

### 2. Pedal & MIDI Settings Clarity (`SettingsPedalsPage`)
- **2.1. Title Refinement:** Renamed "Active Pedal Profile" to "Default Active Pedal Profile" to clarify that this option represents the global baseline fallback profile when no specific profile is defined on a setlist.
- **2.2. International Translations:** Fully localized across all 8 supported languages (French, English, German, Spanish, Italian, Dutch, Polish, Portuguese).

---

## v2.5.3 — 09/10/2026

### 1. Accurate Annotation Alignment in 2-Page Landscape Mode (`ViewerPage`)
- **1.1. Coordinate Projection Calculation Fix (`PageToScreen` / `ScreenToPage`):** Fixed relative single-page width calculation (`pageWRel`) which was distorted in 2-page mode when handling odd terminal pages or layout transitions. Each page of a two-page spread now strictly maps to 50% of the spread canvas (`_canvasWRel / 2.0`), guaranteeing millimeter-precise alignment of annotations made in portrait mode when turning the device to 2-page landscape mode.
- **1.2. Orientation Change Race Condition Mitigation:** Synchronized actual layout dimensions immediately in `RenderPdfCurrentAsync` when computing canvas boundaries (`UpdateCanvasBounds`), eliminating any aspect-ratio mismatch and coordinate skew caused by stale portrait dimensions.

---

## v2.5.2 — 07/10/2026

### 1. Ultra-Smooth Scores Scrolling (Proposition 2)
- **1.1. Stabilized cell dimensions:** Set a uniform minimum cell height (`MinimumHeightRequest="78"`) in `ScoresPage.xaml`.
- **1.2. Complete tag visibility preserved:** All assigned tags remain visible, rendered with a lightweight native `HorizontalStackLayout` replacing the heavy multi-pass Flexbox engine.
- **1.3. Re-enabled `MeasureFirstItem` strategy:** Measures the first item once on launch and instantly recycles subsequent items at 60/120 fps without continuous height recomputations during scrolling.
- **1.4. Native Android RecyclerView cache tuning:** Configured a 25-item offscreen cache (`SetItemViewCacheSize(25)`) in `MauiProgram.cs` eliminating all scroll stutter even with 400+ scores.

### 2. Central Quick Menu Polish (`ViewerPage`)
- **2.1. Fixed bottom button clipping:** Adjusted internal padding and margins in `CentralMenuOverlay` and its scroll container. "✏️ Edit" and "📑 Assembly" action buttons now display complete rounded corners and ample bottom padding.

### 3. Score Opening Latency Optimization
- **3.1. SQLite Indexing on Audio Files:** Added `[Indexed]` on `ScoreId` foreign key in `ScoreAudioFile`, eliminating full table scans.
- **3.2. Removed redundant score re-fetching:** Stopped synchronous full database re-fetching in `OnAppearing` (since score metadata is already available), replacing it with targeted lightweight audio retrieval.
- **3.3. Lazy Loading for Annotations UI:** Deferred heavy sticker category and palette building until the user actually opens the annotation/sticker tools, speeding up initial PDF display.
- **3.4. Background Page Count Throttling:** Throttled asynchronous missing page count calculations in `ScoresPage` to prevent SQLite connection starvation when selecting a score.

---

## v2.5.1 — 07/10/2026

### 1. Central Quick Menu Polish (`ViewerPage`)
- **1.1. Removed redundant bottom "Close" button:** The modal already features an instant close cross `✕` in the top header.
- **1.2. Cleaner Metronome Row:** Removed the gear icon `⚙️` between "Show Metronome" and the On/Off switch for a streamlined, uniform layout matching the Audio and Annotations rows.

### 2. Improved Bottom Navigation Tab Bar Readability (`AppShell`)
- **2.1. Increased font size & contrast:** Slightly enlarged text size and bold emphasis for main tab labels (*Scores*, *Setlists*, *Tools*, *Settings*, *Quit*) for higher stage legibility.

### 3. Highlighter (Stabilo) Mode State Fix
- **3.1. Clean reset on modal close:** Fixed an issue where closing the highlighter options palette with the `✕` cross left the tool internally active, requiring the user to tap the highlighter icon twice to re-open it. Closing the overlay now cleanly resets the mode and toolbar button state.
- **3.2. Consistency:** Applied the same clean reset to draw and text option palettes.

---

## v2.5.0 — 07/10/2026
- [v2.4.9 — 07/10/2026](#v249-07102026)
- [v2.4.8 — 01/10/2026](#v248-01102026)
- [v2.4.7 — 28/09/2026](#v247-28092026)
- [v2.4.6 — 25/09/2026](#v246-25092026)
- [v2.4.5 — 23/09/2026](#v245-23092026)
- [v2.4.4 — 21/09/2026](#v244-21092026)
- [v2.4.3 — 19/09/2026](#v243-19092026)
- [v2.4.2 — 17/09/2026](#v242-17092026)
- [v2.4.1 — 16/09/2026](#v241-16092026)
- [v2.4.0 — 14/09/2026](#v240-14092026)
- [v2.3.0 — 30/09/2026](#v230-30092026)
- [v2.2.2 — 29/09/2026](#v222-29092026)
- [v2.2.1 — 29/09/2026](#v221-29092026)
- [v2.2.0 — 29/09/2026](#v220-29092026)
- [v2.1.13 — 29/09/2026](#v2113-29092026)
- [v2.1.12 — 25/09/2026](#v2112-25092026)
- [v2.1.11 — 22/09/2026](#v2111-22092026)
- [v2.1.10 — 22/09/2026](#v2110-22092026)
- [v2.1.9 — 22/09/2026](#v219-22092026)
- [v2.1.8 — 20/09/2026](#v218-20092026)
- [v2.1.7 — 20/09/2026](#v217-20092026)
- [v2.1.6 — 19/09/2026](#v216-19092026)
- [v2.1.5 — 18/09/2026](#v215-18092026)
- [v2.1.4 — 18/09/2026](#v214-18092026)
- [v2.1.3 — 18/09/2026](#v213-18092026)
- [v2.1.2 — 17/09/2026](#v212-17092026)
- [v2.1.1 — 17/09/2026](#v211-17092026)
- [v2.1.0 — 17/09/2026](#v210-17092026)
- [v2.0.4 — 13/09/2026](#v204-13092026)
- [v2.0.3 — 13/09/2026](#v203-13092026)
- [v2.0.2 — 12/09/2026](#v202-12092026)
- [v2.0.1 — 11/09/2026](#v201-11092026)
- [v2.0.0 — 10/09/2026](#v200-10092026)
- [v1.9.8.0 — 08/09/2026](#v1980-08092026)

---

## v2.5.0 — 07/10/2026

### 1. Complete Redesign of Bluetooth Pedals & MIDI Events Management
- **1.1. Removal of deprecated sections:** Completely eliminated the legacy diagnostic tester and accordion shortcuts list from the main settings to streamline the UI.
- **1.2. Preserved Stage Safety:** Kept the "Stage Security & Sensitivity" section intact with anti-double page turn cooldown (300 to 800 ms) and long press threshold slider.
- **1.3. Universal Profile System:**
  - Preserved and enhanced all factory presets (PageFlip Dragonfly, Firefly, Butterfly, AirTurn Duo/Quad 500, Donner, Joyo, Harley Benton, iRig BlueTurn, Coda STOMP, etc.).
  - **Unrestricted Customization:** Users can directly modify built-in hardware presets without being required to create a new profile.
  - **Profile Description & Comments:** Added custom description field for hardware notes and physical switch advice (e.g., REPEAT OFF switch, Mode 3 on PageFlip Dragonfly).
  - 1-click profile creation prompting for a name and transitioning immediately to edit mode.
  - Profile deletion and factory defaults restoration.

### 2. Granular Pedal & Button Management (`PedalProfileEditPage`)
- **2.1. Three intuitive operations:**
  - **Add pedal / button:** Prompts for custom label (e.g., "Left Pedal", "Button 1"), then opens configuration page.
  - **Edit pedal:** Edit selected button parameters via dedicated configuration page.
  - **Delete pedal:** Directly remove button binding from profile.
- **2.2. Polished Summary Cards:** Displays button label, captured signal badge, press type badge (Simple vs Long), and mapped action.

### 3. Dedicated Pedal Button Configuration (`PedalButtonConfigPage`)
- **3.1. Button Label:** Custom name / role entry.
- **3.2. Live Signal Auto-Detection:** Real-time Bluetooth HID and MIDI listener capturing raw code (Hex/Dec) and key name with green flash confirmation.
- **3.3. Press Type Selection:** Seamless choice between "⚡ Simple Press" and "⏱️ Long Press".
- **3.4. 13 Strict Stage Actions:**
  1. *Previous page*
  2. *Next page*
  3. *Go to beginning of piece*
  4. *Go to end of piece*
  5. *Previous bookmark*
  6. *Next bookmark*
  7. *Go to beginning of previous setlist song*
  8. *Go to beginning of next setlist song*
  9. *Open setlist songs menu (top drawer)*
  10. *Toggle night mode (future implementation)*
  11. *Zoom +*
  12. *Zoom -*
  13. *Toggle annotations visibility*
- **3.5. Viewer Execution:** Full wiring of all new actions in `ViewerPage` (step zoom, toggle annotations drawing, setlist drawer toggle).

---

## v2.4.9 — 07/10/2026

### 1. Tag Display Bug Fix ("Untagged first" sort)
- **1.1.** Fixed an issue where sorting scores by "Untagged first" in the Scores menu caused all tag badges to disappear across the entire list.
- **1.2.** Replaced fixed item measurement `ItemSizingStrategy="MeasureFirstItem"` with `ItemSizingStrategy="MeasureAllItems"` in the scores `CollectionView`, ensuring dynamic sizing for each score item.
- **1.3.** Added the reactive `HasTags` property and `INotifyPropertyChanged` notification on the `Score` model to bind tag visibility dynamically.

### 2. Page Bookmark / Marker System
- **2.1.** **On/Off Page Toggle:** Added an On/Off toggle in the central viewer menu (default: Off) to place a unique marker on the current page.
- **2.2.** **Discreet and Modern Visual Marker:** Discreet `🔖` page badge positioned in the top-left corner of the score view with automatic alphabetical uppercase naming (`A`, `B`, `C`...).
- **2.3.** **Interactive Dialog Modal:** Tapping the bookmark opens a modern dialog allowing:
  - Renaming the marker (1 to 3 characters max, unique within the score).
  - Deleting the marker from the page.
  - Navigating to the previous or next marker.
  - Viewing all bookmarks defined on the score to jump directly to any marked page.
- **2.4.** **Bluetooth Pedal & MIDI Support:** Added two new pedal actions `NextBookmark` and `PreviousBookmark` for hands-free navigation between markers.
- **2.5.** **SQLite Persistence:** Created the `ScoreBookmark` table with automatic cascade deletion when a score is deleted.

### 3. Viewer Central Menu Ergonomic Redesign
- **3.1.** **Instant Priority Access:** Added a top fixed header with immediate access to "🏠 Home" and "✕ Close" buttons without any scrolling.
- **3.2.** **Grouped Card Layout:**
  - *Bookmark Card:* Marker toggle and Previous/Next navigation buttons.
  - *Display & Navigation Card:* Quick buttons for rotation (+90°), zoom reset (100%), direct page jump, and rotation scope switches.
  - *Tools & Modules Card:* Toggles for metronome (with ⚙️ direct settings button), audio player, and annotations.
  - *Score Management Card:* Edit score and PDF assembly buttons.
- **3.3.** **Adaptive Sizing:** Compact auto-sized menu height avoiding unnecessary scrollbars on desktop/tablet while ensuring smooth scrolling on mobile in landscape mode.

---

## v2.4.8 — 01/10/2026

### 1. Modern Metronome Settings Dialog
- **1.1.** Sleek modern settings dialog for metronome tempo and visual/audio options.
- **1.2.** Sound volume control per score with slider and persistence.
- **1.3.** Removed camera and location Android permissions.

---

## v2.4.7 — 28/09/2026

### 1. Dialog Design Overhaul
- **1.1.** Modern visual styling and smooth animations for import dialogs and system messages.

---

## v2.4.6 — 25/09/2026

### 1. Mobile Responsive Annotation Toolbar
- **1.1.** Responsive adaptation of annotations, pencil, highlighter, and sticker toolbars in portrait and landscape modes.

---

## v2.4.5 — 23/09/2026

### 1. Import Preferences
- **1.1.** Default import mode choice (Local copy vs External link) with persistent preference.

---

## v2.4.4 — 21/09/2026

### 1. Cloud & Drive Import Robustness
- **1.1.** Compatibility improvements for importing scores directly from Google Drive and cloud providers.

---

## v2.4.3 — 19/09/2026

### 1. Central Menu Compactness
- **1.1.** Optimized height without vertical stretching on large screens.

---

## v2.4.2 — 17/09/2026

### 1. Sticker Usability & Documentation
- **1.1.** Sticker visual enhancements and documentation updates.

---

## v2.4.1 — 16/09/2026

### 1. Annotation Options Toolbar
- **1.1.** Compact color palette and brush size selector for drawings and highlighters.

---

## v2.4.0 — 14/09/2026

### 1. Mobile Annotations & Page Number Toggle
- **1.1.** Complete annotation support (pencil, highlighter, stickers).
- **1.2.** Double-tap quick actions and page number visibility toggle.

---

## v2.3.0 — 30/09/2026

### 1. Custom Favorite Stickers Ordering
- **1.1.** **Custom Favorite Reordering:** Added drag-and-drop / Move Up / Move Down controls in annotation settings (`SettingsAnnotationsPage`).
- **1.2.** **Tailored Ergonomics:** Easily reorder frequently used musical stickers to suit personal performance habits.
- **1.3.** **Database Persistence:** Saved order in SQLite database (`FavoriteSticker.OrderIndex`) applied instantly to the viewer toolbar.
- **1.4.** **Google Play Store Assets:** Added official promotional graphics (high-res icon, 1024x500 feature graphic, and 8 key feature screenshots).

---

## v2.2.2 — 29/09/2026

### 1. Alphabetical Index Velocity & Smooth Scroll-To-Top
- **1.1.** **Instant A-Z Navigation:** Optimized scroll position computation for pixel-perfect alignment to the first matching score.
- **1.2.** **Floating Action Button (Scroll-To-Top):** Smooth and immediate scrolling back to the library start without visual stutter.

---

## v2.2.1 — 29/09/2026

### 1. Alphabetical Index Responsiveness Fixes
- **1.1.** **Elimination of Scroll Jumps:** Resolved jumpy behavior when quickly tapping outer letters (A, W, Z).
- **1.2.** **Accented Title Targeting:** Full support for accented letters and special characters in indexation calculations.

---

## v2.2.0 — 29/09/2026

### 1. Absolute Fluidity on Large Libraries (300+ scores)
- **1.1.** **High-Performance Virtualization:** Ultra-fast rendering of score collections without UI lag, even with hundreds of imported files.
- **1.2.** **Lateral A-Z Alphabetical Index Bar:** Quick touch-and-drag index on the right edge of the screen to jump directly to any letter.
- **1.3.** **Floating Scroll-To-Top Button:** Elegant floating action button appearing on scroll to return to top in one tap.
- **1.4.** **Dedicated Settings Toggle:** Preference to enable or disable the alphabetical index bar in Score Settings.

---

## v2.1.13 — 29/09/2026

### 1. Highlighter Precision & Elimination of Touch Artifacts
- **1.1.** **Highlighter Rendering:** Refined highlighter drawing engine preserving optical clarity and transparency over music staves.
- **1.2.** **Touch Artifact Elimination:** Completely removed residual dots caused by short touch contacts when activating drawing tools.

---

## v2.1.12 — 25/09/2026

### 1. Advanced Setlist Management & Default Sorting
- **1.1.** **Configurable Default Sort:** Added default setlist sorting options in settings (by name, concert date, or creation date).
- **1.2.** **Automatic Relegation of Past Setlists:** Option to move completed/past events to the bottom of the list.
- **1.3.** **Clear Visual Distinction:** Highlighting active setlists while dimming past performances.

---

## v2.1.11 — 22/09/2026

### 1. Multilingual Harmonization & General Stability
- **1.1.** **I18n Translation Fixes:** Full translations across backup dialogs, Wi-Fi Direct transfers, and pedal modules in all 8 languages.
- **1.2.** **Rendering Engine Robustness:** Hardened lifecycle handling during rapid switching between scores.

---

## v2.1.10 — 22/09/2026

### 1. Memory Management & Performance Optimizations
- **1.1.** **RAM Cache Management:** Cleaned up image buffers and memory streams during long rehearsal sessions.
- **1.2.** **Application Resilience:** Safe handling of potential edge-case navigation exceptions.

---

## v2.1.9 — 22/09/2026

### 1. Complete Multilingual Internationalization (i18n)
- **1.1.** **8 Supported Languages:** Native translations in French 🇫🇷, English 🇬🇧, German 🇩🇪, Spanish 🇪🇸, Italian 🇮🇹, Polish 🇵🇱, Dutch 🇳🇱, and Portuguese 🇵🇹.
- **1.2.** **Comprehensive Coverage:** Translated menus, application preferences, musical sticker categories, import prompts, and About page.
- **1.3.** **Instant Hot-Switch:** Dynamic language switching in settings with immediate UI update without app restart.

---

## v2.1.8 — 20/09/2026

### 1. Keep Screen Awake During Reading
- **1.1.** **"Keep Screen Awake" Option:** Prevents the device screen from sleeping while reading a score.
- **1.2.** **Organization Menu Rename:** Clarified settings navigation labels for an intuitive user experience.

---

## v2.1.7 — 20/09/2026

### 1. Streamlined Tag Management
- **1.1.** **Tags Module in Tools:** Centralized tag creation, renaming, color picking, and deletion in the Tools menu.
- **1.2.** **Direct Shortcut from Score Settings:** Instant access to global tag management without losing score editing context.

---

## v2.1.6 — 19/09/2026

### 1. Dynamic On/Off Annotations Overlay
- **1.1.** **Quick Visibility Toggle:** Instant show/hide toggle for annotations in the viewer central menu to view original or annotated score.
- **1.2.** **Per-Score Preference:** Set default annotation visibility per score in the score editing page.

---

## v2.1.5 — 18/09/2026

### 1. Audio Pre-Roll & Synchronized Metronome Pre-Count
- **1.1.** **High-Precision Pre-Count:** Synchronized visual and audible metronome countdown (1 to 4 bars) before backing track playback.
- **1.2.** **Systematic Pre-Count on Resume:** Re-triggers the countdown on resume after pause for perfect rhythm alignment.

---

## v2.1.4 — 18/09/2026

### 1. Floating Movable Audio Player
- **1.1.** **Movable Mini Player:** Draggable backing track audio player that can be repositioned anywhere without blocking notes.
- **1.2.** **Auto-Enable Setting:** Option to automatically load and start audio playback when opening a score.
- **1.3.** **Reactive Menu Control:** Direct audio switch in the viewer central menu.

---

## v2.1.3 — 18/09/2026

### 1. Reliable Shell Navigation to PDF Assembler
- **1.1.** **Race Condition Elimination:** Hardened MAUI Shell routing when navigating to the PDF assembler and splitter tool.

---

## v2.1.2 — 17/09/2026

### 1. Anti-Fast-Page-Turn Protection & Pedal Ergonomics
- **1.1.** **Cooldown / Anti-Bounce Protection:** Configurable debounce delay (200 ms to 1000 ms) preventing accidental double page turns.
- **1.2.** **Collapsible Pedal Shortcuts Accordion:** Streamlined settings interface with expandable sections per function.

---

## v2.1.1 — 17/09/2026

### 1. Customizable Dynamic Subtitles
- **1.1.** **Draggable Subtitle Elements:** Choose and reorder elements displayed under score title (composer, key, tempo, tags, page count).
- **1.2.** **Landscape Optimization:** Clean metadata presentation without text overlapping in horizontal orientation.

---

## v2.1.0 — 17/09/2026

### 1. Ultra-Fast Native PDF Rendering Engine
- **1.1.** **Hardware Native Rendering:** Direct integration with Android `PdfRenderer` and Windows `Windows.Data.Pdf` for 3x faster page loading.
- **1.2.** **Two-Page Landscape Mode:** Display two pages side by side in landscape mode with synchronized page flipping.
- **1.3.** **Dynamic RAM Caching:** Smart pre-caching of adjacent pages for perceived 0 ms page turn delay.

---

## v2.0.4 — 13/09/2026

### 1. Secure Image Import & Setlist Enhancements
- **1.1.** **Modal Conversion Dialog:** Clear dialog guiding users to convert photos and sheet music images to PDF.
- **1.2.** **Multi-Tag Filtering:** Cross-tag search when adding scores to a setlist.
- **1.3.** **Duplicate Scores in Setlists:** Support for adding the same score multiple times (for encores or repeated pieces).

---

## v2.0.3 — 13/09/2026

### 1. Robust Image-to-PDF Conversion
- **1.1.** **Safe Temporary Paths:** Resolved file access errors when converting images from external apps or photo galleries.
- **1.2.** **Friendly Prompts:** Rephrased import prompts with clear, reassuring guidance.

---

## v2.0.2 — 12/09/2026

### 1. Proactive Image Conversion Prompts
- **1.1.** Automatic detection of image formats (PNG, JPEG, WebP) upon import with instant prompt to convert to standardized PDF.

---

## v2.0.1 — 11/09/2026

### 1. Setlist Live Progress Drawer Refinements
- **1.1.** **Progress Color Coding:** Clear distinction between completed songs, current song, and upcoming songs.
- **1.2.** **Auto-Centering:** Automatically keeps the active score centered in the drawer.
- **1.3.** **Overlay Toggle:** Option to display or hide the setlist progress bar based on performance needs.

---

## v2.0.0 — 10/09/2026

### 1. Major Stage Experience Overhaul (Setlist Live Mode)
- **1.1.** **Setlist Live Progress Drawer:** Retractable top drawer in the viewer showing the full concert set without leaving the score.
- **1.2.** **Direct Touch Navigation:** Tap any song in the drawer to switch to it instantly during rehearsals or live shows.

---

## v1.9.8.0 — 08/09/2026

### 1. Bluetooth Pedals & MIDI Controller Support
- **1.1.** **Live Monitor:** Real-time display of incoming Bluetooth keypresses and MIDI events (Control Change, Program Change, Note On).
- **1.2.** **Pre-configured Hardware Profiles:** Ready-to-use profiles for AirTurn (Duo 500, QUAD 500, PEDpro), PageFlip (Firefly, Butterfly, Dragonfly), Coda STOMP, Donner, Joyo, Harley Benton, iRig BlueTurn, and standard keyboards.
- **1.3.** **Custom Profiles:** Create, duplicate, rename, and delete personalized pedal mappings for any device.
- **1.4.** **Short Press / Long Press Dual Actions:** Assign distinct actions for short and long presses per pedal, with adjustable sensitivity (200 ms to 1000 ms).
- **1.5.** **Full Musical Action Palette:** Next/Previous page, Next/Previous score, Metronome On/Off, Audio play/pause, 100% zoom, direct page jump, central menu, and annotation lock.

