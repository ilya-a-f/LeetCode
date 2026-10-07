public class Solution
{
    public IList<string> RemoveInvalidParentheses(string s)
    {
        var maxLength = 0;
        var totalMasks = 1 << s.Length;
        var arr = new int[totalMasks];
        Array.Fill(arr, int.MinValue);
        arr[0] = 0;

        for (var mask = 1; mask < arr.Length; mask++)
        {
            var upper = int.Log2(mask);
            var other = mask ^ 1 << upper;
            var delta = s[upper] switch
            {
                '(' => +1,
                ')' => -1,
                 _  =>  0,
            };

            if (arr[other] != int.MinValue && arr[other] + delta >= 0)
                arr[mask] = arr[other] + delta;

            if (arr[mask] == 0)
                maxLength = Math.Max(int.PopCount(mask), maxLength);
        }

        var buffer = new StringBuilder();
        var result = new HashSet<string>();

        for (var mask = 0; mask < arr.Length; mask++)
        {
            if (arr[mask] != 0 || int.PopCount(mask) != maxLength)
                continue;

            buffer.Clear();

            for (var tmp = mask; tmp != 0; tmp &= tmp - 1)
                buffer.Append(s[int.TrailingZeroCount(tmp)]);

            result.Add(buffer.ToString());
        }

        return result.ToList();
    }
}