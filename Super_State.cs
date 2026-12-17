using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public sealed class Super_State : IState
    {
        private Super_State() { }
        public static Super_State Instance { get; } = new Super_State();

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
