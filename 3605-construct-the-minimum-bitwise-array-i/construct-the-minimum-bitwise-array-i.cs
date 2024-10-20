public class Solution
{
    public int[] MinBitwiseArray(IList<int> nums) =>
    (
        from num in nums
        let or =
            from i in Enumerable.Range(0, num + 1)
            where (i | i + 1) == num
            select i
        select or.FirstOrDefault(-1)
    ).ToArray();
}