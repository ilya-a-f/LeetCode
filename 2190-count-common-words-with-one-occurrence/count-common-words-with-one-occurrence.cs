public class Solution
{
    public int CountWords(string[] words1, string[] words2) =>
    (
        from word1 in ExactlyOnce(words1)
        join word2 in ExactlyOnce(words2)
            on word1 equals word2 into gr
        where gr.Count() == 1
        select word1
    ).Count();

    public IEnumerable<string> ExactlyOnce(string[] words) =>
    (
        from word in words
        group word by word into gr
        where gr.Count() == 1
        select gr.Key
    );
}