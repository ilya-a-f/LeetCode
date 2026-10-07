public class Solution
{
    const int Invalid = -1_000_000;

    public IList<string> RemoveInvalidParentheses(string s)
    {
        var maxLength = 0;
        var totalMasks = 1 << s.Length;
        var balance = new int[totalMasks];
        var result = new List<string>();
        result.Add(string.Empty);

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var upper = int.Log2(mask);
            var other = mask ^ 1 << upper;
            var delta = s[upper] switch
            {
                '(' => +1,
                ')' => -1,
                 _  =>  0,
            };

            balance[mask] = balance[other] + delta;

            if (balance[mask] < 0) balance[mask] = Invalid;

            if (balance[mask] == 0 && maxLength <= int.PopCount(mask))
            {
                var length = int.PopCount(mask);
                Span<char> buffer = stackalloc char[length];

                for (int i = 0, tmp = mask; tmp != 0; tmp &= tmp - 1)
                    buffer[i++] = s[int.TrailingZeroCount(tmp)];

                if (maxLength < int.PopCount(mask))
                {
                    maxLength = int.PopCount(mask);
                    result.Clear();
                }

                result.Add(new string(buffer));
            }
        }

        return result.Distinct().ToList();
    }
}