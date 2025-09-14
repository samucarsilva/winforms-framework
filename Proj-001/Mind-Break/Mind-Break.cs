using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mind_Break
{
    public partial class MindBreak : Form
    {

        private string tip;

        private int randomNumber;
        private int attempts = 10;
        private int playerGuess;

        private bool gameWon = false;

        public MindBreak()
        {
            InitializeComponent();
        }

        private void MindBreak_Load(object sender, EventArgs e)
        {
            Random rand = new Random();
            randomNumber = rand.Next(1, 101); // Random Number Between 1 And 100
        }

        private void btnAttempts_Click(object sender, EventArgs e)
        {

            // Checks If The Game Has Already Been Won

            if (gameWon)
            {
                txtResult.Text = "You've already guessed the number! Restart the game again.";
                return;
            }

            // Checks If The Number of Attempts Has Reached 0

            if (attempts == 0)
            {
                txtResult.Text = "You have no more attempts. The game is over.";
                return;
            }

            // Validation Of The Guess Value

            if (!int.TryParse(txtNumberEntered.Text, out playerGuess) ||
                    playerGuess < 1 || playerGuess > 100)
            {
                txtResult.Text = "Please, enter a number between 1 and 100";
                return;
            }

            attempts--;
            lblAttempts.Text = attempts.ToString();

            if (playerGuess == randomNumber)
            {
                gameWon = true;
                tip = "Congratulations! You got the number right.";
            }
            else if (playerGuess < randomNumber)
            {
                tip = "The secret number is bigger.";
            }
            else
            {
                tip = "The secret number is smaller.";
            }

            txtResult.Text = tip;

        }

    }

}