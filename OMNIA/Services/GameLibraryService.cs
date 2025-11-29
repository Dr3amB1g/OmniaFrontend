using System.Collections.Generic;
using System.Linq;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class GameLibraryService
    {
        private readonly SteamLibraryService _steamService;
        private readonly EpicGamesService _epicService;
        private readonly XboxLibraryService _xboxService;
        private readonly GOGLibraryService _gogService;
        private readonly OriginLibraryService _originService;
        private readonly UbisoftLibraryService _ubisoftService;
        private readonly BattleNetLibraryService _battleNetService;
        private readonly RockstarLibraryService _rockstarService;
        private readonly RiotLibraryService _riotService;

        public GameLibraryService()
        {
            _steamService = new SteamLibraryService();
            _epicService = new EpicGamesService();
            _xboxService = new XboxLibraryService();
            _gogService = new GOGLibraryService();
            _originService = new OriginLibraryService();
            _ubisoftService = new UbisoftLibraryService();
            _battleNetService = new BattleNetLibraryService();
            _rockstarService = new RockstarLibraryService();
            _riotService = new RiotLibraryService();
        }

        public List<GameInfo> GetAllGames()
        {
            var allGames = new List<GameInfo>();

            // Get Steam games
            if (_steamService.IsSteamInstalled())
            {
                var steamGames = _steamService.GetInstalledGames();
                allGames.AddRange(steamGames);
            }

            // Get Epic games
            if (_epicService.IsEpicInstalled())
            {
                var epicGames = _epicService.GetInstalledGames();
                allGames.AddRange(epicGames);
            }

            // Get Xbox/Microsoft Store games
            if (_xboxService.IsXboxInstalled())
            {
                var xboxGames = _xboxService.GetInstalledGames();
                allGames.AddRange(xboxGames);
            }

            // Get GOG games
            if (_gogService.IsGOGInstalled())
            {
                var gogGames = _gogService.GetInstalledGames();
                allGames.AddRange(gogGames);
            }

            // Get Origin/EA App games
            if (_originService.IsOriginInstalled())
            {
                var originGames = _originService.GetInstalledGames();
                allGames.AddRange(originGames);
            }

            // Get Ubisoft Connect games
            if (_ubisoftService.IsUbisoftInstalled())
            {
                var ubisoftGames = _ubisoftService.GetInstalledGames();
                allGames.AddRange(ubisoftGames);
            }

            // Get Battle.net games
            if (_battleNetService.IsBattleNetInstalled())
            {
                var battleNetGames = _battleNetService.GetInstalledGames();
                allGames.AddRange(battleNetGames);
            }

            // Get Rockstar games
            if (_rockstarService.IsRockstarInstalled())
            {
                var rockstarGames = _rockstarService.GetInstalledGames();
                allGames.AddRange(rockstarGames);
            }

            // Get Riot games
            if (_riotService.IsRiotInstalled())
            {
                var riotGames = _riotService.GetInstalledGames();
                allGames.AddRange(riotGames);
            }

            // Sort by name
            return allGames.OrderBy(g => g.Name).ToList();
        }

        public Dictionary<GameLauncher, int> GetGameCountByLauncher()
        {
            var counts = new Dictionary<GameLauncher, int>();
            var games = GetAllGames();

            foreach (var game in games)
            {
                if (counts.ContainsKey(game.Launcher))
                    counts[game.Launcher]++;
                else
                    counts[game.Launcher] = 1;
            }

            return counts;
        }

        public long GetTotalSizeBytes()
        {
            return GetAllGames().Sum(g => g.SizeBytes);
        }
    }
}
