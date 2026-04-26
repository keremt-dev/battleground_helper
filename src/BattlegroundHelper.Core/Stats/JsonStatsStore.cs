using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BattlegroundHelper.Core.Stats
{
    public sealed class JsonStatsStore : IStatsStore
    {
        private readonly string _path;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonStatsStore(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Stats path must not be empty.", nameof(path));

            _path = path;
            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(_path))
                Save(new StatsDocument());
        }

        public void AddMatch(MatchRecord match)
        {
            var document = Load();
            document.Matches.RemoveAll(m => m.MatchId == match.MatchId);
            document.Matches.Add(match);
            Save(document);
        }

        public void AddTurn(TurnRecord turn)
        {
            var document = Load();
            document.Turns.Add(turn);
            Save(document);
        }

        public IReadOnlyList<MatchRecord> GetRecentMatches(int count)
        {
            return Load().Matches
                .OrderByDescending(m => m.StartedAt)
                .Take(count)
                .ToList();
        }

        public HeroStats GetHeroStats(string hero)
        {
            var matches = Load().Matches
                .Where(m => string.Equals(m.Hero, hero, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count == 0)
                return new HeroStats { Hero = hero };

            return new HeroStats
            {
                Hero = hero,
                Games = matches.Count,
                AveragePlacement = matches.Average(m => m.Placement),
                Top4Rate = matches.Count(m => m.Placement >= 1 && m.Placement <= 4) / (double)matches.Count,
                Top1Rate = matches.Count(m => m.Placement == 1) / (double)matches.Count
            };
        }

        private StatsDocument Load()
        {
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<StatsDocument>(json, _jsonOptions) ?? new StatsDocument();
        }

        private void Save(StatsDocument document)
        {
            File.WriteAllText(_path, JsonSerializer.Serialize(document, _jsonOptions));
        }
    }
}
