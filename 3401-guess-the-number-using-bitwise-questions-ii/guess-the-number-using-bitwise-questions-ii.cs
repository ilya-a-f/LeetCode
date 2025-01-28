using static System.Reflection.BindingFlags;
public class Solution : Problem
{
    public int FindNumber()
    {
        var result = 0;
        var zeros = CommonBits(0);
        //Console.WriteLine("init=" + zeros);

        for (var i = 0; i < 30; i++)
        {
            var cb = CommonBits(1 << i);
            //Console.WriteLine($"i={i} zeros={zeros} {cb}");

            if (cb > zeros)
            {
                result |= 1 << i;
                zeros += 1;
            }
            else
                zeros -= 1;

            //Console.WriteLine(Convert.ToString(result, 2));
        }

        return result;

    }
}