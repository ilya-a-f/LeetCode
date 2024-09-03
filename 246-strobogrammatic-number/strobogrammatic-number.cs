public class Solution
{
    public bool IsStrobogrammatic(string num)
    {
        var result = true;

        for (var i = 0; i <= num.Length / 2 && result; i++)
        {
            result &= (num[i], num[num.Length - i - 1]) switch
            {
                ('9', '6') => true,
                ('6', '9') => true,
                ('8', '8') => true,
                ('0', '0') => true,
                ('1', '1') => true,
                _          => false,
            };
        }

        return result;
    }
}