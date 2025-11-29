using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace OMNIA.Views
{
    public partial class TaskManagerWindow : Window
    {
        private DispatcherTimer? _loadingTimer;

        public TaskManagerWindow()
        {
            InitializeComponent();
            Loaded += TaskManagerWindow_Loaded;
        }

        private void TaskManagerWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Hide the loading panel after a short delay to allow Task Manager to load
            _loadingTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };
            _loadingTimer.Tick += (s, args) =>
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
                _loadingTimer?.Stop();
            };
            _loadingTimer.Start();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                // Double-click to maximize/restore
                WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            }
            else
            {
                // Single click to drag
                DragMove();
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _loadingTimer?.Stop();
        }
    }
}
