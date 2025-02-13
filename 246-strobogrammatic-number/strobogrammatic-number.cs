public class Solution
{
    public bool IsStrobogrammatic(string num)
    {
        for (var i = 0; i < num.Length; i++)
        {
            var j = num.Length - i - 1;
            if (num[i] != GetStroboDigit(num[j]))
                return false;
        }

        return true;

        char GetStroboDigit(char ch) => ch switch
        {
            '0' => '0',
            '1' => '1',
            '6' => '9',
            '8' => '8',
            '9' => '6',
              _ => 'X',
        };
    }
}