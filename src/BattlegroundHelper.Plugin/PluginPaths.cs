using System;
using System.IO;

namespace BattlegroundHelper.Plugin
{
    internal static class PluginPaths
    {
        public static string DataDirectory
        {
            get
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var path = Path.Combine(appData, "BattlegroundHelper");
                Directory.CreateDirectory(path);
                return path;
            }
        }

        public static string StatsPath => Path.Combine(DataDirectory, "stats.json");
    }
}
