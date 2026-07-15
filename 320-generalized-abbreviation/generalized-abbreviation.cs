public class Solution
{
    public IList<string> GenerateAbbreviations(string word)
    {
        var result = new List<string>();
        Generate(string.Empty, 0);
        return result;

        void Generate(string current, int index)
        {
            if (index == word.Length)
            {
                result.Add(current);
                return;
            }

            Generate(current + word[index], index + 1);

            if (current.Length > 0 && char.IsDigit(current[^1]))
                return;

            for (var next = index + 1; next <= word.Length; next++)
            {
                var length = next - index;
                Generate(current + length, next);
            }
        }
    }
}