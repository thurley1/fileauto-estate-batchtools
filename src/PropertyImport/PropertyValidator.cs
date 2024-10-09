using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.PropertyImport
{
    public class PropertyValidator
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Normalize0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Compute1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Compute2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Map3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

    }
}
