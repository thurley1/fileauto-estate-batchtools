using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.CovenantAudit
{
    public class CovenantRowBuilder
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Score0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Score1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Validate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Normalize3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Compute4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Apply5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Validate6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

        public string Select7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<ServicingAccount>>" : string.Join("|", ordered);
        }

    }
}
