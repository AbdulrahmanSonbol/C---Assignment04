using Assignment04.Dictionary;
using Assignment04.HashTable;
using Assignment04.Sorted__Dictionary;
using System.Collections;
using System.Collections.Generic;

namespace Assignment04

{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Sission

            #region HashTable-Non-Generic Collection

            //Hashtable PhoneNote = new Hashtable(new StringEqualityComparer()) { };
            //PhoneNote.Add("Abdo", 7);
            //PhoneNote.Add("Mahmpud", 21);
            //PhoneNote.Add("Sonbol", 17);

            #region Adding

            //if (!PhoneNote.ContainsKey("Abdo"))
            //{
            //    PhoneNote.Add("Sonbol", 700);
            //}
            //PhoneNote.Add("Sonbol", null);
            //PhoneNote.Add("Abdo", 11); // Invalid
            // PhoneNote.Add(null, 21); // Invalid 

            #endregion

            #region Iteration

            //foreach (DictionaryEntry i in PhoneNote)
            //    Console.WriteLine($"Person key: {i.Key}\tnumber: {i.Value}");

            //foreach(object i in PhoneNote)
            //    Console.WriteLine( i);

            //foreach (string i in PhoneNote.Keys)
            //    Console.WriteLine( i);

            //foreach (int i in PhoneNote.Values)
            //    Console.WriteLine(i); 

            #endregion

            #region Indexr

            //Console.WriteLine(PhoneNote["Abdo"]);

            //Console.WriteLine(PhoneNote["Sonbol"]);
            //PhoneNote["Sonbol"] = 30;
            //Console.WriteLine(PhoneNote["Sonbol"]);

            #endregion

            #endregion

            #region Generic - Dictionary <Tkey, Tvalue>

            #region Example01

            //Dictionary<string, int> PhoneNote = new Dictionary<string, int>() 
            //{
            //    //{"Abdo", 7 },                                                                 
            //    //{"Mahmoud", 21},
            //    //{"Sonbol", 22 }

            //};

            #region Adding

            //if (!PhoneNote.ContainsKey("Ibeahim"))
            //{
            //    PhoneNote.Add("Ibrahim", 70);
            //}

            //KeyValuePair<string, int>[] array =
            //{
            //      new KeyValuePair<string, int>("Abdo", 7 ),
            //      new KeyValuePair<string, int>("Mahmoud", 21),
            //      new KeyValuePair<string, int>("Sonbol", 22)

            //};

            //PhoneNote = new Dictionary<string, int>(array);


            #endregion

            #region Iteration 

            //foreach (KeyValuePair<string, int> i in PhoneNote)
            //    Console.WriteLine( i);

            #endregion

            #region Indxer

            //Console.WriteLine(PhoneNote["Abdo"]);
            //PhoneNote["Abdo"] = 1;
            //Console.WriteLine(PhoneNote["Abdo"]);

            //bool result = PhoneNote.TryGetValue("Ali", out int number);
            //Console.WriteLine(number);
            //Console.WriteLine(result);

            #endregion

            #endregion

            #region Example02

            //Emplyee emp01 = new Emplyee(8545,"Abdo", 7000000000);
            //Emplyee emp02 = new Emplyee(7,"Mahmoud", 700000);
            //Emplyee emp03 = new Emplyee(21,"Sonbol", 700);

            //Dictionary<Emplyee, string>  emplyees = new Dictionary<Emplyee, string>() 
            //{
            //    [emp01] =  "1st",
            //    [emp02] = "2nd",
            //    [emp03] = "3erd"

            //};

            //Emplyee emp04 = new Emplyee(8545, "Abdo", 7000000000);
            //emplyees.Add(emp04, "4th"); // valid - refranc type 


            //foreach (KeyValuePair<Emplyee, string> i in emplyees)
            //    Console.WriteLine(i);

            #endregion

            #endregion

            #region Sorted - Dictionary <Tkey, Tvalue>

            #region Example01

            //SortedDictionary<string, int> PhoneNote = new SortedDictionary<string, int>(new StringDecComparer())
            //{
            //    {"Abdo", 7 },
            //    {"Sonbol", 22 },
            //    {"Mahmoud", 21}


            //};

            //foreach (KeyValuePair<string, int> i in PhoneNote)
            //    Console.WriteLine(i);

            #endregion

            #region Example02

            //Employee emp01 = new Employee(8545, "Abdo", 70000);
            //Employee emp02 = new Employee(7, "Mahmoud", 700);
            //Employee emp03 = new Employee(21, "Sonbol", 70);

            //SortedDictionary<Employee, string> SortedEmp = new (new EmployeeNameComparer()) 
            //{
            //    [emp01] = "1st",
            //    [emp02] = "2nd",
            //    [emp03] = "3erd"

            //};


            //foreach(KeyValuePair<Employee, string> i in SortedEmp)

            //    Console.WriteLine( $"key emp = {i.Key}\t value emp = {i.Value} ");

            #endregion

            #endregion

            #region SortedList <Tkey, Tvalue>

            //SortedList<string, int> PhoneNote = new SortedList<string, int>() 
            //{
            //        {"Abdo", 7 },
            //        {"Sonbol", 22 },
            //        {"Mahmoud", 21}

            //};

            //foreach (KeyValuePair<string, int> i in PhoneNote)
            //    Console.WriteLine( i);

            //for (int i = 0; i < PhoneNote.Count; i++)
            //    Console.WriteLine(PhoneNote.Keys[i]);

            //int value01 = PhoneNote.GetValueAtIndex(1);

            //string value02 = PhoneNote.GetKeyAtIndex(1);
            //Console.WriteLine(value02);

            #endregion

            #region Hashset <T>

            //HashSet<string> Names = new HashSet<string>();

            //Names.Add("Abdo");
            //Names.Add("Mahmoud");
            //Names.Add("Sonbol");
            //Names.Add("Sonbol");

            //foreach (string name in Names)
            //    Console.WriteLine(name);

            //HashSet<Employee> employees = new HashSet<Employee>() 
            //{
            //    new Employee (7, "Abdo", 70000),
            //    new Employee (21, "Mahmoud", 700),
            //    new Employee (22, "Sonbol", 70),
            //    new Employee (22, "Sonbol", 70)
            //};

            //foreach (Employee employee in employees)
            //    Console.WriteLine( employee);


            //HashSet<Car> cars = new HashSet<Car>();
            //cars.Add (new Car(7, "Ix", 100000));
            //cars.Add (new Car(7, "Ix", 100000));
            //cars.Add (new Car(1, "BMW", 100000));

            //foreach (Car car in cars)
            //    Console.WriteLine(car);

            #endregion

            #endregion

            #region Assignment

            #region Q1

            //int[] Nums = { 1, 2, 3, 7, 4, 5, 6, 7, 7, 21, 21, 21, 8, 9 };

            //Hashtable frequency = new Hashtable();

            //foreach (int num in Nums)
            //{
            //    if (frequency.ContainsKey(num))
            //        frequency[num] = (int)frequency[num] + 1;

            //    else
            //        frequency[num] = 1;
            //}

            //Console.WriteLine("Element\tFrequency");

            //foreach (DictionaryEntry i in frequency)
            //{
            //    Console.WriteLine($"{i.Key}\t{i.Value}");
            //}

            #endregion

            #region Q2

            //Hashtable Nums = new Hashtable();

            //Nums.Add("Abdo", 5);
            //Nums.Add("Mahmoud", 7);
            //Nums.Add("Sonbol", 3);

            //Hashtable maxnum = new Hashtable();

            //int maxValue = 0;
            //string maxKey = "";


            //foreach (DictionaryEntry i  in Nums)
            //{
            //   if ((int?)i.Value > maxValue)
            //   {
            //        maxValue = (int)i.Value;

            //        maxKey = (string)i.Key;
            //   }
            //}

            //maxnum.Add(maxKey, maxValue);

            //Console.WriteLine($"Max: {maxKey} = {maxValue}");

            #endregion

            #region Q3

            //Hashtable hashtable = new Hashtable()
            //{
            //    [1] = "apple",
            //    [2] = "banana",
            //    [3] = "apple"
            //};

            //bool hashtableChanged = false;

            //Hashtable hashtarget = new Hashtable();


            //Console.Write("Enter target value: ");
            //string? targetvalue = Console.ReadLine();

            //foreach (DictionaryEntry i in hashtable)
            //{
            //    if ((string)hashtable[i.Key] == targetvalue  )
            //    {
            //        hashtarget.Add(i.Key, i.Value);
            //        hashtableChanged = true;
            //    }  

            //}


            //if (hashtableChanged)
            //{
            //    foreach (DictionaryEntry i in hashtarget)
            //        Console.WriteLine($"value: {i.Value}\tkey: {i.Key}");
            //}

            //else
            //    Console.WriteLine("Key not found");

            #endregion

            #region Q          


            #endregion

            #region Q5

            //int[] numbers = { 1, 2, 3, 4, 7, 5, 6 };

            //HashSet<int> unique = new HashSet<int>();

            //bool hasDuplicate = false;

            //foreach (int num in numbers)
            //{
            //    if (!unique.Add(num)) 
            //    {
            //        hasDuplicate = true;
            //        break;
            //    }
            //}

            //if (hasDuplicate)
            //    Console.WriteLine("There are duplicate elements in the array");
            //else
            //    Console.WriteLine("All elements are unique");

            #endregion

            #region Q6

            //SortedDictionary<int, string> student = new ();

            //student.Add(21, "Abdo");
            //student.Add(7, "Mahmoud");
            //student.Add(22, "Ibrahim");
            //student.Add(11, "Sonbol");
            //student.Add(0, "Ali");

            //student.Remove(0);

            //foreach (KeyValuePair<int, string> i in student) 
            //    Console.WriteLine($"student name: {i.Value}");

            #endregion

            #region Q7

            //SortedDictionary<int, string> Employee = new();

            //Employee.Add(21, "Abdo");
            //Employee.Add(7, "Mahmoud");
            //Employee.Add(22, "Ibrahim");
            //Employee.Add(11, "Sonbol");

            //foreach (KeyValuePair<int, string> i in Employee)
            //    Console.WriteLine(i);

            #endregion

            #region Q



            #endregion

            #region Q9

            //List<int> numbers = new List<int>() { 1, 2, 3, 2, 4, 1, 5, 3 };

            //HashSet<int> uniqueNumbers = new (numbers);

            //Console.Write("Unique numbers:");

            //foreach (int num in uniqueNumbers)
            //{
            //    Console.Write($"{num} ");
            //}

            #endregion

            #region Q10

            //Hashtable original = new Hashtable();

            //original.Add("Abdo", 7);
            //original.Add("Mahmpud", 21);
            //original.Add("Sonbol", 17);

            //Hashtable swapped = new Hashtable();


            //foreach (DictionaryEntry entry in original)
            //{
            //    swapped[entry.Value] = entry.Key;
            //}

            //Console.WriteLine("Swapped Hashtable: ");

            //foreach (DictionaryEntry i in swapped)
            //{
            //    Console.WriteLine($"Key: {i.Key}\t Value: {i.Value}");
            //}

            #endregion

            #region Q

            #endregion

            #region Q12

            //Hashtable hashtable = new Hashtable()
            //{
            //    ["apple"] = 1,
            //    ["animal"] = 2,
            //    ["airport"] = 3,
            //};


            //Console.Write("Enter target character: ");
            //char targetChar = Console.ReadLine()[0];  

            //int count = 0;


            //foreach (DictionaryEntry i in hashtable)
            //{
            //    string? key = i.Key.ToString();

            //    if (char.ToLower(key[0]) == char.ToLower(targetChar))
            //    {
            //        count++;
            //    }

            //}

            //if (count > 0)
            //    Console.WriteLine($"Number of keys starting with '{targetChar}' = {count}");
            //else
            //    Console.WriteLine("Not found");

            #endregion

            #region Q13

            //SortedSet<int> sortedSet = new SortedSet<int>() { 1, 3, 5, 7, 9, 11 };
            //List<int> resultList = new List<int>();

            //Console.Write("Enter target number: ");
            //int target = int.Parse(Console.ReadLine());

            //foreach (int num in sortedSet)
            //{
            //    if (num > target)
            //    {
            //        resultList.Add(num);
            //    }
            //}

            //if (resultList.Count > 0)
            //{
            //    Console.Write("Numbers greater than target: ");
            //    foreach (int i in resultList)
            //    {
            //        Console.Write($"{i} ");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("No numbers greater than target");
            //}

            #endregion

            #region Q14

            //SortedList sortedList = new SortedList()
            //{
            //    ["a"] = 10,
            //    ["b"] = 7,
            //    ["c"] = 12,
            //    ["d"] = 5
            //};

            
            //foreach (DictionaryEntry i in sortedList)
            //{
            //    int value = (int)i.Value;

            //    if (value % 2 == 0)
            //    {
            //        Console.WriteLine(i.Key);
            //    }
            //}

            #endregion

            #endregion

        }
    }
}
