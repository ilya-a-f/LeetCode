public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var dict = Enumerable.Range(0, nums.Length)
            .ToDictionary(i => nums[i]);

        foreach (var op in operations)
        {
            var index = dict[op[0]];
            nums[index] = op[1];
            dict[op[1]] = index;
            //dict.Remove(op[0]);
        }

        //foreach (var (n, i) in dict)
            //Console.WriteLine($"n={n} i={i}");

        return nums;        
    }
}