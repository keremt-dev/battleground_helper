using System;
using System.Windows;
using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Plugin.Overlay
{
    public partial class AdviceOverlayWindow : Window
    {
        public AdviceOverlayWindow()
        {
            InitializeComponent();
        }

        public void Render(AdviceResponse response)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.Invoke(() => Render(response));
                return;
            }

            TitleText.Text = "Battleground Helper";
            ActionText.Text = response.Recommendation.Title;
            ReasonText.Text = response.Recommendation.Reason;
            MetaText.Text = $"Action: {response.Recommendation.Action} | Confidence: {Math.Round(response.Recommendation.Confidence * 100)}% | Hero Tier: {response.Meta.HeroTier}";
        }
    }
}
