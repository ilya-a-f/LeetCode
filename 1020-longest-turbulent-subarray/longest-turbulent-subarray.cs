public class Solution
{
    public int MaxTurbulenceSize(int[] arr)
    {
        if (arr.Length == 1)
            return 1;

        var result = 1;
        var length = 1;
        var nums = arr.Prepend(arr[1]);

        foreach (var (f, s, t) in nums.Zip(nums.Skip(1), nums.Skip(2)))
        {
            //Console.WriteLine($"f={f}, s={s}, t={t} {Math.Sign(t - s)} {Math.Sign(s - f)}");
            if (Math.Sign(t - s) * Math.Sign(s - f) == -1)
            {
                length += 1;
                //Console.WriteLine($"length={length}");
            }
            else
            {
                length = Math.Sign(t - s) == 0 ? 1 : 2;
                //Console.WriteLine($"else length={length}");
            }

            result = Math.Max(result, length);
        }

        return result;

/*
        var result = 0;
        var length = 0;
        int? preSign = null;
        int? preNum = null;

        foreach (var num in arr)
        {
            var curSign = num - preNum;
            length = (preSign, curSign) switch
            {
                (null, null)  => 1,
                (null, > 0 or < 0) => length + 1,
                (< 0, > 0)    => length + 1,
                (> 0, < 0)    => length + 1,
                (_, not 0)    => 1,
                _ => 0,
            };

            result = Math.Max(result, length);
            preSign = curSign;
            preNum = num;
        }

        return result;
    */
    }
}