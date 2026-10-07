public class Solution
{
    const int Invalid = -1_000_000;

    public IList<string> RemoveInvalidParentheses(string s)
    {
        var parenthesis = string.Concat(s.Where("()".Contains));
        var letters = string.Concat(s.Where(char.IsLetter));
        var totalMasks = 1 << parenthesis.Length;
        var balance = new int[totalMasks];
        var result = new List<string>();
        result.Add(letters);
        var maxLength = 0;

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var upper = int.Log2(mask);
            var other = mask ^ 1 << upper;
            var delta = parenthesis[upper] switch
            {
                '(' => +1,
                ')' => -1,
            };

            balance[mask] = balance[other] + delta;

            if (balance[mask] < 0) balance[mask] = Invalid;

            if (balance[mask] == 0 && maxLength <= int.PopCount(mask))
            {
                if (maxLength < int.PopCount(mask))
                {
                    maxLength = int.PopCount(mask);
                    result.Clear();
                }

                result.Add(BuildCandidate(mask));
            }
        }

        return result.Distinct().ToList();

        string BuildCandidate(int mask)
        {
            var length = letters.Length + int.PopCount(mask);
            Span<char> buffer = stackalloc char[length];
            var index = 0;
            var parenIdx = 0;

            for (var i = 0; i < s.Length; i++)
            {
                if (char.IsLetter(s[i]))
                    buffer[index++] = s[i];
                else if ((mask & (1 << parenIdx++)) != 0)
                    buffer[index++] = s[i];
            }

            return new string(buffer);
        }
    }
}