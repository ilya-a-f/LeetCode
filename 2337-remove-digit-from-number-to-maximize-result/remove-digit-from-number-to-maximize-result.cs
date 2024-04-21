public class Solution
{
    public string RemoveDigit(string number, char digit) =>
        Enumerable.Range(0, number.Length)
            .Where(i => number[i] == digit)
            .Select(i => number.Remove(i, 1))
            .Max();
}