public class Solution
{
    public int SubarrayBitwiseORs(int[] arr)
    {
        var set = new HashSet<int>();
        var prev = new HashSet<int>();
        var next = new HashSet<int>();

        for (var i = 0; i < arr.Length; i++)
        {
            foreach (var num in prev)
                next.Add(num | arr[i]);

            next.Add(arr[i]);
            (prev, next) = (next, prev);
            set.UnionWith(prev);
            next.Clear();
        }

        return set.Count;
    }
}