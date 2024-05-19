public class Solution
{
    public int MaxTurbulenceSize(int[] arr)
    {
        if (arr.Length == 1)
            return 1;

        var result = 1;
        var length = 1;

        for (var i = 1; i < arr.Length; i++)
        {
            var prepre = i >= 2 ? arr[i - 2] : arr[i];
            var signCur = Math.Sign(arr[i] - arr[i - 1]);
            var signPre = Math.Sign(arr[i - 1] - prepre);

            length = (signCur, signPre) switch
            {
                (< 0, > 0) or (> 0, < 0) => length + 1,
                (0, _) => 1,
                _ => 2,
            };

            result = Math.Max(result, length);
        }

        return result;

/*
            if (signCur * signPre == -1)
            {
                length += 1;
            }
            else
            {
                length = signCur == 0 ? 1 : 2;
            }


        }
    */

        
    }
}