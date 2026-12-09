using SplashKitSDK;
using static SplashKitSDK.SplashKit;

string imageUrl =
    "https://programmers.guide/resources/code-examples/part-0/earth.png";

// Download the bitmap from the web server
Bitmap earth = DownloadBitmap("Earth", imageUrl, 443);
bool bitmapLoaded = earth is not null && BitmapValid(earth);
string status = bitmapLoaded
    ? "Bitmap downloaded from the internet"
    : "Could not download or load the bitmap.";

OpenWindow("Downloaded Bitmap", 700, 500);

while (!QuitRequested())
{
    ProcessEvents();

    ClearScreen(ColorWhite());

    DrawText(
        status,
        ColorBlack(),
        170,
        40
    );

    if (bitmapLoaded && earth is not null)
    {
        DrawBitmap(earth, 220, 100);
    }

    RefreshScreen(60);
}

CloseAllWindows();