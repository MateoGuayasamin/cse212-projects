using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;

public static class SetsAndMaps
{
    /// <summary>
    /// The words parameter contains a list of two character 
    /// words (lower case, no duplicates). Using sets, find an O(n) 
    /// solution for returning all symmetric pairs of words.  
    /// </summary>
    /// <param name="words">An array of 2-character words (lowercase, no duplicates)</param>
    public static string[] FindPairs(string[] words)
    {
        var seenWords = new HashSet<string>();
        var pairs = new List<string>();

        foreach (var word in words)
        {
            // Reverse the 2-character word dynamically
            string reversed = $"{word[1]}{word[0]}";

            // If the reversed version was already processed, we have a symmetric pair
            if (seenWords.Contains(reversed))
            {
                pairs.Add($"{reversed} & {word}");
            }
            else
            {
                seenWords.Add(word);
            }
        }

        return pairs.ToArray();
    }

    /// <summary>
    /// Read a census file and summarize the degrees (education)
    /// earned by those contained in the file.
    /// </summary>
    /// <param name="filename">The name of the file to read</param>
    public static Dictionary<string, int> SummarizeDegrees(string filename)
    {
        var degrees = new Dictionary<string, int>();
        foreach (var line in File.ReadLines(filename))
        {
            var fields = line.Split(",");
            if (fields.Length > 3)
            {
                // Extract the 4th column and clean up surrounding spaces
                string degree = fields[3].Trim();
                
                if (degrees.ContainsKey(degree))
                {
                    degrees[degree]++;
                }
                else
                {
                    degrees[degree] = 1;
                }
            }
        }

        return degrees;
    }

    /// <summary>
    /// Determine if 'word1' and 'word2' are anagrams using a dictionary.
    /// </summary>
    public static bool IsAnagram(string word1, string word2)
    {
        // Normalize: Strip spaces and ignore case variations
        string cleanWord1 = word1.Replace(" ", "").ToLower();
        string cleanWord2 = word2.Replace(" ", "").ToLower();

        if (cleanWord1.Length != cleanWord2.Length)
        {
            return false;
        }

        var letterCounts = new Dictionary<char, int>();

        // Build character frequency profile for word1
        foreach (char c in cleanWord1)
        {
            if (letterCounts.ContainsKey(c))
            {
                letterCounts[c]++;
            }
            else
            {
                letterCounts[c] = 1;
            }
        }

        // Match profile against characters in word2
        foreach (char c in cleanWord2)
        {
            if (!letterCounts.ContainsKey(c))
            {
                return false;
            }

            letterCounts[c]--;

            // Optimization catch: More occurrences in word2 than word1
            if (letterCounts[c] < 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Fetches the live daily earthquake data feed from USGS and balances
    /// the nested JSON properties into an actionable string tracking array.
    /// </summary>
    public static string[] EarthquakeDailySummary()
    {
        const string uri = "https://earthquake.usgs.gov/earthquakes/feed/v1.0/summary/all_day.geojson";
        using var client = new HttpClient();
        using var getRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);
        using var jsonStream = client.Send(getRequestMessage).Content.ReadAsStream();
        using var reader = new StreamReader(jsonStream);
        var json = reader.ReadToEnd();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        var featureCollection = JsonSerializer.Deserialize<FeatureCollection>(json, options);
        var summaries = new List<string>();

        if (featureCollection?.Features != null)
        {
            foreach (var feature in featureCollection.Features)
            {
                if (feature?.Properties != null)
                {
                    string place = feature.Properties.Place;
                    double? mag = feature.Properties.Mag;
                    
                    summaries.Add($"{place} - Mag {mag}");
                }
            }
        }

        return summaries.ToArray();
    }
}