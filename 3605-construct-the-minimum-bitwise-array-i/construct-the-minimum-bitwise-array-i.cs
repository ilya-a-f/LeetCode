public class Solution
{
    public int[] MinBitwiseArray(IList<int> nums) =>
    (
        from num in nums
        let ors =
            from i in Enumerable.Range(0, num)
            where (i | i + 1) == num
            select i
        select ors.FirstOrDefault(-1)
    ).ToArray();
}