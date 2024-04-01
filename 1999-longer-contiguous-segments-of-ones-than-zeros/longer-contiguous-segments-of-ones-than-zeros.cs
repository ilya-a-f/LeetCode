public class Solution
{
    public bool CheckZeroOnes(string s) =>
        s.Split('0').Max(l => l.Length) >
        s.Split('1').Max(l => l.Length);
        
}