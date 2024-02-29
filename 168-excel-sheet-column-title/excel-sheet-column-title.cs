public class Solution
{
    public string ConvertToTitle(int columnNumber)
    {
        var size = 'Z' - 'A' + 1;
        var buff = new StringBuilder();

        while (columnNumber > 0)
        {
            var q = (columnNumber - 1) / size;
            var d = (columnNumber - q * size) + 'A' - 1;
            buff.Insert(0, (char)d);
            columnNumber = q;
        }

        return buff.ToString();
    }
}