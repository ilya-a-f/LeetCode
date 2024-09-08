public class Solution
{
    public string ConvertDateToBinary(string date)
    {
        return $"{DatePart(0..4)}-{DatePart(5..7)}-{DatePart(8..10)}";
        
        string DatePart(Range range) => ToBinary(int.Parse(date[range]));

        string ToBinary(int n) => Convert.ToString(n, 2);
    }
}