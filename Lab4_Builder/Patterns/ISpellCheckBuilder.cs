using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Інтерфейс будівельника звіту перевірки орфографії. Кожен метод — окремий крок.</summary>
    public interface ISpellCheckBuilder
    {
        string FormatName { get; }
        void Reset(string text);
        void NormalizeText();        // крок 1
        void SplitIntoWords();       // крок 2
        void FindErrors();           // крок 3
        void AddSuggestions();       // крок 4
        void CorrectText();          // крок 5
        void CalculateStatistics();  // крок 6
        void FormatOutput();         // крок 7
        SpellCheckReport GetResult();
    }
}
