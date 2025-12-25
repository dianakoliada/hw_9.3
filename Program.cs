/*
Ви отримали рядок, який містить декілька слів, розділених комами. 
Ваша мета - видалити всі пробіли з цього рядка та вивести результат.
*/

Console.WriteLine("Enter some words split by commas.");
string userInput = Console.ReadLine();

string modifiedInput = userInput.Replace(" ", "");
Console.WriteLine(modifiedInput);