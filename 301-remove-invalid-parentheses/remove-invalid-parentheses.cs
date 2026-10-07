public class Solution
{
    public IList<string> RemoveInvalidParentheses(string s)
    {
        var maxLength = 0;
        var len = 1 << s.Length;
        var arr = new int[len];
        var buffer = new StringBuilder();
        var result = new HashSet<string>();
        result.Add(string.Empty);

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

            arr[mask] = arr[other] + delta;

            if (arr[mask] < 0)
                arr[mask] = -1000;

            if (arr[mask] != 0)
                continue;

            if (maxLength <= int.PopCount(mask))
            {
                for (var tmp = mask; tmp != 0; tmp &= tmp - 1)
                    buffer.Append(s[int.TrailingZeroCount(tmp)]);

                if (maxLength < int.PopCount(mask))
                {
                    maxLength = int.PopCount(mask);
                    result.Clear();
                }

                result.Add(buffer.ToString());
                buffer.Clear();
            }
        }

        return result.ToList();
    }
}