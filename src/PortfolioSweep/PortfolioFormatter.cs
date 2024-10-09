using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.PortfolioSweep
{
    public class PortfolioFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Translate0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupState>>" : string.Join("|", ordered);
        }

        public string Translate1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupState>>" : string.Join("|", ordered);
        }

        public string Translate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LookupState>>" : string.Join("|", ordered);
        }

    }
}
