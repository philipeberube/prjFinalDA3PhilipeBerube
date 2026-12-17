using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public interface IState
    {
        string Name { get; }
        void Eat_Apple();
        void Take_Damage();
        void Hit_Ghost();
        void Take_Diamond();
    }
}
