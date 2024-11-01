/** 
 * Definition of commonSetBits API (defined in the parent class Problem).
 * int CommonSetBits(int num);
 */

public class Solution : Problem
{
    public int FindNumber()
    {
        var result = 0;

        for (var i = 0; i < sizeof(int) * 8; i++)
        {
            if (CommonSetBits(1 << i) != 0)
                result |= 1 << i;
        }

        return result;
    }
}