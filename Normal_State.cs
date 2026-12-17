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

        public void Eat_Apple(Player player)
        {
            player.Heal();
            player.State = Super_State.Instance;
        }

        public void Hit_Ghost(Player player)
        {
            int damage = RNG.GetInstance().Next(20, 31);
            player.Lose_Energy(damage);
        }

        public void Take_Diamond(Player player)
        {
            player.Diamonds += 1;
        }
    }
}
