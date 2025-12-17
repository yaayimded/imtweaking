using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Reversi.Persistence
{
    public class ReversiTimer : IDisposable, IReversiTimer
    {
        private readonly System.Timers.Timer timer;
        private DateTime startTime;
        private TimeSpan elapsedBeforePause;

        public event EventHandler<TimeSpan>? Tick;

        public ReversiTimer()
        {
            timer = new System.Timers.Timer(1000);
            timer.Elapsed += OnElapsed;
            elapsedBeforePause = TimeSpan.Zero;
        }

        private void OnElapsed(object? sender, ElapsedEventArgs e)
        {
            Tick?.Invoke(this, Elapsed);
        }

        public TimeSpan Elapsed
        {
            get
            {
                if (timer.Enabled) return elapsedBeforePause + (DateTime.Now - startTime);
                else return elapsedBeforePause;
            }
        }

        public void SetElapsed(TimeSpan value)
        {
            elapsedBeforePause = value;
            startTime = DateTime.Now;
            timer.Stop();
        }

        public void Start()
        {
            startTime = DateTime.Now;
            timer.Start();
        }

        public void Stop()
        {
            elapsedBeforePause = Elapsed;
            timer.Stop();
        }

        public void Reset()
        {
            timer.Stop();
            elapsedBeforePause = TimeSpan.Zero;
            startTime = DateTime.Now;
        }

        public bool Enabled
        {
            get { return timer.Enabled; }
        }

        public void Dispose()
        {
            timer?.Dispose();
        }
    }

}
