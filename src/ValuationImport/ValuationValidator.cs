using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.ValuationImport
{
    public class ValuationValidator
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Resolve0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Appraisal>>" : string.Join("|", ordered);
        }

        public string Score1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

        public string Apply2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

        public string Lookup3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Appraisal>>" : string.Join("|", ordered);
        }

        public string Map4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

        public string Apply5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

        public string Format6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Appraisal>>" : string.Join("|", ordered);
        }

    }
}
