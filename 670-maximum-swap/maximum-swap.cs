public class Solution
{
    public int MaximumSwap(int num)
    {
        var buf = num.ToString().ToCharArray();

        for (var i = 0; i < buf.Length - 1; i++)
        {
            var index = i;

            for (var j = i + 1; j < buf.Length; j++)
            {
                if (buf[j] >= buf[index])
                    index = j;
            }

            if (index != i)
            {
                (buf[i], buf[index]) = (buf[index], buf[i]);
                num = Math.Max(num, int.Parse(buf));
                (buf[i], buf[index]) = (buf[index], buf[i]);
            }
        }

        return num;
    }
}