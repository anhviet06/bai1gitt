using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAI1GIT
{
    class Student
    {
        public long Id { get; set; }   
        public string Name { get; set; }
        public int Age { get; set; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student(){ Id = 2380612345, Name = "Vu", Age = 16 },
                new Student(){ Id = 2380616789, Name = "Cuong", Age = 18 },
                new Student(){ Id = 2380623456, Name = "Viet", Age = 15 },
                new Student(){ Id = 2380639876, Name = "Tri", Age = 17 },
                new Student(){ Id = 2380641111, Name = "Nguyen", Age = 19 }
            };
            // a. In danh sach toan bo hoc sinh
            Console.WriteLine("=== Danh sach toan bo hoc sinh ===");
            foreach (var s in students)
            {
                Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
            }
            // b. Danh sach hoc sinh co tuoi tu 15 den 18
            Console.WriteLine("\n=== Hoc sinh tu 15 den 18 tuoi ===");
            var hs15_18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in hs15_18)
            {
                Console.WriteLine($"{s.Name} - {s.Age} tuoi");
            }
            // c. Hoc sinh co ten bat dau bang chu A
            Console.WriteLine("\n=== Hoc sinh co ten bat dau bang chu A ===");
            var hsBatDauA = students.Where(s => s.Name.StartsWith("A"));
            foreach (var s in hsBatDauA)
            {
                Console.WriteLine($"{s.Name} - {s.Age} tuoi");
            }
            // d. Tinh tong tuoi cua tat ca hoc sinh
            Console.WriteLine("\n=== Tong tuoi cua tat ca hoc sinh ===");
            var tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine($"Tong tuoi = {tongTuoi}");
            // e. Hoc sinh co tuoi lon nhat
            Console.WriteLine("\n=== Hoc sinh co tuoi lon nhat ===");
            var tuoiLonNhat = students.Max(s => s.Age);
            var hsLonNhat = students.Where(s => s.Age == tuoiLonNhat);
            foreach (var s in hsLonNhat)
            {
                Console.WriteLine($"{s.Name} - {s.Age} tuoi");
            }
            // f. Sap xep danh sach hoc sinh theo tuoi tang dan
            Console.WriteLine("\n=== Danh sach hoc sinh sap xep theo tuoi tang dan ===");
            var sapXepTuoi = students.OrderBy(s => s.Age);
            foreach (var s in sapXepTuoi)
            {
                Console.WriteLine($"{s.Name} - {s.Age} tuoi");
            }
            Console.ReadLine();
        }
    }
}
