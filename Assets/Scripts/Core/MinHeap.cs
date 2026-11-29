using System;
using System.Collections.Generic;

// A priority queue: Pop always returns the item with the smallest priority.
// A* uses it to pick the most promising square. Push and Pop take O(log n).
public class MinHeap<T>
{
    private readonly List<(float priority, T item)> items = new List<(float priority, T item)>();

    public int Count => items.Count;

    public void Push(T item, float priority)
    {
        items.Add((priority, item));
        SiftUp(items.Count - 1);
    }

    public T Pop()
    {
        if (items.Count == 0)
        {
            throw new InvalidOperationException("The heap is empty.");
        }

        T top = items[0].item;
        int last = items.Count - 1;
        items[0] = items[last];
        items.RemoveAt(last);
        if (items.Count > 0)
        {
            SiftDown(0);
        }

        return top;
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (items[parent].priority <= items[index].priority)
            {
                return;
            }

            Swap(parent, index);
            index = parent;
        }
    }

    private void SiftDown(int index)
    {
        while (true)
        {
            int left = index * 2 + 1;
            int right = left + 1;
            int smallest = index;
            if (left < items.Count && items[left].priority < items[smallest].priority)
            {
                smallest = left;
            }

            if (right < items.Count && items[right].priority < items[smallest].priority)
            {
                smallest = right;
            }

            if (smallest == index)
            {
                return;
            }

            Swap(smallest, index);
            index = smallest;
        }
    }

    private void Swap(int a, int b)
    {
        (items[a], items[b]) = (items[b], items[a]);
    }
}
