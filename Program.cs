//Write a menu driven application to perform calculation functions like addition, subtraction, multiplication, and division.
//Call them appropriately when user selects the option. Give the user the option to continue or exit the program.
Boolean ContinueProgram = true;
while (ContinueProgram)
{
    Console.WriteLine("Welcome to my Calculator!");
    Console.WriteLine("Please enter the first number:");
    int Userinput1 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Please enter the second number:");
    int Userinput2 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Please enter the operation (a-additon, s-subtraction, m-multiplication, d-division,or exit):");
    string? operation = (Console.ReadLine());
    string lowerOperation = operation.ToLower();

    if (lowerOperation != "a" && lowerOperation != "s" && lowerOperation != "m" && lowerOperation != "d" && lowerOperation !="exit")
    {
        Console.WriteLine("Invalid operation. Please enter a, s, m d, or exit.");
        continue;
    }



    switch (lowerOperation)
    {
        case "a":
            Console.WriteLine(Userinput1 + Userinput2);
            break;
        case "s":
            Console.WriteLine(Userinput1 - Userinput2);
            break;
        case "m":
            Console.WriteLine(Userinput1 * Userinput2);
            break;
        case "d":
            Console.WriteLine(Userinput1 / Userinput2);
            break;
            case "exit":
            Console.WriteLine("Exiting the program!");
            ContinueProgram = false;
            Environment.Exit(0);
            break;
          





    }
}








