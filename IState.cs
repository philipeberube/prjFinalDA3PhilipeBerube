using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public interface IState
    {
        void Eat_Apple();
        void Take_Damage();
        void Hit_Ghost();
    }
}
