using System;
using System.Windows.Forms;

namespace Ex05
{
    public partial class EndGameForm : Form
    {
        public EndGameForm()
        {
            InitializeComponent();
        }

        public void SetEndGameMsg(string i_EndGameMsg)
        {
            this.endGameMsg.Text = i_EndGameMsg;
        }

        private void playAgainButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            RunGame.StopPlaying();
            Application.Exit();
        }
    }
}
