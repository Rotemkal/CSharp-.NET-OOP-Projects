using System;
using System.Windows.Forms;

namespace Ex05
{
    public partial class StartForm : Form
    {
        public int NumberOfGuesses { get; private set; }
        public StartForm()
        {
            InitializeComponent();
            NumberOfGuesses = 4; 
        }

        private void buttonNumberOfChances_Click(object sender, EventArgs e)
        {
            if (NumberOfGuesses == 10)
            {
                NumberOfGuesses = 4;
                
            }
            else
            {
                NumberOfGuesses++;
            }

            (sender as Button).Text = string.Format("Number of chances: {0}", NumberOfGuesses);
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
