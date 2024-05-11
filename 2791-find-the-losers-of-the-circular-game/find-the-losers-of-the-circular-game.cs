public class Solution
{
    public int[] CircularGameLosers(int n, int k)
    {
        var friends = Enumerable.Repeat(false, n).ToList();
        var i = 0;

        friends[i] = true;
        for (var step = 1;true;step++)
        {
            i += k * step;
            i %= n;

            if (friends[i] == true)
                break;
            else            
                friends[i] = true;
        }

        return Enumerable.Range(1, n).Where(i => !friends[i - 1]).ToArray();
    }
}