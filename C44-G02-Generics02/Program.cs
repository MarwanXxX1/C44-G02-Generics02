using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

class Assignment02
{
    static void Main()
    {
        CountGreaterElements();
        CheckPalindrome();
        ReverseQueueDemo();
        Console.WriteLine(IsBalanced("[()]{ }") ? "Balanced" : "Not Balanced");
        Console.WriteLine(string.Join(", ", RemoveDuplicates(new int[] { 1, 2, 2, 3, 4, 4 })));

        ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };
        RemoveOdds(list);
        Console.WriteLine(string.Join(", ", list.ToArray()));

        MixedQueueDemo();
        SearchInStack();
        Console.WriteLine(string.Join(", ", Intersect(new int[] { 1, 2, 3, 4, 4 }, new int[] { 10, 4, 4 })));

        var result = FindSubarraySum(new int[] { 1, 2, 3, 7, 5 }, 12);
        Console.WriteLine("[" + string.Join(", ", result) + "]");

        Queue<int> q = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
        var reversed = ReverseFirstK(q, 3);
        Console.WriteLine("[" + string.Join(", ", reversed) + "]");
    }

    #region Q1 Count Elements Greater Than X
    static void CountGreaterElements()
    {
        int[] arr = { 11, 5, 3 };
        int[] queries = { 1, 5, 13 };
        foreach (int x in queries)
        {
            int count = 0;
            foreach (int num in arr)
                if (num > x) count++;
            Console.WriteLine(count);
        }
    }
    #endregion

    #region Q2 Check Palindrome
    static void CheckPalindrome()
    {
        int[] arr = { 1, 3, 2, 3, 1 };
        bool isPalindrome = true;
        for (int i = 0; i < arr.Length / 2; i++)
            if (arr[i] != arr[arr.Length - 1 - i]) isPalindrome = false;
        Console.WriteLine(isPalindrome ? "YES" : "NO");
    }
    #endregion

    #region Q3 Reverse Queue Using Stack
    static void ReverseQueueDemo()
    {
        Queue<int> q = new Queue<int>(new[] { 1, 2, 3 });
        ReverseQueue(q);
        Console.WriteLine(string.Join(", ", q));
    }

    static void ReverseQueue<T>(Queue<T> queue)
    {
        Stack<T> stack = new Stack<T>();
        while (queue.Count > 0) stack.Push(queue.Dequeue());
        while (stack.Count > 0) queue.Enqueue(stack.Pop());
    }
    #endregion

    #region Q4 Balanced Parentheses
    static bool IsBalanced(string input)
    {
        Stack<char> stack = new Stack<char>();
        foreach (char ch in input)
        {
            if ("({[".Contains(ch)) stack.Push(ch);
            else if (")}]".Contains(ch))
            {
                if (stack.Count == 0) return false;
                char top = stack.Pop();
                if ((ch == ')' && top != '(') ||
                    (ch == '}' && top != '{') ||
                    (ch == ']' && top != '['))
                    return false;
            }
        }
        return stack.Count == 0;
    }
    #endregion

    #region Q5 Remove Duplicates
    static int[] RemoveDuplicates(int[] arr)
    {
        return arr.Distinct().ToArray();
    }
    #endregion

    #region Q6 Remove Odd Numbers
    static void RemoveOdds(ArrayList list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
            if ((int)list[i] % 2 != 0)
                list.RemoveAt(i);
    }
    #endregion

    #region Q7 Mixed Queue
    static void MixedQueueDemo()
    {
        Queue<object> mixedQueue = new Queue<object>();
        mixedQueue.Enqueue(1);
        mixedQueue.Enqueue("Apple");
        mixedQueue.Enqueue(5.28);
        Console.WriteLine(string.Join(", ", mixedQueue));
    }
    #endregion

    #region Q8 Search Stack
    static void SearchInStack()
    {
        Stack<int> stack = new Stack<int>(new[] { 1, 3, 5, 7, 9, 11 });
        Console.Write("Enter target: ");
        int target = int.Parse(Console.ReadLine());
        int count = 0;
        bool found = false;
        foreach (int num in stack)
        {
            count++;
            if (num == target)
            {
                Console.WriteLine($"Target was found successfully and the count = {count}");
                found = true;
                break;
            }
        }
        if (!found)
            Console.WriteLine("Target was not found");
    }
    #endregion

    #region Q9 Array Intersection
    static int[] Intersect(int[] nums1, int[] nums2)
    {
        var dict = new Dictionary<int, int>();
        foreach (int n in nums1)
        {
            if (!dict.ContainsKey(n)) dict[n] = 0;
            dict[n]++;
        }
        List<int> result = new List<int>();
        foreach (int n in nums2)
        {
            if (dict.ContainsKey(n) && dict[n] > 0)
            {
                result.Add(n);
                dict[n]--;
            }
        }
        return result.ToArray();
    }
    #endregion

    #region Q10 Subarray Sum
    static List<int> FindSubarraySum(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            int sum = 0;
            List<int> subList = new List<int>();
            for (int j = i; j < arr.Length; j++)
            {
                sum += arr[j];
                subList.Add(arr[j]);
                if (sum == target)
                    return subList;
            }
        }
        return new List<int>();
    }
    #endregion

    #region Q11 Reverse First K in Queue
    static Queue<int> ReverseFirstK(Queue<int> queue, int k)
    {
        Stack<int> stack = new Stack<int>();
        for (int i = 0; i < k; i++)
            stack.Push(queue.Dequeue());

        Queue<int> result = new Queue<int>();
        while (stack.Count > 0)
            result.Enqueue(stack.Pop());

        while (queue.Count > 0)
            result.Enqueue(queue.Dequeue());

        return result;
    }
    #endregion
}
