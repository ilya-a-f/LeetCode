public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        var evens = new int[(nums.Length  + 1) / 2];
        var odds = new int[nums.Length / 2];

        for (var i = 0; i < evens.Length; i++)
            evens[i] = nums[i * 2];

        for (var i = 0; i < odds.Length; i++)
            odds[i] = nums[i * 2 + 1];

        Array.Sort(evens);
        Array.Sort(odds);
        Array.Reverse(odds);

        for (var i = 0; i < evens.Length; i++)
            nums[i * 2] = evens[i];

        for (var i = 0; i < odds.Length; i++)
            nums[i * 2 + 1] = odds[i];
        
        return nums;        
    }
}