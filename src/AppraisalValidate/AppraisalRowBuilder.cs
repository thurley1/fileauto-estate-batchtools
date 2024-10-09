using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.AppraisalValidate
{
    public class AppraisalRowBuilder
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Select0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

        public string Map1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

        public string Merge2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

        public string Normalize3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

        public string Normalize4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

        public string Map5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Covenant>>" : string.Join("|", ordered);
        }

    }
}
