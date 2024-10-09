using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.InsuranceSplit
{
    public class InsuranceMapper
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Select0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Merge1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Normalize2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Translate3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

    }
}
