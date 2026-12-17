using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public sealed class Door : Entity
    {
        public int Cost { get; private set; } = 3;
        public Door(int row, int col) : base(row, col)
        {
        }

        public override void Draw(Graphics g, int size)
        {
            Rectangle r = Tile(size);
            Brush brush = new SolidBrush(Color.LightBlue);

            g.FillRectangle(brush, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
        }

    }
}
