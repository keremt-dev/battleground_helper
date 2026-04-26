using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace BattlegroundHelper.Plugin.Hdt
{
    internal sealed class HdtDebugSnapshotWriter
    {
        private readonly string _path;

        public HdtDebugSnapshotWriter(string path)
        {
            _path = path;
        }

        public void WriteObjectShape(string label, object value)
        {
            var builder = new StringBuilder();
            builder.AppendLine("Label: " + label);
            builder.AppendLine("CapturedAtUtc: " + DateTimeOffset.UtcNow.ToString("O"));

            if (value == null)
            {
                builder.AppendLine("Value: null");
            }
            else
            {
                builder.AppendLine("Type: " + value.GetType().FullName);
                foreach (var property in value.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
                {
                    object propertyValue;
                    try
                    {
                        propertyValue = property.GetValue(value, null);
                    }
                    catch (Exception ex)
                    {
                        propertyValue = "read-error: " + ex.GetType().Name;
                    }

                    builder.AppendLine(property.Name + " = " + (propertyValue ?? "null"));
                }
            }

            File.AppendAllText(_path, builder.ToString() + Environment.NewLine);
        }
    }
}
