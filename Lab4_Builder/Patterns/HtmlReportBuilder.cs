using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Будує звіт у вигляді HTML-документа з підсвічуванням помилок.</summary>
    public class HtmlReportBuilder : SpellCheckBuilderBase
    {
        public HtmlReportBuilder(SpellDictionary d) : base(d) { }
        public override string FormatName => "HTML";

        public override void FormatOutput()
        {
            string Enc(string s) => System.Net.WebUtility.HtmlEncode(s);
            var text = new StringBuilder();
            int last = 0;
            foreach (var e in Report.Errors.OrderBy(x => x.Position))
            {
                text.Append(Enc(Report.NormalizedText.Substring(last, e.Position - last)));
                text.Append($"<span style=\"color:red;text-decoration:underline wavy\" title=\"{Enc(string.Join(", ", e.Suggestions))}\">{Enc(e.Word)}</span>");
                last = e.Position + e.Word.Length;
            }
            text.Append(Enc(Report.NormalizedText.Substring(Math.Min(last, Report.NormalizedText.Length))));

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>" + Enc(Report.Title) + "</title></head><body>");
            sb.AppendLine("<h2>" + Enc(Report.Title) + "</h2>");
            sb.AppendLine("<p>" + text + "</p>");
            sb.AppendLine("<h3>Помилки</h3><ul>");
            foreach (var e in Report.Errors)
                sb.AppendLine($"<li><b>{Enc(e.Word)}</b> — {Enc(e.Suggestions.Count > 0 ? string.Join(", ", e.Suggestions) : "варіантів немає")}</li>");
            sb.AppendLine("</ul>");
            if (!string.IsNullOrEmpty(Report.CorrectedText))
                sb.AppendLine("<h3>Виправлений текст</h3><p>" + Enc(Report.CorrectedText) + "</p>");
            if (Report.Statistics.Count > 0)
            {
                sb.AppendLine("<h3>Статистика</h3><table border=\"1\" cellpadding=\"4\">");
                foreach (var kv in Report.Statistics) sb.AppendLine($"<tr><td>{Enc(kv.Key)}</td><td>{Enc(kv.Value)}</td></tr>");
                sb.AppendLine("</table>");
            }
            sb.AppendLine("</body></html>");
            Report.Output = sb.ToString();
        }
    }
}
