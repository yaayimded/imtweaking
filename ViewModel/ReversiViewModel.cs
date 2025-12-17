using Reversi.Model;
using Reversi.Persistence;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Reversi.WPF.ViewModel
{
    public class ReversiViewModel : INotifyPropertyChanged
    {
        private ReversiGameModel model;

        public DelegateCommand NewGameCommand { get; private set; }
        public DelegateCommand LoadGameCommand { get; private set; }
        public DelegateCommand SaveGameCommand { get; private set; }
        public DelegateCommand QuitGameCommand { get; private set; }

        public ObservableCollection<ReversiField> Fields { get; set; }

        //GameTime-okra itt van szükség, lehetőleg stringként adjuk itt vissza

        public Boolean TableSize10
        {
            get { return model.Size == 10; }
            set
            {
                if (!value) return;
                
                    model.Size = 10;
                    WindowHeight = 600; //itt se műxik
                    WindowWidth = 530;

                    OnPropertyChanged(nameof(WindowHeight));
                    OnPropertyChanged(nameof(WindowWidth));

                    OnPropertyChanged(nameof(TableSize10));
                    OnPropertyChanged(nameof(TableSize20));
                    OnPropertyChanged(nameof(TableSize30));
                
            }
        }

        public Boolean TableSize20
        {
            get { return model.Size == 20; }
            set
            {
                if (!value) return;
                
                    model.Size = 20;
                    WindowHeight = 900;
                    WindowWidth = 830;

                    OnPropertyChanged(nameof(WindowHeight));
                    OnPropertyChanged(nameof(WindowWidth));

                    OnPropertyChanged(nameof(TableSize10));
                    OnPropertyChanged(nameof(TableSize20));
                    OnPropertyChanged(nameof(TableSize30));
                
            }
        }

        public Boolean TableSize30
        {
            get { return model.Size == 30; }
            set
            {
                if (!value) return;
                
                model.Size = 30;
                WindowHeight = 1000;
                    WindowWidth = 930;

                    OnPropertyChanged(nameof(WindowHeight));
                    OnPropertyChanged(nameof(WindowWidth));

                    OnPropertyChanged(nameof(TableSize10));
                    OnPropertyChanged(nameof(TableSize20));
                    OnPropertyChanged(nameof(TableSize30));
                
            }
        }

        private double windowWidth = 530;
        public double WindowWidth
        {
            get => windowWidth;
            set
            {
                windowWidth = value;
                OnPropertyChanged();
            }
        }

        private double windowHeight = 600;
        public double WindowHeight
        {
            get => windowHeight;
            set
            {
                windowHeight = value;
                OnPropertyChanged();
            }
        }


        public int TableSize
        {
            get { return model.BoardSize; }
        }

        public event EventHandler? NewGame;
        public event EventHandler? LoadGame;
        public event EventHandler? SaveGame;
        public event EventHandler? QuitGame;

        public ReversiViewModel(ReversiGameModel model)
        {
            this.model = model;
            //eventhandlerek, előző beadandóból igen ki kellene nézni őket

            NewGameCommand = new DelegateCommand(param => OnNewGame());
            LoadGameCommand = new DelegateCommand(param => OnLoadGame());
            SaveGameCommand = new DelegateCommand(param => OnSaveGame());
            QuitGameCommand = new DelegateCommand(param => OnQuitGame());

            Fields = new ObservableCollection<ReversiField>();
            for(int i = 0; i < model.BoardSize; i++)
            {
                for(int j = 0; j < model.BoardSize; j++)
                {
                    Fields.Add(new ReversiField
                    {
                        X = j,
                        Y = i,
                        StepCommand = new DelegateCommand(param =>
                        {
                            if (param is Tuple<int, int> position)
                            {
                                model.Step(position.Item1, position.Item2);
                                RefreshTable();
                            }
                        })
                    });
                }
            }

            RefreshTable();
        }

        private void RefreshTable()
        {
            foreach(ReversiField field in Fields)
            {
                field.Player = model.GetPlayer(field.XY.Item1, field.XY.Item2);
            }

            //OnPropertyChanged(nameof(GameTime));
        }

        // itt hagytam abba egyelőre, nagyon kevésnek tűnik ez így, nemtom működni fog-e valami

        private void OnNewGame()
        {
            NewGame?.Invoke(this, EventArgs.Empty);
            
            switch(model.BoardSize)
            {
                case 10:
                    WindowHeight = 600; //ez itt se műxik
                    WindowWidth = 530;
                    break;

                case 20:
                    WindowHeight = 900;
                    WindowWidth = 830;
                    break;

                case 30:
                    WindowHeight = 1000;
                    WindowWidth = 930;
                    break;
            }

            RefreshTable();
        }
        private void OnLoadGame()
        {
            LoadGame?.Invoke(this, EventArgs.Empty);
            RefreshTable();
        }

        private void OnSaveGame()
        {
            SaveGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnQuitGame()
        {
            QuitGame?.Invoke(this, EventArgs.Empty);
        }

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
