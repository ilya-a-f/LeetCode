public class Solution : Problem
{
    public int FindNumber()
    {
        var number = 0;
        var count = CommonBits(0);

        for (var i = 1; i != 0; i <<= 1)
        {
            if (CommonBits(i) > count)
                number |= i;

            CommonBits(i);
        }

        return number;
    }
}