using System;
using System.Linq;
using System.Windows.Forms;

namespace Ex05
{
    public class GameLogic
    {
        public static Guess GenerateTargetSequence(int i_Length)
        {
            eGuessColor[] targetSequence, validColors;
            int currentRnd, amountOfValidColors, i = 0;

            validColors = (eGuessColor[])Enum.GetValues(typeof(eGuessColor));
            amountOfValidColors = Enum.GetValues(typeof(eGuessColor)).Length;
            targetSequence = new eGuessColor[i_Length];

            Random randomChar = new Random();

            while (i < i_Length)
            {
                currentRnd = randomChar.Next(amountOfValidColors);

                if (!targetSequence.Contains(validColors[currentRnd]))
                {
                    targetSequence[i] = validColors[currentRnd];
                    i++;
                }
            }

            return new Guess(targetSequence);
        }

        public static Guess ConvertButtonsArrayToGuess(Button[,] i_ButtonsRowOfGuess, int i_RowIndex, int i_GuessLength)
        {
            string selectedColorAsStr;
            Guess newGuess;
            eGuessColor[] guessColors = new eGuessColor[i_GuessLength];

            for (int i = 0; i < i_GuessLength; i++)
            {
                selectedColorAsStr = i_ButtonsRowOfGuess[i_RowIndex, i].BackColor.Name;
                guessColors[i] = (eGuessColor)Enum.Parse(typeof(eGuessColor), selectedColorAsStr);
            }

            newGuess = new Guess(guessColors);

            return newGuess;
        }
    }
}
