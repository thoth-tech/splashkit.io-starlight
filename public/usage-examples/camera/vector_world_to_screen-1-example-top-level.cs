using SplashKitSDK;
using static SplashKitSDK.SplashKit;


OpenWindow(
    "World Point to Screen Position",
    800,
    600
);

// Position the camera away from the origin so the translation is visible.
MoveCameraTo(150, 100);

Point2D worldPoint = PointAt(500, 350);
Vector2D worldToScreen = VectorWorldToScreen();

// Apply the returned vector to map the world point onto the screen.
Point2D screenPoint = PointAt(
    worldPoint.X + worldToScreen.X,
    worldPoint.Y + worldToScreen.Y
);

DrawingOptions screenOptions = OptionToScreen();

while (!QuitRequested())
{
    ProcessEvents();
    ClearScreen(Color.White);

    // Draw the world point normally so it is affected by the camera.
    FillCircle(
        Color.Blue,
        worldPoint.X,
        worldPoint.Y,
        30
    );

    // Draw the calculated screen point without applying the camera again.
    DrawCircle(
        Color.Red,
        screenPoint.X,
        screenPoint.Y,
        40,
        screenOptions
    );

    DrawText(
        "Vector World To Screen",
        Color.Black,
        20,
        20,
        screenOptions
    );

    DrawText(
        "Camera position: (150, 100)",
        Color.Black,
        20,
        55,
        screenOptions
    );

    DrawText(
        "World point: " + PointToString(worldPoint),
        Color.Black,
        20,
        85,
        screenOptions
    );

    DrawText(
        "Translation vector: "
            + VectorToString(worldToScreen),
        Color.Black,
        20,
        115,
        screenOptions
    );

    DrawText(
        "Calculated screen point: "
            + PointToString(screenPoint),
        Color.Black,
        20,
        145,
        screenOptions
    );

    DrawText(
        "The matching circles confirm the coordinate conversion.",
        Color.Black,
        20,
        175,
        screenOptions
    );

    RefreshScreen(60);
}

CloseAllWindows();
