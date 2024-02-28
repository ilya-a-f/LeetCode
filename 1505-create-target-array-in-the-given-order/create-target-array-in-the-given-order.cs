public class Solution
{
    public int[] CreateTargetArray(int[] nums, int[] index)
    {
        var result = new List<int>(nums.Length);

        foreach (var (num, i) in nums.Zip(index))
        {
            result.Insert(i, num);
        }

        return result.ToArray();
    }
}