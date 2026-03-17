using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTask1.Models
{
    internal class Teacher : Person
    {

        private string _subject;

        public string Subject
        {
            get { return _subject; }
            set
            {
                if (value.Length != 0)
                {

                    _subject = value;

                }
            }
        }

        public void Teach()
        {
            Console.WriteLine("\nKece bilmir");
        }

    }
}
