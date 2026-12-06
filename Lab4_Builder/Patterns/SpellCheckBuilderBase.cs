using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Спільна логіка кроків перевірки; нащадки визначають формат виводу.</summary>
    public abstract class SpellCheckBuilderBase : ISpellCheckBuilder
    {
        protected SpellCheckReport Report;
        protected readonly SpellDictionary Dictionary;

        protected SpellCheckBuilderBase(SpellDictionary dictionary)
        {
            Dictionary = dictionary;
        }

        public abstract string FormatName { get; }

        public void Reset(string text)
        {
            Report = new SpellCheckReport { OriginalText = text ?? "" };
        }

        public void NormalizeText()
        {
            string t = Report.OriginalText.Replace('\'', '’').Replace("`", "’");
            t = Regex.Replace(t, @"\s+", " ").Trim();
            Report.NormalizedText = t;
        }

        public void SplitIntoWords()
        {
            Report.Words = Regex.Matches(Report.NormalizedText, @"[\p{L}’-]+")
                .Select(m => m.Value.Trim('-'))
                .Where(w => w.Length > 0)
                .ToList();
        }

        public void FindErrors()
        {
            Report.Errors.Clear();
            foreach (Match m in Regex.Matches(Report.NormalizedText, @"[\p{L}’-]+"))
            {
                string w = m.Value.Trim('-');
                if (w.Length == 0 || w.All(char.IsUpper)) continue; // абревіатури не перевіряємо
                string check = w.Replace('’', '\'').ToLowerInvariant();
                if (!Dictionary.Contains(check) && !Dictionary.Contains(w.ToLowerInvariant()))
                    Report.Errors.Add(new SpellingError { Word = w, Position = m.Index });
            }
        }

        public void AddSuggestions()
        {
            foreach (var e in Report.Errors)
            {
                string lower = e.Word.ToLowerInvariant();
                e.Suggestions = Dictionary.All
                    .Select(d => new { d, dist = Levenshtein(lower, d) })
                    .Where(x => x.dist <= Math.Max(1, lower.Length / 3))
                    .OrderBy(x => x.dist).ThenBy(x => x.d)
                    .Take(3)
                    .Select(x => x.d)
                    .ToList();
            }
        }

        public void CorrectText()
        {
            var sb = new StringBuilder(Report.NormalizedText);
            foreach (var e in Report.Errors.OrderByDescending(x => x.Position))
            {
                if (e.Suggestions.Count == 0) continue;
                string s = e.Suggestions[0];
                if (char.IsUpper(e.Word[0])) s = char.ToUpper(s[0]) + s.Substring(1);
                sb.Remove(e.Position, e.Word.Length).Insert(e.Position, s);
            }
            Report.CorrectedText = sb.ToString();
        }

        public void CalculateStatistics()
        {
            int total = Report.Words.Count;
            int errors = Report.Errors.Count;
            Report.Statistics = new Dictionary<string, string>
            {
                ["Символів"] = Report.NormalizedText.Length.ToString(),
                ["Слів"] = total.ToString(),
                ["Помилок"] = errors.ToString(),
                ["Без варіантів виправлення"] = Report.Errors.Count(e => e.Suggestions.Count == 0).ToString(),
                ["Грамотність"] = total == 0 ? "—" : $"{100.0 * (total - errors) / total:F1}%",
            };
        }

        public abstract void FormatOutput();

        public SpellCheckReport GetResult()
        {
            Report.Format = FormatName;
            return Report;
        }

        public static int Levenshtein(string a, string b)
        {
            var d = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) d[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
                for (int j = 1; j <= b.Length; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                }
            return d[a.Length, b.Length];
        }
    }
}
