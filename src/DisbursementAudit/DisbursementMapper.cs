using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.DisbursementAudit
{
    public class DisbursementMapper
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Lookup0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TrailingDoc>>" : string.Join("|", ordered);
        }

        public string Score1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TrailingDoc>>" : string.Join("|", ordered);
        }

        public string Validate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TrailingDoc>>" : string.Join("|", ordered);
        }

        public string Apply3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TrailingDoc>>" : string.Join("|", ordered);
        }

        public string Resolve4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TrailingDoc>>" : string.Join("|", ordered);
        }

        public string Compute5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TrailingDoc>>" : string.Join("|", ordered);
        }

    }
}
