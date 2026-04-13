using FruitMemory.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FruitMemory
{
    public partial class Form1 : Form
    {
        stGameResult GameState;
        enPlayer PlayerTurn = enPlayer.Player1;
        public Form1()
        {
            InitializeComponent();
        } 
        struct stGameResult
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }
        enum enPlayer
        {
            Player1,
            Player2,
        }
        enum enWinner
        {
            Draw,
            Player1,
            Player2,
            GameNotFinished,
        }
        public bool checkValue(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?" &&
                btn2.Tag.ToString() == btn1.Tag.ToString() &&
                btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.Green;
                btn2.BackColor = Color.Green;
                btn3.BackColor = Color.Green;

                if (btn1.Tag.ToString() == "O")
                    GameState.Winner = enWinner.Player1;
                else
                    GameState.Winner = enWinner.Player2;

                GameState.GameOver = true;
                EndGame();
                return true;
            }

            // ❌ حذفنا GameOver = false من هون
            return false;
        }



        public void ChechWinner()
        {
            //check rows
            if (checkValue(button2, button4, button8)) return;
            if (checkValue(button3, button5, button9)) return;
            if (checkValue(button6, button7, button10)) return;

            //check columns
            if (checkValue(button2, button3, button6)) return;
            if (checkValue(button4, button5, button7)) return;
            if (checkValue(button8, button9, button10)) return;

            //check diagonals
            if (checkValue(button2, button5, button10)) return;
            if (checkValue(button6, button5, button8)) return;

            //check draw
          
        }
       

        void EndGame()
        {
            lbplayer.Text = "Game Over!";
            switch (GameState.Winner)
            {
                case enWinner.Draw:
                    lbplayer.Text = "It's a Draw!";
                    break;
                case enWinner.Player1:
                    lbplayer.Text = "Player 1 Wins!";
                    break;
                case enWinner.Player2:
                    lbplayer.Text = "Player 2 Wins!";
                    break;
            }
            MessageBox.Show(lbplayer.Text, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }




        public void changeImage(Button btn)
        {
            // ✅ حماية أساسية
            if (GameState.GameOver)
                return;

            if (btn.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayer.Player1:
                        btn.Image = Resources.orange;
                        btn.Tag = "O";
                        PlayerTurn = enPlayer.Player2;
                        lbplayer.Text = "Player 2";
                        ChechWinner();
                        break;

                    case enPlayer.Player2:
                        btn.Image = Resources.grapes;
                        btn.Tag = "G";
                        PlayerTurn = enPlayer.Player1;
                        lbplayer.Text = "Player 1";
                        ChechWinner();
                        break;
                }

                GameState.PlayCount++;
                

                // ✅ التعادل بعد فحص الفوز
                if (!GameState.GameOver && GameState.PlayCount == 9)
                {
                    GameState.GameOver = true;
                    GameState.Winner = enWinner.Draw;
                    EndGame();
                }
            }
            else
            {
                MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void Form1_Paint(object sender, PaintEventArgs e)
        {

            Color white = Color.FromArgb(255, 255, 255, 255);
            Pen whitePen = new Pen(white);
            whitePen.Width = 15;
            //whitePen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            whitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            whitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            //draw Horizental lines
            e.Graphics.DrawLine(whitePen, 400, 300, 1050, 300);
            e.Graphics.DrawLine(whitePen, 400, 460, 1050, 460);

            //draw Vertical lines
            e.Graphics.DrawLine(whitePen, 610, 140, 610, 620);
            e.Graphics.DrawLine(whitePen, 840, 140, 840, 620);



        }


        private void button_Click(object sender, EventArgs e)
        {
            changeImage((Button)sender);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

      

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void ResetButton(Button btn)
        {
            btn.Image = Resources.question_mark_96;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }
        private void ResetGame()
        {
            ResetButton(button2);
            ResetButton(button3);
            ResetButton(button4);
            ResetButton(button5);
            ResetButton(button6);
            ResetButton(button7);
            ResetButton(button8);
            ResetButton(button9);
            ResetButton(button10);

            GameState.GameOver = false;
            GameState.PlayCount = 0;
            PlayerTurn = enPlayer.Player1;
            lbplayer.Text = "Player 1";
            GameState.Winner = enWinner.GameNotFinished;
            lbWinner.Text = "Winner: N/A";

        }
        private void btnrestart_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void btnclos_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
