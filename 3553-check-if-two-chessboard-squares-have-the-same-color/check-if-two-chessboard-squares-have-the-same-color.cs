public class Solution
{
    public bool CheckTwoChessboards(string coord1, string coord2) =>
        int.IsEvenInteger(coord1[0] + coord1[1] + coord2[0] + coord2[1]);
}