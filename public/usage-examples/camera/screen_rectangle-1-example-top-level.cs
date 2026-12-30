using SplashKitSDK;
using static SplashKitSDK.SplashKit;

OpenWindow("Screen Rectangle", 640, 480);

Rectangle screen = ScreenRectangle();

ClearScreen(ColorWhite());

FillRectangle(
    ColorLightBlue(),
    screen.X,
    screen.Y,
    screen.Width,
    screen.Height
);

DrawRectangle(
    ColorDarkBlue(),
    screen.X,
    screen.Y,
    screen.Width,
    screen.Height
);

DrawText(
    "screen_rectangle() represents the current window area",
    ColorBlack(),
    30,
    40
);

DrawText(
    "Window size: " + screen.Width + " x " + screen.Height,
    ColorBlack(),
    30,
    75
);

RefreshScreen();

Delay(4000);

CloseAllWindows();
