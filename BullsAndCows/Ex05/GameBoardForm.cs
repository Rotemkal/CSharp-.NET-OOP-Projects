using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Text;

namespace Ex05
{
    public partial class GameBoardForm : Form
    {
        private readonly Button[,] r_GuessButtonsBoard;
        private readonly Button[] r_ArrowButtons;
        private readonly Button[,] r_FeedbackButtonsBoard;

        private readonly GameBoard r_GameBoard;
        private Button m_LastClickedButton;
        private readonly List<eGuessColor> r_SelectedColorsInCurrentRow;
        private readonly List<Button> r_TargetSequenceButtonsList;

        private const int k_GuessLength = 4;
        private const int k_ButtonSize = 50;
        private const int k_ButtonMargin = 10;
        private const int k_ButtonStartHeight = 100;
        private const bool k_EnableRowButtons = true;

        public GameBoardForm(StartForm i_StartForm)
        {
            int maxNumberOfGuesses = i_StartForm.NumberOfGuesses;

            r_GameBoard = new GameBoard(maxNumberOfGuesses, k_GuessLength);
            r_GuessButtonsBoard = new Button[r_GameBoard.MaxNumberOfGuesses, k_GuessLength];
            r_ArrowButtons = new Button[r_GameBoard.MaxNumberOfGuesses];
            r_FeedbackButtonsBoard = new Button[r_GameBoard.MaxNumberOfGuesses, k_GuessLength];
            InitializeComponent();

            r_TargetSequenceButtonsList = new List<Button>();
            r_TargetSequenceButtonsList.Add(button1);
            r_TargetSequenceButtonsList.Add(button2);
            r_TargetSequenceButtonsList.Add(button3);
            r_TargetSequenceButtonsList.Add(button4);

            initializeDynamicControls();
            r_SelectedColorsInCurrentRow = new List<eGuessColor>();
        }

        private Button createNewButton(int i_Width, int i_Height, int i_XPosition, int i_YPosition, Color i_BackColor, string i_Text = "", bool i_Enabled = false)
        {
            Button button = new Button();
            button.Width = i_Width;
            button.Height = i_Height;
            button.Text = i_Text;
            button.Enabled = i_Enabled;
            button.BackColor = i_BackColor;
            button.Location = new Point(i_XPosition, i_YPosition);

            return button;
        }

        private void initializeGuessButtonsBoard()
        {
            int xPosition, yPosition;

            for (int row = 0; row < r_GameBoard.MaxNumberOfGuesses; row++)
            {
                for (int col = 0; col < k_GuessLength; col++)
                {
                    xPosition = col * (k_ButtonSize + k_ButtonMargin) + k_ButtonMargin;
                    yPosition = row * (k_ButtonSize + k_ButtonMargin) + k_ButtonStartHeight;
                    r_GuessButtonsBoard[row, col] = createNewButton(k_ButtonSize, k_ButtonSize, xPosition, yPosition, Color.LightGray);
                    r_GuessButtonsBoard[row, col].Click += guessButton_Click;
                    this.Controls.Add(r_GuessButtonsBoard[row, col]);
                }
            }
        }

        private void initializeArrowButtons()
        {
            int xPosition, yPosition;

            for (int row = 0; row < r_GameBoard.MaxNumberOfGuesses; row++)
            {
                xPosition = k_GuessLength * (k_ButtonSize + k_ButtonMargin) + k_ButtonMargin;
                yPosition = row * (k_ButtonSize + k_ButtonMargin) + k_ButtonSize / k_GuessLength + k_ButtonStartHeight;
                r_ArrowButtons[row] = createNewButton(k_ButtonSize, k_ButtonSize / 2, xPosition, yPosition, Color.LightGray, "-->");
                r_ArrowButtons[row].Click += arrowButton_Click;
                this.Controls.Add(r_ArrowButtons[row]);
            }
        }

        private void initializeFeedbackButtonsBoard()
        {
            int xPosition, yPosition;

            for (int row = 0; row < r_GameBoard.MaxNumberOfGuesses; row++)
            {
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        xPosition = r_ArrowButtons[row].Location.X + k_ButtonSize + ((j + 1) * k_ButtonSize / 2);
                        yPosition = k_ButtonStartHeight + row * (k_ButtonSize + k_ButtonMargin) + (i * k_ButtonSize / 2);
                        r_FeedbackButtonsBoard[row, i * 2 + j] = createNewButton(k_ButtonSize / 2, k_ButtonSize / 2, xPosition, yPosition, Color.LightGray);
                        this.Controls.Add(r_FeedbackButtonsBoard[row, i * 2 + j]);
                    }
                }
            }
        }

        private void initializeDynamicControls()
        {
            int formHeigth;
            int additionalMargin = 10;

            initializeGuessButtonsBoard();
            initializeArrowButtons();
            initializeFeedbackButtonsBoard();

            setRowGuessButtonsState(k_EnableRowButtons);

            formHeigth = r_FeedbackButtonsBoard[r_GameBoard.MaxNumberOfGuesses - 1, k_GuessLength - 1].Bottom;
            this.ClientSize = new Size(373 + additionalMargin, formHeigth + additionalMargin);
        }

        private void setRowGuessButtonsState(bool i_IsEnabled)
        {
            int rowToEnable = r_GameBoard.CurrentGuessNumber;

            for (int i = 0; i < k_GuessLength; i++)
            {
                r_GuessButtonsBoard[rowToEnable, i].Enabled = i_IsEnabled;
            }
        }

        private void setGuessButtonColor(Color i_SelectedColor)
        {
            eGuessColor prevSelectedColor, selectedColor;
            bool isButtonClickedGray;

            prevSelectedColor = eGuessColor.Pink;
            selectedColor = (eGuessColor)Enum.Parse(typeof(eGuessColor), i_SelectedColor.Name);
            isButtonClickedGray = m_LastClickedButton.BackColor.Name.Equals("LightGray");

            if (!isButtonClickedGray)
            {
                prevSelectedColor = (eGuessColor)Enum.Parse(typeof(eGuessColor), m_LastClickedButton.BackColor.Name);
            }

            if (!r_SelectedColorsInCurrentRow.Contains(selectedColor))
            {
                if (!isButtonClickedGray)
                {
                    r_SelectedColorsInCurrentRow.Remove(prevSelectedColor);
                }

                r_SelectedColorsInCurrentRow.Add(selectedColor);
                m_LastClickedButton.BackColor = i_SelectedColor;

                if (r_SelectedColorsInCurrentRow.Count == k_GuessLength)
                {
                    r_ArrowButtons[r_GameBoard.CurrentGuessNumber].Enabled = true;
                }
            }
            else
            {
                MessageBox.Show("This color is already selected in your guess. Please choose a another color.", "Color is Already Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void setFeedbackButtonsColors()
        {
            Feedback feedback;
            int feedbackIndex = 0;

            feedback = r_GameBoard.Turns[r_GameBoard.CurrentGuessNumber].Feedback;

            for (int i = 0; i < feedback.NumberOfBulls; i++)
            {
                r_FeedbackButtonsBoard[r_GameBoard.CurrentGuessNumber, feedbackIndex].BackColor = Color.Black;
                feedbackIndex++;
            }

            for (int i = 0; i < feedback.NumberOfPgias; i++)
            {
                r_FeedbackButtonsBoard[r_GameBoard.CurrentGuessNumber, feedbackIndex].BackColor = Color.Yellow;
                feedbackIndex++;
            }
        }

        private void guessButton_Click(object sender, EventArgs e)
        {
            ColorsForm colorForm = new ColorsForm();

            m_LastClickedButton = sender as Button;
            colorForm.ColorSelected += setGuessButtonColor;
            colorForm.ShowDialog();
        }

        private void arrowButton_Click(object sender, EventArgs e)
        {
            Guess newGuess = GameLogic.ConvertButtonsArrayToGuess(r_GuessButtonsBoard, r_GameBoard.CurrentGuessNumber, k_GuessLength);

            (sender as Button).Enabled = false;
            r_GameBoard.ComputeAndInsertTurnToBoard(newGuess);
            setFeedbackButtonsColors();

            if (r_GameBoard.IsWinner(r_GameBoard.Turns[r_GameBoard.CurrentGuessNumber].Feedback))
            {
                endGame("You Won :)");
            }
            else
            {
                if (r_GameBoard.IsLoser())
                {
                    endGame("You lost :(");
                }
                else
                {
                    setRowGuessButtonsState(!k_EnableRowButtons);
                    r_GameBoard.IncreaseCurrentGuessNumber();
                    setRowGuessButtonsState(k_EnableRowButtons);
                    r_SelectedColorsInCurrentRow.Clear();
                }
            }
        }

        private void showTargetSequence()
        {
            string targetSequence = r_GameBoard.TargetSequence.ToString();

            for (int i = 0; i < targetSequence.Length; i++)
            {
                r_TargetSequenceButtonsList[i].BackColor = Color.FromName(((eGuessColor)targetSequence[i]).ToString());
            }
        }

        private void endGame(string i_EndMessageToUser)
        {
            EndGameForm endForm = new EndGameForm();

            showTargetSequence();
            setRowGuessButtonsState(!k_EnableRowButtons);
            endForm.SetEndGameMsg(i_EndMessageToUser);
            endForm.ShowDialog();
            this.Close(); 
        }
    }
}