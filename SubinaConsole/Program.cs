using SubinaConsole;

//Day 1
Console.WriteLine(EdabitTasks.Addition(5));
Console.WriteLine(EdabitTasks.ReverseAndNot(123));
Console.WriteLine(string.Join(", ", EdabitTasks.FindMinMax(new double[] { 1, 55, 78, 23, 47, 65 })));
Console.WriteLine(string.Join(", ", EdabitTasks.ArrayOfMultiples(6, 15)));
Console.WriteLine(EdabitTasks.CalcAge(22));
Console.WriteLine(EdabitTasks.MonthName(3));
Console.WriteLine(EdabitTasks.Reverse(true));
Console.WriteLine(EdabitTasks.Remainder(15, 3));
Console.WriteLine(EdabitTasks.triArea(12, 17));
Console.WriteLine(string.Join(", ", EdabitTasks.ParseArray(new object[] { 42, "hello", 3.14, true, 'X' })));

// Day 2
Console.WriteLine(EdabitTasks.ReverseCase(("Happy Birthday")));
Console.WriteLine(string.Join(", ", EdabitTasks.IndexOfCapitals("HelLo WoRld!")));
Console.WriteLine(EdabitTasks.lessThan100(77, 3));
Console.WriteLine(EdabitTasks.Uncensor("*PP*RC*S*", "UEAE"));
Console.WriteLine(EdabitTasks.DuplicateCount("Indivisibilities"));
Console.WriteLine(EdabitTasks.IsSmooth("Someone is outside the doorway"));
Console.WriteLine(EdabitTasks.Cons([5, 1, 4, 3, 2, 8]));
Console.WriteLine(EdabitTasks.TrueAlphabetic("have a nice day"));
Console.WriteLine(string.Join(", ", EdabitTasks.FindLargest([[4, 2, 7, 1], [20, 70, 40, 90], [1, 2, 0]])));
Console.WriteLine(string.Join(", ", EdabitTasks.FindVertex(-1, 0, 25)));

//Day3
Console.WriteLine(EdabitTasks.NextPrime(20));
Console.WriteLine(EdabitTasks.IsPalindrome(443344));
Console.WriteLine(EdabitTasks.AlmostPalindrome("abcdcba"));
Console.WriteLine(EdabitTasks.Prefix("* 4 13"));
Console.WriteLine(EdabitTasks.ReverseOdd("One two three four"));
Console.WriteLine(EdabitTasks.MysteryFunc("T4S2V2"));
Console.WriteLine(EdabitTasks.LongestCommonEnding("multiplication", "ration"));
Console.WriteLine(EdabitTasks.Maskify("64607935616"));
Console.WriteLine(EdabitTasks.ValidateEmail("a@.l"));
Console.WriteLine(EdabitTasks.ValidateEmail("a@gmail.com"));
Console.WriteLine(EdabitTasks.CheckPerfect(28));
Console.WriteLine(EdabitTasks.CheckPerfect(97));

//Day 5
Console.WriteLine(EdabitTasks.GetAbsSum([-3, -4, -10, -2, -3]));
Console.WriteLine(EdabitTasks.FunnyNumbers(46288, 3));
Console.WriteLine(EdabitTasks.count_all("H3ll0 Wor1d"));
Console.WriteLine(string.Join(", ", EdabitTasks.TwoProduct(new int[] { 1, 2, 3, 4, 13, 5 }, 39)));
Console.WriteLine(string.Join(", ", EdabitTasks.TwoProduct(new int[] { 100, 12, 4, 1, 2 }, 15)));
int[] primes = { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97 };
Console.WriteLine(EdabitTasks.IsPrime(primes, 8));
Console.WriteLine(EdabitTasks.Stutter("enthusiastic"));
Console.WriteLine(EdabitTasks.Encrypt("banana"));
Console.WriteLine(EdabitTasks.GetMiddle("testing"));
Console.WriteLine(EdabitTasks.GetMiddle("middle"));
EdabitTasks.multiplicationTable(-3);
Console.WriteLine(EdabitTasks.MinMissPos(new int[] { 5, 9, -2, 0, 1, 3, 9, 3, 8, 9 }));

//Day 4
PersonalInfo.Getallusers();

//Day 6
Calculator.Calculate();
TemperatureTracker.InsertWeeklyTemp();