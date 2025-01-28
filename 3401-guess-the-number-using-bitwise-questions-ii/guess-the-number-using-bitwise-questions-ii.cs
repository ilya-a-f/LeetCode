public class Solution : Problem
{
    public int FindNumber()
    {
        var result = 0;
        var initial = CommonBits(0);

        for (var i = 0; i < sizeof(int) * 8; i++)
        {
            if (CommonBits(1 << i) > initial)
                result |= 1 << i;

            CommonBits(1 << i);
        }

        return result;
    }
}