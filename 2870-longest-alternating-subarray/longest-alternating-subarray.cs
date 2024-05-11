public class Solution
{
    public int AlternatingSubarray(int[] nums)
    {
        var result = 0;
        var length = 0;
        int? prev = null;

        foreach (var num in nums)
        {
            //Console.WriteLine($"num={num} len={length} prev={prev}");
            if (prev == null)
            {
                //Console.WriteLine("1");
                length = 1;
                prev = num;
            }
            else if (length % 2 == 0 ? num == prev - 1 : num == prev + 1)
            {
                //Console.WriteLine("2");
                length += 1;
                prev = num;
            }
            else
            {
                //Console.WriteLine("3");
                length = num == prev + 1 ? 2 : 1;
                prev = num == prev + 1 ? num : num;
            }

            prev = num;
            result = Math.Max(result, length);
            //Console.WriteLine($"res={result} len={length}");
        }

        return result > 1 ? result : -1;
    }
}