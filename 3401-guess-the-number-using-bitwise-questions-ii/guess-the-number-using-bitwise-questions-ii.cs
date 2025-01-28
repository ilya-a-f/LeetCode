public class Solution : Problem
{
    public int FindNumber()
    {
        var number = 0;
        var common = CommonBits(0);

        for (var i = 0; i < 31; i++)
        {
            if (CommonBits(1 << i) > common)
            {
                number |= 1 << i;
                common += 1;
            }
            else
                common -= 1;
        }

        return number;

    }
}