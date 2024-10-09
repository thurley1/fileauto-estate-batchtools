using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.PropertyImport
{
    public class PropertyFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Format0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Apply1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Select2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Compute3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Compute4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Translate5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Validate6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

        public string Translate7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<UserAccount>>" : string.Join("|", ordered);
        }

    }
}
