public class Solution
{
    public bool CheckIfPangram(string sentence) =>
        sentence.Distinct().Count() == 'z' - 'a' + 1;
}