using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Lesson6
{
    internal class Client
    {

        public int ID { get; set; }
        public List<Operation> Operations { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }

        private double _salary;

        public double Salary
        {
            get { return _salary; }
            set
            {
                if (value < 0)
                    throw new Exception("Maas menfi ola bilmez!");

                _salary = value;
            }
        }


        private int _age;

        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0)
                    throw new Exception("Yas menfi ola bilmez!");

                _age = value;
            }
        }

        public BankCart? BANKCART { get; set; }

        public static int StaticID { get; set; }

        static Client()
        {
            StaticID = 0;
        }



        public override string ToString()
        {
            return $"ID: {ID}\nName: {Name}\nSurname: {Surname}\nSalary: {Salary}\nAge: {Age}\nBank Cart:\n{BANKCART}";
        }

        public Client(string? name, string? surname, double salary, int age, BankCart? bANKCART)
        {
            ID = ++StaticID;
            Name = name;
            Surname = surname;
            Age = age;
            Salary = salary;
            BANKCART = bANKCART;
            Operations = new List<Operation>();
        }
    }
}
