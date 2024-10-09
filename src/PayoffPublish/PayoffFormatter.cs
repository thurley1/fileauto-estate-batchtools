using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.PayoffPublish
{
    public class PayoffFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Resolve0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LoanBalance>>" : string.Join("|", ordered);
        }

        public string Translate1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Payoff>>" : string.Join("|", ordered);
        }

        public string Merge2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Payoff>>" : string.Join("|", ordered);
        }

    }
}
