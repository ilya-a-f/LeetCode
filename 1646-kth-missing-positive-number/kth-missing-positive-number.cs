public class Solution
{
    public int FindKthPositive(int[] arr, int k)
    {
        var i = 0;
        var n = 0;

        while (k > 0)
        {
            n += 1;

            if (i == arr.Length)
            {
                n += (k - 1);
                break;
            }
            else if (arr[i] != n)
            {
                k -= 1;
            }
            else
            {
                i += 1;
            }
        }

        return n;
    }
}