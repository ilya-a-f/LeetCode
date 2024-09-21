public class Solution
{
    public int MaxNumberOfApples(int[] weight, int total = 5000) =>        
        weight.Order().Count(w => (total -= w) >= 0);
}