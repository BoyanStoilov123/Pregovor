Console.WriteLine("Number:");
string day3Input = Console.ReadLine();


int age = int.Parse(day3Input);
if (age < 0)
    Console.WriteLine("Not born yet");
else if (age < 18)
    Console.WriteLine("Still minor!");
else
    Console.WriteLine("Now a sinor");
