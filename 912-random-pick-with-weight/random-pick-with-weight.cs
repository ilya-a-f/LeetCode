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
        var next = Random.Shared.Next(sums[^1]);
        var left = 0;
        var right = sums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (sums[mid] > next)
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