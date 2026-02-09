namespace Numbers_and_Math
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("I will now count my chickens");
            Console.WriteLine("Hens " + (10+5*2));
            Console.WriteLine("Roosters " + (25+30/6));
            Console.WriteLine("six" + 6);
            Console.WriteLine("6 + 6");
            Console.WriteLine("6" + 6);
            Console.WriteLine(6+6);
            Console.WriteLine();
            
            
            Console.WriteLine("Now I will count the eggs");
            Console.WriteLine(11.0 / 2);

            Console.WriteLine("Is it true that 3 + 2 < 5 - 7");
            Console.WriteLine(3 + 2 < 5 - 7);
            
            Console.WriteLine();
            Console.WriteLine("What is 3 + 2? " + (3 + 2));
            Console.WriteLine("What is 5 - 7? " + (5 - 7));
            Console.WriteLine("Oh, thats why its " + (3 + 2 < 5 - 7));

            //Tasks
            Console.WriteLine();
            Console.WriteLine("How much money was made working for 8 hours earning $21/hour? " + (8*21).ToString("C") +(" was made"));
            Console.WriteLine();
            Console.WriteLine("One egg will cost " + (6.0 / 12).ToString("C"));
            Console.WriteLine();    
            Console.WriteLine("The tax on $79.99 would be " + (79.99*0.13).ToString("C"));
            Console.WriteLine();
            Console.WriteLine("There are " + (5 * 12 + 6) * 2.54 + " cm in 5'6\"");
            
            
           



        }
    }
}
