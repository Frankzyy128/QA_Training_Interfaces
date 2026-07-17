using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceProject
{
    //public class Person : IEquatable<Person> 
    //{
    //    public string Name { get; }
    //    public string Address { get; }
    //    public DateTime Dob { get; }

    //    public Person(string name, string address, DateTime dob)
    //    {
    //        Name = name;
    //        Address = address;
    //        Dob = dob;
    //    }

    //    public bool Equals(Person? other)
    //    {
    //        return (
    //            Name == other.Name &&
    //            Address == other.Address &&
    //            Dob == other.Dob
    //        );
    //    }
    //}
    public class Person : IComparable<Person>
    {
        public string Name { get; }
        public string Address { get; }
        public DateTime Dob { get; }

        public Person(string name, string address, DateTime dob)
        {
            Name = name;
            Address = address;
            Dob = dob;
        }

        public int CompareTo(Person? other)
        {
            if (Dob > other.Dob)
            {
                return 1;
            }
            else if (Dob < other.Dob)
            {
                return -1;
            }
            else { return 0; }
        }
    }
}

