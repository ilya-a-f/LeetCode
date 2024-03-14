public class Solution
{
    public bool DoesValidArrayExist(int[] derived) =>
        derived.Aggregate((xor, n) => xor ^ n) == 0;
}