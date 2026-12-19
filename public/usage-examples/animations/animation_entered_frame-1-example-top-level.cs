using SplashKitSDK;
using static SplashKitSDK.SplashKit;

// Open the window for the usage example
OpenWindow("Animation Frame Tracker", 800, 500);

AnimationScript frameScript = LoadAnimationScript("FrameCycle", "frame_cycle.txt");
Animation frameAnimation = CreateAnimation(frameScript, "Cycle");

bool enteredNewFrame = false;
int frameNoticeCountdown = 0;
int currentFrame = 0;

while (!QuitRequested())
{
    ProcessEvents();
    UpdateAnimation(frameAnimation);

    enteredNewFrame = AnimationEnteredFrame(frameAnimation);
    currentFrame = AnimationCurrentCell(frameAnimation);

    // Keep the triggered message visible long enough to be noticed.
    if (enteredNewFrame)
    {
        frameNoticeCountdown = 30;
    }
    else if (frameNoticeCountdown > 0)
    {
        frameNoticeCountdown--;
    }

    ClearScreen(ColorWhite());
    DrawText("Animation Frame Tracker", ColorBlack(), 270, 60);
    DrawText("The highlighted circle shows the current animation frame.", ColorBlack(), 175, 100);

    FillCircle(ColorGray(), 160, 240, 50);
    FillCircle(ColorGray(), 320, 240, 50);
    FillCircle(ColorGray(), 480, 240, 50);
    FillCircle(ColorGray(), 640, 240, 50);

    if (currentFrame == 0)
    {
        FillCircle(ColorBlue(), 160, 240, 50);
    }
    else if (currentFrame == 1)
    {
        FillCircle(ColorBlue(), 320, 240, 50);
    }
    else if (currentFrame == 2)
    {
        FillCircle(ColorBlue(), 480, 240, 50);
    }
    else if (currentFrame == 3)
    {
        FillCircle(ColorBlue(), 640, 240, 50);
    }

    DrawText("Frame 1", ColorBlack(), 130, 310);
    DrawText("Frame 2", ColorBlack(), 290, 310);
    DrawText("Frame 3", ColorBlack(), 450, 310);
    DrawText("Frame 4", ColorBlack(), 610, 310);

    if (frameNoticeCountdown > 0)
    {
        DrawText("A new animation frame was entered!", ColorGreen(), 245, 390);
    }
    else
    {
        DrawText("Waiting for the next frame...", ColorBlack(), 275, 390);
    }

    RefreshScreen(60);
}

FreeAnimation(frameAnimation);
FreeAnimationScript(frameScript);
CloseAllWindows();