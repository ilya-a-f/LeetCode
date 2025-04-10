public class Solution
{
    public int FindNumberOfLIS(int[] nums)
    {
        var n = nums.Length;
        var lens = new int[n];
        var counts = new int[n];
        Array.Fill(lens, 1);
        Array.Fill(counts, 1);

        for (var i = 0; i < n; i++)
        for (var j = 0; j < i; j++)
        {
            if (nums[i] <= nums[j])
                continue;
            
            if (lens[i] < lens[j] + 1)
            {
                lens[i] = lens[j] + 1;
                counts[i] = 0;
            }

            if (lens[i] == lens[j] + 1)
                counts[i] += counts[j];
        }

        var max = lens.Max();
        //Console.WriteLine("max=" + max);
        //Console.WriteLine("lens=" + string.Join(',', lens));
        //Console.WriteLine("counts=" + string.Join(',', counts));


        return lens.Zip(counts).Where(p => p.First == max).Sum(p => p.Second);


        return 0;
    }
}