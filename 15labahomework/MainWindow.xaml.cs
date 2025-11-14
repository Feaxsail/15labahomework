using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace _15labahomework
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer;
        private int _remainingSeconds;
        private bool _isRunning;

        public MainWindow()
        {
            InitializeComponent();

            
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            
            ResetTimer();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_remainingSeconds > 0)
            {
                _remainingSeconds--;
                UpdateTimerDisplay();
            }
            else
            {
                
                _timer.Stop();
                _isRunning = false;
                StartButton.Content = "Старт";

               
                MessageBox.Show("Время вышло! Фокус-сессия завершена.",
                              "Focus Timer",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRunning)
            {
                
                _timer.Start();
                _isRunning = true;
                StartButton.Content = "Пауза";
                DurationComboBox.IsEnabled = false;
            }
            else
            {
                
                _timer.Stop();
                _isRunning = false;
                StartButton.Content = "Продолжить";
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            _isRunning = false;
            StartButton.Content = "Старт";
            DurationComboBox.IsEnabled = true;
            ResetTimer();
        }

        private void DurationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isRunning)
            {
                ResetTimer();
            }
        }

        private void ResetTimer()
        {
            if (DurationComboBox.SelectedItem is ComboBoxItem selectedItem &&
                selectedItem.Tag is string tagValue &&
                int.TryParse(tagValue, out int seconds))
            {
                _remainingSeconds = seconds;
                UpdateTimerDisplay();
            }
        }

        private void UpdateTimerDisplay()
        {
            int minutes = _remainingSeconds / 60;
            int seconds = _remainingSeconds % 60;
            TimerText.Text = $"{minutes:D2}:{seconds:D2}";
        }
    }
}
