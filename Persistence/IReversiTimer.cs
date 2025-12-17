using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace Reversi.Persistence
{
    public interface IReversiTimer : IDisposable
    {
        event EventHandler<TimeSpan>? Tick;

        TimeSpan Elapsed { get; }
        bool Enabled { get; }

        void Start();
        void Stop();
        void Reset();

        void SetElapsed(TimeSpan value);
    }
}
