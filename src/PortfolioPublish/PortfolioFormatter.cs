using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.PortfolioPublish
{
    public class PortfolioFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Select0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Score1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Map2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Resolve3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Merge4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Select5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Apply6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

        public string Map7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ReportSubscription>>" : string.Join("|", ordered);
        }

    }
}
