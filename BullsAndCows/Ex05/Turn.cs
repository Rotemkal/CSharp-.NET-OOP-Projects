using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex05
{
    public class Turn
    {
        public Guess UserGuess { get; }
        public Feedback Feedback { get; }

        public Turn(Guess i_Guess, Feedback i_Feedback)
        {
            UserGuess = i_Guess;
            Feedback = i_Feedback;     
        }
    }
}
