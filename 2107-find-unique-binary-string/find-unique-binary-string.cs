public class Solution
{
    public string FindDifferentBinaryString(string[] nums) =>
        string.Concat(nums.Select((num, i) => num[i] == '0' ? '1' : '0'));
}