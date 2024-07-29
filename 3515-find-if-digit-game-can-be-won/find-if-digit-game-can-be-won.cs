public class Solution
{
    public bool CanAliceWin(int[] nums) =>
        nums.Sum(num => num <= 9 ? num : -num) != 0;
}