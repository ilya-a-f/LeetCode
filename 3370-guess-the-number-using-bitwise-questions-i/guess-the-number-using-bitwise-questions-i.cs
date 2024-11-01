public class Solution : Problem
{
    public int FindNumber()
    {
        var result = 0;

        for (var i = 1; i != 0; i <<= 1)
            result |= CommonSetBits(i) * i;

        return result;
    }
}