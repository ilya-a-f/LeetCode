public class Solution
{
    public bool SquareIsWhite(string coordinates) =>
        int.IsOddInteger(coordinates[0] + coordinates[1]);
}