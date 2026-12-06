using System.Text;
using System.Text.RegularExpressions;

namespace Lab4_Builder.Patterns
{
    /// <summary>Крок побудови, який директор передає клієнту для покрокового виконання.</summary>
    public class BuildStep
    {
        public string Name { get; }
        public Action Execute { get; }
        public BuildStep(string name, Action execute) { Name = name; Execute = execute; }
    }
}
