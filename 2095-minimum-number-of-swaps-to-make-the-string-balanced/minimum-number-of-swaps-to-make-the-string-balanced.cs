public class Solution
{
    public int MinSwaps(string s)
    {
        var result = 0;
        var balance = 0; 
        var buf = s.ToCharArray();
        var left = 0;
        var right = buf.Length - 1;

        while (left <= right)
        {
            balance += buf[left] == '[' ? +1 : -1;

            if (balance < 0)
            {
                for (; buf[right] == '['; right--);

                var tmp = buf[right];
                buf[right] = buf[left];
                buf[left] = tmp;
                balance += 2;
                result += 1;
            }

            left += 1;
        }

        return result;
    }
}