using System;

public class Class1
{
	public Class1()
	{

        decimal balance = 5000;
        int num = 0;

        do
        {
            
            Console.WriteLine("===== ATM MENU =====");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Exit");
            Console.WriteLine("Enter your choice:");
            num = Convert.ToInt32(Console.ReadLine());
            if (num == 1)
            {
                Console.WriteLine("Current Balance :" + balance);

            }
            else if (num == 2)
            {
                Console.WriteLine("Enter deposit amount:");
                decimal deposit = Convert.ToDecimal(Console.ReadLine());
                balance += deposit;
                Console.WriteLine("Updated Balance: " + balance);

            }
            else if (num == 3)
            {
                Console.WriteLine("Enter withdrawal amount:");
                decimal withdraw = Convert.ToDecimal(Console.ReadLine());
                if (withdraw > balance)
                {
                    Console.WriteLine("Insufficient Balance");
                }
                else
                {
                    balance -= withdraw;
                    Console.WriteLine("Balance: " + balance);

                }
    

            }

            else if (num == 4)
            {
                Console.WriteLine("Thank you for using our ATM.");
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
            


        }
        while(num != 4 );

        

        

        


    }
}
