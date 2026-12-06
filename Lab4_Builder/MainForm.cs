using Lab4_Builder.Patterns;

namespace Lab4_Builder
{
    /// <summary>Форма з покроковою демонстрацією патерну Будівельник.</summary>
    public partial class MainForm : Form
    {
        private readonly SpellDictionary _dictionary = new SpellDictionary();
        private SpellCheckDirector _director;
        private List<BuildStep> _steps;
        private int _current;

        public MainForm()
        {
            InitializeComponent();
            cbBuilder.SelectedIndex = 0;
            cbMode.SelectedIndex = 0;
        }

        private ISpellCheckBuilder CreateBuilder()
        {
            switch (cbBuilder.SelectedIndex)
            {
                case 1: return new HtmlReportBuilder(_dictionary);
                case 2: return new MarkdownReportBuilder(_dictionary);
                default: return new PlainTextReportBuilder(_dictionary);
            }
        }

        private void Start()
        {
            _director = new SpellCheckDirector(CreateBuilder());
            _steps = cbMode.SelectedIndex == 0
                ? _director.FullCheckSteps(tbInput.Text)
                : _director.QuickCheckSteps(tbInput.Text);
            _current = 0;
            lbSteps.Items.Clear();
            foreach (BuildStep step in _steps)
                lbSteps.Items.Add("○ " + step.Name);
            tbOutput.Clear();
            btnNext.Enabled = true;
        }

        private void NextStep()
        {
            if (_steps == null || _current >= _steps.Count) return;
            _steps[_current].Execute();
            lbSteps.Items[_current] = "✔ " + _steps[_current].Name;
            lbSteps.SelectedIndex = _current;
            _current++;
            ShowPartial(_director.Builder.GetResult());
            if (_current >= _steps.Count) btnNext.Enabled = false;
        }

        /// <summary>Показує стан продукту після кожного кроку.</summary>
        private void ShowPartial(SpellCheckReport r)
        {
            if (!string.IsNullOrEmpty(r.Output))
            {
                tbOutput.Text = r.Output;
                return;
            }
            var lines = new List<string> { "Нормалізований текст: " + r.NormalizedText };
            if (r.Words.Count > 0) lines.Add($"Слова ({r.Words.Count}): " + string.Join(" | ", r.Words));
            foreach (SpellingError e in r.Errors)
                lines.Add($"Помилка: {e.Word} (поз. {e.Position})" + (e.Suggestions.Count > 0 ? " → " + string.Join(", ", e.Suggestions) : ""));
            if (!string.IsNullOrEmpty(r.CorrectedText)) lines.Add("Виправлено: " + r.CorrectedText);
            foreach (KeyValuePair<string, string> kv in r.Statistics) lines.Add($"{kv.Key}: {kv.Value}");
            tbOutput.Text = string.Join(Environment.NewLine, lines);
        }

        private void btnStart_Click(object sender, EventArgs e) => Start();

        private void btnNext_Click(object sender, EventArgs e) => NextStep();

        private void btnAll_Click(object sender, EventArgs e)
        {
            Start();
            while (_current < _steps.Count) NextStep();
        }

        private void btnAddWord_Click(object sender, EventArgs e)
        {
            _dictionary.Add(tbNewWord.Text);
            MessageBox.Show($"Слово додано. У словнику {_dictionary.Count} слів.");
            tbNewWord.Clear();
        }
    }
}
