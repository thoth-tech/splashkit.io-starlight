using SplashKitSDK;

namespace DownloadBitmapExample
{
    public class Program
    {
        public static void Main()
        {
            string imageUrl =
                "https://programmers.guide/resources/code-examples/part-0/earth.png";

            // Download the bitmap from the web server
            Bitmap earth = SplashKit.DownloadBitmap(
                "Earth",
                imageUrl,
                443
            );
            bool bitmapLoaded = earth is not null && SplashKit.BitmapValid(earth);
            string status = bitmapLoaded
                ? "Bitmap downloaded from the internet"
                : "Could not download or load the bitmap.";

            Window window = new Window(
                "Downloaded Bitmap",
                700,
                500
            );

            while (!window.CloseRequested)
            {
                SplashKit.ProcessEvents();

                window.Clear(Color.White);

                window.DrawText(
                    status,
                    Color.Black,
                    170,
                    40
                );

                if (bitmapLoaded)
                {
                    earth?.Draw(220, 100);
                }

                window.Refresh(60);
            }

            window.Close();
        }
    }
}