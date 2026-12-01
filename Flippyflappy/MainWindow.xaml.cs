using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Flippyflappy
{
    public partial class MainWindow : Window
    {
        readonly DispatcherTimer gameTimer;
        readonly Ellipse bird;
        double birdY = 255;
        double velocity;
        const double BirdX = 60;
        const double Gravity = 0.5;
        const double JumpStrength = -8;
        bool gameOn;

        public MainWindow()
        {
            InitializeComponent();
            bird = CreateBird();
            GameCanvas.Children.Add(bird);
            Canvas.SetLeft(bird, BirdX);
            Canvas.SetTop(bird, birdY);
            gameOn = true;

            gameTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };
            gameTimer.Tick += Engineergaming;
            gameTimer.Start();
            GameCanvas.Focus();
        }

        private void Engineergaming(object? sender, EventArgs e)
        {
            if (!gameOn)
            {
                gameTimer.Stop();
                return;
            }

            velocity += Gravity;
            birdY += velocity;

            const double ceiling = 0;
            double ground = GameCanvas.ActualHeight - bird.Height;

            if (birdY >= ground)
            {
                birdY = ground;
                gameOn = false;
            }
            else if (birdY <= ceiling)
            {
                birdY = ceiling;
                gameOn = false;
            }

            Canvas.SetTop(bird, birdY);
        }

        private Ellipse CreateBird()
        {
            return new Ellipse
            {
                Width = 30,
                Height = 30,
                Fill = Brushes.Yellow
            };
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space || e.Key == Key.Up)
            {
                Jump();
            }
        }

        private void Jump()
        {
            if (gameOn)
            {
                velocity = JumpStrength;
            }
            else
            {
                Startgame();
            }
        }

        private void Startgame()
        {
            birdY = 255;
            velocity = 0;
            gameTimer.Start();
            gameOn = true;
            Canvas.SetLeft(bird, BirdX);
            Canvas.SetTop(bird, birdY);
        }
    }
}