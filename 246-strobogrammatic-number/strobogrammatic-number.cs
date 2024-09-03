public class Solution
{
    public bool IsStrobogrammatic(string num) =>
        num.Reverse().Zip(num).All(p => dict.GetValueOrDefault(p.First) == p.Second);

    static readonly Dictionary<char, char> dict = new()
    {
        ['0'] = '0',
        ['1'] = '1',
        ['6'] = '9',
        ['8'] = '8',
        ['9'] = '6',
    };
}