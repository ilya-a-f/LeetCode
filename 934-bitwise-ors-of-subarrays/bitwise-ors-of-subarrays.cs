public class Solution
{
    public int SubarrayBitwiseORs(int[] arr)
    {
        var uniq = new HashSet<int>();
        var prev = new HashSet<int>();
        var next = new HashSet<int>();

        for (var i = 0; i < arr.Length; i++)
        {
            next.Clear();
            next.Add(arr[i]);
            uniq.Add(arr[i]);

            foreach (var num in prev)
            {
                uniq.Add(num | arr[i]);
                next.Add(num | arr[i]);
            }

            (prev, next) = (next, prev);
        }

        return uniq.Count;
    }
}