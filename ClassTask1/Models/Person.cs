using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTask1.Models
{
    internal class Person
    {
        private string _name;
        private string _surname;
        private int _age;
        public string Name
        {
            get { return _name; }
            set
            {
                if (value.Length != 0)
                {
                    _name = value;
                }
            }
        }
        public string Surname
        {
            get
            {
                return _surname;
            }


            set
            {
                if (value.Length != 0)
                {
                    _surname = value;
                }

            }

        }

        public int Age
        {
            get
            {
                return _age;
            }


            set
            {
                if (value != 0)
                {
                    _age = value;
                }

            }
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\nAd : {_name}\nSoyad : {_surname}\nYas : {_age}");
        }
    }
}
