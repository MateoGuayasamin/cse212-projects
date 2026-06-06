using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public static class Recursion
{
    /// <summary>
    /// #############
    /// # Problem 1 #
    /// #############
    /// Using recursion, find the sum of 1^2 + 2^2 + 3^2 + ... + n^2
    /// and return it.
    /// </summary>
    public static int SumSquaresRecursive(int n)
    {
        // Base Case: If n <= 0, return 0 as required
        if (n <= 0)
            return 0;

        // Recursive Case: Express solution in terms of a smaller problem
        return (n * n) + SumSquaresRecursive(n - 1);
    }

    /// <summary>
    /// #############
    /// # Problem 2 #
    /// #############
    /// Using recursion, insert permutations of length
    /// 'size' from a list of 'letters' into the results list.
    /// </summary>
    public static void PermutationsChoose(List<string> results, string letters, int size, string word = "")
    {
        // Base Case: If the current word has reached the desired size, add it to results
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }

        // Recursive Case: Loop through remaining available letters
        for (int i = 0; i < letters.Length; i++)
        {
            char choice = letters[i];
            
            // Create a new string excluding the chosen letter to prevent reusing it
            string remainingLetters = letters[..i] + letters[(i + 1)..];
            
            // Advance recursion with the updated word and remaining pool of options
            PermutationsChoose(results, remainingLetters, size, word + choice);
        }
    }

    /// <summary>
    /// #############
    /// # Problem 3 #
    /// #############
    /// Counts how many ways there are to climb the stairs using 1, 2, or 3 steps at a time.
    /// Uses memoization via the 'remember' dictionary to efficiently compute large inputs.
    /// </summary>
    public static decimal CountWaysToClimb(int s, Dictionary<int, decimal>? remember = null)
    {
        // Initialize the memoization table on the first call
        remember ??= new Dictionary<int, decimal>();

        // Base Cases
        if (s == 0) return 0;
        if (s == 1) return 1;
        if (s == 2) return 2;
        if (s == 3) return 4;

        // Check if the result has already been calculated and cached
        if (remember.ContainsKey(s))
        {
            return remember[s];
        }

        // Solve using recursion with memoization passed through
        decimal ways = CountWaysToClimb(s - 1, remember) + 
                       CountWaysToClimb(s - 2, remember) + 
                       CountWaysToClimb(s - 3, remember);

        // Cache the calculated value before returning
        remember[s] = ways;
        return ways;
    }

    /// <summary>
    /// #############
    /// # Problem 4 #
    /// #############
    /// Using recursion, insert all possible binary strings for a given pattern 
    /// containing wildcards (*) into the results list.
    /// </summary>
    public static void WildcardBinary(string pattern, List<string> results)
    {
        // Find the index of the first wildcard symbol
        int wildcardIndex = pattern.IndexOf('*');

        // Base Case: If no wildcards remain, the string is fully resolved
        if (wildcardIndex == -1)
        {
            results.Add(pattern);
            return;
        }

        // Recursive Case: Replace the wildcard with '0' and '1' and branch out
        string prefix = pattern[..wildcardIndex];
        string suffix = pattern[(wildcardIndex + 1)..];

        WildcardBinary(prefix + "0" + suffix, results);
        WildcardBinary(prefix + "1" + suffix, results);
    }

    /// <summary>
    /// #############
    /// # Problem 5 #
    /// #############
    /// Use recursion to insert all paths that start at (0,0) and end at the
    /// 'end' square into the results list.
    /// </summary>
    public static void SolveMaze(List<string> results, Maze maze, int x = 0, int y = 0, List<ValueTuple<int, int>>? currPath = null)
    {
        // Initialize the path tracker if this is the entry execution
        if (currPath == null)
        {
            currPath = new List<ValueTuple<int, int>>();
        }

        // Check if moving to (x, y) is a valid, unvisited path choice
        if (!maze.IsValidMove(currPath, x, y))
        {
            return;
        }

        // Add current coordinate to the tracking path
        currPath.Add((x, y));

        // Base Case: If we reached an ending square, serialize and record the path
        if (maze.IsEnd(x, y))
        {
            results.Add(currPath.AsString());
        }
        else
        {
            // Recursive Case: Try moving in all 4 cardinal directions
            SolveMaze(results, maze, x + 1, y, currPath); // Move Right
            SolveMaze(results, maze, x - 1, y, currPath); // Move Left
            SolveMaze(results, maze, x, y + 1, currPath); // Move Down
            SolveMaze(results, maze, x, y - 1, currPath); // Move Up
        }

        // Backtrack: Remove current position before unwinding the call stack
        currPath.RemoveAt(currPath.Count - 1);
    }
}