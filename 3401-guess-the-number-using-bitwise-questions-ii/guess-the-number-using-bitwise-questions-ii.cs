public class Solution : Problem
{
    const int numberOfBits = 30;

    public int FindNumber()
    {
        var number = 0;
        var common = CommonBits(0);

        for (var i = 1; i < 1 << numberOfBits; i <<= 1)
        {
            if (CommonBits(i) > common)
            {
                number |= i;
                common += 1;
            }
            else
                common -= 1;
        }

        return number;
    }
}