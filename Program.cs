using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_23_Rotate_a_queue
{
    internal class Program
    {

        public static void Rotate(Queue<int> queue , int K = 3)
        {
            for (int i = 0; i < K; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }

        static void Main(string[] args)
        {
            Queue<int> queue = new Queue<int>(new[] { 1, 2, 3, 4, 5 });

            Rotate(queue);

            Console.WriteLine(string.Join("," , queue));
        }
    }
}
