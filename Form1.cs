using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prjFinalDA3PhilipeBerube
{
    public partial class Form1 : Form
    {

        private const int TileSize = 120; // 10 * 12

        private readonly Label status = new Label();

        private readonly Button restart = new Button();

        //private readonly Panel board = new Panel();
        private readonly GameBoard board = new GameBoard();

        private Maze maze = null;
        public Form1()
        {
            InitializeComponent();
            Text = "Scary Maze -- prjFinalDA3PhilipeBerube";
            ClientSize = new Size(12 * TileSize + 24, 10 * TileSize + 90);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            KeyPreview = true;

            //========================== Menu Bar ==========================
            status.SetBounds(12, 10, 300, 35);
            status.ForeColor = Color.White;
            status.Font = new Font("Times New Roman", 10, FontStyle.Bold);
            restart.Text = "Restart";
            restart.SetBounds(ClientSize.Width - 100, 10, 88, 32);
            restart.Click += RestartClick;
            restart.ForeColor = Color.White;
            restart.BackColor = Color.DarkGray;
            restart.TabStop = false;

            //========================= Board Game =========================
            board.SetBounds(12, 52, 12 * TileSize, 10 * TileSize);
            board.BackColor = Color.Black;
            board.Paint += (sender, e) => maze.Draw(e.Graphics, TileSize);

            BackColor = Color.Black;

            Controls.Add(status);
            Controls.Add(restart);
            Controls.Add(board);

            startNewGame();
        }

        private void RestartClick(object sender, EventArgs e)
        {
            startNewGame();
        }
        private void startNewGame()
        {
            // new Maze()
            maze = new Maze();
            //maze.Won += (sender, e) =>
            //{
            //    UpdateStatus();
            //    board.Invalidate();
            //    MessageBox.Show(this, "You reached the escape pod!", "You win!");
            //};



            //maze.Lost += (sender, e) =>
            //{
            //    UpdateStatus();
            //    board.Invalidate();
            //    MessageBox.Show(this, "You Lost all your Lives!", "Game Over!");
            //};

            //update status
            UpdateStatus();
            //board.Invalidate();
            // restart my controls
            ActiveControl = null;
            Focus();
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            int row = maze.Player.Row;
            int col = maze.Player.Col;

            // i will get KeyData up - down - left - right
            switch (keyData)
            {
                case Keys.Up:
                    row--;
                    break;
                case Keys.Down:
                    row++;
                    break;
                case Keys.Left:
                    col--;
                    break;
                case Keys.Right:
                    col++;
                    break;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);

            }
            maze.MovePlayer(row, col);
            UpdateStatus();
            //board.Invalidate();
            return true;
        }
        private void UpdateStatus()
        {
            status.Text = $"Lives: {maze.Player.Lives} | Suplies: {maze.Player.Diamonds}/40 | {maze.Player.State.Name}";
        }


        private sealed class GameBoard
        {
            public GameBoard()
            {
                //TabStop = false;
                //DoubleBuffered = true;
            }
        }
    }
}
