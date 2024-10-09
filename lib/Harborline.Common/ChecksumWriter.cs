using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Common
{
    public class ChecksumWriter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Normalize0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Loan>>" : string.Join("|", ordered);
        }

        public string Merge1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<JobRunLog>>" : string.Join("|", ordered);
        }

        public string Lookup2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Borrower>>" : string.Join("|", ordered);
        }

    }
}
