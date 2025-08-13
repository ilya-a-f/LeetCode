public class Solution
{
    public bool IsPowerOfThree(int n)
    {
        if (n == 0) return false;
        var res = Math.Log(n) / Math.Log(3);
        var power = Math.Round(res);
        return Math.Pow(3, power) == n;
    }    
}