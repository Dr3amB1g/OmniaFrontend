using System;

namespace OMNIA.Services
{
    /// <summary>
    /// Simple event service to notify when a game is launched
    /// </summary>
    public class GameLaunchEventService
    {
        private static GameLaunchEventService? _instance;
        private static readonly object _lock = new object();

        public static GameLaunchEventService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new GameLaunchEventService();
                        }
                    }
                }
                return _instance;
            }
        }

        // Event that fires when a game is launched
        public event EventHandler? GameLaunched;

        // Method to raise the event
        public void NotifyGameLaunched()
        {
            GameLaunched?.Invoke(this, EventArgs.Empty);
        }
    }
}
