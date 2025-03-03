public class Solution
{
    public int[] PivotArray(int[] nums, int pivot)
    {
        var less = new List<int>();
        var greater = new List<int>();
        var equal = 0;

        foreach (var num in nums)
        {
            if (num < pivot)
                less.Add(num);
            
            if (num > pivot)
                greater.Add(num);
            
            if (num == pivot)
                equal += 1;
        }

        return [..less, ..Enumerable.Repeat(pivot, equal), ..greater];
    }
}