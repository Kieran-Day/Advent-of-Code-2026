namespace AdventOfCode
{
    class DayOne
    {
        static void Main(String[] args)
        {
            string inputPath = "../../inputs/day1.txt";

            // List of Ids and their associated counts
            Dictionary<int, int> gizmoIds = [];

            // File reader
            using StreamReader sr = new(inputPath);
            string? line;

            // Reach each line sequentially
            while ((line = sr.ReadLine()) != null)
            {
                // Skip the current loop iteration, if the current file line isn't an integer ID.
                if (!int.TryParse(line, out int gizmoId))
                    continue;

                // If an ID has been seen before
                if (gizmoIds.TryGetValue(gizmoId, out int seenCount))
                    // Increment the count of how many times this ID has been seen.
                    gizmoIds[gizmoId] = seenCount + 1;
                else
                    // This ID hasn't been seen yet, so add an entry with count '1'.
                    gizmoIds.Add(gizmoId, 1);
            }

            // Descending order of No of occurences.
            // The problem asks to multiply the **3** most common Ids, so take the top 3.
            var kvpGroups = gizmoIds.OrderByDescending(x => x.Value).Take(3);
            
            // Print each ID, and multiply them together for the total
            int total = 1;
            foreach (KeyValuePair<int, int> kvp in kvpGroups)
            {
                Console.WriteLine($"Common ID: {kvp.Key}");
                total *= kvp.Key;
            }
            Console.WriteLine($"Answer: {total}");
        }
    }
}