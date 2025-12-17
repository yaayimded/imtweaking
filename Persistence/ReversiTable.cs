using System.Data;

namespace Reversi.Persistence
{
    public enum Players { None, White, Black }

    public class ReversiTable
    {
        private Players[,] field;

        public bool IsFull
        {
            get
            {
                foreach (Players field in field)
                {
                    if(field == Players.None) return false;
                }
                return true;
            }
        }

        public int Size
        {
            get { return field.GetLength(0); }
        }

        public Players this[int i, int j]
        {
            get { return GetPlayer(i, j); }
        }

        public ReversiTable() : this(10) { }
        
        public ReversiTable(int tableSize)
        {
            if (tableSize < 0) throw new ArgumentOutOfRangeException();

            field = new Players[tableSize, tableSize];

            for(int i = 0; i < tableSize; i++)
            {
                for(int j = 0; j < tableSize; j++)
                {
                    field[i, j] = Players.None;
                }
            }

            // kezdőpozíció
            switch(tableSize)
            {
                case 10:
                    field[4, 4] = Players.Black;
                    field[5, 5] = Players.Black;
                    field[4, 5] = Players.White;
                    field[5, 4] = Players.White;
                    break;

                case 20:
                    field[9, 9] = Players.Black;
                    field[10, 10] = Players.Black;
                    field[9, 10] = Players.White;
                    field[10, 9] = Players.White;
                    break;

                case 30:
                    field[14, 14] = Players.Black;
                    field[15, 15] = Players.Black;
                    field[14, 15] = Players.White;
                    field[15, 14] = Players.White;
                    break;
            }
        }

        public void SetPlayer(int i, int j, Players player)
        {
            if (j < 0 || j >= field.GetLength(0)) throw new ArgumentOutOfRangeException();
            if (i < 0 || i >= field.GetLength(1)) throw new ArgumentOutOfRangeException();

            field[i, j] = player;
        }

        public Players GetPlayer(int i, int j)
        {
            if (i < 0 || i >= field.GetLength(0)) throw new ArgumentOutOfRangeException();
            if (j < 0 || j >= field.GetLength(1)) throw new ArgumentOutOfRangeException();

            return field[i, j];
        }

        public bool CheckStep(int i, int j, Players player)
        {
            if (i < 0 || j < 0) return false;

            if(field[i, j] != Players.None) return false;

            for (int tempi = i - 1; tempi <= i + 1; tempi++)
            {
                for (int tempj = j - 1; tempj <= j + 1; tempj++)
                {
                    if (tempi >= 0 && tempj >= 0 && tempi < field.GetLength(0) && tempj < field.GetLength(0))
                    {
                        if (field[tempi, tempj] == NegatePlayer(player))
                        {
                            int tempX = i - tempi;
                            int tempY = j - tempj;

                            int kutya = tempi - tempX;
                            int cica = tempj - tempY;

                            if (kutya < 0) kutya = -kutya;
                            if (cica < 0) cica = -cica;

                            int size = field.GetLength(0);

                            if(kutya >= size) kutya = size - 1;
                            if(cica >= size) cica = size - 1;
                            
                            if (field[kutya, cica] == player) return true;
                           
                        }
                    }
                }
            }

            return false;
        }

        public bool StepPlayer(int  i, int j, Players player)
        {
            if (i < 0 || i >= field.GetLength(0)) throw new ArgumentOutOfRangeException();
            if (j < 0 || j >= field.GetLength(1)) throw new ArgumentOutOfRangeException();

            if(CheckStep(i, j, player))
            {
                for (int tempi = i - 1; tempi <= i + 1; tempi++)
                {
                    for (int tempj = j - 1; tempj <= j + 1; tempj++)
                    {
                        if (tempi >= 0 && tempj >= 0 && tempi < field.GetLength(0) && tempj < field.GetLength(0))
                        {
                            if (field[tempi, tempj] == NegatePlayer(player))
                            {
                                int tempX = i - tempi;
                                int tempY = j - tempj;

                                int kutya = tempi - tempX;
                                int cica = tempj - tempY;

                                if (kutya < 0) kutya = -kutya;
                                if (cica < 0) cica = -cica;

                                int size = field.GetLength(0);

                                if (kutya >= size) kutya = size - 1;
                                if (cica >= size) cica = size - 1;

                                if (field[kutya,cica] == player)
                                {
                                    field[tempi, tempj] = player;
                                }
                            }
                        }
                    }
                }
                field[i, j] = player;
                return true;
            }

            return false;
        }

        public bool IsThereValidMove(Players player)
        {
            for(int i = 0; i < field.GetLength(0); i++)
            {
                for(int j = 0;  j < field.GetLength(1); j++)
                {
                    if (CheckStep(i, j, player)) return true;
                }
            }

            return false;
        }

        public Players NegatePlayer(Players player)
        {
            switch(player)
            {
                case Players.Black:
                    return Players.White;

                case Players.White:
                    return Players.Black;

                default:
                    return Players.None;
            }
        }
    }
}
