public class Solution
{
    public IList<bool> KidsWithCandies(int[] candies, int extraCandies)
    {
        var max = candies.Max();
        var result =
            from c in candies
            select c + extraCandies >= max;

        return result.ToList();        
    }
}