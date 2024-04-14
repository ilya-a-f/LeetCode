public class Solution
{
    public int CountWords(string[] words1, string[] words2) =>
    (
        from word1 in words1
        group word1 by word1 into gr1
        where gr1.Count() == 1
        select gr1.Key into word1
        join word2 in words2 on word1 equals word2 into gr2
        where gr2.Count() == 1
        select word1
    ).Count();
}