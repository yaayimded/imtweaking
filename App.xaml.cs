using Microsoft.Win32;
using Reversi.Model;
using Reversi.Persistence;
using Reversi.WPF.View;
using Reversi.WPF.ViewModel;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Data;

namespace Reversi.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ReversiGameModel model = null!;
        private ReversiViewModel viewModel = null!;
        private MainWindow view = null!;

        public App()
        {
            Startup += new StartupEventHandler(App_Startup);
        }

        private void App_Startup(object? sender, StartupEventArgs e)
        {
            model = new ReversiGameModel(new ReversiDataAccess(), new ReversiTimer(), new ReversiTimer());
            model.GameOver += new EventHandler<ReversiEventArgs>(Model_GameOver);
            model.NewGame();

            viewModel = new ReversiViewModel(model);
            viewModel.NewGame += new EventHandler(ViewModel_NewGame);
            viewModel.LoadGame += new EventHandler(ViewModel_LoadGame);
            viewModel.SaveGame += new EventHandler(ViewModel_SaveGame);
            viewModel.QuitGame += new EventHandler(ViewModel_QuitGame);

            view = new MainWindow();
            view.DataContext = viewModel;
            view.Closing += new System.ComponentModel.CancelEventHandler(View_Closing);
            view.Show();
        }

        private void View_Closing(object? sender, CancelEventArgs e)
        {
            Boolean restartTimer = !model.IsGameOver;
            model.PauseGame();

            if (MessageBox.Show("Biztos, hogy ki akar lépni?", "Reversi", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                e.Cancel = true;

                if (restartTimer)
                    model.ResumeGame();
            }
        }

        private void ViewModel_NewGame(object? sender, EventArgs e)
        {
            model.NewGame();
        }

        private void ViewModel_LoadGame(object? sender, System.EventArgs e)
        {
            Boolean restartTimer = !model.IsGameOver;
            model.PauseGame();

            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog(); // dialógusablak
                openFileDialog.Title = "Sudoku tábla betöltése";
                openFileDialog.Filter = "Sudoku tábla|*.stl";
                if (openFileDialog.ShowDialog() == true)
                {
                    // játék betöltése
                    model.Load(openFileDialog.FileName);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("A fájl betöltése sikertelen!", "Sudoku", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            if (restartTimer) // ha szükséges, elindítjuk az időzítőt
                model.ResumeGame();
        }

        private void ViewModel_SaveGame(object? sender, EventArgs e)
        {
            Boolean restartTimer = !model.IsGameOver;
            model.PauseGame();

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog(); // dialógablak
                saveFileDialog.Title = "Sudoku tábla betöltése";
                saveFileDialog.Filter = "Sudoku tábla|*.stl";
                if (saveFileDialog.ShowDialog() == true)
                {
                    try
                    {
                        // játéktábla mentése
                        model.Save(saveFileDialog.FileName);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Játék mentése sikertelen!" + Environment.NewLine + "Hibás az elérési út, vagy a könyvtár nem írható.", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch
            {
                MessageBox.Show("A fájl mentése sikertelen!", "Sudoku", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            if (restartTimer) // ha szükséges, elindítjuk az időzítőt
                model.ResumeGame();
        }

        private void ViewModel_QuitGame(object? sender, System.EventArgs e)
        {
            view.Close(); // ablak bezárása
        }

        private void Model_GameOver(object? sender, ReversiEventArgs e)
        {
            if (e.Winner == Players.White)
            {
                MessageBox.Show("Fehér játékos győzött!", "Reversi játék", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            }
            else if (e.Winner == Players.Black)
            {
                MessageBox.Show("Fekete játékos győzött!", "Reversi játék", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            }
            else
            {
                MessageBox.Show("Döntetlen!", "Reversi játék", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            }
        }
    }

}
