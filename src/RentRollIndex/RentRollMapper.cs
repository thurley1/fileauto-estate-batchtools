using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.RentRollIndex
{
    public class RentRollMapper
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Apply0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Normalize1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Map2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Merge3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Translate4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Resolve5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Compute6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Merge7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Format8(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

    }
}
