public class Solution
{
    public string FindDifferentBinaryString(string[] nums) =>
        string.Concat(nums.Select((n, i) => n[i] == '0' ? '1' : '0'));
}