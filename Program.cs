using System;
using System.Diagnostics.Contracts;
namespace HospitalEmergencyRoomSystem;

// PATIENT CLASS   
public class Patient
{
    public string PatientId { get; private set; }
    public string FullName { get; private set; }
    public int Age { get; private set; }
    public string MedicalConcern { get; private set; }
    public int PriorityLevel { get; private set; }

    public Patient(string id, string name, int age,
                   string concern, int priority)
    {
        PatientId = id;
        FullName = name;
        Age = age;
        MedicalConcern = concern;
        PriorityLevel = priority;
    }
    public void DisplayInfo()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Patient ID: " + PatientId);
        Console.WriteLine("Name: " + FullName);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Medical Concern: " + MedicalConcern);
        Console.WriteLine("Priority Level: " + PriorityLevel);
        Console.WriteLine("---------------------------------");
    }
    public override string ToString()
    {
        return PatientId + " - " + FullName + "(Priority: " + PriorityLevel + ")";
    }
}

// Custom Stack ADT
//LIFO (LAST IN FIRST OUT) DATA STRUCTURE
public class CustomStack
{
    private string[] items;
    private int top;

    public CustomStack(int capacity)
    {
        items = new string[capacity];
        top = -1;
    }
    public bool IsEmpty()
    {
        return top == -1;
    }
    public bool Push(string item)
    {
        if (top == items.Length - 1)
            return false;
        top++;
        items[top] = item;
        return true;
    }
    public string Pop()
    {
        if (IsEmpty())
            return null;
        string item = items[top];
        top--;
        return item;
    }
    public string Peek()
    {
        if (IsEmpty())
            return null;
        return items[top];
    }
    public void DisplayStack()
    {
        if (IsEmpty())
        {
            Console.WriteLine("No Action History Available.");
            return;
        }
        Console.WriteLine("\nAction History:");
        for (int i = top; i >= 0; i--)
        {
            Console.WriteLine(items[i]);
        }
    }
}

//CUSTOM PRIORITY QUEUE ADT
//FIFO (FIRST IN FIRST OUT) DATA STRUCTURE
public class CustomQueue
{
    private Patient[] items;
    private int front;
    private int rear;
    private int count;
    public CustomQueue(int capacity)
    {
        items = new Patient[capacity];
        front = 0;
        rear = -1;
        count = 0;
    }
    public bool IsEmpty()
    {
        return count == 0;
    }
    public bool Enqueue(Patient patient)
    {
        if (count == items.Length)
            return false;
        rear = (rear + 1) % items.Length;
        items[rear] = patient;
        count++;
        return true;
    }
    public Patient Dequeue()
    {
       if(IsEmpty())
            return null;
        Patient patient = items[front];
        front = (front + 1) % items.Length;
        count--;
        if(count == 0)
        {
            front = 0;
            rear = -1;
        }
        return patient;
    }
    public void DisplayQueue()
    {
        if (IsEmpty())
        {
            Console.WriteLine("Consultation Queue is empty.");
            return;
        }
        Console.WriteLine("\nConsultation Queue:");
        for (int i = 0; i < count; i++)
        {
            int index = (front + i) % items.Length;
            Console.WriteLine(items[index]);
        }
    }
}
//CUSTOM PRIORITY QUEUE ADT
//HIGHER PRIORITY PATIENTS IS PROCESSED FIRST
public class CustomPriorityQueue
{
    public Patient[] items;
    public int[] priorities;
    public int count;

    public CustomPriorityQueue(int capacity)
    {
        items = new Patient[capacity];
        priorities = new int[capacity];
        count = 0;
    }
    public bool IsEmpty()
    {
        return count == 0;
    }
    public bool Enqueue(Patient patient, int priority)
    {
        if (count == items.Length)
            return false;
        int position = count;
        while (position > 0 && priorities[position - 1] < priority)
        {
            items[position] = items[position - 1];
            priorities[position] = priorities[position - 1];
            position--;
        }
        items[position] = patient;
        priorities[position] = priority;
        count++;
        return true;
    }
    public Patient Dequeue()
    {
        if (IsEmpty())
            return null;
        Patient patient = items[0];
        for(int i = 1; i < count; i++)
        {
            items[i - 1] = items[i];
            priorities[i - 1] = priorities[i];
        }
        count--;
        items[count] = null;
        priorities[count] = 0;
        return patient;

    }
    public void DisplayQueue()
    {
        if (IsEmpty())
        {
            Console.WriteLine("No emergency patients is waiting.");
            return;
        }
        Console.WriteLine("\nEMERGENCY TRIAGE");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(items[i]);
        }
    }
}
//CUSTOM SET ADT 
public class CustomSet
{
    private string[] items;
    private int count;

    public CustomSet(int capacity)
    {
        items = new string[capacity];
        count = 0;
    }
    public bool Contains(string value)
    {
        for (int i = 0; i < count; i++)
        {
            if (items[i] == value)
                return true;
        }

        return false;

    }
    public bool Add(string value)
    {
        if (Contains(value) || count == items.Length)
            return false;

        items[count] = value;
        count++;

        return true;
    }
    public bool Remove(string value)
    {
        for (int i = 0; i < count; i++)
        {
            if(items[i] == value)
            {
                items[i] = items[count - 1];
                items[count - 1] = null;    
                count--;

                return true;
            }
        }

        return false;

    }
    public CustomSet Union(CustomSet other)
    {
        CustomSet result = new CustomSet(items.Length + other.items.Length);
        for (int i = 0; i < count; i++)
        
            result.Add(items[i]);
        for (int i = 0; i < other.count; i++)
            result.Add(other.items[i]);
        
        return result;
    }
    public CustomSet Intersection(CustomSet other)
    {
        CustomSet result = new CustomSet(items.Length);

        for (int i = 0; i < count; i++)
        {
            if (other.Contains(items[i]))
                result.Add(items[i]);
        }
        return result;
    }
    public CustomSet Difference(CustomSet other)
    {
        CustomSet result = new CustomSet(items.Length);

        for (int i = 0; i < count; i++)
        {
            if (!other.Contains(items[i]))
                result.Add(items[i]);
        }

        return result;

    }
    public void Display()
    {
        if (count == 0)
        {
            Console.WriteLine("Set is empty.");
            return;
        }
        
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("- " + items[i]);
        }
    }
}
// CUSTOM MAP / DICTIONARY ADT
// PATIENT ID -> PATIENT RECORD
public class CustomMap
{
    private string[] keys;
    private Patient[] values;

    private bool[] occupied;
    private int count;
   
    public CustomMap(int capacity)
    {
        keys = new string[capacity];
        values = new Patient[capacity];
        occupied = new bool[capacity];
        count = 0;
    }
    private int GetIndex(string key)
    {
       int hast = key.GetHashCode() & 0x7fffffff;
        return hast % keys.Length;
    }
    public bool Add(string key, Patient value)
    {
        int start = GetIndex(key); 
        
        for (int i = 0; i < keys.Length; i++)
        {
            int index = (start + i) % keys.Length;
            if (!occupied[index])
            {
                keys[index] = key;
                values[index] = value;
                occupied[index] = true;
                count++;
                return true;
            }
            if (keys[index] == key)
            {
                values[index] = value;
                return true;
            }
        }
        return false;
    }
    public Patient Get(string key)
    {
        int start = GetIndex(key);

        for (int i = 0; i < keys.Length; i++)
        {
            int index = (start + i) % keys.Length;

            if (!occupied[index])
                return null;

            if (keys[index] == key)
                return values[index];
        }
        return null;
    }
    public void DisplayAll()
    {
        if(count == 0)
        {
            Console.WriteLine("No patient records found.");
            return;
        }
            Console.WriteLine("\nAllPatient Records:");

        for (int i = 0; i < keys.Length; i++)
        {
            if (occupied[i])
                values[i].DisplayInfo();
        }
    }
}
//==============
//MAIN PROGRAM
//==============
internal class Program
{

    static CustomStack history = new CustomStack(100);
    static CustomQueue consultationQueue = new CustomQueue(100);
    static CustomPriorityQueue emergencyQueue = new CustomPriorityQueue(100);
    static CustomSet patientSet = new CustomSet(100);
    static CustomMap patientMap = new CustomMap(211);

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine(" HOSPITAL EMERGENCY ROOM SYSTEM");
            Console.WriteLine("================================");
            Console.WriteLine("1. Register Patient");
            Console.WriteLine("2. View All Patient");
            Console.WriteLine("3. Search Patient");
            Console.WriteLine("4. Add Patient to Emergency Triage");
            Console.WriteLine("5. Process Emergency Patient");
            Console.WriteLine("6. Add Patient to Consultation Queue");
            Console.WriteLine("7. Process Next Consultation");
            Console.WriteLine("8. View Action History");
            Console.WriteLine("9. Undo Last Last History Entry");
            Console.WriteLine("10. Manage Medical License IDs");
            Console.WriteLine("11. View Waiting Queue");
            Console.WriteLine("12. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RegisterPatient();
                    break;

                case "2":
                    patientMap.DisplayAll();
                    break;

                case "3":
                    SearchPatient();
                    break;

                case "4":
                    AddToEmergencyPatient();
                    break;
                case "5":
                    ProcessEmergencyPatient();
                    break;

                case "6":
                    AddCunsultationPatient();
                    break;

                case "7":
                    ProcessConsultation();
                    break;

                case "8":
                    history.DisplayStack();
                    break;

                case "9":
                    UndoHistory();
                    break;

                case "10":
                    ManageMedicalLicenseIds();
                    break;

                case "11":
                    emergencyQueue.DisplayQueue();
                    consultationQueue.DisplayQueue();
                    break;

                case "12":
                    running = false;
                    Console.WriteLine("System Closed.");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
    // REGISTER PATIENT
    static void RegisterPatient()
    {
        Console.Write("\nEnter Patient ID: ");
        string id = Console.ReadLine()?.Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(id))
        {
            Console.WriteLine("Patient ID is required.");
            return;
        }
        if (patientMap.Get(id) != null)
        {
            Console.WriteLine("Patient ID already exists.");
            return;
        }
        Console.Write("Enter Full Name: ");
        string name = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name is required.");
            return;
        }
        Console.Write("Enter Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age) || age < 0 || age > 120)
        {
            Console.WriteLine("Invalid age.");
            return;
        }
        Console.Write("Medical Concern: ");
        string concern = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(concern))
        {
            Console.WriteLine("Medical concern is required.");
            return;
        }
        Console.WriteLine("Priority Levels:");
        Console.WriteLine("1. - Non-Critical");
        Console.WriteLine("2. - Urgent");
        Console.WriteLine("3. - Critical");
        Console.Write("Enter Priority Level: ");

        if (!int.TryParse(Console.ReadLine(), out int priority) || priority < 1 || priority > 3)
        {
            Console.WriteLine("Invalid priority .");
            return;
        }

        Patient patient = new Patient(id, name, age, concern, priority);

        if (patientMap.Add(id, patient))
        {
            history.Push("Registered Patient: " + id);
            Console.WriteLine("Patient successfully registered.");
        }
        else
        {
            Console.WriteLine("Patient storage is full.");
        }

    }
    // SEARCH PATIENT
    static void SearchPatient()
    {
        Console.Write("Enter Patient ID: ");
        string id = Console.ReadLine()?.Trim().ToUpper();

        Patient patient = patientMap.Get(id);

        if (patient != null)
        {
            patient.DisplayInfo();
        }
        else
        {
            Console.WriteLine("Patient not found.");
        }
    }

        // ADD TO EMERGENCY PRIORITY QUEUE
        static void AddToEmergencyPatient()
        {
            Console.Write("Enter Patient ID: ");
            string id = Console.ReadLine()?.Trim().ToUpper();
            Patient patient = patientMap.Get(id);

            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return;

            }
            if (emergencyQueue.Enqueue(patient, patient.PriorityLevel))
            {
                history.Push("Added to Emergency Triage: " + id);
                Console.WriteLine("Patient added to emergency triage.");
            }
            else
            {
                Console.WriteLine("Emergency triage is full.");
            }
        }
        //PROCESS EMERGENCY PATIENT
        static void ProcessEmergencyPatient()
        {
            Patient patient = emergencyQueue.Dequeue();

            if (patient == null)
            {
                Console.WriteLine("No emergency patients to process.");
                return;
            }
            Console.WriteLine("Now attending: " + patient.FullName);
            history.Push("Processed Emergency Patient: " + patient.PatientId);
        }
        // ADD TO NORMAL CONSULTATION QUEUE
        static void AddCunsultationPatient()
        {
            Console.Write("Enter Patient ID: ");
            string id = Console.ReadLine()?.Trim().ToUpper();

            Patient patient = patientMap.Get(id);

            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return;
            }
            if (consultationQueue.Enqueue(patient))
            {
                history.Push("Added to Consultation Queue: " + id);
                Console.WriteLine("Patient added to consultation queue.");
            }
            else
            {
                Console.WriteLine("Consultation queue is full.");
            }
        }
        //PROCESS NORMAL CONSULTATION 
        static void ProcessConsultation()
        {
            Patient patient = consultationQueue.Dequeue();

            if (patient == null)
            {
                Console.WriteLine("No patients in consultation queue.");
                return;
            }
            Console.WriteLine("Next Patient: " + patient.FullName);
            history.Push("Processed Consultation: " + patient.PatientId);
        }
        //UNDO LAST HISTORY ENTRY
        static void UndoHistory()
        {
            string action = history.Pop();

            if (action == null)
                Console.WriteLine("No history to undo.");
            else
                Console.WriteLine("Undone: " + action);

            Console.WriteLine("Note: This removes the history entry only. It does not reverse the actual operation.");

        }
        //MANAGE MEDICAL LICENSE SET    
        static void ManageMedicalLicenseIds()
        {
            Console.WriteLine("\nMedical License Registry");
            Console.WriteLine("1. Add License ID");
            Console.WriteLine("2. View License IDs ");
            Console.WriteLine("3. Demonstrate Set Operations");
            Console.WriteLine("choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter License ID: ");
                string Id = Console.ReadLine()?.Trim().ToUpper();

                if(string.IsNullOrWhiteSpace(Id))
                    Console.WriteLine("License ID is required.");
                else if(patientSet.Add(Id))
                 
                    Console.WriteLine("License ID added.");
                else
                    Console.WriteLine("Duplicate License ID or set is full.");
            }
            else if (choice == "2")
            {
                patientSet.Display();
            }
            else if (choice == "3")
            {
                DemonstrateSetOperations();
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

        }
        // union, intersection, difference
        static void DemonstrateSetOperations()
        {
            CustomSet first = new CustomSet(100);
            CustomSet second = new CustomSet(100);

            first.Add("LIC001");
            first.Add("LIC002");  
            first.Add("LIC003");

            second.Add("LIC002");
            second.Add("LIC003");
            second.Add("LIC004");

            Console.WriteLine("\nFirst Set:");
            first.Display();

            Console.WriteLine("\nSecond Set: ");
            second.Display();

            Console.WriteLine("\nUnion:");
            first.Union(second).Display();

            Console.WriteLine("\nIntersection:");
            first.Intersection(second).Display();

            Console.WriteLine("\nDifference (First - Second):");
            first.Difference(second).Display();
        }
    }




