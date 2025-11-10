using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SubinaConsole;

public static class EdabitTasks
{
    /// <summary>
    /// Increments the specified integer value by one and returns the result.
    /// </summary>
    public static int Addition(int num)
    {
        return ++num;
    }

    /// <summary>
    ///A function that takes an integer i and returns a string with the integer backwards followed by the original integer
    ///</summary>
    public static string ReverseAndNot(int i)
    {
        string str1 = Convert.ToString(i);
        int r = 0;
        while (i != 0)
        {
            int digit = i % 10;
            r = r * 10 + digit;
            i = i / 10;
        }
        string str = Convert.ToString(r);
        return str + str1;
    }

    /// <summary>
    ///A function that takes an array of numbers and return both the minimum and maximum numbers, in that order
    ///</summary>
    public static (double Min, double Max) FindMinMax(double[] values)
    {
        double min = values[0];
        double max = values[0];
        foreach (double x in values)
        {
            if (min > x)
            {
                min = x;
            }
            if (max < x)
            {
                max = x;
            }
        }
        return (min, max);
    }

    /// <summary>
    ///A function that takes two numbers as arguments (num, length) and returns an array of multiples of num until the array length reaches length.
    ///</summary>
    public static int[] ArrayOfMultiples(int num, int length)
    {
        int[] multiple = new int[length];
        for (int i = 0; i < length; i++)
        {
            multiple[i] = (i + 1) * num;
        }
        return multiple;
    }

    /// <summary>
    /// A function that takes the age in years and returns the age in days.
    /// </summary>
    public static int CalcAge(int age)
    {
        return age * 365;
    }

    /// <summary>
    ///A function that takes a number (from 1 to 12) and returns its corresponding month name as a string.
    /// </summary>
    public static string MonthName(int num)
    {
        string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
        return months[num - 1];
    }

    /// <summary>
    ///Create a function that reverses a boolean value.
    /// </summary>
    public static bool Reverse(bool boolean)
    {
        return !boolean;
    }

    /// <summary>
    /// Return the Remainder from Two Numbers
    /// </summary>
    public static int Remainder(int x, int y)
    {
        return x % y;
    }

    /// <summary>
    /// Return area of traingle given base and height
    /// </summary>
    public static int triArea(int b, int h)
    {
        return (b * h) / 2;
    }

    /// <summary>
    ///A function that takes an array of integers and strings, converts integers to strings, and returns the array as a string array.
    /// </summary>
    public static string[] ParseArray(object[] arr)
    {
        string[] str = new string[arr.Length];
        for (int i = 0; i < arr.Length; i++)
        {
            str[i] = arr[i]?.ToString() ?? string.Empty;
        }
        return str;
    }

    /// <summary>
    ///Given a string, create a function to reverse the case. All lower-cased letters should be upper-cased, and vice versa.
    /// </summary>
    /// <example>
    /// ReverseCase("Happy Birthday") ➞ "hAPPY bIRTHDAY"
    /// </example>
    public static string ReverseCase(string str)
    {
        if (str == null)
        {
            return "Given string is null";
        }

        string str1 = string.Empty;
        foreach (char c in str)
        {
            if (char.IsUpper(c))
            {
                str1 += char.ToLower(c);
            }
            else if (char.IsLower(c))
            {
                str1 += char.ToUpper(c);
            }
            else
            {
                str1 += c;
            }
        }
        return str1;
    }

    /// <summary>
    /// Create a function that takes a single string as argument and returns an ordered array containing the indices of all capital letters in the string.
    /// </summary>
    /// <example>
    /// IndexOfCapitals("eDaBiT") ➞ [1, 3, 5]
    /// </example>
    public static int[] IndexOfCapitals(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Given string is null or empty");
        }
        int count = 0;
        foreach (char c in str)
        {
            if (char.IsUpper(c))
            {
                count++;
            }
        }
        int[] arr = new int[count];
        int index = 0;
        for (int i = 0; i < str.Length; i++)
        {
            if (char.IsUpper(str[i]))
            {
                arr[index] = i;
                index++;
            }
        }
        return arr;
    }

    /// <summary>
    /// Given a censored string and a string of the censored vowels, return the original uncensored string.
    /// </summary>
    /// <example>
    /// uncensor("Wh*r* d*d my v*w*ls g*?", "eeioeo") ➞ "Where did my vowels go?"
    /// </example> 
    public static string Uncensor(string txt, string vowels)
    {
        if (txt == null || vowels == null)
        {
            return "Given txt or vowel is null";
        }
        int index = 0;
        char[] FullString = new char[txt.Length];
        for (int i = 0; i < txt.Length; i++)
        {
            if (txt[i] == '*')
            {
                FullString[i] = vowels[index];
                index++;
            }
            else
            {
                FullString[i] = txt[i];
            }
        }
        string str = new string(FullString);
        return str;
    }

    /// <summary>
    /// Given two numbers, return true if the sum of both numbers is less than 100. Otherwise return false.
    /// </summary>
    public static bool lessThan100(int a, int b)
    {
        int sum = a + b;
        if (sum >= 100)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    /// <summary>
    /// A function that takes a string and returns the number of alphanumeric characters that occur more than once.
    /// </summary>
    ///<example>
    ///DuplicateCount("Indivisibilities") ➞ 2
    ///</example>
    public static int DuplicateCount(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Given string is null or empty");
        }
        int count = 0;
        string counted = "";
        for (int i = 0; i < str.Length; i++)
        {
            char c = str[i];
            if (!char.IsLetterOrDigit(c))
            {
                continue;
            }
            if (counted.Contains(c.ToString()))
            {
                continue;
            }
            int charcount = 0;
            for (int j = 0; j < str.Length; j++)
            {
                if (str[j] == c)
                    charcount++;
            }
            if (charcount > 1)
            {
                count++;
                counted += c;
            }
        }
        return count;
    }

    /// <summary>
    /// A function that determines whether the input sentence is a smooth sentence, returning a boolean value true if it is, false if it is not.
    /// </summary>
    /// <example> 
    /// IsSmooth("Marta appreciated deep perpendicular right trapezoids") ➞ true  
    /// IsSmooth("Someone is outside the doorway") ➞ false
    /// </example>    
    public static bool IsSmooth(string sentence)
    {
        if (String.IsNullOrWhiteSpace(sentence))
        {
            throw new ArgumentException("Given string is null or empty");
        }
        string[] words = sentence.Split(' ');
        for (int i = 0; i < words.Length - 1; i++)
        {
            string FirstWord = words[i];
            string SecondWord = words[i + 1];
            char LastCharFirstWord = FirstWord[FirstWord.Length - 1];
            char FirstCharSecondWord = SecondWord[0];
            if (char.ToLower(LastCharFirstWord) != char.ToLower(FirstCharSecondWord))
            {
                return false;
            }

        }
        return true;
    }

    /// <summary>
    /// A function that determines whether elements in an array can be re-arranged to form a consecutive list of numbers where each number appears exactly once.
    /// </summary>
    ///<example>
    ///Cons([5, 1, 4, 3, 2]) ➞ true
    ///Cons([5, 1, 4, 3, 2, 8]) ➞ false
    ///</example>
    public static bool Cons(int[] arr)
    {
        if (arr == null || arr.Length == 0)
        {
            return false;
        }
        int min = arr[0];
        int max = arr[0];
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < min)
            {
                min = arr[i];
            }
            if (arr[i] > max)
            {
                max = arr[i];
            }
        }
        if (max - min + 1 != arr.Length)
        {
            return false;
        }
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[i] == arr[j])
                    return false;
            }
        }
        return true;
    }

    /// <summary>
    /// A function which takes every letter in every word, and puts it in alphabetical order. Note how the original word lengths must stay the same.
    /// </summary>
    /// <example>
    /// TrueAlphabetic("edabit is awesome") ➞ "aabdee ei imosstw"
    /// </example>
    public static string TrueAlphabetic(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            return "Given string is null";
        }
        char[] ch = str.Replace(" ", "").ToLower().ToCharArray();
        Array.Sort(ch);
        int index = 0;
        string str1 = "";
        foreach (char c in str)
        {
            if (c == ' ')
            {
                str1 += " ";
            }
            else
            {
                str1 += ch[index];
                index++;
            }
        }
        return str1;
    }

    /// <summary>
    ///A function that takes an array of arrays with numbers. Return a new (single) array with the largest numbers of each.
    /// </summary>
    /// <example>
    /// FindLargest([[4, 2, 7, 1], [20, 70, 40, 90], [1, 2, 0]]) ➞ [7, 90, 2]
    /// FindLargest([[-34, -54, -74], [-32, -2, -65], [-54, 7, -43]]) ➞ [-34, -2, 7]
    /// </example>
    public static double[] FindLargest(double[][] values)
    {
        if ((values == null) || values.Length == 0)
        {
            throw new ArgumentException("Given array is null or empty");
        }
        double[] Largest = new double[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            double[] subarr = values[i];
            if (subarr.Length == 0)
            {
                continue;
            }
            double max = subarr[0];
            for (int j = 0; j < subarr.Length; j++)
            {
                if (max < subarr[j])
                {
                    max = subarr[j];
                }
            }
            Largest[i] = max;
        }
        return Largest;
    }

    /// <summary>
    /// Given the values a, b and c, you need to return the coordinates of the vertex. Return your answers rounded to 2 decimal places.
    /// </summary>
    public static double[] FindVertex(int a, int b, int c)
    {
        if (a == 0)
        {
            throw new ArgumentException("a cannot be 0 for a quadratic function.");
        }
        double x = -(b / (2.0 * a));
        double y = a * x * x + b * x + c;
        return new double[] { x, y };
    }

    /// <summary>
    /// Given an integer, create a function that returns the next prime. If the number is prime, return the number itself.
    /// </summary>
    /// <example>
    /// NextPrime(12) ➞ 13
    /// </example>
    public static int NextPrime(int num)
    {
        if (num <= 1)
        {
            return 2;
        }
        while (true)
        {
            bool isPrime = true;
            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
                return num;
            num++;
        }
    }

    /// <summary>
    /// Create a function that returns true if a number is a palindrome.
    /// </summary>
    /// <example>
    /// IsPalindrome(838) ➞ true
    /// IsPalindrome(4433) ➞ false
    /// </example>
    public static bool IsPalindrome(int num)
    {
        int savednum = num;
        int reverse = 0;
        while (num != 0)
        {
            int digit = num % 10;
            reverse = digit * 10 + reverse;
            num = num / 10;
        }
        return savednum == reverse;
    }

    /// <summary>
    /// a function that returns true if a string is an almost-palindrome and false otherwise.
    /// </summary>
    /// <example>
    /// AlmostPalindrome("abcdcbg") ➞ true
    /// </example>
    public static bool AlmostPalindrome(string str)
    {
        if (str == null)
        {
            return false;
        }
        string rev = "";
        int len = str.Length;
        int flag = 0;
        for (int i = len - 1; i >= 0; i--)
        {
            rev += str[i];
        }
        for (int i = 0; i < (len / 2); i++)
        {
            if (str[i] != rev[i])
            {
                flag++;
            }
        }
        if (flag == 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    ///A function that takes a mathematical expression in prefix notation as a string and evaluates the expression.
    /// </summary>
    /// <example>
    /// Prefix("+ 5 4") ➞ 9
    /// Prefix("* 12 2") ➞ 24
    /// Prefix("+ -10 10") ➞ 0
    /// </example>
    public static int Prefix(string exp)
    {
        if (String.IsNullOrWhiteSpace(exp))
        {
            throw new ArgumentException("Given string is null or empty");
        }
        char op = exp[0];
        Regex regex = new Regex(@"\d+");
        MatchCollection matches = regex.Matches(exp);
        int num1 = int.Parse(matches[0].Value);
        int num2 = int.Parse(matches[1].Value);
        return op switch
        {
            '+' => num1 + num2,
            '-' => num1 - num2,
            '*' => num1 * num2,
            '/' => num2 != 0 ? num1 / num2 : throw new DivideByZeroException(),
            _ => throw new ArgumentException("Invalid operator")
        };
    }

    /// <summary>
    /// Given a string, reverse all the words which have odd length. The even length words are not changed.
    /// </summary>
    ///<example>
    ///ReverseOdd("One two three four") ➞ "enO owt eerht four"
    ///</example>
    public static string ReverseOdd(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Given string is null or empty");
        }
        string[] words = str.Split(' ');
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length % 2 != 0)
            {
                char[] chars = words[i].ToCharArray();
                Array.Reverse(chars);
                words[i] = new string(chars);
            }
        }
        return string.Join(" ", words);
    }

    /// <summary>
    ///A function that, when fed the inputs below, produce the sample outputs shown.
    /// </summary>
    ///<example>
    ///"A4B5C2" ➞ "AAAABBBBBCC"
    ///"T4S2V2" ➞ "TTTTSSVV"
    ///</example>
    public static string MysteryFunc(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            return "Given string is null or empty";
        }
        string str1 = "";
        for (int i = 0; i < str.Length; i += 2)
        {
            char ch = str[i];
            if (char.IsLetter(ch))
            {
                int repeat = int.Parse(str[i + 1].ToString());
                for (int j = 0; j < repeat; j++)
                {
                    str1 += ch;
                }
            }
        }
        return str1;
    }

    /// <summary>
    /// A function that returns the longest common ending between two strings.
    /// </summary>
    /// <example>
    /// LongestCommonEnding("multiplication", "ration") ➞ "ation"
    /// LongestCommonEnding("potent", "tent") ➞ "tent"
    /// </example>
    public static string LongestCommonEnding(string str1, string str2)
    {
        if (str1 == null || str2 == null)
        {
            return "No match found";
        }
        int i = str1.Length - 1;
        int j = str2.Length - 1;
        string str3 = "";
        while (i >= 0 && j >= 0 && str1[i] == str2[j])
        {
            str3 = str1[i] + str3;
            i--;
            j--;
        }
        return str3;
    }

    /// <summary>
    ///A function that takes a string, transforms all but the last four characters into "#" and returns the new masked string.
    /// </summary>
    ///<example>Maskify("4556364607935616") ➞ "############5616"
    ///Maskify("64607935616") ➞ "#######5616"
    ///Maskify("1") ➞ "1"
    ///Maskify("") ➞ ""
    ///</example>  
    public static string Maskify(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Given string is null or empty");
        }
        string str1 = "";
        if (str.Length <= 4)
        {
            return str;
        }
        else
        {
            for (int i = str.Length - 1; i >= 0; i--)
            {
                if (i < str.Length - 4)
                {
                    str1 = str[i] + str1;
                }
                else
                {
                    str1 += "#";
                }
            }
        }
        return str1;
    }

    /// <summary>
    /// A function that accepts a string, checks if it's a valid email address and returns either true or false, depending on the evaluation.
    /// </summary>

    public static bool ValidateEmail(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Given string is null or empty");
        }
        else if (!(str.Contains('@') && str.Contains('.')))
        {
            return false;
        }
        else if (str.IndexOf('@') == 0)
        {
            return false;
        }
        else if (str.LastIndexOf('.') < str.IndexOf('@'))
        {
            return false;
        }
        else if (str.LastIndexOf('.') == str.Length - 1)
        {
            return false;
        }
        else if (str.IndexOf('.') - str.IndexOf('@') <= 1)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    /// <summary>
    /// A function that tests whether or not an integer is a perfect number. A perfect number is a number that can be written as the sum of its factors, (equal to sum of its proper divisors) excluding the number itself.
    /// </summary>
    /// <example>   CheckPerfect(496) ➞ true
    /// CheckPerfect(12) ➞ false
    /// </example>
    public static bool CheckPerfect(int num)
    {
        if (num <= 1)
        {
            return false;
        }
        int sum = 0;
        for (int i = 1; i <= num / 2; i++)
        {
            if (num % i == 0)
            {
                sum += i;
            }
        }
        return num == sum;
    }

    /// <summary>
    /// Take an array of integers (positive or negative or both) and return the sum of the absolute value of each element.
    /// </summary>
    /// <example>
    /// getAbsSum([2, -1, 4, 8, 10]) ➞ 25
    /// getAbsSum([-3, -4, -10, -2, -3]) ➞ 22
    /// getAbsSum([2, 4, 6, 8, 10]) ➞ 30
    /// getAbsSum([-1]) ➞ 1
    ///</example>
    public static int GetAbsSum(int[] arr)
    {
        if (arr == null || arr.Length == 0)
        {
            throw new ArgumentException("Given array is null or empty");
        }
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < 0)
            {
                arr[i] = -arr[i];
            }
            sum += arr[i];
        }
        return sum;
    }

    /// <summary>
    /// A function that takes a number n and a starting power p as arguments, and returns the product of each digit in n taken to the successive powers of p.
    /// </summary>
    /// <example> 89 --> 8¹ + 9² = 89 * 1 
    /// 695 --> 6² + 9³ + 5⁴ = 1390 = 695 * 2  
    /// 46288 --> 4³ + 6⁴ + 2⁵ + 8⁶ + 8⁷ = 2360688 = 46288 * 51
    /// </example>
    public static int? FunnyNumbers(int n, int p)
    {
        if (n < 0 || p < 0)
        {
            throw new ArgumentException("Given n or p is negative");
        }
        int count = 0;
        int num = n;
        int sum = 0;
        while (num != 0)
        {
            num = num / 10;
            count++;
        }
        num = n;
        int divisor = (int)Math.Pow(10, count - 1);
        for (int i = 0; i < count; i++)
        {
            int digit = num / divisor;
            sum += (int)Math.Pow(digit, p + i);
            num = num % divisor;
            divisor = divisor / 10;
        }
        if (sum % n == 0)
        {
            return sum / n;
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Count the number of letters and digits in a given string.
    /// </summary>
    /// <example>
    /// count_all("Hello World") ➞ "{ LETTERS =  10, DIGITS =  0 }"  
    /// count_all("H3ll0 Wor1d") ➞ "{ LETTERS =  7, DIGITS =  3 }"
    /// count_all("149990") ➞ "{ LETTERS =  0, DIGITS = 6 }"
    /// </example>
    public static string count_all(string txt)
    {
        if (String.IsNullOrWhiteSpace(txt))
        {
            return "Given string is null or empty";
        }
        char[] ch = txt.ToCharArray();
        int CountDigit = 0;
        int CountLetter = 0;
        foreach (char c in ch)
        {
            if (Char.IsLetter(c))
            {
                CountLetter++;
            }
            if (Char.IsDigit(c))
            {
                CountDigit++;
            }
        }
        return $"NoOfLetter = {CountLetter}, NoOfDigit = {CountDigit}";
    }

    /// <summary>
    /// A function that takes an array arr and a number n and returns an array of two integers whose product is that of the number n.
    /// </summary>
    /// <example>
    /// TwoProduct(new int[] { 1, 2, 3, 4, 13, 5 }, 39) ➞  { 3, 13 } 
    /// TwoProduct(new int[] { 11, 2, 7, 3, 5, 0 }, 55) ➞ { 5, 11 }  
    /// TwoProduct(new int[] { 100, 12, 4, 1, 2 }, 15) ➞ { }
    /// </example>
    public static int[] TwoProduct(int[] arr, int n)
    {
        if (arr == null || arr.Length == 0)
        {
            throw new ArgumentException("Given array is null or empty");
        }
        int[] arr1 = new int[2];
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr.Length; j++)
            {
                if (arr[i] * arr[j] == n)
                {
                    arr1 = [arr[i], arr[j]];
                    break;
                }
            }
        }
        return arr1;
    }

    /// <summary>
    /// a function that finds a target number in a list of prime numbers. Implement a binary search algorithm in your function. The target number will be from 2 through 97. If the target is prime then return "yes" else return "no".
    /// </summary>
    /// <example>
    /// int[] primes = { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97 } 
    /// IsPrime(primes, 3) ➞ "yes" 
    /// IsPrime(primes, 4) ➞ "no"  
    /// IsPrime(primes, 67) ➞ "yes"
    /// IsPrime(primes, 36) ➞ "no"
    /// </example>
    public static string IsPrime(int[] primes, int num)
    {
        int lb = 0;
        int ub = primes.Length - 1;
        while (lb < ub)
        {
            int mid = lb + (ub - lb) / 2;
            if (primes[mid] == num)
            {
                return "yes";
            }
            else if (num > primes[mid])
            {
                lb = mid + 1;
            }
            else if (num < primes[mid])
            {
                ub = mid - 1;
            }
        }
        return "No";
    }

    /// <summary>
    /// A function that stutters a word as if someone is struggling to read it. The first two letters are repeated twice with an ellipsis ... and space after each, and then the word is pronounced with a question mark ?.
    /// </summary>
    /// <example>
    /// Stutter("incredible") ➞ "in... in... incredible?"
    /// Stutter("enthusiastic") ➞ "en... en... enthusiastic?"
    /// Stutter("outstanding") ➞ "ou... ou... outstanding?"
    /// </example>
    public static string Stutter(string word)
    {
        if (String.IsNullOrWhiteSpace(word))
        {
            return "Given string is null or empty or length is less than 2";
        }
        string str = "";
        for (int i = 0; i < 2; i++)
        {
            str += word[0].ToString() + word[1].ToString() + " ... ";
        }
        str += word + "?";
        return str;
    }

    /// <summary>
    /// Create a function that takes a string as an argument and returns an encrypted version of that string.
    /// </summary>
    /// <example>
    /// a => 0 ,e => 1 ,i => 2 ,o => 2 ,u => 3
    /// Encrypt("banana") ➞ "0n0n0baca"
    /// Encrypt("karaca") ➞ "0c0r0kaca" 
    /// Encrypt("burak") ➞ "k0r3baca"
    /// Encrypt("alpaca") ➞ "0c0pl0aca"
    /// </example>
    public static string Encrypt(string word)
    {
        if (String.IsNullOrWhiteSpace(word))
        {
            return "Given string is null or empty";
        }
        word = word.ToLower();
        char[] ch = word.ToCharArray();
        Array.Reverse(ch);
        for (int i = 0; i < ch.Length; i++)
        {
            ch[i] = ch[i] switch
            {
                'a' => '0',
                'e' => '1',
                'i' => '2',
                'o' => '3',
                'u' => '4',
                _ => ch[i]
            };
        }
        string encrypted = new string(ch);
        encrypted += "aca";
        return encrypted;
    }

    /// <summary>
    /// Given a string of even length, return the middle two characters if length is even or the middle character if length is odd.
    /// </summary>
    /// <example>
    /// GetMiddle("test") ➞ "es" 
    /// GetMiddle("testing") ➞ "t" 
    /// GetMiddle("middle") ➞ "dd"
    /// GetMiddle("A") ➞ "A"
    /// </example>
    public static string GetMiddle(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            return "Given string is null or empty";
        }
        int length = str.Length;
        string str1 = "";
        int midindex = (length - 1) / 2;
        if (length % 2 == 0)
        {
            str1 += str[midindex].ToString() + str[midindex + 1].ToString();
        }
        else
        {
            str1 += str[midindex];
        }
        return str1;
    }

    /// <summary>
    /// A function that takes a number n and returns the multiplication table of n numbers upto n.
    /// </summary>
    public static void multiplicationTable(int n)
    {
        if (n <= 0)
        {
            Console.WriteLine("Given number is less than or equal to zero");
            return;
        }
        int[,] arr1 = new int[n, n];
        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= n; j++)
            {
                arr1[i - 1, j - 1] = i * j;
            }
        }
        Console.Write("[");
        for (int i = 0; i < n; i++)
        {
            Console.Write("[");
            for (int j = 0; j < n; j++)
            {
                Console.Write(arr1[i, j]);
                if (j < n - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.Write("]");
            if (i < n - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine("]");
    }

    /// <summary>
    ///A function that takes an array of numbers and returns the smallest missing positive integer. 
    /// </summary>
    /// <example>MinMissPos({ -2, 6, 4, 5, 7, -1, 1, 3, 6, -2, 9, 10, 2, 2 }) ➞ 8
    /// MinMissPos({ 5, 9, -2, 0, 1, 3, 9, 3, 8, 9 }) ➞ 2 
    /// MinMissPos({ 0, 4, 4, -1, 9, 4, 5, 2, 10, 7, 6, 3, 10, 9 }) ➞ 1 
    /// </example>
    public static int MinMissPos(int[] arr)
    {
        if (arr == null)
        {
            throw new ArgumentException("Given array is null");
        }
        Array.Sort(arr);
        int missing = 1;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == missing)
            {
                missing++;
            }
        }
        return missing;
    }
}