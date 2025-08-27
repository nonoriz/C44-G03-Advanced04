using System.Collections;

namespace Assignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 [Given an array of integers, count the frequency of each element using a hash table.]
            //int [] numbers = { 1, 2, 2, 3, 4, 4, 4, 5 ,5,6};
            //Hashtable hashtable = new Hashtable();
            //foreach (int number in numbers)
            //{
            //    if (hashtable.ContainsKey(number))
            //    {
            //        hashtable[number] = (int)hashtable[number] + 1;
            //    }
            //    else
            //    {
            //        hashtable[number] = 1;
            //    }
            //}
            //foreach (DictionaryEntry number in hashtable)
            //{
            //    Console.WriteLine($"Number: {number.Key}, Frequency: {number.Value}");
            //}

            #endregion

            #region Q2 [You have a hashtable where its values are integers, find the key associated with the highest value.]
            //Hashtable hashtable = new Hashtable
            //{
            //    { "1st" ,10},
            //    { "2nd" , 20},
            //    { "3rd" , 30},
            //    { "4th" , 40},
            //    { "5th" , 50}
            //};

            //string keyWithHighestValue="";
            //int highestValue = int.MinValue;
            //foreach (DictionaryEntry item in hashtable)
            //{
            //    if ((int)item.Value > highestValue)
            //    {
            //        highestValue = (int)item.Value;
            //        keyWithHighestValue = (string)item.Key;
            //    }
            //}
            //Console.WriteLine($"The key with highest value {highestValue} is {keyWithHighestValue}");


            #endregion

            #region Q3 [You have a hashtable , the  user will enter targetValue find all keys that associated with a specific targetValue]
            //Hashtable hashtable = new Hashtable
            //{
            //   { "key1", "apple" }, { "key2", "banana" }, { "key3", "apple" }
            //};

            //string targetValue=Console.ReadLine();



            //List<string> keysHaveTargetValue = new List<string>();
            //foreach (DictionaryEntry item in hashtable)
            //{
            //    if (item.Value.Equals(targetValue))
            //    {
            //        keysHaveTargetValue.Add((string)item.Key);
            //    }
            //}
            //if (keysHaveTargetValue.Count > 0)
            //{
            //    Console.WriteLine($"Keys with target value {targetValue}: {string.Join(", ", keysHaveTargetValue)}");
            //}
            //else
            //{
            //    Console.WriteLine("No keys found");
            //}


            #endregion

          
            #region Q5 [Given an array of integers, check if the array contains any duplicates.]
            //int[] arr = { 1, 2, 3, 4, 4, 7, 8, 7, 9 };
            //HashSet<int> set = new HashSet<int>();
            //bool isDuplicate = false;

            //foreach (int i in arr)
            //{
            //    if (set.Contains(i))
            //    {
            //        isDuplicate = true;
            //        break;
            //    }
            //    set.Add(i);
            //}
            //Console.WriteLine(isDuplicate ? "yes,contain duplicates" : "doesn't have duplicates");

            #endregion

            #region Q6 [Implement a SortedDictionary that stores student IDs (int) and their names (string). Perform operations like adding, removing, and retrieving student names.]
            //SortedDictionary<int, string> students = new()
            //{
            //    { 111,"Nour"},
            //    { 112,"Salma"},
            //    {114,"Menna" },
            //    {113,"Omar" }

            //};
            //students.Remove(113);

            //if (!students.ContainsKey(115))
            //{
            //    students.Add(115, "Aliaa");
            //}

            //foreach (KeyValuePair<int,string> student in students) 
            //    Console.WriteLine(student.Value);

            #endregion


            #region Q7 [Create an employee directory where employee IDs (int) are keys and employee names (string) are values. Use a SortedList to manage and retrieve employees in order of their IDs.]
            //SortedList<int, string> employees = new()
            //{
            //    { 111,"Nour"},
            //    { 112,"Salma"},
            //    {114,"Menna" },
            //    {113,"Omar" }
            //};

            //foreach (KeyValuePair<int,string> employee in employees)
            //{
            //    Console.WriteLine(employee);
            //}

            #endregion

            #region Q8[Given an array of integers from 1 to N with some numbers missing, find the missing numbers.]
            //int[] arr = { 1, 3, 5, 7, 8, 10 };
            //int n = 10;
            //HashSet<int> set01 = new HashSet<int>();
            //for (int i = 1; i <= n; i++)
            //{
            //    set01.Add(i);
            //}

            //HashSet<int> set02 = new HashSet<int>();

            //foreach (int element in arr)
            //{
            //    set02.Add(element);
            //}
            //set01.ExceptWith(set02);

            //foreach (int item in set01)
            //{
            //    Console.Write(item + " ");
            //}


            #endregion


            #region Q9 [You  have a list of integers with possible duplicates, create a HashSet that contains only unique values.]

            //List<int> numbers = [ 1, 2, 5, 5, 7, 7, 9 ];
            //HashSet<int> UniqueValues = new HashSet<int>(numbers);

            //foreach (int value in UniqueValues)
            //{
            //    Console.Write($"{value} ");
            //}


            #endregion

            #region Q10 [You have a hashtable with unique values, create a new hashtable where the keys and values are swapped.]
            //Hashtable hashtable = new Hashtable
            //{
            //    { "A", 1 },
            //    { "B", 2 },
            //    { "C", 3 }
            //};
            //Hashtable swappedHashtable = new Hashtable();
            //foreach (DictionaryEntry item in hashtable)
            //{
            //    swappedHashtable[item.Value] = item.Key;
            //}
            //foreach (DictionaryEntry item in swappedHashtable)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #region Q11 [Find the union of two sets, returning the unique elements from both sets.]
            //HashSet<int> set01 = new HashSet<int> { 1, 2, 3 , 4, 5, 7};
            //HashSet<int> set02 = new HashSet<int> { 3, 4, 7, 8, 9 };

            //set01.SymmetricExceptWith(set02);

            //foreach (int item in set01)
            //{
            //    Console.Write($"{item} ");
            //}

            #endregion

            #region Q12 [You have a dictionary with string keys, the user will enter targetChar , count how many keys start with this targetChar.]
            //Dictionary<string, int> dictionary = new()
            //{
            //    {"apple",1},
            //    {"animal",2},
            //    {"airport",3}

            //};
            //char targetChar;
            //char.TryParse(Console.ReadLine(), out targetChar);
            //int count = 0;

            //foreach(string c in dictionary.Keys)
            //{
            //    if (c.StartsWith(targetChar.ToString(), StringComparison.OrdinalIgnoreCase))
            //        count++;
            //}
            //Console.WriteLine($"keys starts with this {targetChar} : {count}");


            #endregion


            #region Q13 [You have a sorted set , the user will enter an integer target, find all elements that are greater than target and add them in the list.]
            //SortedSet<int> set= [1,2,4,6,8,19];
            //int.TryParse(Console.ReadLine(), out int targetInt);

            //List<int> result= new List<int>();
            //foreach(int number in set)
            //{
            //    if(number > targetInt)
            //        result.Add(number);
            //}

            //foreach (int item in result)
            //    Console.Write($"{item} ");


            #endregion

            #region Q14 [You have a sorted list with integer values, find all the keys associated with even values.]
            //SortedList<string, int> list01 = new()
            //{
            //    {"1st",20 },
            //    {"2nd",95 },
            //    {"3rd",60 }
            //};
            //foreach(KeyValuePair<string,int> item in list01)
            //{
            //    if ((item.Value) % 2 == 0) 
            //    {
            //        Console.WriteLine(item.Key);
            //    }

            //}
            #endregion

        }
    }
}
