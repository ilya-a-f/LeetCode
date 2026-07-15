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

            for (var i = index; i < word.Length; i++)
            {
                var len = i - index + 1;
                Generate(current + len, i + 1);
            }
        }
    }
}