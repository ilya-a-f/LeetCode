public class Solution
{
    public bool IsStrobogrammatic(string num) =>
        num.Reverse().Zip(num).All(p => GetNumber(p.First) == p.Second);

    static char GetNumber(char ch) => ch switch
    {
        '0' => '0',
        '1' => '1',
        '6' => '9',
        '8' => '8',
        '9' => '6',
          _ => '\0',
    };
}