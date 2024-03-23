public class Solution
{
    public bool CanBeEqual(int[] target, int[] arr)
    {
        var freq = new int[1001];
        Array.ForEach(arr, a => freq[a] += 1);
        return target.All(t => (freq[t] -= 1) >= 0);
    }
}