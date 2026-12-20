namespace TaskTracker
{
    // Our own search and sort code, written by hand with simple loops
    // (no LINQ) so we can see exactly how each algorithm works.
    public static class SearchSort
    {
        // LINEAR SEARCH: look at every task one by one, from first to last.
        // Slow for huge lists, but it works on an unsorted list and can match
        // part of a word, e.g. "log" finds "Fix login page".
        public static List<WorkItem> LinearSearch(List<WorkItem> tasks, string text)
        {
            List<WorkItem> results = new List<WorkItem>();
            // Lower case on both sides so "sabin" finds "Sabin".
            string searchText = text.Trim().ToLower();

            for (int i = 0; i < tasks.Count; i++)
            {
                string title = tasks[i].Title.ToLower();
                string assignee = tasks[i].Assignee.ToLower();

                if (title.Contains(searchText) || assignee.Contains(searchText))
                {
                    results.Add(tasks[i]);
                }
            }
            return results;
        }

        // Binary search only works on a SORTED list, so we sort by ID first.
        // Returns a new sorted copy and leaves the original list alone.
        public static List<WorkItem> SortById(List<WorkItem> tasks)
        {
            List<WorkItem> sorted = new List<WorkItem>(tasks);

            // Simple bubble sort: swap neighbours that are in the wrong order.
            for (int pass = 0; pass < sorted.Count - 1; pass++)
            {
                for (int i = 0; i < sorted.Count - 1 - pass; i++)
                {
                    // CompareOrdinal compares letter by letter, so "B001" comes before "T001".
                    if (string.CompareOrdinal(sorted[i].Id, sorted[i + 1].Id) > 0)
                    {
                        WorkItem temp = sorted[i];
                        sorted[i] = sorted[i + 1];
                        sorted[i + 1] = temp;
                    }
                }
            }
            return sorted;
        }

        // BINARY SEARCH: look at the middle task. If our ID is bigger, throw away the
        // left half; if smaller, throw away the right half. Repeat until found.
        // Much faster than linear search on big lists (it halves the list every step),
        // but the list MUST be sorted by ID and it only finds an exact ID.
        // Returns the position in the list, or -1 if the ID is not there.
        public static int BinarySearchById(List<WorkItem> sortedTasks, string id)
        {
            string target = id.Trim().ToUpper();
            int low = 0;
            int high = sortedTasks.Count - 1;

            while (low <= high)
            {
                int middle = (low + high) / 2;
                int compare = string.CompareOrdinal(sortedTasks[middle].Id, target);

                if (compare == 0)
                {
                    return middle;          // found it
                }
                else if (compare < 0)
                {
                    low = middle + 1;       // our ID is further right
                }
                else
                {
                    high = middle - 1;      // our ID is further left
                }
            }
            return -1;                      // not found
        }

        // ---------- Sorting ----------

        // Decides which of two tasks should come first when sorting by due date.
        // Returns a negative number if a comes first, positive if b comes first, 0 if equal.
        // If two tasks have the same date we use the ID as a tie-breaker, so the
        // order is always the same (this matters when we compare with List.Sort later).
        public static int CompareByDueDate(WorkItem a, WorkItem b)
        {
            int result = a.DueDate.CompareTo(b.DueDate);   // earliest date first
            if (result == 0)
            {
                result = string.CompareOrdinal(a.Id, b.Id);
            }
            return result;
        }

        // Same idea for priority: High first, then Medium, then Low.
        // Ties are broken by due date, then by ID.
        public static int CompareByPriority(WorkItem a, WorkItem b)
        {
            // b compared to a (not a to b) so the BIGGER priority (High = 3) comes first.
            int result = b.Priority.CompareTo(a.Priority);
            if (result == 0)
            {
                result = CompareByDueDate(a, b);
            }
            return result;
        }

        // BUBBLE SORT: go through the list again and again, swapping any two
        // neighbours that are in the wrong order. After each pass the "biggest"
        // item has bubbled to the end, so the next pass can stop one place earlier.
        // Easy to understand but slow on big lists (about n x n comparisons).
        public static List<WorkItem> BubbleSortByDueDate(List<WorkItem> tasks)
        {
            List<WorkItem> sorted = new List<WorkItem>(tasks);   // copy, keep the original as it is

            for (int pass = 0; pass < sorted.Count - 1; pass++)
            {
                bool swapped = false;
                for (int i = 0; i < sorted.Count - 1 - pass; i++)
                {
                    if (CompareByDueDate(sorted[i], sorted[i + 1]) > 0)
                    {
                        WorkItem temp = sorted[i];
                        sorted[i] = sorted[i + 1];
                        sorted[i + 1] = temp;
                        swapped = true;
                    }
                }
                // No swaps in a whole pass means the list is already sorted, so stop early.
                if (!swapped)
                {
                    break;
                }
            }
            return sorted;
        }

        public static List<WorkItem> BubbleSortByPriority(List<WorkItem> tasks)
        {
            List<WorkItem> sorted = new List<WorkItem>(tasks);

            for (int pass = 0; pass < sorted.Count - 1; pass++)
            {
                bool swapped = false;
                for (int i = 0; i < sorted.Count - 1 - pass; i++)
                {
                    if (CompareByPriority(sorted[i], sorted[i + 1]) > 0)
                    {
                        WorkItem temp = sorted[i];
                        sorted[i] = sorted[i + 1];
                        sorted[i + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped)
                {
                    break;
                }
            }
            return sorted;
        }

        // ---------- Built-in sort, to check our bubble sort ----------

        // List.Sort is the sort that comes with C#. It is much faster than bubble sort.
        // We give it the SAME compare method, so if our bubble sort is correct,
        // both should give exactly the same order.
        public static List<WorkItem> BuiltInSortByDueDate(List<WorkItem> tasks)
        {
            List<WorkItem> sorted = new List<WorkItem>(tasks);
            sorted.Sort(CompareByDueDate);
            return sorted;
        }

        public static List<WorkItem> BuiltInSortByPriority(List<WorkItem> tasks)
        {
            List<WorkItem> sorted = new List<WorkItem>(tasks);
            sorted.Sort(CompareByPriority);
            return sorted;
        }

        // True if both lists have the same tasks in the same order (checked by ID).
        public static bool SameOrder(List<WorkItem> first, List<WorkItem> second)
        {
            if (first.Count != second.Count)
            {
                return false;
            }

            for (int i = 0; i < first.Count; i++)
            {
                if (first[i].Id != second[i].Id)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
