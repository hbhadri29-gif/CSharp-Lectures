/* using System;
public class Node
{
    public int Data;
    public Node Next;
    public Node(int data)
    {
        Data = data;
        Next = null;
    }
}
public class SinglyLinkedList
{
    public Node Head;
    public void AddLast(int data)
    {
        Node newNode = new Node(data);
        if (Head == null)
        {
            Head = newNode;
            return;
        }

        Node current = Head;
        while (current.Next != null)
        {
            current = current.Next;
        }
        current.Next = newNode;
    }

    public void RotateRight(int k)
    {
        if (Head == null || Head.Next == null || k <= 0)
        {
            return;
        }
        Node oldTail = Head;
        int length = 1;
        while (oldTail.Next != null)
        {
            oldTail = oldTail.Next;
            length++;
        }
        k = k % length;
        if (k == 0)
        {
            return;
        }
        oldTail.Next = Head;

        Node newtrail=head;

        for (int i = 0; i < length - k - 1; i++)
        {
            newTail = newTail.Next;
        }


        Head = newTail.Next;
        newTail.Next = null;
    }

    public void PrintList()
    {
        Node current = Head;
        while (current != null)
        {
            Console.Write(current.Data + " ");
            current = current.Next;
        }
        Console.WriteLine();
    }
}

class Progra
{
    static void Main()
    {
        SinglyLinkedList list = new SinglyLinkedList();
        int[] values = { 1, 3, 4, 7, 9 };

        foreach (int val in values)
        {
            list.AddLast(val);
        }

        Console.Write("Original List: ");
        list.PrintList();

        int k = 1;
        list.RotateRight(k);

        Console.Write($"Rotate the said singly linked list to the right by {k} places: ");
        list.PrintList();
    }
} */