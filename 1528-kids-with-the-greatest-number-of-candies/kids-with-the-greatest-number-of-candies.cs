public class Solution
{
    public IList<bool> KidsWithCandies(int[] candies, int extraCandies)
    {
        var max = candies.Max() - extraCandies;
        return candies.Select(c => c >= max).ToList();
    }
}