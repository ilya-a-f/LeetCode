public class Solution
{
    public int CalculateScore(int a, int b) =>
        int.PopCount(b) <= int.PopCount(a) ?
        int.PopCount(b) *  int.PopCount(a) :
        int.PopCount(b) /  int.PopCount(a) ;
}