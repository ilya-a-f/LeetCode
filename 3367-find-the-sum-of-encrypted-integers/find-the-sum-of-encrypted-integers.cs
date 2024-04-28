public class Solution
{
    public int SumOfEncryptedInt(int[] nums) => nums.Sum(num => encrypt(num));

    int encrypt(int x)
    {
        var str = x.ToString();
        var max = str.Max();
        var enc = string.Concat(str.Select(_ => max));
        return int.Parse(enc);
    }
}