// See https://aka.ms/new-console-template for more information

using System.Globalization;
using System.Numerics;

bool PlayAgaine = true;
while (PlayAgaine == true)
{
    Console.WriteLine("This App calculate what you can buy with the amount of");
    Console.WriteLine("How do You like to be called in this Programm? :\n ");
    var name = Console.ReadLine();
    Console.WriteLine("Hello Mr." + name);

// Das Gald calculation wird gemacht.

    Console.WriteLine("enter how much You earn in an hour ?: \n ");
    var SaleryPerH = int.Parse(Console.ReadLine());
    Console.WriteLine("Enter how many houers You have worked in the last week ? \n  ");
    var HouresWorked = int.Parse(Console.ReadLine());
    var FinalPayckeck = SaleryPerH * HouresWorked;
    Console.WriteLine("\n you have earned " + FinalPayckeck + " in total");


// Hier werden die Ganzen Items die zu verfügung stehen gespeichert.

    Item[] items =
        [new Item(300, "Playstation 4"), new Item(500, "TV"), new Item(10, "Skin"), new Item(900, "Samsung")];

// hier wird ein vor den Items durch die Eingaben des User gewält
    Console.WriteLine("Which Item do you like to buy ?\nplease select an Item by entering the number!\n");
    for (int i = 0; i < items.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {items[i]}");
    }

    Console.WriteLine("enter a number to pick an Item:");
    string Input = Console.ReadLine();

    if (!int.TryParse(Input, out int choise))
    {
        Console.WriteLine("Invalid input! Please enter a number.");
        return;
    }

    if (choise < 1 || choise > items.Length)
    {
        Console.WriteLine("Invalid choice! Number out of range.");
        return;
    }

    Console.WriteLine($"You selected: {items[choise - 1].Name}");
    Console.WriteLine($"you can buy {items[choise - 1].Name} " + FinalPayckeck / items[choise - 1].Cost + " Times !");

    bool beingBrokie = false;

    if (FinalPayckeck / items[choise - 1].Cost == 0)
    {
        beingBrokie = true;
        Console.WriteLine("You are broke as Faaaaaaaa");
    }
    else
    {
        beingBrokie = false;
    }

    if (beingBrokie != true)
    {
        Console.WriteLine("You did earn some good money !");
    }


    Console.WriteLine("Do you wish to re-use the programm ? (y/n)");
    string Choise= Console.ReadLine();


    if (Choise != "y")
    {
        Console.WriteLine("Programm ended , have a nice day !");
        PlayAgaine = false;
    }
    else
    {
        PlayAgaine = true;
    }
// To do List
// 1 ) One time Name input
// 2) start_end_Research
