public class Solution
{
    static readonly Dictionary<char, string> mappings = new()
    {
        ['0'] = " ",
        ['1'] = "1",
        ['2'] = "abc",
        ['3'] = "def",
        ['4'] = "ghi",
        ['5'] = "jkl",
        ['6'] = "mno",
        ['7'] = "pqrs",
        ['8'] = "tuv",
        ['9'] = "wxyz",
    };

    public IList<string> LetterCombinations(string digits)
    {
        var n = digits.Length;
        var buffer = new char[n];
        var result = new List<string>();
        Generate(index: 0);
        return result;

        void Generate(int index)
        {
            if (index == n)
            {
                result.Add(new string(buffer));
                return;
            }

            if (!mappings.TryGetValue(digits[index], out var mapping))
                throw new Exception("Invalid input");

            foreach (var letter in mapping)
            {
                buffer[index] = letter;
                Generate(index + 1);
            }
        }
    }
}