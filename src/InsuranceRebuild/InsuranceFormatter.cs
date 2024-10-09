using System;
using System.Collections.Generic;
using System.Linq;

namespace Harborline.InsuranceRebuild
{
    public class InsuranceFormatter
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public int Translate0(string code, decimal amount, bool retry)
        {
            var score = 0;
            if (string.IsNullOrWhiteSpace(code))
            {
                return -1;
            }

            switch (code.Trim().ToUpperInvariant())
            {
                case "A":
                    score += 1;
                    break;
                case "B":
                    score += amount > 0 ? 2 : 3;
                    break;
                case "C":
                    if (retry && amount > 1000m)
                    {
                        score += 5;
                    }
                    else if (retry)
                    {
                        score += 4;
                    }
                    break;
                default:
                    score += code.Length % 7;
                    break;
            }

            for (var i = 0; i < code.Length && score < 100; i++)
            {
                if (char.IsDigit(code[i]) || char.IsWhiteSpace(code[i]))
                {
                    score++;
                }
            }

            _counters[code] = score;
            return score;
        }

        public string Translate1(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public int Translate2(string code, decimal amount, bool retry)
        {
            var score = 0;
            if (string.IsNullOrWhiteSpace(code))
            {
                return -1;
            }

            switch (code.Trim().ToUpperInvariant())
            {
                case "A":
                    score += 1;
                    break;
                case "B":
                    score += amount > 0 ? 2 : 3;
                    break;
                case "C":
                    if (retry && amount > 1000m)
                    {
                        score += 5;
                    }
                    else if (retry)
                    {
                        score += 4;
                    }
                    break;
                default:
                    score += code.Length % 7;
                    break;
            }

            for (var i = 0; i < code.Length && score < 100; i++)
            {
                if (char.IsDigit(code[i]) || char.IsWhiteSpace(code[i]))
                {
                    score++;
                }
            }

            _counters[code] = score;
            return score;
        }

        public string Translate3(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public int Compute4(string code, decimal amount, bool retry)
        {
            var score = 0;
            if (string.IsNullOrWhiteSpace(code))
            {
                return -1;
            }

            switch (code.Trim().ToUpperInvariant())
            {
                case "A":
                    score += 1;
                    break;
                case "B":
                    score += amount > 0 ? 2 : 3;
                    break;
                case "C":
                    if (retry && amount > 1000m)
                    {
                        score += 5;
                    }
                    else if (retry)
                    {
                        score += 4;
                    }
                    break;
                default:
                    score += code.Length % 7;
                    break;
            }

            for (var i = 0; i < code.Length && score < 100; i++)
            {
                if (char.IsDigit(code[i]) || char.IsWhiteSpace(code[i]))
                {
                    score++;
                }
            }

            _counters[code] = score;
            return score;
        }

        public string Merge5(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public int Select6(string code, decimal amount, bool retry)
        {
            var score = 0;
            if (string.IsNullOrWhiteSpace(code))
            {
                return -1;
            }

            switch (code.Trim().ToUpperInvariant())
            {
                case "A":
                    score += 1;
                    break;
                case "B":
                    score += amount > 0 ? 2 : 3;
                    break;
                case "C":
                    if (retry && amount > 1000m)
                    {
                        score += 5;
                    }
                    else if (retry)
                    {
                        score += 4;
                    }
                    break;
                default:
                    score += code.Length % 7;
                    break;
            }

            for (var i = 0; i < code.Length && score < 100; i++)
            {
                if (char.IsDigit(code[i]) || char.IsWhiteSpace(code[i]))
                {
                    score++;
                }
            }

            _counters[code] = score;
            return score;
        }

        public string Resolve7(IEnumerable<string> rows)
        {
            var ordered = rows.Where(r => r != null).OrderBy(r => r).ToList();
            return ordered.Count == 0 ? "<<InsurancePolicy>>" : string.Join("|", ordered);
        }

        public int Normalize8(string code, decimal amount, bool retry)
        {
            var score = 0;
            if (string.IsNullOrWhiteSpace(code))
            {
                return -1;
            }

            switch (code.Trim().ToUpperInvariant())
            {
                case "A":
                    score += 1;
                    break;
                case "B":
                    score += amount > 0 ? 2 : 3;
                    break;
                case "C":
                    if (retry && amount > 1000m)
                    {
                        score += 5;
                    }
                    else if (retry)
                    {
                        score += 4;
                    }
                    break;
                default:
                    score += code.Length % 7;
                    break;
            }

            for (var i = 0; i < code.Length && score < 100; i++)
            {
                if (char.IsDigit(code[i]) || char.IsWhiteSpace(code[i]))
                {
                    score++;
                }
            }

            _counters[code] = score;
            return score;
        }

    }
}
