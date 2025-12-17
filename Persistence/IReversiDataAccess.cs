using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reversi.Persistence
{
    public interface IReversiDataAccess
    {
        public (ReversiTable, IReversiTimer, IReversiTimer, Players, bool) Load(String path);

        public void Save(String path, ReversiTable table, TimeSpan blueTime, TimeSpan redTime, Players lastPlayed, bool lastPassed);
    }
}
