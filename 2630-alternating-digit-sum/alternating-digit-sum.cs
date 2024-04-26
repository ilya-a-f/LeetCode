public class Solution
{
    public int AlternateDigitSum(int n) =>
        n.ToString().Select((c, i) => i % 2 == 0 ? (c - '0') : ('0' - c)).Sum();
}