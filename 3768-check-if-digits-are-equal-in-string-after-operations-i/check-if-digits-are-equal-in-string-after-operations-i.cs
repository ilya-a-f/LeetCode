public class Solution
{
    public bool HasSameDigits(string s)
    {
        var curr = s.Select(c => c - '0').ToList();
        var next = new List<int>();

        while (curr.Count > 2)
        {
            for (var i = 1; i < curr.Count; i++)
                next.Add((curr[i - 1] + curr[i]) % 10);

            (curr, next) = (next, curr);
            next.Clear();
        }

        return curr[0] == curr[1];
    }
}