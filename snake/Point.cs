using System;
using System.Collections.Generic;
using System.Text;

namespace snake
{
    public struct Point
    {
        public int X;
        public int Y;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static bool operator ==(Point a, Point b) => a.X == b.X && a.Y == b.Y;

        public static bool operator !=(Point a, Point b) => !(a == b);

        public override bool Equals(object obj) => obj is Point other && this == other;

        public override int GetHashCode() => (X, Y).GetHashCode();
    }
}
