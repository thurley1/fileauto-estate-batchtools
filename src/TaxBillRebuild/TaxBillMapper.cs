using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.TaxBillRebuild
{
    public class TaxBillMapper
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Lookup0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Compute1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Score2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Resolve3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Select4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

    }
}
