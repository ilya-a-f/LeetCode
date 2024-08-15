public class Solution
{
    public bool LemonadeChange(int[] bills)
    {
        int _5 = 0, _10 = 0, _20 = 0;

        return bills.All(b => (b, _10) switch
        {
            ( 5, _) => Bills(+1,  0,  0),
            (10, _) => Bills(-1, +1,  0),
            (20, 0) => Bills(-3,  0, +1),
            (20, _) => Bills(-1, -1, +1),
        });

        bool Bills(int d5, int d10, int d20) =>
            ( _5 +=  d5) >= 0 &&
            (_10 += d10) >= 0 &&
            (_20 += d20) >= 0;
    }
}