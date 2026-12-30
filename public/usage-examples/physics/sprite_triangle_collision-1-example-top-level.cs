using SplashKitSDK;
using static SplashKitSDK.SplashKit;

OpenWindow("Move the Sprite into the Triangle", 800, 600);

// Prepare the generated bitmap pixels for collision testing
Bitmap spriteBitmap = CreateBitmap("blue square", 40, 40);
ClearBitmap(spriteBitmap, ColorBlue());
SetupCollisionMask(spriteBitmap);
Sprite testSprite = CreateSprite(spriteBitmap);

Triangle collisionArea = TriangleFrom(400, 120, 650, 500, 150, 500);
Point2D mouseLocation;
string statusText;
Color triangleColor;

while (!QuitRequested())
{
    ProcessEvents();

    // Let the user test the triangle area by moving the sprite
    mouseLocation = MousePosition();
    SpriteSetPosition(testSprite, mouseLocation);

    if (SpriteTriangleCollision(testSprite, collisionArea))
    {
        triangleColor = ColorGreen();
        statusText = "Collision detected!";
    }
    else
    {
        triangleColor = ColorRed();
        statusText = "No collision detected.";
    }

    ClearScreen(ColorWhite());
    FillTriangle(triangleColor, collisionArea);
    DrawSprite(testSprite);
    DrawText("Move the blue sprite into the triangle", ColorBlack(), 20, 20);
    DrawText(statusText, ColorBlack(), 20, 50);
    RefreshScreen(60);
}

CloseAllWindows();
