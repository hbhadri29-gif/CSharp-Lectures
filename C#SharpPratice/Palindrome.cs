using System;
using System.Security;

class No
{

    public int data;
    public No next;

    public No(int value)
    {
        data = value;
        next = null;
    }
}


class List
    {

    No head;
    int[] arr;
    int l = 0;
   
    public void Edn(int value)
    {

        No on = new No(value);
        if(head==null)
        {
            head = on;
            l++;
            return;
            

        }

        No cur = head;
        while(cur.next!=null)
        {

            cur = cur.next;
            l++;
        }

        cur.next = on;
        l++;
    }
    
    public void  Palin()
    {
        
        if (head==null)
        {
            Console.WriteLine("Linked is Empty");
            return;
        }


        arr = new int[l];
        No temp = head;
        int g = 0;
        while(temp != null)
        {
            arr[g] = temp.data;
        }
       
    }

    public void final()
    {
        int g = 0;
        No temp = head;
        while (temp != null)
        {
            for (int i = l; i < 0; i++)
            {
                if (temp.data == arr[i]) ;
                temp = temp.next;
                g++;

            }


                }
        Console.Write(g);
    }


    }

class Palindrome
{
    public static void Run()
    {
        List il = new List();
          il.Edn(1);
        il.Edn(2);
        il.Edn(3);

        il.Palin();
        il.final();
    }
}