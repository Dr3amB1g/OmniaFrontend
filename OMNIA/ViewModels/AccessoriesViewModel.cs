using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using System.Windows.Threading;
using OMNIA.Models;
using OMNIA.Services;
using OMNIA.Utils;

namespace OMNIA.ViewModels
{
    public class AccessoriesViewModel : ViewModelBase, IDisposable
    {
        private readonly AccessoriesService _accessoriesService;
        private readonly Dispatcher _dispatcher;
        private readonly DispatcherTimer _refreshTimer;
        private ManagementEventWatcher? _deviceWatcher;

        public ObservableCollection<AccessoryInfo> Accessories { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> Mice { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> Keyboards { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> Headsets { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> Speakers { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> Microphones { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> Webcams { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> Controllers { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> Monitors { get; } = new ObservableCollection<AccessoryInfo>();
        public ObservableCollection<AccessoryInfo> OtherAccessories { get; } = new ObservableCollection<AccessoryInfo>();

        private bool _isLoading = true;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        private int _totalAccessories;
        public int TotalAccessories
        {
            get => _totalAccessories;
            set => SetProperty(ref _totalAccessories, value);
        }

        private int _connectedCount;
        public int ConnectedCount
        {
            get => _connectedCount;
            set => SetProperty(ref _connectedCount, value);
        }

        private string _statusText = "Loading accessories...";
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public AccessoriesViewModel()
        {
            _accessoriesService = new AccessoriesService();
            _dispatcher = Dispatcher.CurrentDispatcher;

            // Setup periodic refresh timer (every 3 seconds)
            _refreshTimer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromSeconds(3)
            };
            _refreshTimer.Tick += (s, e) => Task.Run(() => RefreshAccessories());

            // Setup device change watcher for instant detection
            SetupDeviceWatcher();

            // Load accessories asynchronously
            Task.Run(() => LoadAccessories());
        }

        private void SetupDeviceWatcher()
        {
            try
            {
                // Watch for USB device insertion/removal
                var query = new WqlEventQuery("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 2 OR EventType = 3");
                _deviceWatcher = new ManagementEventWatcher(query);
                _deviceWatcher.EventArrived += (s, e) =>
                {
                    // Small delay to let Windows finish registering the device
                    Task.Delay(500).ContinueWith(_ => RefreshAccessories());
                };
                _deviceWatcher.Start();
            }
            catch
            {
                // If event watcher fails, fall back to timer-only refresh
            }
        }

        private void LoadAccessories()
        {
            try
            {
                var accessories = _accessoriesService.GetConnectedAccessories();

                _dispatcher.Invoke(() =>
                {
                    UpdateCollections(accessories);
                    IsLoading = false;
                    _refreshTimer.Start(); // Start refresh timer after initial load
                });
            }
            catch (Exception ex)
            {
                _dispatcher.Invoke(() =>
                {
                    StatusText = "Error loading accessories";
                    IsLoading = false;
                });
            }
        }

        private void RefreshAccessories()
        {
            try
            {
                var accessories = _accessoriesService.GetConnectedAccessories();

                _dispatcher.Invoke(() =>
                {
                    // Only update if there's a change
                    if (HasChanges(accessories))
                    {
                        UpdateCollections(accessories);
                    }
                });
            }
            catch
            {
                // Silently handle refresh errors
            }
        }

        private bool HasChanges(System.Collections.Generic.List<AccessoryInfo> newAccessories)
        {
            if (newAccessories.Count != Accessories.Count)
                return true;

            var currentIds = Accessories.Select(a => a.DeviceId).OrderBy(x => x).ToList();
            var newIds = newAccessories.Select(a => a.DeviceId).OrderBy(x => x).ToList();

            return !currentIds.SequenceEqual(newIds);
        }

        private void UpdateCollections(System.Collections.Generic.List<AccessoryInfo> accessories)
        {
            Accessories.Clear();
            Mice.Clear();
            Keyboards.Clear();
            Headsets.Clear();
            Speakers.Clear();
            Microphones.Clear();
            Webcams.Clear();
            Controllers.Clear();
            Monitors.Clear();
            OtherAccessories.Clear();

            foreach (var accessory in accessories)
            {
                Accessories.Add(accessory);

                // Add to category-specific collections
                switch (accessory.Type)
                {
                    case AccessoryType.Mouse:
                        Mice.Add(accessory);
                        break;
                    case AccessoryType.Keyboard:
                        Keyboards.Add(accessory);
                        break;
                    case AccessoryType.Headset:
                        Headsets.Add(accessory);
                        break;
                    case AccessoryType.Speakers:
                        Speakers.Add(accessory);
                        break;
                    case AccessoryType.Microphone:
                        Microphones.Add(accessory);
                        break;
                    case AccessoryType.Webcam:
                        Webcams.Add(accessory);
                        break;
                    case AccessoryType.Controller:
                        Controllers.Add(accessory);
                        break;
                    case AccessoryType.Monitor:
                        Monitors.Add(accessory);
                        break;
                    default:
                        OtherAccessories.Add(accessory);
                        break;
                }
            }

            TotalAccessories = Accessories.Count;
            ConnectedCount = Accessories.Count(a => a.IsConnected);
            StatusText = $"{ConnectedCount} accessories detected";
        }

        public void Dispose()
        {
            _refreshTimer?.Stop();
            _deviceWatcher?.Stop();
            _deviceWatcher?.Dispose();
        }
    }
}
