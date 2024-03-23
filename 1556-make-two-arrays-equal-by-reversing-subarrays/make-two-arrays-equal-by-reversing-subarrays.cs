public class Solution
{
    public bool CanBeEqual(int[] target, int[] arr)
    {
        var dict = new Dictionary<int, int>();
        Array.ForEach(arr, a => dict[a] = dict.GetValueOrDefault(a) + 1);
        return target.All(t => (dict[t] = dict.GetValueOrDefault(t) - 1) >= 0);
    }
}