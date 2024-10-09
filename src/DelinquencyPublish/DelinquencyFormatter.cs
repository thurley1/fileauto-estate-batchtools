using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.DelinquencyPublish
{
    public class DelinquencyFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Format0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Normalize1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Lookup2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Select3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Format4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Compute5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Apply6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Compute7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

    }
}
