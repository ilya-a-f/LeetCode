public class Solution
{
    public int MaximumRemovals(string s, string p, int[] removable)
    {
        var left = 0;
        var right = removable.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckK(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckK(int k)
        {
            var remove = removable.Take(k).ToHashSet();
            var j = 0;

            for (var i = 0; i < s.Length; i++)
            {
                //Console.WriteLine($"i={i} j={j} s[i]={s[i]} p[j]={p[j]} === {s[i] == p[j]}");
                if (remove.Contains(i))
                {
                    //Console.WriteLine("contains");
                    continue;
                }

                if (s[i] == p[j])
                {
                    //Console.WriteLine("equal");
                    j++;
                }

                if (j == p.Length)
                {
                    //Console.WriteLine("found");
                    return true;
                }
            }

            return false;
        }
    }
}