using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesAndEvents
{
    internal class Program
    {
        //static void Main(string[] args)
        //{
        //    Worker worker = new Worker(WorkerNotification);
        //    worker.DoWork();

        //    // Wait for user input before closing the console window
        //    Console.WriteLine("Press any key to exit...");
        //    Console.ReadKey();
        //}

        //public static void WorkerNotification(string message)
        //{
        //    Console.WriteLine($"Notification: {message}");
        //}


        static void Main(string[] args)
        {
            //NotifyDelegate notifyDelegate = WorkerNotification1;
            //notifyDelegate += WorkerNotification2; // Adding another notification method

            Worker worker1 = new Worker(OriginalWorkerNotification, Addition);
            worker1.DoWork();
        }


        public static int Addition(int a, int b)
        {
            return a + b;
        }

        public static void OriginalWorkerNotification(string message)
        {
            WorkerNotification1(message);
            WorkerNotification2(message);
        }

        public static void WorkerNotification1(string message)
        {
            Console.WriteLine($"Notification: {message}");
        }

        public static void WorkerNotification2(string message)
        {
            Console.WriteLine($"Worker Notification 2: {message}");
        }


    }
}
