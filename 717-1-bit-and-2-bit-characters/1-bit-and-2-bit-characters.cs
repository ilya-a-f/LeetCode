public class Solution
{
    public bool IsOneBitCharacter(int[] bits) => Parse(bits).Last() == 0;

    public IEnumerable<int> Parse(int[] bits)
    {
        for (var i = 0; i < bits.Length;)
        {
            yield return bits[i] switch
            {
                0 => bits[i++],
                1 => bits[i++] * 10 + bits[i++],
            };
        }
    }
}