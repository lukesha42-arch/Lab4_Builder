using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Знайдена орфографічна помилка.</summary>
    public class SpellingError
    {
        public string Word { get; set; }
        public int Position { get; set; }
        public List<string> Suggestions { get; set; } = new();
    }
}
