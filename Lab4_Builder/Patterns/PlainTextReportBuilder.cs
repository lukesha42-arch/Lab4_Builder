using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Будує звіт у вигляді звичайного тексту.</summary>
    public class PlainTextReportBuilder : SpellCheckBuilderBase
    {
        public PlainTextReportBuilder(SpellDictionary d) : base(d) { }
        public override string FormatName => "Текст";

        public override void FormatOutput()
        {
            var sb = new StringBuilder();
            sb.AppendLine(Report.Title.ToUpperInvariant());
            sb.AppendLine(new string('=', Report.Title.Length));
            sb.AppendLine("Вихідний текст: " + Report.OriginalText);
            sb.AppendLine();
            sb.AppendLine("Знайдені помилки:");
            if (Report.Errors.Count == 0) sb.AppendLine("  помилок не знайдено");
            foreach (var e in Report.Errors)
                sb.AppendLine($"  [{e.Position}] {e.Word} -> {(e.Suggestions.Count > 0 ? string.Join(", ", e.Suggestions) : "варіантів немає")}");
            if (!string.IsNullOrEmpty(Report.CorrectedText))
            {
                sb.AppendLine();
                sb.AppendLine("Виправлений текст: " + Report.CorrectedText);
            }
            if (Report.Statistics.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Статистика:");
                foreach (var kv in Report.Statistics) sb.AppendLine($"  {kv.Key}: {kv.Value}");
            }
            Report.Output = sb.ToString();
        }
    }
}
