public class Solution
{
    public char KthCharacter(int k) => (char)(k switch
    {
          1 => 'a',
        < 1 => throw new ArgumentOutOfRangeException(nameof(k)),
        _ when int.IsOddInteger(k)  => KthCharacter((k + 1) / 2),
        _ when int.IsEvenInteger(k) => KthCharacter((k + 1) / 2) + 1,
    });
}