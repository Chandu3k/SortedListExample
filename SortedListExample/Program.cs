using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SortedListExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SortedList item = new SortedList();
            item.Add(1, 20);
            item.Add(4, 30);
            item.Add(2, "chandu");
            item.Add(3,"Indhu");
            Console.WriteLine(item.ContainsValue(20));
            SortedList newlist=(SortedList)item.Clone();

            foreach (DictionaryEntry i in item)
            {
                Console.WriteLine(i.Key + " " + i.Value);
            }
            foreach (DictionaryEntry j in newlist)
            {
                Console.WriteLine(j.Key + " " + j.Value);

            }

        }
    }
}
