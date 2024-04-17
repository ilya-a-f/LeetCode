public class Solution
{
    public int[] FairCandySwap(int[] aliceSizes, int[] bobSizes)
    {
        var bobAmount = bobSizes.Sum();
        var aliceAmount = aliceSizes.Sum();
        var fairAmount = (aliceAmount + bobAmount) / 2;
        var bobSizesSet = new HashSet<int>(bobSizes);

        var result =
            from aliceSize in aliceSizes
            let bobSize = fairAmount - (aliceAmount - aliceSize)
            where bobSizesSet.Contains(bobSize)
            select new[] { aliceSize, bobSize };

        return result.First();
    }
}