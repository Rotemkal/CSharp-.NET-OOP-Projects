using System;
using System.Collections.Generic;
using System.Text;

namespace Ex05
{
    public class GameBoard
    {
        public Guess TargetSequence {  get; }
        public int MaxNumberOfGuesses { get; }
        public int CurrentGuessNumber { get; private set; }
        private readonly Feedback r_Feedback;
        public List<Turn> Turns { get; private set; }

        public GameBoard(int i_MaxNumberOfGuesses, int i_LengthOfSequence) 
        {
            this.MaxNumberOfGuesses = i_MaxNumberOfGuesses;
            this.TargetSequence = GameLogic.GenerateTargetSequence(i_LengthOfSequence);
            this.CurrentGuessNumber = 0;
            this.r_Feedback = new Feedback();
            Turns = new List<Turn>();
        }

        public void ComputeAndInsertTurnToBoard(Guess i_UserGuess)
        {
            r_Feedback.ComputeAndSetFeedback(i_UserGuess, TargetSequence);
            Turns.Add(new Turn(i_UserGuess, r_Feedback));
        }

        public void IncreaseCurrentGuessNumber()
        {
            CurrentGuessNumber++;
        }

        public bool IsWinner(Feedback i_Feedback)
        {
            bool isWinner = false;

            if (i_Feedback.NumberOfBulls == TargetSequence.ColorsSequence.Length)
            {
                isWinner = true;
            }

            return isWinner;
        }

        public bool IsLoser()
        {
            return CurrentGuessNumber + 1 >= MaxNumberOfGuesses;
        }
    }
}
