using System.Windows;
using System.Windows.Threading;

namespace Marychev_homework_laba15
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer timer = new();
        private TimeSpan remainingTime = TimeSpan.FromMinutes(25);
        private bool isRunning = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            UpdateTimerDisplay();
        }
        private void InitializeTimer()
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }
        private void UpdateTimerDisplay()
        {
            TimerTextBlock.Text = $"{remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";
        }
        private void Timer_Tick(object? sender, EventArgs e)
        {
            remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1));
            UpdateTimerDisplay();

            if (remainingTime.TotalSeconds <= 0)
            {
                timer.Stop();
                isRunning = false;
                StartButton.IsEnabled = true;
                MessageBox.Show("Время вышло");
            }
        }
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isRunning)
            {
                timer.Start();
                isRunning = true;
                StartButton.IsEnabled = false;
            }
        }
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            isRunning = false;
            remainingTime = TimeSpan.FromMinutes(25);
            UpdateTimerDisplay();
            StartButton.IsEnabled = true;
        }
    }
}