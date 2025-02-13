public class Solution
{
    public bool IsStrobogrammatic(ReadOnlySpan<char> num)
    {
        while (!num.IsEmpty)
        {
            if (num[0] != GetStroboDigit(num[^1]))
                return false;
            
            var len = Math.Max(0, num.Length - 2);
            num = num.Slice(1, len);
        }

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