using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.DrawSweep
{
    public class DrawRowBuilder
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Translate0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<WatchlistItem>>" : string.Join("|", ordered);
        }

        public string Normalize1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<WatchlistItem>>" : string.Join("|", ordered);
        }

        public string Select2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<WatchlistItem>>" : string.Join("|", ordered);
        }

        public string Normalize3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<WatchlistItem>>" : string.Join("|", ordered);
        }

    }
}
