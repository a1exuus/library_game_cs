using System;
using System.IO;
string filePath = "GameLibrary.txt";

string format = "Игра {0}: [Название: {1}, Разработчики: {2}]";

Console.Write("Сколько игр вы хотите добавить?: ");
int gamesCount = int.Parse(Console.ReadLine());

for (int i = 0; i<gamesCount; i++)
{
    Console.Write("\nВведите название игры: ");
    string gameName = Console.ReadLine();

    Console.Write("Введите жанр игры: ");
    string gameGenre = Console.ReadLine();

    Console.Write("Введите студию разработчиков игры: ");
    string gameDevelopers = Console.ReadLine();

    string textToAdd = string.Format(format, gameGenre, gameName, gameDevelopers);
    File.AppendAllText(filePath, textToAdd + "\n");
}

Console.WriteLine("\nИгры были добавлены в вашу библиотеку!");
