using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.RentRollIndex
{
    public class RentRollValidator
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Format0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Format1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Select2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Translate3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Translate4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Merge5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Format6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Normalize7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

        public string Normalize8(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<AuditLog>>" : string.Join("|", ordered);
        }

    }
}
