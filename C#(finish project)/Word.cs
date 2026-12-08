using System;
using System.Collections.Generic;
using System.Text;

namespace C__finish_project_
{
    internal class Word
    {
        public string OriginalWord {  get; set; }
        public List<string> Translations { get; set; }

        public Word(string  originalWord)
        {
            OriginalWord = originalWord;
            Translations = new List<string>();
        }
    }
}
