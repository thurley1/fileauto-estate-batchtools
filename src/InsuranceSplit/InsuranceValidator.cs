using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.InsuranceSplit
{
    public class InsuranceValidator
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Resolve0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Compute1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Compute2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Map3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Merge4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Select5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public string Score6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

    }
}
// rev 83
