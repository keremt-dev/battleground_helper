using System;
using System.Linq;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Core.Meta;

namespace BattlegroundHelper.Core.Advice
{
    public sealed class RuleBasedAdviceEngine : IAdviceEngine
    {
        private readonly IMetaProvider _metaProvider;

        public RuleBasedAdviceEngine(IMetaProvider metaProvider)
        {
            _metaProvider = metaProvider ?? throw new ArgumentNullException(nameof(metaProvider));
        }

        public AdviceResponse GetAdvice(AdviceRequest request)
        {
            var snapshot = request?.Snapshot ?? new GameSnapshot();

            if (snapshot.Phase == GamePhase.HeroSelect)
                return HeroPickAdvice(snapshot);

            if (snapshot.Phase == GamePhase.Recruit)
                return RecruitAdvice(snapshot);

            return new AdviceResponse
            {
                Recommendation = new Recommendation
                {
                    Action = AdviceAction.Hold,
                    Confidence = 0.4,
                    Title = "No active decision",
                    Reason = "The helper only gives MVP advice during hero select and recruit phases."
                }
            };
        }

        private AdviceResponse HeroPickAdvice(GameSnapshot snapshot)
        {
            var offeredHeroes = (snapshot.OfferedHeroes ?? Enumerable.Empty<HeroOption>())
                .Where(h => h != null)
                .ToList();

            var ranked = offeredHeroes
                .Select(h => _metaProvider.GetHero(h.Name))
                .OrderBy(h => h.AveragePlacement)
                .ThenByDescending(h => h.Top4Rate)
                .ToList();

            var best = ranked.FirstOrDefault() ?? _metaProvider.GetHero("");

            return new AdviceResponse
            {
                Recommendation = new Recommendation
                {
                    Action = AdviceAction.PickHero,
                    Confidence = best.Name == "Unknown" ? 0.45 : 0.72,
                    Title = best.Name == "Unknown" ? "Pick your strongest comfort hero" : $"Pick {best.Name}",
                    Reason = best.Plan
                },
                Meta = new AdviceMeta
                {
                    HeroTier = best.Tier,
                    SuggestedDirections = (best.Directions ?? Enumerable.Empty<string>()).ToList()
                }
            };
        }

        private AdviceResponse RecruitAdvice(GameSnapshot snapshot)
        {
            var heroMeta = _metaProvider.GetHero(snapshot.Hero);
            var board = (snapshot.Board ?? Enumerable.Empty<MinionState>())
                .Where(m => m != null)
                .ToList();
            var shop = (snapshot.Shop ?? Enumerable.Empty<ShopItem>())
                .Where(s => s != null)
                .ToList();
            var tripleCandidates = (snapshot.TripleCandidates ?? Enumerable.Empty<string>())
                .Where(candidate => !string.IsNullOrWhiteSpace(candidate))
                .ToList();
            var boardPower = board.Sum(m => m.Attack + m.Health);
            var shopValue = shop.Sum(s => s.Attack + s.Health + s.TavernTier);

            if (tripleCandidates.Count > 0 && snapshot.Gold < 6 && !snapshot.IsFrozen)
            {
                return Response(
                    AdviceAction.Freeze,
                    0.78,
                    "Freeze for the triple",
                    $"You have a triple candidate: {tripleCandidates[0]}. Preserve the shop if you cannot buy it now.",
                    heroMeta);
            }

            if (snapshot.Turn == 1 && snapshot.Gold >= 3 && shop.Count > 0)
            {
                return Response(
                    AdviceAction.Buy,
                    0.82,
                    "Buy the best tempo minion",
                    "Turn 1 is usually about putting stats on board instead of rolling.",
                    heroMeta);
            }

            if (snapshot.Health > 0 && snapshot.Health <= 20 && boardPower < 18 && shop.Count > 0)
            {
                return Response(
                    AdviceAction.Stabilize,
                    0.74,
                    "Stabilize before leveling",
                    "Your health and board are low, so buying immediate stats is safer than taking a greedy level.",
                    heroMeta);
            }

            if (snapshot.TavernUpgradeCost > 0 &&
                snapshot.Gold >= snapshot.TavernUpgradeCost &&
                snapshot.TavernTier <= 4 &&
                boardPower >= 12 &&
                shopValue < 30)
            {
                return Response(
                    AdviceAction.Level,
                    0.73,
                    $"Level to Tavern {snapshot.TavernTier + 1}",
                    "Your board is stable enough and the current shop is not strong enough to delay the upgrade.",
                    heroMeta);
            }

            if (snapshot.Gold > 1 && shop.Count > 0 && shopValue < 18)
            {
                return Response(
                    AdviceAction.Roll,
                    0.62,
                    "Roll for a better shop",
                    "The visible shop has low immediate value and you have enough gold to look for stronger options.",
                    heroMeta);
            }

            if (shop.Count > 0)
            {
                return Response(
                    AdviceAction.Buy,
                    0.66,
                    "Buy for tempo",
                    "The current shop is acceptable and spending gold on stats is better than floating resources.",
                    heroMeta);
            }

            return Response(
                AdviceAction.Hold,
                0.5,
                "Hold position",
                "There is no clear shop action from the available snapshot.",
                heroMeta);
        }

        private static AdviceResponse Response(
            AdviceAction action,
            double confidence,
            string title,
            string reason,
            HeroMeta heroMeta)
        {
            return new AdviceResponse
            {
                Recommendation = new Recommendation
                {
                    Action = action,
                    Confidence = confidence,
                    Title = title,
                    Reason = reason,
                    Alternatives =
                    {
                        new AlternativeRecommendation
                        {
                            Action = AdviceAction.Buy,
                            Reason = "Buying is the safe fallback when the board is behind or the rule confidence is low."
                        }
                    }
                },
                Meta = new AdviceMeta
                {
                    HeroTier = heroMeta.Tier,
                    SuggestedDirections = (heroMeta.Directions ?? Enumerable.Empty<string>()).ToList()
                }
            };
        }
    }
}
