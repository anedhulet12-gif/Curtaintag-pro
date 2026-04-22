using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CurtainTagPro
{
    public static class IconGenerator
    {
        public static BitmapSource CreateTagIcon()
        {
            return CreateVectorIcon("M2,2 L14,2 L30,18 L18,30 L2,14 Z M8,8 A2,2 0 1,1 8,7.99 Z", Colors.White, Color.FromRgb(0, 122, 204));
        }

        public static BitmapSource CreateSettingsIcon()
        {
            // Simple generic gear path approximation
            string path = "M16,2 A2,2 0 0,0 14,4 L14,6 A10,10 0 0,0 12,7 L10,5.5 A2,2 0 0,0 8,6 L6,8 A2,2 0 0,0 6.5,10 L8,12 A10,10 0 0,0 7,14 L5,14 A2,2 0 0,0 3,16 L3,18 A2,2 0 0,0 5,20 L7,20 A10,10 0 0,0 8,22 L6.5,24 A2,2 0 0,0 6,26 L8,28 A2,2 0 0,0 10,28.5 L12,27 A10,10 0 0,0 14,28 L14,30 A2,2 0 0,0 16,32 L18,32 A2,2 0 0,0 20,30 L20,28 A10,10 0 0,0 22,27 L24,28.5 A2,2 0 0,0 26,28 L28,26 A2,2 0 0,0 27.5,24 L26,22 A10,10 0 0,0 27,20 L29,20 A2,2 0 0,0 31,18 L31,16 A2,2 0 0,0 29,14 L27,14 A10,10 0 0,0 26,12 L27.5,10 A2,2 0 0,0 28,8 L26,6 A2,2 0 0,0 24,5.5 L22,7 A10,10 0 0,0 20,6 L20,4 A2,2 0 0,0 18,2 Z M16,11 A5,5 0 1,1 16,21 A5,5 0 1,1 16,11 Z";
            return CreateVectorIcon(path, Colors.White, Color.FromRgb(105, 105, 105));
        }

        public static BitmapSource CreateRefreshIcon()
        {
            // Simple generic refresh path approximation
            string path = "M16,4 A12,12 0 0,0 4.5,12 L1,12 L7,18 L13,12 L9.5,12 A8,8 0 0,1 16,8 A8,8 0 0,1 24,16 A8,8 0 0,1 16,24 A8,8 0 0,1 9.5,20 L6.5,23 A12,12 0 1,0 16,4 Z";
            return CreateVectorIcon(path, Colors.White, Color.FromRgb(40, 167, 69));
        }

        private static BitmapSource CreateVectorIcon(string pathData, Color strokeFillColor, Color bgColor)
        {
            int size = 32;
            DrawingVisual drawingVisual = new DrawingVisual();
            using (DrawingContext drawingContext = drawingVisual.RenderOpen())
            {
                // Background
                drawingContext.DrawRectangle(new SolidColorBrush(bgColor), null, new Rect(0, 0, size, size));

                // Path
                Geometry geometry = Geometry.Parse(pathData);
                drawingContext.DrawGeometry(new SolidColorBrush(strokeFillColor), new Pen(new SolidColorBrush(strokeFillColor), 1), geometry);
            }

            RenderTargetBitmap renderBitmap = new RenderTargetBitmap(
                size, size, 96, 96, PixelFormats.Pbgra32);
            renderBitmap.Render(drawingVisual);
            return renderBitmap;
        }
    }
}
