using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjFinalDA3PhilipeBerube
{
    public class Maze
    {   
        // 10 row x 12 col
        private readonly string[] layout = 
        {
            
            "############", // row 1
            "#P..#G.I...#", // row 2
            "#...#.....A#", // row 3
            "#...#..#####", // row 4
            "#.........I#", // row 5
            "#####.######", // row 6
            "#.......G..#", // row 7
            "#I.........#", // row 8
            "#....A....D#", // row 9
            "############"  // row 10

        };
        public int Rows => layout.Length;
        public int Columns => layout[0].Length;
        public bool IsFinished;
        public List<Entity> Entities { get; } = new List<Entity>();
        public Player Player { get; private set; } = null;
        public void GameOver() { }
        public void RemoveEntity(int row, int column) { }

        public event EventHandler Won;
        public event EventHandler Lost;
        public Maze()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    Entity entity = null;
                    switch (layout[row][col]) 
                    {
                        case '#':
                            entity = new Wall(row, col);
                            break;
                        case 'A':
                            entity = new Apple(row,col);
                            break;
                        case 'D':
                            entity = new Door(row,col);
                            break;
                        case 'I':
                            entity = new Diamond(row,col);
                            break;
                        case 'G':
                            entity = new Ghost(row,col);
                            break;
                        default:
                            entity = null;
                            break;
                    }
                    if (entity != null) Entities.Add(entity);
                    if (layout[row][col] == 'P') Player = new Player(row, col);
                }
            }
            if (Player == null) throw new InvalidOperationException("The map must have a player!");
        }
        public bool Check_Maze_Bounds(int next_Row, int next_Col)
        {
            if (next_Row < 0 || next_Row >= Rows || next_Col < 0 || next_Col >= Columns)
                return false;
            return true;
        }

        public bool MovePlayer(int newRow, int newCol) 
        {
            Check_Maze_Bounds(newRow, newCol);
            Entity next = null;
            foreach (Entity entity in Entities)
            {
                if (entity.Row == newRow && entity.Col == newCol)
                {
                    next = entity;
                    break;
                }
            }
            if (next is Wall) return false;
            

            if (next is Diamond)
            {
                Player.Take_Diamond();
                Entities.Remove(next);
            }
            if (next is Apple)
            {
                Player.Eat_Apple();
                Entities.Remove(next);
            }
            else if (next is Door)
            {
                Player.Open_Door(next);
                Entities.Remove(next);
            }
            else if (next is Ghost)
            {
                Player.Hit_Ghost();
                Entities.Remove(next);
            }

            return true;
        }
        public void Draw(Graphics g, int tileSize)
        {
            foreach (Entity entity in Entities)
            {
                entity.Draw(g, tileSize);
            }
            
            Player.Draw(g, tileSize);
        }
    }


}