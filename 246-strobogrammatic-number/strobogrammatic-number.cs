public class Solution
{
    public bool IsStrobogrammatic(string num)
    {
        for (int i = 0, j = num.Length - 1; i <= j; i++, j--)
            if (num[i] != GetStroboDigit(num[j]))
                return false;

        return true;

        char GetStroboDigit(char ch) => ch switch
        {
            '0' => '0',
            '1' => '1',
            '6' => '9',
            '8' => '8',
            '9' => '6',
             _ => '\0',
        };
    }
}