public class Solution
{
    public int SubarrayBitwiseORs(int[] arr)
    {
        var set = new HashSet<int>();
        var next = new HashSet<int>();
        //var prev = new HashSet<int>();

        for (var i = 0; i < arr.Length; i++)
        {
            var prev = next.ToList();
            next.Clear();

            foreach (var num in prev)
                next.Add(num | arr[i]);

            next.Add(arr[i]);
            set.UnionWith(next);
        }

        // Console.WriteLine(string.Join(",", set));

        return set.Count;
    }
}