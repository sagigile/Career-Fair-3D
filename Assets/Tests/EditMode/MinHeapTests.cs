using System;
using NUnit.Framework;

public class MinHeapTests
{
    [Test]
    public void Pops_items_in_order_of_priority()
    {
        var heap = new MinHeap<string>();
        heap.Push("c", 3f);
        heap.Push("a", 1f);
        heap.Push("d", 4f);
        heap.Push("b", 2f);

        Assert.AreEqual("a", heap.Pop());
        Assert.AreEqual("b", heap.Pop());
        Assert.AreEqual("c", heap.Pop());
        Assert.AreEqual("d", heap.Pop());
    }

    [Test]
    public void Sorts_many_random_numbers()
    {
        var random = new Random(7);
        var heap = new MinHeap<int>();
        for (int i = 0; i < 500; i++)
        {
            int value = random.Next(1000);
            heap.Push(value, value);
        }

        int previous = int.MinValue;
        while (heap.Count > 0)
        {
            int next = heap.Pop();
            Assert.GreaterOrEqual(next, previous);
            previous = next;
        }
    }

    [Test]
    public void Counts_its_items()
    {
        var heap = new MinHeap<int>();
        Assert.AreEqual(0, heap.Count);

        heap.Push(5, 5f);
        heap.Push(6, 6f);
        Assert.AreEqual(2, heap.Count);

        heap.Pop();
        Assert.AreEqual(1, heap.Count);
    }

    [Test]
    public void Popping_an_empty_heap_throws()
    {
        Assert.Throws<InvalidOperationException>(() => new MinHeap<int>().Pop());
    }
}
