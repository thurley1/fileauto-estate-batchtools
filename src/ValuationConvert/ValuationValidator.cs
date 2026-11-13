using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.ValuationConvert
{
    public class ValuationValidator
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Apply0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Appraisal>>" : string.Join("|", ordered);
        }

        public string Resolve1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

        public string Compute2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Valuation>>" : string.Join("|", ordered);
        }

    }
}
// rev 129
