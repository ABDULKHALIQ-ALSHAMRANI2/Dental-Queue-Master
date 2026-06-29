using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalQueueMaster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize the patient queue using the First-In, First-Out (FIFO) structure
            Queue<string> qpatientQueue = new Queue<string>();

            int nUserChoos = 1;

            // Main application loop
            while (true)
            {
                Console.Clear();
                PrintMessage("🦷 Welcome To Dental Queue Master 🦷", '*');

                PrintMessage("- Add Patient Press       (1)\n - Call Next Patient Press (2)\n - Show Waiting Room Press (3)\n - Peek Next Press         (4)\n - Exit Press              (5)");

                // Input validation loop to ensure the user enters a valid option between 1 and 5
                while (!int.TryParse(Console.ReadLine(), out nUserChoos) || !(nUserChoos >= 1 && nUserChoos <= 5))
                {
                    PrintMessage("❌ Please enter a number\nbetween 1 and 5.\nTry again...");
                }

                // Route control flow based on user selection
                switch (nUserChoos)
                {
                    case 1:
                        AddPatient(qpatientQueue);
                        break;
                    case 2:
                        CallNextPatient(qpatientQueue);
                        break;
                    case 3:
                        ShowWaitingRoom(qpatientQueue);
                        break;
                    case 4:
                        PeekNext(qpatientQueue);
                        break;
                    case 5:
                        // Graceful exit interface
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("╔══════════════════════════════════════════════════╗");
                        Console.WriteLine("║         We wish you safety... Dev:C#Fazza++ 😏   ║");
                        Console.WriteLine("╚══════════════════════════════════════════════════╝");
                        Console.ResetColor();
                        return;
                }
            }
        }

        // Helper method to print green styled framing boundaries around text
        static void PrintMessage(string message, char pattern = '-')
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Pattern(pattern);
            Console.ResetColor();
            Console.WriteLine($" {message} ");
            Console.ForegroundColor = ConsoleColor.Green;
            Pattern(pattern);
            Console.ResetColor();
        }

        // Helper method to generate the repeated pattern lines
        static void Pattern(char pattern)
        {
            for (int i = 0; i < 38; i++)
            {
                Console.Write(pattern);
            }
            Console.WriteLine();
        }

        // Enqueues a new patient into the back of the queue
        static void AddPatient(Queue<string> qAdd)
        {
            PrintMessage("Please enter the patient's name:");
            string Name = Console.ReadLine();
            qAdd.Enqueue(Name); // Adding to the end of the line

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"The patient was registered:\n{Name} ✅");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Press any key to continue.");
            Console.ResetColor();
            Console.ReadKey();
        }

        // Dequeues the front-most patient and removes them from the waiting list
        static void CallNextPatient(Queue<string> qCallNext)
        {
            // Guard clause to prevent Dequeue operations on an empty queue
            if (qCallNext.Count == 0)
            {
                PrintMessage("❌ There are no patients currently.");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("Press any key to continue.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            string sNext = qCallNext.Dequeue(); // Removes the first person in line
            PrintMessage($"🩺 Current patient checking in:\n{sNext}");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Press any key to continue.");
            Console.ResetColor();
            Console.ReadKey();
        }

        // Converts the queue to an array and prints all active waiting patients
        static void ShowWaitingRoom(Queue<string> qShow)
        {
            // Guard clause if there are no patients in the room
            if (qShow.Count == 0)
            {
                PrintMessage("🪑 The waiting room is currently empty!");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("Press any key to continue.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            string[] sNames = qShow.ToArray(); // Snapshot of the queue for iteration
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n📋 Patients in Waiting Room:");
            Console.ResetColor();

            for (int i = 0; i < sNames.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($" [{i + 1}] - {sNames[i]}");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Press any key to continue.");
            Console.ResetColor();
            Console.ReadKey();
        }

        // Peeks at the front of the queue without removing the patient
        static void PeekNext(Queue<string> qPeek)
        {
            // Guard clause to prevent Peeking on an empty queue
            if (qPeek.Count == 0)
            {
                PrintMessage("❌ No patients in the queue to peek at.");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("Press any key to continue.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            string sPeekNext = qPeek.Peek(); // Looking at the next person without removal
            PrintMessage($"👀 Next Patient in line: {sPeekNext}");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Press any key to continue.");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}