namespace leetcode.P0030_SubstringWithConcatenationOfAllWords;

using System.Collections.Generic;

public class Solution
{
    public IList<int> FindSubstring(string s, string[] words)
    {
        var result = new List<int>();
        if (string.IsNullOrEmpty(s) || words == null || words.Length == 0)
        {
            return result;
        }

        int wordLen = words[0].Length;
        int wordCount = words.Length;
        int totalLen = wordLen * wordCount;

        if (s.Length < totalLen)
        {
            return result;
        }

        var wordFreq = new Dictionary<string, int>();
        foreach (string word in words)
        {
            wordFreq[word] = wordFreq.GetValueOrDefault(word, 0) + 1;
        }

        // Slide a window for each possible alignment offset
        for (int i = 0; i < wordLen; i++)
        {
            int left = i;
            int right = i;
            int matchedWords = 0;
            var windowFreq = new Dictionary<string, int>();

            while (right + wordLen <= s.Length)
            {
                string word = s.Substring(right, wordLen);
                right += wordLen;

                if (wordFreq.TryGetValue(word, out int targetCount))
                {
                    windowFreq[word] = windowFreq.GetValueOrDefault(word, 0) + 1;
                    matchedWords++;

                    // Shrink from the left if this word appears too many times
                    while (windowFreq[word] > targetCount)
                    {
                        string leftWord = s.Substring(left, wordLen);
                        windowFreq[leftWord]--;
                        matchedWords--;
                        left += wordLen;
                    }

                    if (matchedWords == wordCount)
                    {
                        result.Add(left);
                    }
                }
                else
                {
                    // Reset window when encountering an invalid word
                    windowFreq.Clear();
                    matchedWords = 0;
                    left = right;
                }
            }
        }

        return result;
    }
}
