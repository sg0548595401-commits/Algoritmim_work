using System;
using System.Collections.Generic;

public class Program
{
    // -------------------- Q1 --------------------
    // Maximum Sub Array Sum (Kadane's Algorithm)
    public static int MaxSubArraySum(int[] a)
    {
        if (a.Length == 0) return 0;

        int max = a[0];
        int currentMax = a[0];

        for (int i = 1; i < a.Length; i++)
        {
            currentMax = Math.Max(a[i], currentMax + a[i]);
            max = Math.Max(max, currentMax);
        }

        return max;
    }

    // -------------------- Q2 --------------------
    // SmartDataStructure: Set, Get, SetAll in O(1)
    public class SmartDataStructure
    {
        private Dictionary<int, (int val, int time)> d =new Dictionary<int, (int, int)>();
        private int globalValue = 0;
        private int globalTime = -1;
        private int timer = 0;

        public void Set(int key, int val)
        {
            d[key] = (val, timer);
            timer++;
        }

        public int Get(int key)
        {
            if (!d.ContainsKey(key))
                return -1;

            var (itemValue, itemTime) = d[key];
            if (itemTime < globalTime)
                return globalValue;

            return itemValue;
        }

        public void SetAll(int val)
        {
            globalValue = val;
            globalTime = timer;
            timer++;
        }
    }

    // -------------------- Q3 --------------------
    // Longest Increasing Subsequence (O(n log n))
    public static int Longest(int[] nums)
    {
        List<int> tail = new List<int>();

        foreach (var num in nums)
        {
            int pos = BinarySearch(tail, num);
            if (pos < tail.Count)
                tail[pos] = num;
            else
                tail.Add(num);
        }

        return tail.Count;
    }

    private static int BinarySearch(List<int> tail, int num)
    {
        int left = 0;
        int right = tail.Count;

        while (left < right)
        {
            int mid = (left + right) / 2;
            if (tail[mid] < num)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }

    // -------------------- Q4 --------------------
    // Count adjacent pairs with sum > x
    public static int Func4(int[] a, int x)
    {
        int count = 0;
        for (int i = 0; i < a.Length - 1; i++)
        {
            if (a[i] + a[i + 1] > x)
            {
                count++;
                i++; // skip next element to avoid overlap
            }
        }
        return count;
    }

    // -------------------- Q5 --------------------
    public static int Func5(int s, int t)
    {
        return 1 + Math.Min(s, t);
    }

    // -------------------- MAIN --------------------
    public static void Main()
    {
        Console.WriteLine("---- Q1: Max Subarray Sum ----");
        int[] arr1 = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };
        Console.WriteLine(MaxSubArraySum(arr1)); // Output: 6

        Console.WriteLine("\n---- Q2: SmartDataStructure ----");
        SmartDataStructure sds = new SmartDataStructure();
        sds.Set(1, 10);
        sds.Set(2, 20);
        Console.WriteLine(sds.Get(1)); // 10
        sds.SetAll(5);
        Console.WriteLine(sds.Get(1)); // 5
        Console.WriteLine(sds.Get(2)); // 5
        sds.Set(2, 15);
        Console.WriteLine(sds.Get(2)); // 15

        Console.WriteLine("\n---- Q3: Longest Increasing Subsequence ----");
        int[] arr3 = { 10, 9, 2, 5, 3, 7, 101, 18 };
        Console.WriteLine(Longest(arr3)); // Output: 4

        Console.WriteLine("\n---- Q4: Count Adjacent Pairs > x ----");
        int[] arr4 = { 1, 3, 2, 5, 1, 4 };
        int x = 4;
        Console.WriteLine(Func4(arr4, x)); // Output: 2

        Console.WriteLine("\n---- Q5: Func5 ----");
        Console.WriteLine(Func5(3, 7)); // Output: 4
    }
}