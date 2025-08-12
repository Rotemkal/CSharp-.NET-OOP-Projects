using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex05
{
    public class Guess
    {
        public eGuessColor[] ColorsSequence;

        public Guess(eGuessColor[] i_ColorsSequence)
        {
            ColorsSequence = i_ColorsSequence;
        }

        public override string ToString()
        {
            StringBuilder guessAsString = new StringBuilder();

            for (int i = 0; i < ColorsSequence.Length; i++)
            {
                guessAsString.Append((char)ColorsSequence[i]);
            }

            return guessAsString.ToString();
        }
    }
}
