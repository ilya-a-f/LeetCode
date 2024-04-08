public class Solution
{
    int[] w = [];

    public Solution(int[] w)
    {
        this.w = w;

        for (var i = 1; i < w.Length; i++)
        {
            w[i] += w[i - 1];
        }
    }
    
    public int PickIndex()
    {
        var next = Random.Shared.Next(w[^1]);
        var left = 0;
        var right = w.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (w[mid] > next)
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