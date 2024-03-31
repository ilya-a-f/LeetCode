public class Solution
{
    public int CountKeyChanges(string s) =>
        s.Zip(s.Skip(1)).Sum(p => 1 << p.First == 1 << p.Second ? 0 : 1);
}