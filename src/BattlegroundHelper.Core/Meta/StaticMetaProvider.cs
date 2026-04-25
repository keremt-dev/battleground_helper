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

        public StaticMetaProvider(MetaDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            Patch = document.Patch ?? "";
            _heroes = new Dictionary<string, HeroMeta>(StringComparer.OrdinalIgnoreCase);

            foreach (var hero in document.Heroes ?? Enumerable.Empty<HeroMeta>())
            {
                if (hero == null)
                    continue;

                if (string.IsNullOrWhiteSpace(hero.Name))
                    throw new InvalidOperationException("Meta document contains a blank hero name.");

                hero.Directions = hero.Directions ?? new List<string>();

                if (_heroes.ContainsKey(hero.Name))
                    throw new InvalidOperationException($"Duplicate hero name in meta document: {hero.Name}");

                _heroes.Add(hero.Name, hero);
            }
        }

        public string Patch { get; }

        public HeroMeta GetHero(string heroName)
        {
            if (string.IsNullOrWhiteSpace(heroName))
                return CreateDefaultHero();

            return _heroes.TryGetValue(heroName, out var hero) ? hero : CreateDefaultHero();
        }

        private static HeroMeta CreateDefaultHero()
        {
            return new HeroMeta
            {
                Name = "Unknown",
                Tier = "C",
                AveragePlacement = 4.5,
                Top4Rate = 0.5,
                Plan = "Use standard tempo rules until more specific hero data is available."
            };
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
