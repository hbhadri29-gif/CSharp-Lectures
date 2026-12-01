using System;

class nd
{
    public int data;
  public nd  next ;

    public nd(int val)
    {
        data = val;
        next = null;
    }
}

class Clist
{
    nd head;
    public void End(int val)
    {
        nd pc = new nd(val);
        
        if (head == null) 
        {
            head = pc;
            pc.next = head;
            return;
        }

        nd curr = head;

        while (curr.next != head)
        {
            curr = curr.next;
        }

        curr.next = pc;
        pc.next = head;
    }

    public void Disp()
    {
        if(head==null)
        {
        
            Console.WriteLine("No data");
            return;
            
        }

        nd temp = head;
        do
        {
            Console.Write(temp.data + "->");
            temp = temp.next;
        }
        while (temp != head);
            {
                Console.WriteLine("Back to Head");
            }


                  
        
    }

}

class Connect
{
    public static void Run()
    {
        Clist no = new Clist();
        no.End(44);
        no.End(45);
        no.End(46);
        no.End(47);

        no.Disp();
    }
}