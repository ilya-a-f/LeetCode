public class Solution
{
    public int CountSymmetricIntegers(int low, int high) =>
        Enumerable.Range(low, high - low + 1)
            .Select(x => x.ToString())
            .Where(s => int.IsEvenInteger(s.Length))
            .Count(s =>
                s.Take(s.Length / 2).Sum(c => c - '0') ==
                s.Skip(s.Length / 2).Sum(c => c - '0'));
}