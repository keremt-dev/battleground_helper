using System.IO;

namespace BattlegroundHelper.Api.Services
{
    public static class MetaPath
    {
        public static string Resolve(string contentRootPath)
        {
            var current = new DirectoryInfo(contentRootPath);
            while (current != null)
            {
                var candidate = Path.Combine(current.FullName, "data", "meta", "35.2", "meta.json");
                if (File.Exists(candidate))
                    return candidate;

                current = current.Parent;
            }

            throw new FileNotFoundException("Could not find data/meta/35.2/meta.json from content root.", contentRootPath);
        }
    }
}
