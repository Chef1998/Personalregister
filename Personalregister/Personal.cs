using System;
using System.Collections.Generic;
using System.Text;

namespace Personalregister {
    public class Personal(string first, string last, int salary) {
        public string employeeId = Guid.NewGuid().ToString();
        public string firstName = first;
        public string lastName = last;
        public int salary = salary;
        public DateTime employmentDate = DateTime.Now;

        public void Print() {
            Console.WriteLine($"Anställningsnummer: {employeeId}");
            Console.WriteLine($"Namn: {firstName} {lastName}");
            Console.WriteLine($"Lön: {salary}");
            Console.WriteLine($"Anställd: {employmentDate}");
        }
        //public Personal(string first, string last, int salary){
        //    firstName = first;
        //    lastName = last;
        //    this.salary = salary;
        //    employmentDate = DateTime.Now;
        //}

    }
}
