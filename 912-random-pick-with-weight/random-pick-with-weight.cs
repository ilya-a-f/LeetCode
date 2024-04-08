public class Solution
{
    public int[] sums = [];

    public Solution(int[] w)
    {
        var sum = 0;
        sums = Array.ConvertAll(w, n => sum += n);
    }
    
    public int PickIndex()
    {
        var left = 0;
        var right = sums.Length;
        var random = Random.Shared.Next(sums[^1]);

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (sums[mid] > random)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left;
    }
}