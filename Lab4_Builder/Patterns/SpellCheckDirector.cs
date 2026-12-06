using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Директор: визначає порядок виклику кроків будівельника.</summary>
    public class SpellCheckDirector
    {
        public ISpellCheckBuilder Builder { get; set; }

        public SpellCheckDirector(ISpellCheckBuilder builder) { Builder = builder; }

        /// <summary>Повна перевірка: усі 7 кроків.</summary>
        public List<BuildStep> FullCheckSteps(string text) => new()
        {
            new BuildStep("Підготовка: новий звіт", () => Builder.Reset(text)),
            new BuildStep("1. Нормалізація тексту", Builder.NormalizeText),
            new BuildStep("2. Поділ на слова", Builder.SplitIntoWords),
            new BuildStep("3. Пошук помилок у словнику", Builder.FindErrors),
            new BuildStep("4. Підбір варіантів виправлення", Builder.AddSuggestions),
            new BuildStep("5. Автовиправлення тексту", Builder.CorrectText),
            new BuildStep("6. Підрахунок статистики", Builder.CalculateStatistics),
            new BuildStep("7. Форматування звіту", Builder.FormatOutput),
        };

        /// <summary>Швидка перевірка: лише пошук помилок без виправлень і статистики.</summary>
        public List<BuildStep> QuickCheckSteps(string text) => new()
        {
            new BuildStep("Підготовка: новий звіт", () => Builder.Reset(text)),
            new BuildStep("1. Нормалізація тексту", Builder.NormalizeText),
            new BuildStep("2. Поділ на слова", Builder.SplitIntoWords),
            new BuildStep("3. Пошук помилок у словнику", Builder.FindErrors),
            new BuildStep("4. Форматування звіту", Builder.FormatOutput),
        };

        public SpellCheckReport BuildFull(string text)
        {
            foreach (var s in FullCheckSteps(text)) s.Execute();
            return Builder.GetResult();
        }

        public SpellCheckReport BuildQuick(string text)
        {
            foreach (var s in QuickCheckSteps(text)) s.Execute();
            return Builder.GetResult();
        }
    }
}
