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
            throw new NotImplementedException();
        }
    }
}
