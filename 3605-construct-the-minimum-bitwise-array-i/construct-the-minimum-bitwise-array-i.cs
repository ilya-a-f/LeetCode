public class Solution
{
    public int[] MinBitwiseArray(IList<int> nums) =>
    (
        from num in nums
        let ans =
            from i in Enumerable.Range(0, num)
            where (i | i + 1) == num
            select i
        select ans.FirstOrDefault(-1)
    ).ToArray();
}