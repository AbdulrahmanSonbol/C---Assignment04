using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment04.Dictionary
{
    internal class Employee : IComparable<Employee>
    {
        #region Atrribute

        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }

        #endregion

        #region Para const

        public Employee(int id, string name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        #endregion

        #region Ovvie

        public override string ToString()
        {
            return $" Id = {Id}\tName = {Name}\tSalary = {Salary}\t";
        }

        public override bool Equals(object? obj)
        {
            return obj is Employee emplyee && 
                Id == emplyee.Id && Name == emplyee.Name && Salary == emplyee.Salary ;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary);  
        }

        #endregion

        #region CompareTo

        public int CompareTo(Employee? other)
        {
           if (other is null) return -1;

           return Id.CompareTo(other.Id);

        }

        #endregion

    }
}
