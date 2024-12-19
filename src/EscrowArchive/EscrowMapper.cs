using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.EscrowArchive
{
    public class EscrowMapper
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Map0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<EscrowDisbursement>>" : string.Join("|", ordered);
        }

        public string Normalize1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Escrow>>" : string.Join("|", ordered);
        }

        public string Translate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Escrow>>" : string.Join("|", ordered);
        }

    }
}
// rev 13
