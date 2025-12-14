

namespace MySnakeGame
{
    class Settings
    {

        public static int Width { get; set; }
        public static int Height { get; set; }

        public static string directions;

        public Settings()
        {
            Width = 15;
            Height = 15;
            directions = "down";
        }


    }
}
