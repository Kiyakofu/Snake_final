using System;
using System.Collections.Generic;
using System.Text;
using static System.Console;
namespace snake
{
    public class GameEngine
    {
        private readonly Board _board;
        private readonly ISnake _snake;
        private readonly IFood _food;
        private readonly IScoreSaver _scoreSaver;
        private int _score;
        private bool _isGameOver;

        public GameEngine(Board board, ISnake snake, IFood food, IScoreSaver scoreSaver)
        {
            _board = board;
            _snake = snake;
            _food = food;
            _scoreSaver = scoreSaver;
            _score = 0;
            _isGameOver = false;
        }
        public void Run()
        {
            CursorVisible = false;
            _board.Draw();
            _food.Respawn(_board.Width, _board.Height, _snake.Body);

            while (!_isGameOver)
            {
                HandleInput();
                Update();
                Render();
                Thread.Sleep(150);
            }

            _scoreSaver.SaveScore(_score);

            ShowGameOverScreen();
        }

        private void HandleInput()
        {
            if (!KeyAvailable) return;

            ConsoleKey key = ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _snake.ChangeDirection(Direction.Up);
                    break;
                case ConsoleKey.DownArrow:
                    _snake.ChangeDirection(Direction.Down);
                    break;
                case ConsoleKey.LeftArrow:
                    _snake.ChangeDirection(Direction.Left);
                    break;
                case ConsoleKey.RightArrow:
                    _snake.ChangeDirection(Direction.Right);
                    break;
            }
        }

        private void Update()
        {
            _snake.Move();

            if (_board.IsWallCollision(_snake.Head) || _snake.CheckSelfCollision())
            {
                _isGameOver = true;
                return;
            }

            if (_snake.Head == _food.Position)
            {
                _score += 10;
                _snake.Grow();
                _food.Respawn(_board.Width, _board.Height, _snake.Body);
            }
        }

        private void Render()
        {
            _food.Draw();
            _snake.Draw();

            SetCursorPosition(0, _board.Height);
            Write($"Счет: {_score}   ");
        }

        private void ShowGameOverScreen()
        {
            int highScore = _scoreSaver.GetHighScore();

            Clear();
            SetCursorPosition(_board.Width / 2 - 7, _board.Height / 2 - 1);
            WriteLine("Конец игры");
            SetCursorPosition(_board.Width / 2 - 7, _board.Height / 2);
            WriteLine($"Ваш счет: {_score}");
            SetCursorPosition(_board.Width / 2 - 7, _board.Height / 2 + 1);
            WriteLine($"Лучший рекорд: {highScore}");
        }
    }

}
