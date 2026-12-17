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
            throw new NotImplementedException();
        }

    }
}
