using Reversi.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reversi.Model
{
    public class ReversiEventArgs : EventArgs
    {
        private Players winner;

        public Players Winner
        {
            get { return winner; }
        }

        public ReversiEventArgs(Players winner)
        {
            this.winner = winner;
        }
    }
}
