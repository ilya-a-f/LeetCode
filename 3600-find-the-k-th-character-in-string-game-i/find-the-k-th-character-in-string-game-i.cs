public class Solution
{
    public char KthCharacter(int k)
    {
        var chr = k switch
        {
            1 => 'a',
            _ when int.IsOddInteger(k) => KthCharacter((k + 1 )/ 2),
            _ when int.IsEvenInteger(k) => KthCharacter((k + 1 ) / 2) + 1,
        };

        return (char)chr;
    }
}