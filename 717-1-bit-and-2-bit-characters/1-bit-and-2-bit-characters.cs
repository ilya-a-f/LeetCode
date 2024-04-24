public class Solution
{
    public bool IsOneBitCharacter(int[] bits) => Parse(bits).Last() == 0;

    public IEnumerable<int> Parse(int[] bits)
    {
        for (var i = 0; i < bits.Length;)
        {
            if (bits[i] == 0)
                yield return bits[i++];
            else
                yield return bits[i++] * 10 + bits[i++];
        }
    }
}