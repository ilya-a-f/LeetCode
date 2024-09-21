public class Solution
{
    public int MaxNumberOfApples(int[] weight)
    {
        var total = 0;
        return weight.Order().TakeWhile(w => (total += w) <= 5000).Count();
    }
}