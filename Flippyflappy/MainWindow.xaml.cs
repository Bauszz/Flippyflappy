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
        const double NormalJumpStrength = -8;
        double JumpStrength = NormalJumpStrength;
        bool gameOn;
        const double PipeGap = 150;
        const double PipeWidth = 60;
        const double PipeSpeed = 3;
        const double MinimumPipeHeight = 60;
        readonly Rectangle pipeTop;
        readonly Rectangle pipeBottom;
        readonly Random random = new();
        double pipeX;
        double gapY = 180;
        int score;
        bool pipePassed;
        bool EventOn;
        readonly DispatcherTimer eventCheckTimer;
        readonly DispatcherTimer eventDurationTimer;

        public MainWindow()
        {
            InitializeComponent();
            pipeTop = CreatePipe();
            pipeBottom = CreatePipe();
            GameCanvas.Children.Add(pipeTop);
            GameCanvas.Children.Add(pipeBottom);

            bird = CreateBird();
            GameCanvas.Children.Add(bird);
            Canvas.SetLeft(bird, BirdX);
            Canvas.SetTop(bird, birdY);
            pipeX = double.IsNaN(GameCanvas.Width) ? 400 : GameCanvas.Width;
            gameOn = true;

            gameTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };
            gameTimer.Tick += Engineergaming;

            eventCheckTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(10)
            };
            eventCheckTimer.Tick += EventCheckTimer_Tick;

            eventDurationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            eventDurationTimer.Tick += EventDurationTimer_Tick;

            gameTimer.Start();
            eventCheckTimer.Start();
            GameCanvas.Focus();
        }

        private void Engineergaming(object? sender, EventArgs e)
        {
            if (!gameOn)
            {
                gameTimer.Stop();
                return;
            }

            Resetpipe();

            velocity += Gravity;
            birdY += velocity;

            const double ceiling = 0;
            double ground = GameCanvas.ActualHeight - bird.Height;

            if (birdY >= ground)
            {
                birdY = ground;
                EndGame();
            }
            else if (birdY <= ceiling)
            {
                birdY = ceiling;
                EndGame();
            }

            Canvas.SetTop(bird, birdY);

            if (IsPipeCollision())
            {
                EndGame();
            }
        }

        private void Resetpipe()
        {
            double canvasHeight = GameCanvas.ActualHeight;
            double canvasWidth = GameCanvas.ActualWidth;

            if (canvasHeight <= 0)
            {
                return;
            }

            if (canvasWidth <= 0)
            {
                canvasWidth = 400;
            }

            pipeX -= PipeSpeed;

            if (pipeX + PipeWidth < 0)
            {
                pipeX = canvasWidth;
                pipePassed = false;
                double maximumGapY = canvasHeight - PipeGap - MinimumPipeHeight;
                gapY = MinimumPipeHeight + random.NextDouble() * (maximumGapY - MinimumPipeHeight);
            }

            if (!pipePassed && pipeX + PipeWidth < BirdX)
            {
                pipePassed = true;
                score++;
                ScoreText.Text = $"Score: {score}";
            }

            pipeTop.Height = gapY;
            pipeBottom.Height = canvasHeight - gapY - PipeGap;
            Canvas.SetLeft(pipeTop, pipeX);
            Canvas.SetTop(pipeTop, 0);
            Canvas.SetLeft(pipeBottom, pipeX);
            Canvas.SetTop(pipeBottom, gapY + PipeGap);
        }

        private void EventCheckTimer_Tick(object? sender, EventArgs e)
        {
            if (!gameOn || EventOn)
            {
                return;
            }

            double eventChance = Math.Min(0.10 + score * 0.05, 0.90);

            if (random.NextDouble() > eventChance)
            {
                return;
            }

            EventOn = true;
            eventDurationTimer.Start();

            if (random.Next(2) == 0)
            {
                JumpStrength = NormalJumpStrength * 0.6;
                EventText.Text = "RAIN!";
            }
            else
            {
                FogOverlay.Visibility = Visibility.Visible;
                EventText.Text = "FOG!";
            }

            EventText.Visibility = Visibility.Visible;
        }

        private void EventDurationTimer_Tick(object? sender, EventArgs e)
        {
            ResetEventState();
        }

        private Rectangle CreatePipe()
        {
            return new Rectangle
            {
                Width = PipeWidth,
                Fill = Brushes.Green
            };
        }

        private bool IsPipeCollision()
        {
            Rect birdBounds = new(BirdX, birdY, bird.Width, bird.Height);
            Rect topPipeBounds = new(pipeX, 0, pipeTop.Width, pipeTop.Height);
            Rect bottomPipeBounds = new(pipeX, gapY + PipeGap, pipeBottom.Width, pipeBottom.Height);

            return birdBounds.IntersectsWith(topPipeBounds) || birdBounds.IntersectsWith(bottomPipeBounds);
        }

        private void EndGame()
        {
            gameOn = false;
            eventCheckTimer.Stop();
            ResetEventState();
            RestartText.Visibility = Visibility.Visible;
        }

        private void ResetEventState()
        {
            eventDurationTimer.Stop();
            EventOn = false;
            JumpStrength = NormalJumpStrength;
            FogOverlay.Visibility = Visibility.Collapsed;
            EventText.Visibility = Visibility.Collapsed;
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
            ResetEventState();
            birdY = 255;
            velocity = 0;
            pipeX = GameCanvas.ActualWidth > 0 ? GameCanvas.ActualWidth : 400;
            gapY = 180;
            score = 0;
            pipePassed = false;
            ScoreText.Text = "Score: 0";
            RestartText.Visibility = Visibility.Collapsed;
            gameTimer.Start();
            gameOn = true;
            eventCheckTimer.Start();
            Canvas.SetLeft(bird, BirdX);
            Canvas.SetTop(bird, birdY);
        }
    }
}