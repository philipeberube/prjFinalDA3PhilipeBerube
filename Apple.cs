using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public sealed class Apple : Item
    {
        public IState Eat_Apple { get; }

        public Apple(int row, int col) : base(row, col) { }

        public override void Draw(Graphics g, int size)
        {
            Rectangle r = Tile(size);
            Brush brush = new SolidBrush(Color.Red);

            g.FillEllipse(brush, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
        }
    }
}
