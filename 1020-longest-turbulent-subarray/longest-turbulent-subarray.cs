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
            var cur = arr[i];
            var pre = arr[i - 1];
            var prepre = i >= 2 ? arr[i - 2] : arr[i];
            var signCur = Math.Sign(cur - pre);
            var signPre = Math.Sign(pre - prepre);

            if (signCur * signPre == -1)
            {
                length += 1;
            }
            else
            {
                length = signCur == 0 ? 1 : 2;
            }

            result = Math.Max(result, length);
        }

        return result;
    }
}