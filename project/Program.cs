using System;
namespace project;
class program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter grade for Math: ");
        int math = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter grade for Physics: ");
        int physics=int.Parse(Console.ReadLine());

        Console.WriteLine("Enter grade for Programming: ");
        int programming=int.Parse(Console.ReadLine());

        Console.WriteLine("Enter grade for English: ");
        int english=int.Parse(Console.ReadLine());

        Console.WriteLine("Enter grade for chemistr: ");
        int chemistry=int.Parse(Console.ReadLine());

        int total = math + physics + programming + english + chemistry;
        float avg = total / 5;

        Console.WriteLine("The Total :" + total);
        Console.WriteLine("The Average :" + avg);
        


        if ( avg>=90)
        {
            Console.WriteLine("Your grade is A");
        }
        else if( avg>=80)
        {
            Console.WriteLine("Your grade is B");
        }
        else if( avg >= 70)
        {
            Console.WriteLine("Your grade is c");
        }
        else if ( avg >= 60)
        {
            Console.WriteLine("Your grade is D");
        }
        else if (avg <= 59)
        {
            Console.WriteLine("Your grade is F");
        }


    }
}

