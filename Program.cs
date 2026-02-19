using System;

namespace MyApplication
{
    // Student Class
    class Student
    {
        private string studentID;
        private string name;
        private string course;

        // Constructor
        public Student(string studentID, string name, string course)
        {
            this.studentID = studentID;
            this.name = name;
            this.course = course;
        }

        // Display Method
        public void displayInfo()
        {
            Console.WriteLine("Student ID: " + studentID);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Course: " + course);
            Console.WriteLine();
        }
    }

    // BankAccount Class
    class BankAccount
    {
        private string accountNumber;
        private string accountHolder;
        private double balance;

        // Constructor
        public BankAccount(string accountNumber, string accountHolder, double balance)
        {
            this.accountNumber = accountNumber;
            this.accountHolder = accountHolder;
            this.balance = balance;
        }

        // Deposit Method
        public void deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine("Deposit Successful!");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        // Withdraw Method
        public void withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Withdrawal Successful!");
            }
            else
            {
                Console.WriteLine("Insufficient balance or invalid amount.");
            }
        }

        // Display Balance Method
        public void displayBalance()
        {
            Console.WriteLine("Current Balance: " + balance.ToString("F2"));
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create Student Objects
            Student student1 = new Student("2023001", "Marian Santos", "BS Computer Science");
            Student student2 = new Student("2023002", "John Santiago", "BS Information Technology");

            student1.displayInfo();
            student2.displayInfo();

            // Create BankAccount Object
            BankAccount account = new BankAccount("123456789", "Marian Santos", 5000.00);

            account.deposit(1000.00);
            account.withdraw(1500.00);
            account.displayBalance();

            Console.ReadLine();
        }
    }
}
