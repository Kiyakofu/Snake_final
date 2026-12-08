namespace snake
{
    class Program
    {
        static void Main(string[] args)
        {
            int width = 30;  
            int height = 20; 

            Board board = new Board(width, height);                        
            ISnake snake = new Snake(new Point(width / 2, height / 2));    
            IFood food = new Food();                                       
            IScoreSaver scoreSaver = new FileScoreSaver();                 

            GameEngine game = new GameEngine(board, snake, food, scoreSaver);
            game.Run();
        }
    }
}
