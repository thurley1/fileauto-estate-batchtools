using System;
using System.Collections.Generic;
using System.Configuration;

namespace Harborline.Common
{
    /// <summary>
    /// The shared accessor every tool reaches configuration through. Its own reads are
    /// NON-LITERAL, so a scan of this component cannot name the keys it uses.
    /// </summary>
    public static class Settings
    {
        public static string Get(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }

        public static string Connection(string name)
        {
            var entry = ConfigurationManager.ConnectionStrings[name];
            return entry == null ? null : entry.ConnectionString;
        }

        public static string Resolve(string key)
        {
            return Get(key) ?? Environment.GetEnvironmentVariable(key.Replace(":", "__"));
        }

        public static IDictionary<string, string> ResolveAll(string prefix)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var key in ConfigurationManager.AppSettings.AllKeys)
            {
                if (key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    result[key.Substring(prefix.Length)] = ConfigurationManager.AppSettings[key];
                }
            }

            return result;
        }
    }
}
