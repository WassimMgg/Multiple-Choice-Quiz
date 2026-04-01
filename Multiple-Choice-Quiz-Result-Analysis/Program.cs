using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        string keyPath = "Files/key.txt";
        string responsesPath = "Files/responses.txt";
        string resultPath = "Files/results.txt";

        try
        {
            // Check if key file exists
            if (!File.Exists(keyPath))
            {
                Console.WriteLine("Error: key.txt not found.");
                return;
            }

            // Read answer key
            string keyLine = File.ReadAllText(keyPath).Trim();
            string[] keyParts = keyLine.Split(' ');
            int[] answerKey = new int[keyParts.Length];

            for (int i = 0; i < keyParts.Length; i++)
            {
                answerKey[i] = int.Parse(keyParts[i]);
            }

            // Check if responses file exists
            if (!File.Exists(responsesPath))
            {
                Console.WriteLine("Error: responses.txt not found.");
                return;
            }

            // Read all participants
            string[] lines = File.ReadAllLines(responsesPath);

            // Create results array with same size as participants
            string[] results = new string[lines.Length];

            for (int j = 0; j < lines.Length; j++)
            {
                string line = lines[j];

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(' ');

                // Validate line
                if (parts.Length != answerKey.Length + 2)
                {
                    Console.WriteLine("Invalid line: " + line);
                    continue;
                }

                string firstName = parts[0];
                string lastName = parts[1];

                int correct = 0;

                // Compare answers
                for (int i = 0; i < answerKey.Length; i++)
                {
                    int answer = int.Parse(parts[i + 2]);

                    if (answer < 1 || answer > 4)
                    {
                        Console.WriteLine("Invalid answer value.");
                        continue;
                    }

                    if (answer == answerKey[i])
                    {
                        correct++;
                    }
                }

                // Calculate percentage
                int percentage = correct * 100 / answerKey.Length;

                // Anonymize first name
                string anonFirst = firstName.Substring(0, 1);

                // Anonymize last name
                string firstLetter = lastName.Substring(0, 1);
                string lastThree = lastName.Substring(lastName.Length - 3);
                string hiddenPart = "";

                if (lastName.Length > 3)
                {
                    hiddenPart = new string('-', lastName.Length - 4);
                }

                string anonLast = firstLetter + hiddenPart + lastThree;

                // Store in array
                results[j] = anonFirst + " " + anonLast + " " + percentage + "%";
            }

            // Write array to file
            File.WriteAllLines(resultPath, results);

            Console.WriteLine("Results saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}