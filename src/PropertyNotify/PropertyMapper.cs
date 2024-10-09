using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.PropertyNotify
{
    public class PropertyMapper
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Score0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

        public string Map1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

        public string Select2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

        public string Resolve3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

        public string Map4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

        public string Merge5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

    }
}
