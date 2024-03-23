public class Solution
{
    public bool CanBeEqual(int[] target, int[] arr)
    {
        var dic = new Dictionary<int, int>();
        Array.ForEach(arr, a => dic[a] = dic.GetValueOrDefault(a) + 1);
        Array.ForEach(target, t => dic[t] = dic.GetValueOrDefault(t) - 1);
        return dic.All(kv => kv.Value == 0);
    }
}