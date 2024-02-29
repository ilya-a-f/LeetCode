public class Solution
{
    public string ConvertToTitle(int columnNumber)
    {
        var size = 'Z' - 'A' + 1;
        var buff = new StringBuilder();

        while (columnNumber > 0)
        {
            var q = ((long)columnNumber + size - 1) / size - 1;
            var d = (columnNumber - q * size) + ('A' - 1);
            buff.Insert(0, (char)d);
            columnNumber = (int)q;
        }

        return buff.ToString();
    }
}