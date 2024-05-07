public class Solution
{
    string[] morse = [".-","-...","-.-.","-..",".","..-.","--.","....","..",".---","-.-",".-..","--",
        "-.","---",".--.","--.-",".-.","...","-","..-","...-",".--","-..-","-.--","--.."];

    public int UniqueMorseRepresentations(string[] words) =>
        words.DistinctBy(word => string.Concat(word.SelectMany(c => morse[c - 'a']))).Count();
}