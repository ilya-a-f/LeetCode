public class Solution
{
    public int SubarrayBitwiseORs(int[] arr)
    {
        var uniq = new HashSet<int>();
        var prev = new List<int>(32); // OR values ending at i-1, ordered by growing subarray length
        var next = new List<int>(32);

        for (var i = 0; i < arr.Length; i++)
        {
            next.Clear();
            next.Add(arr[i]);
            uniq.Add(arr[i]);

            foreach (var num in prev)
            {
                var cur = num | arr[i];
                // Values form a bit-superset chain, so equal values are always adjacent:
                // comparing with the last element replaces the HashSet dedupe
                if (cur != next[next.Count - 1])
                {
                    next.Add(cur);
                    uniq.Add(cur);
                }
            }

            (prev, next) = (next, prev);
        }

        return uniq.Count;
    }
}