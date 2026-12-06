using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Будує короткий звіт у форматі Markdown.</summary>
    public class MarkdownReportBuilder : SpellCheckBuilderBase
    {
        public MarkdownReportBuilder(SpellDictionary d) : base(d) { }
        public override string FormatName => "Markdown";

        public override void FormatOutput()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# " + Report.Title);
            sb.AppendLine();
            sb.AppendLine("| Слово | Позиція | Варіанти |");
            sb.AppendLine("|---|---|---|");
            foreach (var e in Report.Errors)
                sb.AppendLine($"| {e.Word} | {e.Position} | {string.Join(", ", e.Suggestions)} |");
            if (!string.IsNullOrEmpty(Report.CorrectedText)) sb.AppendLine().AppendLine("**Виправлено:** " + Report.CorrectedText);
            foreach (var kv in Report.Statistics) sb.AppendLine($"- {kv.Key}: {kv.Value}");
            Report.Output = sb.ToString();
        }
    }
}
