public class Solution
{
    public int LongestAlternatingSubarray(int[] nums, int threshold)
    {
        var result = 0;
        var length = 0;
        int? prev = null;

        foreach (var num in nums)
        {
            //Console.WriteLine("num=" + num);
            if (num > threshold)
            {
                //Console.WriteLine("1");
                length = 0;
                prev = null;
            }
            else if (prev is null || prev is int p && int.IsEvenInteger(num + p))
            {
                //Console.WriteLine("2");
                length = int.IsEvenInteger(num) ? 1 : 0;
                prev = int.IsEvenInteger(num) ? num : null;
            }
            else
            {            
                //Console.WriteLine("3");
                length += 1;
                prev = num;
            }

            result = Math.Max(result, length);
            //Console.WriteLine($"len={length} res={result}");
        }

        return result;
    }
}