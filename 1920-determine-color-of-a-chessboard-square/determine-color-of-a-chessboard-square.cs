public class Solution
{
    public bool SquareIsWhite(string coordinates) =>
        (coordinates.Sum(c => c) & 1) == 1;
}