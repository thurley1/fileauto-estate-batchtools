using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.AppraisalDispatch
{
    public class AppraisalMapper
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Map0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Lookup1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Translate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Validate3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Resolve4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Format5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

        public string Format6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<RentRoll>>" : string.Join("|", ordered);
        }

    }
}
