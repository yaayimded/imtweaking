using Reversi.Persistence;
using System.Drawing;

namespace Reversi.Model
{
    public class ReversiGameModel
    {
        private ReversiTable table;
        private IReversiDataAccess dataAccess;

        private IReversiTimer whiteTimer;
        private IReversiTimer blackTimer;

        private Players lastPlayed;

        private bool lastPassed;

        private int size;
        public int Size
        {
            get { return size; }
            set { size = value; }
        }

        public bool IsGameOver
        {
            get { return table.IsFull || (lastPassed && !table.IsThereValidMove(table.NegatePlayer(lastPlayed))); }
        }

        public int BoardSize
        {
            get { return table.Size; }
        }

        public bool IsValid(int i, int j)
        {
            return table.CheckStep(i, j, table.NegatePlayer(lastPlayed));
        }

        public Players GetPlayer(int i, int j)
        {
            return table[i, j];
        }

        public event EventHandler<TimeSpan>? WhiteTimeChanged;
        public event EventHandler<TimeSpan>? BlackTimeChanged;

        public ReversiGameModel(IReversiDataAccess dataAccess, IReversiTimer whiteTimer, IReversiTimer blackTimer)
        {
            this.dataAccess = dataAccess;
            size = 10;
            table = new ReversiTable(size);

            lastPlayed = Players.Black;
            lastPassed = false;

            this.whiteTimer = whiteTimer;
            this.blackTimer = blackTimer;

            whiteTimer.Tick += (s, e) => WhiteTimeChanged?.Invoke(this, e);
            blackTimer.Tick += (s, e) => BlackTimeChanged?.Invoke(this, e);
        }

        public event EventHandler<EventArgs>? StepTaken;

        public void Step(int i, int j)
        {
            if(table.IsThereValidMove(table.NegatePlayer(lastPlayed)))
            {
                if(table.StepPlayer(i, j, table.NegatePlayer(lastPlayed)))
                {
                    lastPassed = false;
                    lastPlayed = table.NegatePlayer(lastPlayed);

                    OnStepTaken();
                }
            }
            else
            {
                lastPassed = true;
                OnStepTaken();
            }

            if (IsGameOver)
            {
                OnGameOver(WhoWon());
            }
        }

        private void ChangeTimer()
        {
            if (!IsGameOver)
            {
                if (whiteTimer.Enabled)
                {
                    whiteTimer.Stop();
                    blackTimer.Start();
                }
                else if (blackTimer.Enabled)
                {
                    blackTimer.Stop();
                    whiteTimer.Start();
                }
                else ResumeGame();
            }
        }

        public void RefreshTimers()
        {
            WhiteTimeChanged?.Invoke(this, whiteTimer.Elapsed);
            BlackTimeChanged?.Invoke(this, blackTimer.Elapsed);
        }

        public event EventHandler? TimersReset;

        public void NewGame()
        {
            table = new ReversiTable(size);
            lastPlayed = Players.Black;
            lastPassed = false;

            whiteTimer.Reset();
            blackTimer.Reset();

            whiteTimer.Start();

            TimersReset?.Invoke(this, EventArgs.Empty);
        }

        public void PauseGame()
        {
            if(whiteTimer.Enabled) whiteTimer.Stop();
            else if(blackTimer.Enabled) blackTimer.Stop();
        }

        public void ResumeGame()
        {
            if (!IsGameOver)
            {
                if (lastPlayed == Players.White) blackTimer.Start();
                else if (lastPlayed == Players.Black) whiteTimer.Start();
            }
        }

        public Players WhoWon()
        {
            int white = 0;
            int black = 0;

            for(int i  = 0; i < BoardSize; i++)
            {
                for(int j = 0; j < BoardSize; j++)
                {
                    if (table[i, j] == Players.Black) black++;
                    else if (table[i, j] == Players.White) white++;
                }
            }

            if(white > black) return Players.White;
            else if(black > white) return Players.Black;
            else return Players.None;
        }

        public void Load(String path)
        {
            if (dataAccess == null) throw new InvalidOperationException();

            (table, whiteTimer, blackTimer, lastPlayed, lastPassed) = dataAccess.Load(path);
            size = table.Size;

            whiteTimer.Tick += (s, e) => WhiteTimeChanged?.Invoke(this, e);
            blackTimer.Tick += (s, e) => BlackTimeChanged?.Invoke(this, e);
        }

        public void Save(String path)
        {
            if (dataAccess == null) throw new InvalidOperationException();

            if (whiteTimer.Enabled) whiteTimer.Stop();
            else if (blackTimer.Enabled) blackTimer.Stop();

            dataAccess.Save(path, table, whiteTimer.Elapsed, blackTimer.Elapsed, lastPlayed, lastPassed);
        }

        private void OnStepTaken()
        {
            if(!table.IsThereValidMove(table.NegatePlayer(lastPlayed)))
            {
                lastPassed = true;
                lastPlayed = table.NegatePlayer(lastPlayed);
            }
            ChangeTimer();
            StepTaken?.Invoke(this, EventArgs.Empty);
        }

        public event EventHandler<ReversiEventArgs>? GameOver;


        private void OnGameOver(Players winner)
        {
            if (whiteTimer.Enabled) whiteTimer.Stop();
            else blackTimer.Stop();

            GameOver?.Invoke(this, new ReversiEventArgs(winner));
        }
    }
}
