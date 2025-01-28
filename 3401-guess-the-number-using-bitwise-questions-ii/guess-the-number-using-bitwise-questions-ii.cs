public class Solution : Problem
{
    const int maxNumber = (1 << 30) - 1;

    public int FindNumber()
    {
        var number = 0;
        var zeroes = CommonBits(0);

        for (var i = 1; i <= maxNumber; i <<= 1)
        {
            var isOne = CommonBits(i) > zeroes;
            zeroes += isOne ? +1 : -1;
            number += isOne ? +i : -0;
        }

        return number;
    }
}