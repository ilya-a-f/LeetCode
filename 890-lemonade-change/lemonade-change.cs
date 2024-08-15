public class Solution
{
    public bool LemonadeChange(int[] bills)
    {
        int _5 = 0, _10 = 0, _20 = 0;

        return bills.All(b => b switch
        {
            5                => Add(+1,  0,  0),
            10               => Add(-1, +1,  0),
            20 when _10 >  0 => Add(-1, -1, +1),
            20 when _10 == 0 => Add(-3,  0, +1),
        });

        bool Add(int d5, int d10, int d20) =>
           ( _5 +=  d5) >= 0 &&
           (_10 += d10) >= 0 &&
           (_20 += d20) >= 0;
    }
}