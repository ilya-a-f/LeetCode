public class Solution
{
    public int SubarrayBitwiseORs(int[] arr)
    {
        var set = new HashSet<int>(arr);
        var prev = new HashSet<int>();
        var next = new HashSet<int>();

        for (var i = 0; i < arr.Length; i++)
        {
            next.Clear();
            next.Add(arr[i]);

            foreach (var num in prev)
            {
                set.Add(num | arr[i]);
                next.Add(num | arr[i]);
            }

            set.UnionWith(next);
            (prev, next) = (next, prev);
        }

        return set.Count;
    }
}