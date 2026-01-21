using ConsoleApp14.Tasks;

Console.WriteLine("Виберіть завдання (1–6):");
var choice = Console.ReadLine();

switch (choice)
{
    case "1": Task1_1.Run(); break;
    case "2": Task1_2.Run(); break;
    case "3": Task1_3.Run(); break;
    case "4": Task2_1.Run(); break;
    case "5": Task2_2.Run(); break;
    case "6": Task2_3.Run(); break;
    case "7": Task3_1.Run(); break;
    case "8": Task3_2.Run(); break;
    case "9": Task3_3.Run(); break;
    
    default:
        Console.WriteLine("Невідоме завдання");
        break;
};