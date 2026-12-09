#include "splashkit.h"

int main()
{
    string image_url =
        "https://programmers.guide/resources/code-examples/part-0/earth.png";

    // Download the bitmap from the web server
    bitmap earth = download_bitmap("Earth", image_url, 443);
    const bool bitmap_loaded = bitmap_valid(earth);
    const string status = bitmap_loaded
        ? "Bitmap downloaded from the internet"
        : "Could not download or load the bitmap.";

    open_window("Downloaded Bitmap", 700, 500);

    while (!quit_requested())
    {
        process_events();

        clear_screen(color_white());

        draw_text(
            status,
            color_black(),
            170,
            40
        );

        if (bitmap_loaded)
        {
            draw_bitmap(earth, 220, 100);
        }

        refresh_screen(60);
    }

    close_all_windows();

    return 0;
}