using System;

public class Class1
{
	public Class1()
	{

        Console.WriteLine("Enter the Age:");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the years of Experience:");
        int exp = Convert.ToInt32(Console.ReadLine());
        if(age >= 21)
        {
            if(exp >= 2)
            {
                Console.WriteLine("Eligible for Promotion");
            }
            else
            {
                Console.WriteLine(" Not Eligible for Promotion");
            }

        }

        else
        {
            Console.WriteLine("Age Requirement Not Met.");
        }
    }
}
