public class Solution
{
    public int BestClosingTime(string customers, int penalty = 0) => customers
        .Select((c, i) => (penalty += c == 'Y' ? -1 : +1, i + 1))
        .Prepend((0, 0))
        .Min().Item2;
}