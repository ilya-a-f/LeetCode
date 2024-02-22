public class Solution
{
    public string MaximumOddBinaryNumber(string s)
    {
        var ones = s.Count(c => c == '1');
        var zeros = s.Count(c => c == '0');

        return
            new String('1', ones - 1) +
            new String('0', zeros) +
            new String('1', 1);
    }
}