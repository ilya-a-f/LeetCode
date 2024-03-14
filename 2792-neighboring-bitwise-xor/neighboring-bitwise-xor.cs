public class Solution
{
    public bool DoesValidArrayExist(int[] derived) =>
        derived.Aggregate((xor, d) => xor ^ d) == 0;
}