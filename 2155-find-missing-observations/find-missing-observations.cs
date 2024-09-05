public class Solution
{
    public int[] MissingRolls(int[] rolls, int mean, int n)
    {
        var m = rolls.Length;
        var sum = mean * (m + n);
        var rest = sum - rolls.Sum();

        if (rest < n || rest > 6 * n)
            return [];

        var result = new int[n];
        Array.Fill(result, rest / n);
        Array.Fill(result, rest / n + 1, 0, rest % n);
        return result;
    }
}