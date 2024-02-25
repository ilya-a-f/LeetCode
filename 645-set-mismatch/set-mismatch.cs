public class Solution
{
    public int[] FindErrorNums(int[] nums)
    {
        var set = new HashSet<int>();
        var rep = nums.SkipWhile(num => set.Add(num)).First();
        var lst = nums.Length * (nums.Length + 1) / 2 - (nums.Sum() - rep);
        return [rep, lst];
    }
}