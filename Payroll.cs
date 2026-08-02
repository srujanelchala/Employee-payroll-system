using System;

namespace practical_2
{
    namespace Employee_Payroll_Management
    {
        abstract class Person
        {
            protected string name;
            protected int age;

            public Person()
            {
                name = "";
                age = 0;
            }

            public Person(string n, int a)
            {
                name = n;
                age = a;
            }

            public abstract void Display();
        }

        class Employee : Person
        {
            private int employeeId;
            private string department;
            private double basicSalary;
            private double allowance;
            private double deduction;

            public Employee()
            {
                employeeId = 0;
                department = "";
                basicSalary = 0;
                allowance = 0;
                deduction = 0;
            }

            public Employee(int id, string n, int a, string dept, double basic) : base(n, a)
            {
                employeeId = id;
                department = dept;
                basicSalary = basic;
            }

            public int GetEmployeeId()
            {
                return employeeId;
            }

            public string GetDepartment()
            {
                return department;
            }

            public double GetBasicSalary()
            {
                return basicSalary;
            }

            public double GetAllowance()
            {
                return allowance;
            }

            public double GetDeduction()
            {
                return deduction;
            }

            public void SetDepartment(string dept)
            {
                department = dept;
            }

            public void SetBasicSalary(double basic)
            {
                basicSalary = basic;
            }

            public void SetAllowance(double a)
            {
                allowance = a;
            }

            public void SetDeduction(double d)
            {
                deduction = d;
            }

            public double CalculateNetSalary()
            {
                return basicSalary + allowance - deduction;
            }

            public override void Display()
            {
                Console.WriteLine("\n----- Employee Payroll Details -----");
                Console.WriteLine("Employee ID  : " + employeeId);
                Console.WriteLine("Name         : " + name);
                Console.WriteLine("Age          : " + age);
                Console.WriteLine("Department   : " + department);
                Console.WriteLine("Basic Salary : " + basicSalary);
                Console.WriteLine("Allowance    : " + allowance);
                Console.WriteLine("Deduction    : " + deduction);
                Console.WriteLine("Net Salary   : " + CalculateNetSalary());
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                int id, age;
                string name, department;
                double basicSalary, allowance, deduction;

                Console.Write("Enter Employee ID: ");
                id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Employee Name: ");
                name = Console.ReadLine();

                Console.Write("Enter Age: ");
                age = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Department: ");
                department = Console.ReadLine();

                Console.Write("Enter Basic Salary: ");
                basicSalary = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Allowance: ");
                allowance = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Deduction: ");
                deduction = Convert.ToDouble(Console.ReadLine());

                Employee e1 = new Employee(id, name, age, department, basicSalary);
                e1.SetDepartment(department);
                e1.SetBasicSalary(basicSalary);
                e1.SetAllowance(allowance);
                e1.SetDeduction(deduction);
                
                e1.Display();

                Console.ReadKey();
            }
        }
    }
}