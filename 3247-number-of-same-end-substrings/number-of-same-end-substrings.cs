public class Solution
{
    public int[] SameEndSubstringCount(string s, int[][] queries)
    {
        var dict = new Dictionary<char, List<int>>();

        for (var i = 0; i < s.Length; i++)
        {
            if (!dict.TryGetValue(s[i], out var indices))
                dict[s[i]] = indices = new();

            indices.Add(i);
        }

        return Array.ConvertAll(queries, q =>
        {
            var result = 0;
            //Console.WriteLine($"query=[{q[0]}, {q[1]}]");

            for (var c = 'a'; c <= 'z'; c++)
            {
                if (dict.TryGetValue(c, out var indices))
                {
                    //Console.WriteLine($"c={c} indices={string.Join(',', indices)}");
                    var start = indices.BinarySearch(q[0]);
                    var end = indices.BinarySearch(q[1]);
                    start = start < 0 ? ~start : start;
                    end = Math.Abs(end + 1);
                    //Console.WriteLine($"start={start} end={end}");
                    var n = end - start;
                    var add = (n + 1) * n / 2;
                    result += add;
                    //Console.WriteLine($"add={add}");
                }
            }


            //Console.WriteLine($"result={result}");
            return result;
        });
    }
}