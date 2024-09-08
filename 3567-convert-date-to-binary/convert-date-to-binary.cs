public class Solution
{
    public string ConvertDateToBinary(string date) =>
        string.Join('-', date.Split('-').Select(Transform));

    public string Transform(string s) =>
        Convert.ToString(int.Parse(s), 2);
}