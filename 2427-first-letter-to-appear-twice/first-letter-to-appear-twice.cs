public class Solution
{
    HashSet<int> set = new();

    public char RepeatedCharacter(string s) => s.SkipWhile(c => set.Add(c)).First();
}