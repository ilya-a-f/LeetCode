public class Solution
{
    public int NumberOfCuts(int n) => n switch
    {
        1 => 0,
        _ when int.IsEvenInteger(n) => n / 2,
        _ => n,
    };
}