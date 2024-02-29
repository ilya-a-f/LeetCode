public class Solution
{
    public string ConvertToTitle(int columnNumber)
    {
        var size = 'Z' - 'A' + 1;
        var buff = new List<char>();

        while (columnNumber > 0)
        {
            var q = (columnNumber - 1) / size;
            var letter = 'A' - 1 + (columnNumber - q * size);
            buff.Add((char)letter);
            columnNumber = q;
        }

        buff.Reverse();
        return string.Concat(buff);
    }
}