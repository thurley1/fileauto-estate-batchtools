using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.BoardingTransform
{
    public class BoardingFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Score0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Borrower>>" : string.Join("|", ordered);
        }

        public string Compute1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Property>>" : string.Join("|", ordered);
        }

        public string Normalize2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Property>>" : string.Join("|", ordered);
        }

    }
}
// rev 117
