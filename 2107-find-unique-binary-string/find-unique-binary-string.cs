public class Solution
{
    public string FindDifferentBinaryString(string[] nums)
    {
        var hash = nums.ToHashSet();
        return Enumerable
            .Range(0, nums.Length + 1)
            .Select(n => n.ToString("b" + nums.Length))
            .First(s => !hash.Contains(s));
    }
        //string.Concat(nums.Select((num, i) => num[i] == '0' ? '1' : '0'));
}