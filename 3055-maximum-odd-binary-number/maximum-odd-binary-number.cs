public class Solution {
    public string MaximumOddBinaryNumber(string s)
    {
        var zeros = s.Count(c => c == '0');
        var ones = s.Count(c => c == '1');
        var result = new String('1', ones - 1) + new String('0', zeros) + '1';
        return result;

    }
}