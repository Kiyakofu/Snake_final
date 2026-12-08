using System;
using System.Collections.Generic;
using System.Text;

namespace snake
{
    public interface IFood : IDrawable
    {
        Point Position { get; }
        void Respawn(int maxWidth, int maxHeight, IReadOnlyList<Point> occupiedPositions);
    }

}
