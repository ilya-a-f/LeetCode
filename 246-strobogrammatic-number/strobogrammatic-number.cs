public class Solution
{
    public bool IsStrobogrammatic(string num)
    {
        for (var i = 0; i <= num.Length / 2; i++)
            if (num[i] != GetNumber(num[^(i + 1)]))
                return false;

        return true;
    }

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