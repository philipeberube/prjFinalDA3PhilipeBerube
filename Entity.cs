using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public abstract class Entity
    {
        private int row;
        private int col;

        public int Row { get => row; set => row = value; }
        public int Col { get => col; set => col = value; }

        protected Entity(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public Rectangle Tile(int size) => new Rectangle(Col * size, Row * size, size, size);

        public abstract void Draw(Graphics g, int size);
    }
}
