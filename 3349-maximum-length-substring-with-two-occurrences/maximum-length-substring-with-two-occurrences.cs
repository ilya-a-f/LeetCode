public class Solution
{
    public int MaximumLengthSubstring(string s) =>
    (
        from i in Enumerable.Range(0, s.Length)
        from j in Enumerable.Range(i, s.Length - i)
        let str = s[i..(j+1)]
        let max = str.GroupBy(c => c).Max(g => g.Count())
        where max <= 2
        select str.Length
    ).Max();
    /*
    {
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        for (var j = i; j < s.Length; j++)
        {
            var str = s[i..(j+1)];
            if (str.GroupBy(c => c).Max(g => g.Count()) <= 2)
                result = Math.Max(result, str.Length);
        }

        return result;
    }
    */
}