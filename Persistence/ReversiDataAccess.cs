using Reversi.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Reversi.Persistence
{
    public class ReversiDataAccess : IReversiDataAccess
    {
        public (ReversiTable, IReversiTimer, IReversiTimer, Players, bool) Load(String path)
        {
            try
            {
                using(StreamReader reader = new StreamReader(path))
                {
                    String line = reader.ReadLine() ?? String.Empty;
                    int tableSize = int.Parse(line);
                    ReversiTable table = new ReversiTable(tableSize);

                    for (int i = 0; i < tableSize; i++)
                    {
                        line = reader.ReadLine() ?? String.Empty;

                        for (int j = 0; j < tableSize; j++)
                        {
                            table.SetPlayer(i, j, ParsePlayers(line[j]));
                        }
                    }

                    TimeSpan blue = TimeSpan.Zero;
                    TimeSpan red = TimeSpan.Zero;

                    line = reader.ReadLine() ?? String.Empty;
                    TimeSpan.TryParse(line, out var bt);
                    blue = bt;

                    line = reader.ReadLine() ?? String.Empty;
                    TimeSpan.TryParse(line, out var rt);
                    red = rt;

                    line = reader.ReadLine() ?? String.Empty;
                    Players lastPlayed = ParsePlayers(Char.Parse(line));
                    line = reader.ReadLine() ?? String.Empty;
                    bool lastPassed = bool.Parse(line);

                    IReversiTimer blueTimer = new ReversiTimer();
                    blueTimer.SetElapsed(blue);
                    IReversiTimer redTimer = new ReversiTimer();
                    redTimer.SetElapsed(red);

                    return (table, blueTimer, redTimer, lastPlayed, lastPassed);
                }
            }
            catch
            {
                throw new Exception();
            }
        }

        public void Save(String path, ReversiTable table, TimeSpan blueTime, TimeSpan redTime, Players lastPlayed, bool lastPassed)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine(table.Size);

                    for(int i = 0; i < table.Size; i++)
                    {
                        for(int j = 0;j < table.Size; j++)
                        {
                            writer.Write(WritePlayers(table[i, j]));
                        }
                        writer.WriteLine();
                    }

                    writer.WriteLine($"{blueTime}");
                    writer.WriteLine($"{redTime}");

                    writer.WriteLine(WritePlayers(lastPlayed));
                    writer.WriteLine(lastPassed);
                }
            }
            catch
            {
                throw new Exception();
            }
        }

        private Players ParsePlayers(Char p)
        {
            switch(p)
            {
                case '0':
                    return Players.None;

                case '1':
                    return Players.White;

                case '2':
                    return Players.Black;

                default:
                    throw new Exception();
            }
        }

        private Char WritePlayers(Players player)
        {
            switch(player)
            {
                case Players.White:
                    return '1';

                case Players.Black:
                    return '2';

                default:
                    return '0';
            }
        }
    }
}
