using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BattlegroundHelper.Core.Meta
{
    public sealed class StaticMetaProvider : IMetaProvider
    {
        private readonly Dictionary<string, HeroMeta> _heroes;
        private readonly HeroMeta _defaultHero = new HeroMeta
        {
            Name = "Unknown",
            Tier = "C",
            AveragePlacement = 4.5,
            Top4Rate = 0.5,
            Plan = "Use standard tempo rules until more specific hero data is available."
        };

        public StaticMetaProvider(MetaDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            Patch = document.Patch;
            _heroes = document.Heroes.ToDictionary(h => h.Name, StringComparer.OrdinalIgnoreCase);
        }

        public string Patch { get; }

        public HeroMeta GetHero(string heroName)
        {
            if (string.IsNullOrWhiteSpace(heroName))
                return _defaultHero;

            return _heroes.TryGetValue(heroName, out var hero) ? hero : _defaultHero;
        }

        public static StaticMetaProvider FromJson(string json)
        {
            var document = JsonSerializer.Deserialize<MetaDocument>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (document == null)
                throw new InvalidOperationException("Meta JSON could not be parsed.");

            return new StaticMetaProvider(document);
        }

        public static StaticMetaProvider FromFile(string path)
        {
            return FromJson(File.ReadAllText(path));
        }
    }
}
