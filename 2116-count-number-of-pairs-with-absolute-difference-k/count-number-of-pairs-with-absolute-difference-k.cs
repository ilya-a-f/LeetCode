public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var dic = nums.ToLookup(num => num);
        return nums.Sum(num => dic[num + k].Count());
    }
}