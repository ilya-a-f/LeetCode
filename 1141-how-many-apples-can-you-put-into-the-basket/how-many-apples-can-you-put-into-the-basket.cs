public class Solution
{
    public int MaxNumberOfApples(int[] weight, int total = 5000) =>        
        weight.Order().TakeWhile(w => (total -= w) >= 0).Count();
}