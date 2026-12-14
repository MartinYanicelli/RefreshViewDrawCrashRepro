# RefreshView draw-pass crash repro (.NET MAUI, Android)

On Android, `RefreshView` runs its `Command` synchronously from `SwipeRefreshLayout`'s refresh callback, and AndroidX invokes that callback at the end of the spinner animation, while the view tree is being drawn. If the command changes the children of a layout that is in the middle of drawing, and that layout has another child after the one being drawn, the app crashes with:

```text
java.lang.NullPointerException: Attempt to read from field 'int android.view.View.mViewFlags' on a null object reference
  at android.view.ViewGroup.dispatchDraw(ViewGroup.java)
```

## Versions

- .NET MAUI 10.0.110 (pinned with `MauiVersion` in the project file). Also reproduced with 10.0.130 (`-p:MauiVersion=10.0.130`).
- .NET MAUI 11.0.20 on `net11.0-android`, with the .NET 11 SDK:

  ```sh
  dotnet build -f net11.0-android -t:Install -p:TargetFrameworks=net11.0-android -p:MauiVersion=11.0.20
  ```

- Android, tested on an Android 16 (API 36) emulator.

## The app

- `App.CreateWindow` returns `new Window(new MainPage())` (no Shell, no DI, no XAML for the page).
- `MainPage` has a `Grid` with two children: a `RefreshView` (wrapping a `CollectionView`) and a `Label`.
- The `RefreshView.Command` does what a state container does when a refresh starts: before its first `await`, it replaces the `Grid`'s children with a "Loading..." label (`Children.Clear()` and `Add()`). After 2 seconds it puts the original children back.
- The **Second child after the RefreshView** switch (on by default) adds or removes the `Label`. With it off, the `RefreshView` is the only child of the `Grid` (control).
- The command writes a line to logcat, so you can see it ran:

  ```sh
  adb logcat | grep RefreshRepro
  ```

## Steps

1. Build and deploy to an Android device or emulator:

   ```sh
   dotnet build -f net10.0-android -t:Install
   ```

2. Open the app and pull down the list.
3. Control: reopen the app, turn the switch off and pull down the list several times.

## Results

| Variant | Result |
| --- | --- |
| Second child after the `RefreshView` (default) | Crash on the first pull, `NullPointerException` in `ViewGroup.dispatchDraw` |
| `RefreshView` as the only child (switch off) | 3 of 3 pulls refresh normally |

Same results with MAUI 10.0.110, 10.0.130 and 11.0.20.
