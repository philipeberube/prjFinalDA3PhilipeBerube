using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public sealed class Diamond : Item
    {
        public IState Take_Diamond { get; }
        public Diamond(int row, int col) : base(row, col)
        {
        }
        public override void Draw(Graphics g, int size)
        {
            Rectangle r = Tile(size);
            Brush brush = new SolidBrush(Color.Teal);

            g.FillEllipse(brush, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
        }
    }
}
