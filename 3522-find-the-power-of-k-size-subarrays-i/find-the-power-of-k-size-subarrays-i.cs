public class Solution
{
    public int[] ResultsArray(int[] nums, int k)
    {
        var len = 0;
        var prev = int.MinValue;
        var lens = Array.ConvertAll(nums, num => len = prev + 1 == (prev = num) ? len + 1 : 1);
        var result = new int[nums.Length - k + 1];

        //Console.WriteLine(string.Join(",", lens));

        for (var i = 0; i <= nums.Length - k; i++)
        { 
            var j = i + k - 1;
            //Console.WriteLine($"i={i} j={j} start={lens[i]} end={lens[j]}");

            if (lens[j] - lens[i] == k - 1)
                result[i] = nums[j];
            else
                result[i] = -1;
        }

        return result;
    }
}