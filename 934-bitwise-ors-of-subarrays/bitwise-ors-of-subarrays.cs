public class Solution
{
    public int SubarrayBitwiseORs(int[] arr)
    {
        var set = new HashSet<int>();
        var prev = new HashSet<int>();

        for (var i = 0; i < arr.Length; i++)
        {
            var next = new HashSet<int>();
            next.Add(arr[i]);

            foreach (var num in prev)
                next.Add(num | arr[i]);

            set.UnionWith(next);
            prev = next;
        }

        return set.Count;
    }
}