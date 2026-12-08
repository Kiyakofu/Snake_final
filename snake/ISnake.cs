using System;
using System.Collections.Generic;
using System.Text;

namespace snake
{
    public interface ISnake : IDrawable
    {
        Point Head { get; }
        IReadOnlyList<Point> Body { get; }
        void ChangeDirection(Direction dir);
        void Move();
        void Grow();
        bool CheckSelfCollision();
    }
}
