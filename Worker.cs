using System;

namespace DelegatesAndEvents
{
    public delegate void NotifyDelegate(string message);
    public delegate int AdditionDelegate(int a, int b);

    public class Worker
    {
        private Action<string> _notifyOnCompletion;
        private AdditionDelegate _additionDelegate;

        public Worker(Action<string> notifyOnCompletion, AdditionDelegate additionDelegate) 
        {
            _notifyOnCompletion = notifyOnCompletion;
            _additionDelegate = additionDelegate;
        }

        public void DoWork()
        {
            Console.WriteLine("Worker is starting work...");
            System.Threading.Thread.Sleep(5000);

            var response = _additionDelegate(5, 10); // Example usage of the addition delegate
            Console.WriteLine("Worker has finished work.");

            _notifyOnCompletion?.Invoke($"Work completed successfully! ... result is {response}");
        }
    }
}
