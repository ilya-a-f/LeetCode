public class Solution
{
    public int TotalFruit(int[] fruits)
    {
        var result = 0;
        var count = 0;
        var freq = new int[fruits.Length];
        
        for (int beg = 0, end = 0; end < fruits.Length; end++)
        {
            if (freq[fruits[end]]++ == 0)
                count += 1;

            while(count > 2)
            {
                if (--freq[fruits[beg]] == 0)
                    count -= 1;

                beg += 1;
            }

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}