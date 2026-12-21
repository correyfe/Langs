using System;
using System.IO;

class Program
{
    static void Main()
    {
        string text = File.ReadAllText("Мастер и Маргарита.txt"); // Или 

        int count = 0;
        string newText = ""; // или StringBuilder (с функциями Append, AppendLine)
        string wordsK = "";
        string wordsY = "";

        int i = 0;

        while (i < text.Length)
        {
            if (!char.IsLetter(text[i]))
            {
                newText += text[i];
                i++;
                continue;
            }

            string word = "";

            while (i < text.Length && char.IsLetter(text[i]))
            {
                word += text[i];
                i++;
            }

            count++;

            if (word[0] == 'К' || word[0] == 'к')
            {
                wordsK += word + "\n";
            }

            for (int j = 0; j < word.Length; j++)
            {
                if (word[j] == 'Й' || word[j] == 'й')
                {
                    wordsY += word + "\n";
                    break;
                }
            }

            if (word == "и")
                newText += "с";
            else if (word == "И")
                newText += "С";
            else
                newText += word;
        }

        Console.WriteLine("Количество слов: " + count);

        Console.WriteLine("\nСлова на букву К:");
        Console.WriteLine(wordsK);

        Console.WriteLine("Слова с буквой Й:");
        Console.WriteLine(wordsY);

        File.WriteAllText("Мастер и Маргарита_new.txt", newText);
    }
}
