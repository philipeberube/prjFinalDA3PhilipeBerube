using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public sealed class Normal_State : IState
    {
        private Normal_State() { }

        public static Normal_State Instance { get; } = new Normal_State();

        public string Name => throw new NotImplementedException();

        public void Eat_Apple()
        {
            throw new NotImplementedException();
        }

        public void Hit_Ghost()
        {
            throw new NotImplementedException();
        }

        public void Take_Damage()
        {
            throw new NotImplementedException();
        }

        public void Take_Diamond()
        {
            throw new NotImplementedException();
        }
    }
}
