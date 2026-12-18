#include "splashkit.h"
#include <string>


int main()
{
    open_window("Screen Rectangle", 640, 480);

    rectangle screen = screen_rectangle();

    int width = static_cast<int>(screen.width);
    int height = static_cast<int>(screen.height);

    std::string width_str = std::to_string(width);
    std::string height_str = std::to_string(height);


    clear_screen(COLOR_WHITE);

    fill_rectangle(COLOR_LIGHT_BLUE, screen);
    draw_rectangle(COLOR_DARK_BLUE, screen);

    draw_text(
        "screen_rectangle() represents the current window area",
        COLOR_BLACK,
        30,
        40
    );

    draw_text(
        "Window size: " + width_str + " x " + height_str,
        COLOR_BLACK,
        30,
        75
    );

    refresh_screen();
    delay(4000);

    close_all_windows();

    return 0;
}
