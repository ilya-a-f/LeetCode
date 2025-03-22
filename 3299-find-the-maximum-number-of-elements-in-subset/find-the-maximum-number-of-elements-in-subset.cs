public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var dict = nums.GroupBy(num => num)
            .ToDictionary(gr => gr.Key, gr => gr.Count());

/*
        Array.Sort(nums);
        Console.WriteLine(string.Join(",", nums));
        foreach (var num in nums)
        {
            var res = TryGetSqrt(num, out var sqrt);
            Console.WriteLine($"num={num} sqrt?={(res ? sqrt : null)} count={dict[num]}");
        }
        */


        var ones = dict.GetValueOrDefault(1);
        var result = int.IsOddInteger(ones) ? ones : Math.Max(0, ones - 1);

        TryGetSqrt(int.MaxValue, out var limit);

        foreach (var num in nums)
        {
            //Console.WriteLine($"Checking num={num}");            

            if (!TryGetSqrt(num, out var sqrt) || dict.GetValueOrDefault(sqrt) <= 1)
            {
                //Console.WriteLine("Starting sequence...");
                var length = 1;
                var current = num;

                while (dict[current] >= 2 && current < limit && dict.ContainsKey(current * current))
                {
                    //Console.WriteLine($"Next in sequence next={next}");
                    length += 2;
                    current *= current;
                }

                result = Math.Max(result, length);
                //Console.WriteLine($"length={length} result={result}");
            }
        }

        return result;
        
        bool TryGetSqrt(int num, out int sqrt)
        {
            sqrt = (int)Math.Sqrt(num);
            return sqrt * sqrt == num;
        }
    }
}