using System;
using System.Collections.Generic;
using System.Text;
using static System.Console;
namespace snake
{
    public class Board : IDrawable
    {
        public int Width { get; }
        public int Height { get; }

        public Board(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public bool IsWallCollision(Point point)
        {
            return point.X <= 0 || point.X >= Width - 1 || point.Y <= 0 || point.Y >= Height - 1;
        }

        public void Draw()
        {
            for (int x = 0; x < Width; x++)
            {
                SetCursorPosition(x, 0);
                Write("#");
                SetCursorPosition(x, Height - 1);
                Write("#");
            }

            for (int y = 0; y < Height; y++)
            {
                SetCursorPosition(0, y);
                Write("#");
                SetCursorPosition(Width - 1, y);
                Write("#");
            }
        }
    }
}
