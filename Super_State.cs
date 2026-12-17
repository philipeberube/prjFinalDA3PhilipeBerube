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

        public void Eat_Apple(Player player)
        {
            player.Heal();
        }

        public void Hit_Ghost(Player player)
        {
            player.State = Normal_State.Instance;
        }

        public void Take_Diamond(Player player)
        {
            player.Diamonds += 2;
        }
    }
}
