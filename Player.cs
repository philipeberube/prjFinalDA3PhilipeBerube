using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public sealed class Player : Entity
    {
        private int Energy { get; set; } = 100;
        private int MaxEnergy { get; set; } = 100;
        private int Diamonds { get; set; } = 0;
        private int Lives { get; set; } = 3;
        private bool Use_Diamonds { get; set; } = false;
        private Direction Current_Dirrection { get; set; } = Direction.NONE;
        private IState State { get; set; } = Normal_State.Instance;

        public Player(int row, int col) : base(row, col) { }
        

        public override void Draw(Graphics g, int size)
        {
            throw new NotImplementedException();
        }
        public void Heal()
        {
            Energy = MaxEnergy;
        }
        public void Lose_Life() 
        {
            Lives -= 1;
            if (Lives <= 0) 
            {
                //Maze.GameOver();
            }
            Heal();
        }
        public void Lose_Energy(int damage) 
        {
            Energy -= damage;
            if (Energy <= 0) 
            {
                Lose_Life();
            }
        }

        public void Open_Door(Entity entity) 
        {
            
            if (entity is Door door)
            {
                if (Diamonds >= 0 && Use_Diamonds == true)
                {
                    Diamonds -= door.Cost;
                    Maze.RemoveEntity(door.Row,door.Col);
                }
            }
        }
    }
}   

    
