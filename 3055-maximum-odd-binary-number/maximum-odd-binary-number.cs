public class Solution
{
    public string MaximumOddBinaryNumber(string s)
    {
        var zeros = s.Count(c => c == '0');
        var ones = s.Count(c => c == '1');

        return
            new String('1', ones - 1) +
            new String('0', zeros) +
            new String('1', 1);
    }
}