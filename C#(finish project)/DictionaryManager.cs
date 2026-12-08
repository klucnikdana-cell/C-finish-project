using System;
using System.Collections.Generic;
using System.Text;

namespace C__finish_project_
{
    internal class DictionaryManager : IDictionaryManager
    {
        private Dictionary dictionary;
        public DictionaryManager(Dictionary dictionary) 
        {
            this.dictionary = dictionary;
        }
        public void AddWord(string  word)
        {
            Word newWord = new Word(word);
            dictionary.Words.Add(newWord);
        }

        public void AddTranslation(string word,string translation)
        {
            foreach(Word item in dictionary.Words)
            {
                if(item.OriginalWord == word)
                {
                    item.Translations.Add(translation);
                }
            }
        }

        public void RemoveWord(string word)
        {
            for (int i = 0; i < dictionary.Words.Count; i++)
            {
                if (dictionary.Words[i].OriginalWord == word)
                {
                    dictionary.Words.RemoveAt(i);
                    break;
                }
            }
        }

        public void RemoveTranslation(string word,string translation)
        {
            for (int i = 0; i < dictionary.Words.Count; i++)
            {
                if (dictionary.Words[i].OriginalWord == word)
                {
                    if (dictionary.Words[i].Translations.Count > 1)
                    {
                        for(int j = 0;j <  dictionary.Words[i].Translations.Count;j++)
                        {
                            if (dictionary.Words[i].Translations[j] == translation)
                            {
                                dictionary.Words[i].Translations.RemoveAt(j);
                                Console.WriteLine("Translation remowved");
                                return;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Cannot delete the last translation!");
                    }
                    return;
                }
            }
            Console.WriteLine("Word not found!");
        }

        public void ReplaceWord(string oldWord,string newWord)
        {
            for (int i = 0; i < dictionary.Words.Count; i++)
            {
                if(dictionary.Words[i].OriginalWord == oldWord)
                {
                    dictionary.Words[i].OriginalWord = newWord;
                    break;
                }
            }
        }

        public void ReplaceTranslation(string word,string oldWord, string newWord)
        {
            for(int i = 0;i < dictionary.Words.Count; i++)
            {
                if( dictionary.Words[i].OriginalWord == word)
                {
                    for(int j = 0;j < dictionary.Words[i].Translations.Count;j++)
                    {
                        if (dictionary.Words[i].Translations[j] ==  oldWord)
                        {
                            dictionary.Words[i].Translations[j] = newWord;
                            break;
                        }
                    }
                    break;
                }
            }
        }


        public void SearchWord(string word)
        {
            bool found = false;
            foreach (Word item in dictionary.Words)
            {
                if(item.OriginalWord == word)
                {
                    found = true;

                    foreach(string translation in item.Translations)
                    {
                        Console.WriteLine(translation);
                    }
                }
            }
            if(found == false )
            {
                Console.WriteLine("The word is not found!");
            }
        }

        public void SaveToFile()
        {
            string path = "dictionary.txt";

            File.WriteAllText(path, "");

            foreach(Word item in dictionary.Words)
            {
                File.AppendAllText(path, item.OriginalWord + "\n");
                
                foreach(string translation in item.Translations)
                {
                    File.AppendAllText(path,translation + "\n");
                }
                File.AppendAllText(path, "\n");
            }
            Console.WriteLine("Dictionary saved!");
        }


        public void LoadFromFile()
        {
            string path = "dictionary.txt";

            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);

                Word word = null;

                foreach (string line in lines)
                {
                    if (line == "")
                    {
                        word = null;
                    }

                    if (line != "")
                    {
                        if (word == null)
                        {
                            word = new Word(line);
                            dictionary.Words.Add(word);
                        }
                        else
                        {
                            word.Translations.Add(line);
                        }
                    }
                }
                Console.WriteLine("Dictionary loaded");
            }
        }
    }
}
