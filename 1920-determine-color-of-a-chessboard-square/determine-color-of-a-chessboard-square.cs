public class Solution
{
    public bool SquareIsWhite(string coordinates) =>
        int.IsEvenInteger(coordinates[0] - 'a') ==
        int.IsEvenInteger(coordinates[1] - '0');
}