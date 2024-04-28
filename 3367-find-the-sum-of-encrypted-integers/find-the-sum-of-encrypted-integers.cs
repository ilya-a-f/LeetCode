public class Solution
{
    public int SumOfEncryptedInt(int[] nums) => nums.Sum(num => encrypt(num));

    int encrypt(int x) =>
        int.Parse(string.Concat(Enumerable.Repeat(x.ToString().Max(), x.ToString().Length)));
}