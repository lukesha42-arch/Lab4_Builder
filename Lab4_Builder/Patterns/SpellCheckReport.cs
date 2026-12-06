using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Продукт — звіт про перевірку орфографії повідомлення.</summary>
    public class SpellCheckReport
    {
        public string Title { get; set; } = "Звіт про перевірку орфографії";
        public string OriginalText { get; set; } = "";
        public string NormalizedText { get; set; } = "";
        public List<string> Words { get; set; } = new();
        public List<SpellingError> Errors { get; set; } = new();
        public Dictionary<string, string> Statistics { get; set; } = new();
        public string CorrectedText { get; set; } = "";
        public string Output { get; set; } = "";
        public string Format { get; set; } = "";
    }
}
