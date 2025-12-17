using Reversi.Persistence;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace Reversi.WPF.ViewModel
{
    public class ReversiField : INotifyPropertyChanged
    {
        private Players player;

        public ReversiField()
        {
            player = Players.None;
        }

        public Players Player
        {
            get => player;
            set
            {
                if (player != value) //nemtom eldönteni, hogy ide None kellene vagy ez
                {
                    player = value;
                    OnPropertyChanged();
                }
            }
        }

        public int X { get; set; }
        public int Y { get; set; }
        
        public Tuple<int, int> XY
        {
            get { return new(X, Y); }
        }

        public DelegateCommand? StepCommand { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] String? propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
