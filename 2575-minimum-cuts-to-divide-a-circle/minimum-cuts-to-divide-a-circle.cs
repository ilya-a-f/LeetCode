public class Solution
{
    public int NumberOfCuts(int n) => n switch
    {
        1 => 0,
        _ when int.IsOddInteger(n) => n,
        _ => n / 2,
    };
}