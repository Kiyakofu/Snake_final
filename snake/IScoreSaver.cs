using System;
using System.Collections.Generic;
using System.Text;

namespace snake
{
    public interface IScoreSaver
    {
        void SaveScore(int score);
        int GetHighScore();
    }
}
