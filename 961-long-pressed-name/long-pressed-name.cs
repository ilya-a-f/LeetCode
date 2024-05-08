public class Solution
{
    public bool IsLongPressedName(string name, string typed)
    {
        var left = 0;
        var right = 0;

        while (left < name.Length && right < typed.Length)
        {
            //Console.WriteLine($"left={left} ({name[left]}) right={right} ({typed[right]})");

            if (name[left] != typed[right])
                return false;

            var count = 0;
            var chr = name[left];

            while (right < typed.Length && typed[right] == chr)
            {
                count += 1;
                right += 1;
                //Console.WriteLine($"count={count} right={right}");
            }

            while (left < name.Length && name[left] == chr)
            {
                count -= 1;
                left += 1;
                //Console.WriteLine($"count={count} left={left}");
            }

            if (count < 0)
                return false;
        }


        //Console.WriteLine($"END left={left} ({name.Length}) right={right} ({typed.Length})");
        return left == name.Length && right == typed.Length;
    }
}