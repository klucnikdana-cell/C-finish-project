namespace C__finish_project_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary dictionary = new Dictionary("English-Ukrainian");
            DictionaryManager manager = new DictionaryManager(dictionary);

            bool actions = true;

            while (actions)
            {
                Console.WriteLine("\n===== DICTIONARY =====");
                Console.WriteLine("1. Add word");
                Console.WriteLine("2. Add translation");
                Console.WriteLine("3. Remove word");
                Console.WriteLine("4. Remove translation");
                Console.WriteLine("5. Replace word");
                Console.WriteLine("6. Replace translation");
                Console.WriteLine("7. Search word");
                Console.WriteLine("8. Save dictionary");
                Console.WriteLine("9. Load dictionary");
                Console.WriteLine("0. Exit");

                Console.WriteLine("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter word: ");
                        string word = Console.ReadLine();
                        manager.AddWord(word);
                        break;

                    case "2":
                        Console.Write("Enter word: ");
                        string original = Console.ReadLine();

                        Console.Write("Enter translation: ");
                        string translation = Console.ReadLine();

                        manager.AddTranslation(original, translation);
                        break;

                    case "3":
                        Console.Write("Enter word: ");
                        string removeWord = Console.ReadLine();
                        manager.RemoveWord(removeWord);
                        break;

                    case "4":
                        Console.Write("Enter word: ");
                        string wordForTranslation = Console.ReadLine();

                        Console.Write("Enter translation: ");
                        string translationToRemove = Console.ReadLine();

                        manager.RemoveTranslation(wordForTranslation, translationToRemove);
                        break;

                    case "5":
                        Console.Write("Enter old word: ");
                        string oldWord = Console.ReadLine();

                        Console.Write("Enter new word: ");
                        string newWord = Console.ReadLine();

                        manager.ReplaceWord(oldWord, newWord);
                        break;

                    case "6":
                        Console.Write("Enter word: ");
                        string wordForReplace = Console.ReadLine();

                        Console.Write("Enter old translation: ");
                        string oldTranslation = Console.ReadLine();

                        Console.Write("Enter new translation: ");
                        string newTranslation = Console.ReadLine();

                        manager.ReplaceTranslation(wordForReplace, oldTranslation, newTranslation);
                        break;

                    case "7":
                        Console.Write("Enter word: ");
                        string searchWord = Console.ReadLine();

                        manager.SearchWord(searchWord);
                        break;

                    case "8":
                        manager.SaveToFile();
                        break;

                    case "9":
                        manager.LoadFromFile();
                        break;

                    case "0":
                        actions = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
            }

        }
    }
}
