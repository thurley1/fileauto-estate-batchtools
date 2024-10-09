using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.TaxBillRebuild
{
    public class TaxBillFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Map0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Compute1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Validate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Translate3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Apply4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Select5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Resolve6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Format7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

        public string Merge8(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TaxBill>>" : string.Join("|", ordered);
        }

    }
}
