using System;
using System.Collections.Generic;
using System.Text;
using static System.Console;
namespace snake
{
    public class Snake : ISnake
    {
        private readonly List<Point> _body;
        private Direction _currentDirection;
        private bool _shouldGrow;

        public Point Head => _body[0];

        public IReadOnlyList<Point> Body => _body;

        public Snake(Point startPosition)
        {
            _currentDirection = Direction.Right;
            _body = new List<Point>
        {
            startPosition,
            new Point(startPosition.X - 1, startPosition.Y),
            new Point(startPosition.X - 2, startPosition.Y)
        };
        }

        public void ChangeDirection(Direction newDirection)
        {
            if (newDirection == Direction.Up && _currentDirection == Direction.Down) return;
            if (newDirection == Direction.Down && _currentDirection == Direction.Up) return;
            if (newDirection == Direction.Left && _currentDirection == Direction.Right) return;
            if (newDirection == Direction.Right && _currentDirection == Direction.Left) return;

            _currentDirection = newDirection;
        }

        public void Move()
        {
            Point newHead = _currentDirection switch
            {
                Direction.Up => new Point(Head.X, Head.Y - 1),
                Direction.Down => new Point(Head.X, Head.Y + 1),
                Direction.Left => new Point(Head.X - 1, Head.Y),
                Direction.Right => new Point(Head.X + 1, Head.Y),
                _ => Head
            };

            _body.Insert(0, newHead);

            if (_shouldGrow)
            {
                _shouldGrow = false;
            }
            else
            {
                Point tail = _body[_body.Count - 1];
                SetCursorPosition(tail.X, tail.Y);
                Write(" ");
                _body.RemoveAt(_body.Count - 1);
            }
        }

        public void Grow()
        {
            _shouldGrow = true;
        }

        public bool CheckSelfCollision()
        {
            for (int i = 1; i < _body.Count; i++)
            {
                if (Head == _body[i])
                    return true;
            }
            return false;
        }

        public void Draw()
        {
            ForegroundColor = ConsoleColor.Green;
            for (int i = 0; i < _body.Count; i++)
            {
                SetCursorPosition(_body[i].X, _body[i].Y);
                Write(i == 0 ? "O" : "o");
            }
            ResetColor();
        }
    }
}

