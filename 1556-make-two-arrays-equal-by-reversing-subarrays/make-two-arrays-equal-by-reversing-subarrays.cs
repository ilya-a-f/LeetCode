public class Solution
{
    public bool CanBeEqual(int[] tgt, int[] src)
    {
        var dic = new Dictionary<int, int>();
        Array.ForEach(src, s => dic[s] = dic.GetValueOrDefault(s) + 1);
        Array.ForEach(tgt, t => dic[t] = dic.GetValueOrDefault(t) - 1);
        return dic.All(kv => kv.Value == 0);
    }
}