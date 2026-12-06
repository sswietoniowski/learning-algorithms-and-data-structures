namespace leetcode.P2097_ValidArrangementOfPairs;

using System.Collections.Generic;

public class Solution
{
    public int[][] ValidArrangement(int[][] pairs)
    {
        var adj = new Dictionary<int, Stack<int>>();
        var balance = new Dictionary<int, int>(); // outDegree - inDegree

        // 1. Build the directed graph and track degree balance
        foreach (var pair in pairs)
        {
            int u = pair[0];
            int v = pair[1];

            if (!adj.ContainsKey(u))
            {
                adj[u] = new Stack<int>();
            }
            adj[u].Push(v);

            balance[u] = balance.GetValueOrDefault(u, 0) + 1;
            balance[v] = balance.GetValueOrDefault(v, 0) - 1;
        }

        // 2. Find the starting node:
        //    - If an Eulerian path exists, start at the node with outDegree - inDegree == 1.
        //    - If it's an Eulerian circuit, any node with outgoing edges works.
        int startNode = pairs[0][0];
        foreach (var kvp in balance)
        {
            if (kvp.Value == 1)
            {
                startNode = kvp.Key;
                break;
            }
        }

        // 3. Iterative Hierholzer's algorithm
        var path = new List<int>(pairs.Length + 1);
        var stack = new Stack<int>();
        stack.Push(startNode);

        while (stack.Count > 0)
        {
            int u = stack.Peek();
            if (adj.TryGetValue(u, out var neighbors) && neighbors.Count > 0)
            {
                stack.Push(neighbors.Pop());
            }
            else
            {
                path.Add(stack.Pop());
            }
        }

        // 4. Reconstruct the pairs (path is recorded in reverse order)
        int[][] result = new int[pairs.Length][];
        int idx = 0;
        for (int i = path.Count - 1; i > 0; i--)
        {
            result[idx++] = new int[] { path[i], path[i - 1] };
        }

        return result;
    }
}
