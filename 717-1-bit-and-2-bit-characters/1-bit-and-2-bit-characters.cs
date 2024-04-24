public class Solution
{
    public bool IsOneBitCharacter(int[] bits)
    {
        var i = 0;

        while (i < bits.Length - 1)
            i += bits[i] == 0 ? 1 : 2;

        return i == bits.Length - 1;
    }
}