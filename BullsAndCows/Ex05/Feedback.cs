using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex05
{
    public class Feedback
    {
        public int NumberOfBulls { get; private set; }
        public int NumberOfPgias { get; private set; }

        public void ComputeAndSetFeedback(Guess i_Guess, Guess i_Target)
        {
            int bullsCounter = 0, pgiasCounter = 0;
            bool[] isGuessBulls, isTargetBulls;

            isGuessBulls = new bool[4];
            isTargetBulls = new bool[4];

            for (int i = 0; i < 4; i++)
            {
                if (i_Guess.ColorsSequence[i] == i_Target.ColorsSequence[i])
                {
                    bullsCounter++;
                    isGuessBulls[i] = true;
                    isTargetBulls[i] = true;
                }
            }

            for (int i = 0; i < 4; i++)
            {
                if (isGuessBulls[i]) continue;

                for (int j = 0; j < 4; j++)
                {
                    if (!isTargetBulls[j] && (i_Guess.ColorsSequence[i] == i_Target.ColorsSequence[j]))
                    {
                        pgiasCounter++;
                        isTargetBulls[j] = true;
                        break;
                    }
                }
            }

            NumberOfBulls = bullsCounter;
            NumberOfPgias = pgiasCounter;
        }
    }
}
