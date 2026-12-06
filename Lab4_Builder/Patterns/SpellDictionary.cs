using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Словник для перевірки орфографії (вбудований невеликий словник + слова користувача).</summary>
    public class SpellDictionary
    {
        private readonly HashSet<string> _words = new(StringComparer.OrdinalIgnoreCase);

        public SpellDictionary()
        {
            const string builtIn =
                "і й та а але або що як це не так у в на з із до від за по для про при під над між без через " +
                "я ти він вона воно ми ви вони мене тебе його її нас вас їх мій твій наш ваш свій цей той " +
                "привіт добрий день ранок вечір дякую будь ласка так ні можна треба буде було є був була були " +
                "повідомлення текст слово слова речення помилка помилки перевірка орфографія програма " +
                "сьогодні завтра вчора зустріч зустрітися зустрінемося робота роботи навчання коледж " +
                "лекція лекції завдання проект проєкт звіт файл документ лист листа відправити надіслати " +
                "прийти прийду прийдемо піти зробити зроблю зробили написати написав написала перевірити " +
                "дуже добре погано швидко повільно разом всі усі кожен " +
                "година години хвилина хвилин о об біля школа університет друг друзі друже " +
                "мама тато брат сестра дім додому вдома хочу хочеш хоче можу можеш може знаю знаєш " +
                "питання відповідь відповісти потім зараз тут там коли де чому бо тому хто що";
            foreach (var w in builtIn.Split(' ', StringSplitOptions.RemoveEmptyEntries)) _words.Add(w);
        }

        public bool Contains(string word) => _words.Contains(word);
        public void Add(string word) { if (!string.IsNullOrWhiteSpace(word)) _words.Add(word.Trim().ToLowerInvariant()); }
        public IEnumerable<string> All => _words;
        public int Count => _words.Count;
    }
}
