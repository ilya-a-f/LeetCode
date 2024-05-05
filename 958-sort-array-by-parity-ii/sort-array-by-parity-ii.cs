public class Solution
{
    public int[] SortArrayByParityII(int[] nums)
    {
        var evenodd = new Stack<int>[]
        {
            new(nums.Where(int.IsEvenInteger).OrderDescending()),
            new(nums.Where(int.IsOddInteger).OrderDescending()),
        };

        return nums.Select((num, i) => evenodd[i % 2].Pop()).ToArray();
    }
}