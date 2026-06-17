using System.Drawing;

namespace MovieCatalog.Helpers
{
    public static class AppTheme
    {
        // Основные цвета (Кинопоиск)
        public static Color DarkBg = Color.FromArgb(26, 31, 46);        // #1A1F2E
        public static Color CardBg = Color.FromArgb(35, 40, 56);        // #232838
        public static Color CardHover = Color.FromArgb(45, 50, 70);     // #2D3246
        public static Color Orange = Color.FromArgb(255, 107, 0);       // #FF6B00
        public static Color OrangeDark = Color.FromArgb(200, 80, 0);    // #C85000
        public static Color BlueAccent = Color.FromArgb(0, 191, 255);   // #00BFFF
        public static Color White = Color.FromArgb(255, 255, 255);
        public static Color LightGray = Color.FromArgb(156, 163, 175);  // #9CA3AF
        public static Color MidGray = Color.FromArgb(75, 85, 100);      // #4B5564
        public static Color Green = Color.FromArgb(34, 197, 94);        // #22C55E
        public static Color Red = Color.FromArgb(239, 68, 68);          // #EF4444
        public static Color Gold = Color.FromArgb(234, 179, 8);         // #EAB308
        public static Color Shadow = Color.FromArgb(0, 0, 0, 80);

        // Шрифты
        public static Font FontTitle = new Font("Segoe UI", 20, FontStyle.Bold);
        public static Font FontSubtitle = new Font("Segoe UI", 14, FontStyle.Bold);
        public static Font FontNormal = new Font("Segoe UI", 10);
        public static Font FontSmall = new Font("Segoe UI", 9);
        public static Font FontBold = new Font("Segoe UI", 10, FontStyle.Bold);
        public static Font FontRating = new Font("Segoe UI", 16, FontStyle.Bold);
    }
}