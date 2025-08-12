using System;
using System.Text;
using System.Windows.Forms;

namespace Ex05
{
    public class RunGame
    {
        private static bool s_IsKeepPlaying = true;

        public static void PlaySession()
        {
            Application.EnableVisualStyles();  

            while (s_IsKeepPlaying)
            {
                StartForm startForm = new StartForm();

                GameBoardForm gameBoardForm;

                startForm.ShowDialog();
                gameBoardForm = new GameBoardForm(startForm);
                gameBoardForm.ShowDialog();
            }   
        }

        public static void StopPlaying()
        {
            s_IsKeepPlaying = false;
        }
    }
}
