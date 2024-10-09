using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.EscrowImport
{
    public class EscrowFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Resolve0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<EscrowDisbursement>>" : string.Join("|", ordered);
        }

        public string Translate1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Escrow>>" : string.Join("|", ordered);
        }

        public string Normalize2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<EscrowDisbursement>>" : string.Join("|", ordered);
        }

        public string Validate3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Escrow>>" : string.Join("|", ordered);
        }

        public string Normalize4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Escrow>>" : string.Join("|", ordered);
        }

        public string Lookup5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<EscrowDisbursement>>" : string.Join("|", ordered);
        }

    }
}
