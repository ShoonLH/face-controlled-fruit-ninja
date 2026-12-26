# Face-controlled Fruit Catcher

A Windows Forms camera-controlled fruit-catching coursework game. Use face position to move the basket, catch 20 fruit to win, and avoid misses. Each round begins with four lives. The source copy includes original newly generated fruit and basket artwork.

## Run on Windows

1. Install compatible Windows Forms build tooling with .NET Framework 4.5 targeting support and a supported webcam.
2. Open the source solution at [src/MYFACE.sln](src/MYFACE.sln) and restore its NuGet packages (EmguCV 3.1.0.1, OpenTK and ZedGraph).
3. Supply the authorized local FaceRecognition.dll and its required cascade resources following [local dependency instructions](local-dependencies/README.md). No compiled tracking library or enrolled face images are distributed here.
4. Build the solution, start the game and allow camera access. Select PLAY to begin. Close the application after use.

The existing external face-position library is retained. Its source is unavailable and public redistribution has not been authorized. The unused identity enrollment form is excluded; the game code does not intentionally save webcam images. Actual camera behavior and release of native resources require verification on Windows.

## Round checks

The state class is shared with the desktop application. With .NET 10 SDK, run:

```sh
dotnet run --project tests/RoundChecks.csproj
```

Checks cover initialization, scoring, winning, missed fruit, terminal state, and restart. These are state-machine checks and do not replace native Windows, rendering or webcam testing. The game assets are independent preview artwork; review third-party package redistribution notices.
