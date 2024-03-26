public class Solution
{
    public int RepeatedNTimes(int[] nums) =>
        nums.GroupBy(num => num).First(gr => gr.Count() > 1).Key;
}