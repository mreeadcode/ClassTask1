using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTask1.Models
{
    internal class Student : Person
    {
        private int _grade;

        public int Grade
        {
            get
            {
                return _grade;
            }

            set
            {
                if (_grade != 0)
                {
                    _grade = value;
                }
            }
        }


        public void Study()
        {
            Console.WriteLine("\nTelebe oxumaga calisir.");
        }




    }
}
