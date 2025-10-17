
//Ədədlər massivindəki bütün elementləri faktorialına yüksəldin (məs: {5, 4, 6} -> {120, 24, 720 })

//    int[] arr = { 5, 4, 6 };
//    FactorialArray(arr);
//void FactorialArray(int[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        int fact = 1;
//        for (int j = 1; j <= arr[i]; j++)
//        {
//            fact *= j;
//        }
//        Console.Write(fact + " ");
//    }
//    Console.WriteLine();
//}

//Ədədlər massivində massivdə olan ən kiçik ədədi çıxardın (məs: {7, 12, 5, 8} -> {7, 12, 8})

//int[] arr = { 2, 3, 4 };
//RemoveSmallestNum(arr);

//static void RemoveSmallestNum(int[] arr)
//{
//    int min = arr[0];
//    for (int i = 1; i < arr.Length; i++)
//    {
//        if (arr[i] < min)
//            min = arr[i];
//    }

//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] != min)
//            Console.Write(arr[i] + " ");
//    }
//    Console.WriteLine();
//}

//Verilmiş ədədin sadə və ya mürəkkəb olmasını tapan alqoritm yazın

//int num = int.Parse(Console.ReadLine());
//int count = 0;
//PrintPrimeNUms(num);

//static void PrintPrimeNUms(int num)
//{

//}
//for (int i = 1; i <= num; i++)
//{
//    if (num % i == 0)
//        count++;

//}
//if (count == 2)
//    Console.WriteLine("sadedir");
//else
//    Console.WriteLine("murekkebdir");

//N və M ədədi veriləcək. o aralıqda olan polindrom ədədləri tapıb çıxışa verən proqram (tərsinə və düzünə oxunuşu eyni olan ədədlərə polindrom deyilir. məs: 121, 343, 77, 2552)

//int x = 500;
//int y = 200;
//PrintNums(x, x, y);
//static void PrintNums (int nums, int x, int y)
//{
//    for (int i = y; i <= x; i++)
//    {
//        int reserved = 0;
//        int temp = i; 
//        while (temp > 0)
//        {
//            int digit = temp % 10;
//            reserved = reserved * 10 + digit;
//            temp = temp / 10;
//        }
//        if (i == reserved)
//            Console.WriteLine(i);

//    }
//}

//Ucbucagin terefleri daxil edilsin. Duzbucagl ucbucag olub olmadigi mueyyenlesdirilsin (elave olarag hansi ucbucag novu oldugunu tapa bilersiniz)

//int num1 = 10;
//int num2 = 15;
//int num3 = 15;
//PrintTriangleType(num1, num2, num3);

//static void PrintTriangleType(int num1, int num2, int num3)
//{
//    if (num1 + num2 > num3 && num1 + num3 > num2 && num2 + num3 > num1)
//    {
//        Console.WriteLine("triangle");

//        if (num1 == num2 && num2 == num3)
//            Console.WriteLine("equilateral");
//        else if (num1 == num2 || num2 == num3 || num1 == num3)
//            Console.WriteLine("isosceles");
//    }
//    else
//    {
//        Console.WriteLine("not triangle");
//    }
//}
//int num = int.Parse(Console.ReadLine());
//int temp = 0;

//Verilmis ededin sade reqemlerinin cemi
//int num = int.Parse(Console.ReadLine());
//int result = SumOfPrimes(num);
//Console.WriteLine(result);

//static int SumOfPrimes(int num)
//{
//    int sum = 0;
//    while (num > 0)
//    {
//        int digit = num % 10;
//        if (digit == 2 || digit == 3 || digit == 5 || digit == 7)
//        {
//            sum += digit;
//        }
//        num /= 10;
//    }
//    return sum;
//}

//İstifadəçidən 3 reqemli eded alın. Onun reqemlerinin yerini dəyişərək mumkun olan en boyuk ededi yaradın və çap edin.  (mes: 296 -> 962, 114 -> 411) 

//int num = int.Parse(Console.ReadLine());
//int result = LargestFromDigits(num);
//Console.WriteLine(result);
//Console.ReadLine();


//static int LargestFromDigits(int num)
//{
//    int a = num % 10;
//    int b = (num / 10) % 10;
//    int c = (num / 100) % 10;
//    int[] arr = { a, b, c };
//    Array.Sort(arr);
//    int largest = arr[0] + arr[1] * 10 + arr[2] * 100;
//    return largest;
//}


//Bir ədəd alın. Əgər onun rəqəmləri artan siradadirsa (hər rəqəm əvvəlkindən böyükdürsə), “Artan sıradır”, əks halda “Artan sıra deyil” çap etMeselen:  
//123 → Artan sıradır
//1459 → Artan sıradır
//1429 → Artan sıra deyil
//string num = Console.ReadLine();
//GetDigitCount(num); 

//static void GetDigitCount(string num)
//{
//    bool digits = true;
//    for (int i = 0; i < num.Length - 1; i++)
//    {
//        if (num[i] > num[i + 1])
//        {
//            digits = false;
//            break;
//        }
//    }

//    if (digits)
//        Console.WriteLine("artan sıradadır");
//    else
//        Console.WriteLine("artan sırada deyil");
//}


//Bir ədəd daxil edin. Əgər bu ədəd yalnız eyni reqemlerden ibarətdirsə, "Bütün rəqəmlər eynidir", əks halda "Fərqli rəqəmlər var" yazılsın.Meselen:
////1111 → Bütün rəqəmlər eynidir
////22222 → Bütün rəqəmlər eynidir
////12345 → Fərqli rəqəmlər var
//string num = Console.ReadLine();
//GetDigitCount(num);

//static void GetDigitCount(string num)
//{

//    bool digits = true;
//    for (int i = 1; i < num.Length; i++)
//    {
//        if (num[i] != num[0])
//        {
//            digits = false;
//            break;
//        }
//    }
//    if (digits)
//        Console.WriteLine("ededde tekrarlanan reqem var");
//    else
//        Console.WriteLine("ededde tekrarlanan reqem yoxdur");
//}

//Verilmiş stringdə yalnız 1 dəfə işlənmiş ilk simvolu çıxışa ver. (məs: "kərtənkələ" -> 'r')
//string word = "kertenkele";
//Word(word);

//static void Word(string word)
//{
//    for (int i = 0; i < word.Length; i++)
//    {
//        int count = 0;

//        for (int j = 0; j < word.Length; j++)
//        {
//            if (word[i] == word[j])
//                count++;
//        }

//        if (count == 1)
//        {
//            Console.WriteLine(word[i]);
//            break;
//        }
//    }
//}

//Verilmiş stringdə ən çox təkrarlanan simvolu və neçə dəfə təkrarlandığını çıxışa verən proqram.
//string word = "helloooo";
//char letters = ' ';
//int max = 0;
//Word(word, letters, max);


//static void Word(string word, char letters, int max)
//{

//for (int i = 0; i < word.Length; i++)
//{
//    int say = 0;

//    for (int j = 0; j < word.Length; j++)
//    {
//        if (word[i] == word[j])
//            say++;
//    }

//    if (say > max)
//    {
//        max = say;
//        letters = word[i];
//    }
//}

//Console.WriteLine(letters + " - " + max + " defe");
//    }

//Verilmis bir stringin yalniz ortadaki simvolunu cixisa verin. eger cut sayda simvol varsa ortadaki iki simvolu ciisa verin. 
//mes: "Salam"-> 'l', "Market"-> 'rk')
//string word = "Market";
//int length = word.Length;
//int orta = length / 2;
//PrintMiddleCharacter(word, length, orta);

//Verilmis bir stringin yalniz ortadaki simvolunu cixisa verin. eger cut sayda simvol varsa ortadaki iki simvolu ciisa verin. 
//mes: "Salam"-> 'l', "Market"-> 'rk')
//static void PrintMiddleCharacter(string word, int length, int orta)
//{

//    if (length % 2 == 1)
//    {
//        Console.WriteLine(word[orta]);
//    }
//    else
//    {
//        Console.Write(word[orta - 1]);
//        Console.WriteLine(word[orta]);
//    }
//}
