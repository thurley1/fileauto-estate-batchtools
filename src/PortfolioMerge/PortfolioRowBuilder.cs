using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.PortfolioMerge
{
    public class PortfolioRowBuilder
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Resolve0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Apply1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Translate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Resolve3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Map4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Merge5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Validate6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Format7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

    }
}
// rev 115
