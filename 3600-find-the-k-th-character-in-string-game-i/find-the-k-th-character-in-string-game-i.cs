public class Solution
{
    public char KthCharacter(int k) => (char)(k switch
    {
        1 => 'a',
        > 0 when int.IsOddInteger(k)  => KthCharacter((k + 1) / 2),
        > 0 when int.IsEvenInteger(k) => KthCharacter((k + 1) / 2) + 1,
        _ => throw new ArgumentException(nameof(k)),
    });
}