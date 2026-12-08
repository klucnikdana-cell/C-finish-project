using System;
using System.Collections.Generic;
using System.Text;

namespace C__finish_project_
{
    internal interface IDictionaryManager
    {
        void AddWord(string word);
        void AddTranslation(string word,string translation);
        void RemoveWord(string word);
        void RemoveTranslation(string word,string translation);
        void ReplaceWord(string oldWord,string newWord);
        void ReplaceTranslation(string word,string oldWord,string newTranslation);
        void SaveToFile();
        void LoadFromFile();

    }
}
