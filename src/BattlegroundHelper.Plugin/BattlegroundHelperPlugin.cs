using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Plugin.Client;
using BattlegroundHelper.Plugin.Hdt;
using BattlegroundHelper.Plugin.Overlay;
using Hearthstone_Deck_Tracker.API;
using Hearthstone_Deck_Tracker.Plugins;

namespace BattlegroundHelper.Plugin
{
    public sealed class BattlegroundHelperPlugin : IPlugin
    {
        private bool _enabled;
        private readonly IAdviceClient _fallbackClient = new FallbackAdviceClient();
        private HdtDebugSnapshotWriter _debugWriter = null!;
        private AdviceOverlayWindow _overlay = null!;

        public string Name => "Battleground Helper";
        public string Description => "Battlegrounds overlay, stats, and economy advice helper.";
        public string ButtonText => "Capture Debug Snapshot";
        public string Author => "Battleground Helper";
        public Version Version => new Version(0, 1, 0);
        public MenuItem MenuItem => null!;

        public void OnLoad()
        {
            _enabled = true;
            _debugWriter = new HdtDebugSnapshotWriter(System.IO.Path.Combine(PluginPaths.DataDirectory, "hdt-debug-shape.txt"));
            _overlay = new AdviceOverlayWindow();
            _overlay.Show();
            GameEvents.OnGameStart.Add(OnGameStart);
            GameEvents.OnGameEnd.Add(OnGameEnd);
        }

        public void OnUnload()
        {
            _enabled = false;
            _overlay?.Close();
            _overlay = null!;
            GameEvents.OnGameStart.Remove(OnGameStart);
            GameEvents.OnGameEnd.Remove(OnGameEnd);
        }

        public void OnButtonPress()
        {
            if (!_enabled || _debugWriter == null)
                return;

            _debugWriter.WriteObjectShape("Core.Game", Core.Game);
            _debugWriter.WriteObjectShape("Core.Game.Player", Core.Game?.Player);
            _debugWriter.WriteObjectShape("Core.Game.Opponent", Core.Game?.Opponent);
        }

        public void OnUpdate()
        {
        }

        private void OnGameStart()
        {
            if (!_enabled)
                return;

            _ = RequestSmokeAdviceAsync();
        }

        private void OnGameEnd()
        {
            if (!_enabled)
                return;

            _debugWriter?.WriteObjectShape("GameEnd.Core.Game", Core.Game);
        }

        private async Task RequestSmokeAdviceAsync()
        {
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    MatchId = Guid.NewGuid().ToString("N"),
                    Patch = "35.2",
                    Phase = GamePhase.Recruit,
                    Turn = 1,
                    Gold = 3,
                    TavernTier = 1,
                    Hero = "Unknown",
                    Shop =
                    {
                        new ShopItem { Name = "MVP Smoke Minion", Attack = 2, Health = 3, TavernTier = 1 }
                    }
                }
            };

            var advice = await _fallbackClient.GetAdviceAsync(request, CancellationToken.None).ConfigureAwait(false);
            _overlay?.Render(advice);
        }
    }
}
