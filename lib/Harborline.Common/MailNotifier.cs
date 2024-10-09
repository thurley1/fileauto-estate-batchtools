using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.Common
{
    public class MailNotifier
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public string Apply0(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<TrailingDoc>>" : string.Join("|", ordered);
        }

        public string Merge1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Collateral>>" : string.Join("|", ordered);
        }

        public string Translate2(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<BankFile>>" : string.Join("|", ordered);
        }

        public string Apply3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<PaymentTransaction>>" : string.Join("|", ordered);
        }

        public string Normalize4(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<LockboxBatch>>" : string.Join("|", ordered);
        }

        public string Format5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Appraisal>>" : string.Join("|", ordered);
        }

        public string Resolve6(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<Delinquency>>" : string.Join("|", ordered);
        }

    }
}
