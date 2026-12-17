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
        public int Energy { get; set; } = 100;
        public int MaxEnergy { get; private set; } = 100;
        public int Diamonds { get; set; } = 0;
        public int Lives { get; private set; } = 3;
        public bool Use_Diamonds { get; private set; } = false;
        public Direction Current_Dirrection { get; set; } = Direction.NONE;
        public IState State { get; set; } = Normal_State.Instance;

        public Player(int row, int col) : base(row, col) { }

        public void Move(int row, int col) 
        {
            Row = row; 
            Col = col;
        }

        public void Get_Velocity()
        {
            int next_Row;
            int next_Col;
            next_Row = Row;
            next_Col = Col;
            
        }

        

        public void Can_Pass_Through(Entity entity) 
        {
            if (entity is Door door)
            {
                if (Diamonds >= door.Cost) 
                { 
                    Use_Diamonds = true;
                }
            }
            
        }

        public void Eat_Apple()
        {
            State.Eat_Apple(this);
        }
       
        public void Hit_Ghost()
        {
            State.Hit_Ghost(this);
        }
        public void Take_Diamond() 
        {
            State.Take_Diamond(this);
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
                    
                }
            }
        }
        public override void Draw(Graphics g, int size)
        {
            Rectangle r = Tile(size);
            Brush body = new SolidBrush(Color.Plum);
            Brush visor = new SolidBrush(Color.White);
            g.FillEllipse(body, r.X + 5, r.Y + 5, r.Width - 10, r.Height - 10);
            g.FillEllipse(visor, r.X + 13, r.Y + 12, r.Width - 26, 8);
        }
    }
}   

    
