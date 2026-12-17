using System;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace GuessingGame
{
    public partial class MainWindow : Window
    {
        // ==================== GAME VARIABLES ====================
        private string PlayerName = "";
        private int Tries = 5;
        private int Level = 1;
        private int Score = 0;
        private int HiddenNumber;
        private bool GameStarted = false;
        private bool GameEnded = false;
        private bool IsMusicOn = true;

        // ==================== SOUND PLAYERS ====================
        private readonly SoundPlayer CorrectSound = new();
        private readonly SoundPlayer WrongSound = new();
        private readonly SoundPlayer ClickSound = new();
        private readonly SoundPlayer BackgroundMusic = new();
        private readonly SoundPlayer WinSound = new();
        private readonly SoundPlayer LoseSound = new();

        // ==================== CONSTRUCTOR ====================
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                CorrectSound.SoundLocation = "Assets/Sounds/correct.wav";
                WrongSound.SoundLocation = "Assets/Sounds/wrong.wav";
                ClickSound.SoundLocation = "Assets/Sounds/click.wav";
                BackgroundMusic.SoundLocation = "Assets/Sounds/background.wav";
                WinSound.SoundLocation = "Assets/Sounds/win.wav";
                LoseSound.SoundLocation = "Assets/Sounds/lose.wav";
            }
            catch { }
        }

        // ==================== WINDOW LOADED ====================
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            StartBackgroundMusic();
        }

        // ==================== WINDOW STATE CHANGED ====================
        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Minimized)
            {
            }
            else if (this.WindowState == WindowState.Normal)
            {
                GameUIGrid.Margin = new Thickness(20);
            }
            else if (this.WindowState == WindowState.Maximized)
            {
                GameUIGrid.Margin = new Thickness(30, 50, 30, 30);
            }
        }

        // ==================== BACKGROUND MUSIC ====================
        private void StartBackgroundMusic()
        {
            if (!IsMusicOn) return;

            try
            {
                if (System.IO.File.Exists("Assets/Sounds/background.wav"))
                {
                    BackgroundMusic.SoundLocation = "Assets/Sounds/background.wav";
                    BackgroundMusic.PlayLooping();
                }
                else if (System.IO.File.Exists("Assets/Sounds/background.mp3"))
                {
                    bgMusic.Source = new Uri(System.IO.Path.GetFullPath("Assets/Sounds/background.mp3"));
                    bgMusic.Volume = 0.4;
                    bgMusic.Play();
                    bgMusic.MediaEnded += (s, args) => bgMusic.Position = TimeSpan.Zero;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Music error: " + ex.Message);
            }
        }

        private void StopBackgroundMusic()
        {
            try { BackgroundMusic.Stop(); } catch { }
            try { bgMusic.Stop(); } catch { }
        }

        // ==================== SOUND EFFECTS ====================
        private void PlayCorrectSound()
        {
            try { CorrectSound.Play(); } catch { }
        }

        private void PlayWrongSound()
        {
            try { WrongSound.Play(); } catch { }
        }

        private void PlayClickSound()
        {
            try { ClickSound.Play(); } catch { }
        }

        private void PlayWinSound()
        {
            try { WinSound.Play(); } catch { }
        }

        private void PlayLoseSound()
        {
            try { LoseSound.Play(); } catch { }
        }

        // ==================== START BUTTON ====================
        private void Start_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();

            PlayerName = txtPlayerName.Text.Trim();

            if (string.IsNullOrEmpty(PlayerName))
            {
                MessageBox.Show("Please enter your name!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            GameStarted = true;
            GameEnded = false;
            Tries = 5;
            HiddenNumber = GenerateRandomNumber();

            btnRestart.Visibility = Visibility.Visible;

            UpdateUI();
            txtWelcomeBig.Text = $"Hi {PlayerName}!";
            txtWelcome.Text = "Guess a number between 1 and 100.";
            txtHint.Text = "";
            txtNumberInput.Text = "";

            NumberInputPanel.Visibility = Visibility.Visible;
            btnStart.Visibility = Visibility.Collapsed;

        }

        // ==================== GUESS BUTTON ====================
        private void Guess_Click(object sender, RoutedEventArgs e)
        {
            if (!GameStarted || GameEnded) return;

            PlayClickSound();

            if (!int.TryParse(txtNumberInput.Text, out int guessedNumber))
            {
                txtHint.Text = "Invalid input! Please enter a number.";
                PlayWrongSound();
                return;
            }

            if (guessedNumber < 1 || guessedNumber > 100)
            {
                txtHint.Text = "OUT OF RANGE! Please enter 1-100.";
                txtNumberInput.Text = "";
                PlayWrongSound();
                return;
            }

            if (guessedNumber == HiddenNumber)
            {
                PlayWinSound();
                Score += (Tries * 10);
                Level++;
                GameEnded = true;
                txtHint.Text = $"CONGRATULATIONS {PlayerName}!\nYou guessed the number {HiddenNumber} correctly!\n+{Tries * 10} Points!";
                ShowResultImage("win");
                OverlayPanel.Visibility = Visibility.Visible;
                btnContinue.Visibility = Visibility.Visible;
                btnBack.Visibility = Visibility.Collapsed;
            }
            else
            {
                PlayWrongSound();
                Tries--;

                if (Tries <= 0)
                {
                    PlayLoseSound();
                    GameEnded = true;
                    txtHint.Text = $"GAME OVER {PlayerName}!\nThe hidden number was: {HiddenNumber}";
                    ShowResultImage("lose");
                    OverlayPanel.Visibility = Visibility.Visible;
                    btnContinue.Visibility = Visibility.Collapsed;
                    btnBack.Visibility = Visibility.Visible;
                }
                else
                {
                    string hint = guessedNumber < HiddenNumber ? "HIGHER" : "LOWER";
                    txtHint.Text = $"WRONG! Try {hint}.";
                    txtNumberInput.Text = "";
                }
            }

            UpdateUI();
        }

        // ==================== GIVE UP BUTTON ====================
        private void GiveUp_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to give up {PlayerName}?\n\nThis means you lose the game.",
                "Confirm Give Up",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                PlayLoseSound();
                GameEnded = true;
                txtHint.Text = $"GAME OVER {PlayerName}!\nYou gave up!\nThe hidden number was: {HiddenNumber}";
                ShowResultImage("lose");
                OverlayPanel.Visibility = Visibility.Visible;
                btnContinue.Visibility = Visibility.Collapsed;
                btnBack.Visibility = Visibility.Visible;
            }
        }

        // ==================== RESTART BUTTON ====================
        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to RESTART?\n\nThis will reset your score, level, and attempts.",
                "Confirm Restart",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                GameStarted = false;
                GameEnded = false;
                Tries = 5;
                Level = 1;
                Score = 0;
                PlayerName = "";
                HiddenNumber = 0;

                txtPlayerName.Text = "";
                txtNumberInput.Text = "";
                txtHint.Text = "";
                txtWelcomeBig.Text = "Welcome!";
                txtWelcome.Text = "Enter your name and click START to begin.";

                btnStart.Visibility = Visibility.Visible;
                NumberInputPanel.Visibility = Visibility.Collapsed;
                btnRestart.Visibility = Visibility.Collapsed;

                UpdateUI();

            }
        }

        // ==================== QUIT BUTTON ====================
        private void Quit_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to QUIT the game?",
                "Confirm Quit",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                StopBackgroundMusic();
                Application.Current.Shutdown();
            }
        }

        // ==================== CONTINUE BUTTON ====================
        private void Continue_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();
            OverlayPanel.Visibility = Visibility.Collapsed;
            StartNewGame();
        }

        // ==================== BACK BUTTON ====================
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            PlayClickSound();
            OverlayPanel.Visibility = Visibility.Collapsed;
            ResetToStartScreen();
        }

        // ==================== START NEW GAME ====================
        private void StartNewGame()
        {
            GameStarted = true;
            GameEnded = false;
            Tries = 5;
            HiddenNumber = GenerateRandomNumber();

            UpdateUI();
            txtWelcomeBig.Text = $"Hi {PlayerName}!";
            txtWelcome.Text = "Guess a number between 1 and 100.";
            txtHint.Text = "";
            txtNumberInput.Text = "";

            NumberInputPanel.Visibility = Visibility.Visible;
            btnStart.Visibility = Visibility.Collapsed;
            btnRestart.Visibility = Visibility.Visible;

            System.Diagnostics.Debug.WriteLine($"New Hidden Number: {HiddenNumber}");
        }

        // ==================== RESET TO START SCREEN ====================
        private void ResetToStartScreen()
        {
            GameStarted = false;
            GameEnded = false;
            Tries = 5;
            Level = 1;
            Score = 0;
            PlayerName = "";
            HiddenNumber = 0;

            txtPlayerName.Text = "";
            txtNumberInput.Text = "";
            txtHint.Text = "";
            txtWelcomeBig.Text = "Welcome!";
            txtWelcome.Text = "Enter your name and click START to begin.";

            btnStart.Visibility = Visibility.Visible;
            NumberInputPanel.Visibility = Visibility.Collapsed;
            btnRestart.Visibility = Visibility.Collapsed;

            UpdateUI();

            System.Diagnostics.Debug.WriteLine("Reset to start screen");
        }

        // ==================== GENERATE RANDOM NUMBER ====================
        private static int GenerateRandomNumber()
        {
            Random random = new();
            return random.Next(1, 101);
        }

        // ==================== UPDATE UI ====================
        private void UpdateUI()
        {
            txtTries.Text = Tries.ToString();
            txtLevel.Text = Level.ToString();
            txtScore.Text = Score.ToString();
        }

        // ==================== SHOW RESULT IMAGE ====================
        private void ShowResultImage(string result)
        {
            string imagePath = result == "win" ? "Assets/Images/win.png" : "Assets/Images/lose.png";
            imgResult.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
        }
    }
}