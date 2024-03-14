public class Solution
{
    public bool AreNumbersAscending(string s)
    {
        var numbers = s.Split().Where(w => char.IsDigit(w[0])).Select(int.Parse);
        return numbers.Skip(1).Zip(numbers).All(p => p.First > p.Second);
    }
}