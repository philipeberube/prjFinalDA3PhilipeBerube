using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public sealed class Ghost : Entity
    {
        public IState Hit_Ghost { get; }
        public Ghost(int row, int col) : base(row, col)
        {
        }

        public override void Draw(Graphics g, int size)
        {
            throw new NotImplementedException();
        }
    }
}
