namespace leetcode.P0032_LongestValidParentheses;

using System;
using System.Collections.Generic;

public class Solution
{
    public int LongestValidParentheses(string s)
    {
        int maxLength = 0;
        Stack<int> stack = new Stack<int>();
        stack.Push(-1); // Base index for calculating valid substring lengths

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
            {
                stack.Push(i);
            }
            else
            {
                stack.Pop();
                if (stack.Count == 0)
                {
                    // Unmatched ')' becomes the new base index
                    stack.Push(i);
                }
                else
                {
                    maxLength = Math.Max(maxLength, i - stack.Peek());
                }
            }
        }

        return maxLength;
    }
}
