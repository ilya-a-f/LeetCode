public class Solution
{
    public int[] ConstructTransformedArray(int[] nums)
    {
        var n = nums.Length;
        int GetAt(int i) => nums[(i % n + n) % n];
        return nums.Select((num, i) => GetAt(i + num)).ToArray();
    }
}