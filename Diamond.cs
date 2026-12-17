using System;
using System.Collections.Generic;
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
    }
}
