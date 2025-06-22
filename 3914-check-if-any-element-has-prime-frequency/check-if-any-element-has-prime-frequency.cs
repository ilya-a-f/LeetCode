public class Solution
{
    static int[] primes = new[]
    { 
        2, 3, 5, 7, 11, 13, 17, 19, 23,
        29, 31, 37, 41, 43, 47, 53, 59,
        61, 67, 71, 73, 79, 83, 89, 97,
    };

    public bool CheckPrimeFrequency(int[] nums) => nums
        .GroupBy(num => num)
        .Any(gr => primes.Contains(gr.Count()));
}