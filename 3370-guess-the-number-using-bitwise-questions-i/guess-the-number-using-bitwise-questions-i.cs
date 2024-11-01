public class Solution : Problem
{
    public int FindNumber()
    {
        var number = 0;

        for (var i = 1; i != 0; i <<= 1)
        {
            if (CommonSetBits(i) != 0)
                number |= i;
        }

        return number;
    }
}