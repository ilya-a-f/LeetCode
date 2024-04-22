public class Solution
{
    HashSet<int> set = new();

    public char RepeatedCharacter(string s) => s.First(c => !set.Add(c));
}