public class Solution
{
    public string ConvertDateToBinary(string date) =>
        string.Join('-', date.Split('-').Select(s => Convert.ToString(int.Parse(s), 2)));
}