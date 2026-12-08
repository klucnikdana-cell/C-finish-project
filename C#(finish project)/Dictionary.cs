using System;
using System.Collections.Generic;
using System.Text;

namespace C__finish_project_
{
    internal class Dictionary
    {
        public string Name { get; set; }
        public List<Word> Words { get; set; }

        public Dictionary(string name)
        {
            Name = name;
            Words = new List<Word>();
        }
    }
}
