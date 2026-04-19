
//1
// while (true)
// {
//     Console.Write("Enter first number: ");
//     int num1 = Convert.ToInt32(Console.ReadLine());

//     Console.Write("Enter second number: ");
//     int num2 = Convert.ToInt32(Console.ReadLine());

//     Calculator calc = new Calculator(num1, num2);

//     Console.Write("Enter operation (+, -, *, /): ");
//     string operation = Console.ReadLine();

//     switch (operation)
//     {
//         case "+":
//             Console.WriteLine("Result: " + calc.Sum());
//             break;

//         case "-":
//             Console.WriteLine("Result: " + calc.Subtract());
//             break;

//         case "*":
//             Console.WriteLine("Result: " + calc.Multiplication());
//             break;

//         case "/":
//             Console.WriteLine("Result: " + calc.Division());
//             break;

//         default:
//             Console.WriteLine("Invalid operation!");
//             break;
//     }
// }
// public class Calculator
// {
//     public int num1;
//     public int num2;

//     public Calculator(int num1, int num2)
//     {
//         this.num1 = num1;
//         this.num2 = num2;
//     }

//     public int Sum()
//     {
//         return num1 + num2;
//     }

//     public int Subtract()
//     {
//         return num1 - num2;
//     }

//     public int Multiplication()
//     {
//         return num1 * num2;
//     }

//     public double Division()
//     {
//         if (num2 == 0)
//         {
//             return 0;
//         }

//         return (double)num1 / num2;
//     }
// }



//2
// Diagram[] users =
// {
//     new Diagram("Numon","Kalandarov","Numonchik","1234"),
//     new Diagram("Abu","Mazelov","Sabr","1234")
// };
// while (true)
// {
//     string inputUserName = Console.ReadLine();
//     string inputPassowrd = Console.ReadLine();
//     bool isFound = false;
//     foreach(var item in users)
//     {
//         if(item.Login(inputUserName, inputPassowrd))
//         {
//             item.GetInfo();
//             isFound = true;
//             break;
//         }
//     }
// }


// public class Diagram
// {
//     public string Firstname{get;set;}
//     public string Lastname{get;set;}
//     public string Username{get;set;}
//     private string password;
//     public Diagram(string firstName,string lastName,string userName,string Password)
//     {
//         Firstname = firstName;
//         Lastname = lastName;
//         Username = userName;
//         password = Password;
//     }
//     public void GetInfo()
//     {
//         System.Console.WriteLine($"{Firstname} {Lastname}");
//     }
//     public bool Login(string userName, string Pass)
//     {
//         return userName == Username && this.password==Pass;
//     }
// }






//3
// var student = new Student(1,"John",20,3.5);
// student.ShowInfo();
// student.IsExcellentStudent();



// public class Student
// {
//     public int Id{get;set;}
//     public string Name{get;set;}
//     public int Age{get;set;}
//     public double Avarage{get;set;}
//     public Student (int id,string name,int age,double avarage)
//     {
//         Id = id;
//         Name = name;
//         Age = age;
//         Avarage = avarage;
//     }
//     public void ShowInfo()
//     {
//         Console.Write($"ID: {Id}"+" ");
//         Console.Write($"Name: {Name}"+" ");
//         Console.Write($"Age: {Age}"+" ");
//         Console.Write($"Avarage: {Avarage}"+" ");
//     }
//     public void IsExcellentStudent()
//     {
//         if (Avarage >= 4.0)
//         {
//             System.Console.WriteLine("true");
//         }
//         else
//         {
//             System.Console.WriteLine("false");
//         }
//     }
// }


//4
// var order1 = new Order(3, "pizza", 2, 500m);
// order1.DisplayInfo();
// public class Order
// {
//     public int orderNumber;
//     public string? ProduceName;
//     public int Quantity;
//     public decimal totalAmount;
//     public Order(int ordernumber, string producename, int producequantity,decimal orderamount)
//     {
//         orderNumber = ordernumber;
//         ProduceName = producename;
//         Quantity = producequantity;
//         totalAmount = orderamount;
//     }
//     public Order(string producename, int producequantity)
//     {
//         ProduceName = producename;
//         Quantity = producequantity;
//     }
//     public Order(int ordernumber,decimal orderamount)
//     {
//         orderNumber = ordernumber;
//         totalAmount = orderamount;
//     }
//     public void DisplayInfo()
//     {
//         System.Console.WriteLine($"Your order is: {orderNumber}, {ProduceName}, {Quantity}, {totalAmount}");
//     }
// }







//homework
//1
// Book book1 = new Book("Harry Potter", "J.K. Rowling", 2007);

// Console.WriteLine(book1.GetInfo());

// Console.WriteLine("Published recently? " + book1.IsPublishedRecently());
// public class Book
// {
//     public string Title;
//     public string Author;
//     public int Year;

//     public Book(string title, string author, int year)
//     {
//         Title = title;
//         Author = author;
//         Year = year;
//     }

//     public string GetInfo()
//     {
//         return $"Title: {Title}, Author: {Author}, Year: {Year}";
//     }

//     public bool IsPublishedRecently()
//     {
//         if (Year > 2010)
//         {
//             return true;
//         }
//         else
//         {
//             return false;
//         }
//     }
// }

//2
// Console.Write("Enter radius: ");
// double r = Convert.ToDouble(Console.ReadLine());
// Circle circle1 = new Circle(r);
// Console.WriteLine($"Radius: {circle1.GetRadius()}");
// Console.WriteLine($"Area: {circle1.GetArea()}");
// Console.WriteLine($"Diameter: {circle1.GetDiameter()}");
// Console.WriteLine($"Circumference: {circle1.GetCircumference()}");
// public class Circle
// {
//     public double radius;
//     public double PI = 3.14159;
//     public Circle(double radius)
//     {
//         this.radius = radius;
//     }
//     public Circle()
//     {
//         radius = 0.0;
//     }
//     public void SetRadius(double radius)
//     {
//         this.radius = radius;
//     }
//     public double GetRadius()
//     {
//         return radius;
//     }
//     public double GetArea()
//     {
//         return PI * radius * radius;
//     }
//     public double GetDiameter()
//     {
//         return radius * 2;
//     }
//     public double GetCircumference()
//     {
//         return 2 * PI * radius;
//     }
// }

//3
// Date date1 = new Date(5, 9, 2024);
// Console.WriteLine(date1.ToString());
// date1.SetDate(12, 11, 2023);
// Console.WriteLine(date1.ToString());
// public class Date
// {
//     private int day;
//     private int month;
//     private int year;
//     public Date(int day, int month, int year)
//     {
//         this.day = day;
//         this.month = month;
//         this.year = year;
//     }
//     public int GetDay()
//     {
//         return day;
//     }
//     public int GetMonth()
//     {
//         return month;
//     }
//     public int GetYear()
//     {
//         return year;
//     }
//     public void SetDay(int day)
//     {
//         this.day = day;
//     }
//     public void SetMonth(int month)
//     {
//         this.month = month;
//     }
//     public void SetYear(int year)
//     {
//         this.year = year;
//     }
//     public void SetDate(int day, int month, int year)
//     {
//         this.day = day;
//         this.month = month;
//         this.year = year;
//     }
//     public override string ToString()
//     {
//         return $"{day}/{month}/{year}";
//     }
// }

//4
// BankAccount account1 = new BankAccount(1, "Alex", 500m);
// account1.ShowInfo();
// account1.Deposit(200m);
// account1.Withdraw(100m);
// account1.FreezeAccount();
// account1.Deposit(50m);
// account1.Withdraw(50m);
// account1.UnfreezeAccount();
// account1.Withdraw(300m);
// account1.ShowInfo();
// public class BankAccount
// {
//     private int accountId;        
//     public string OwnerName;

//     private decimal balance;   
//     private bool isFrozen;

//     public BankAccount(int id, string ownerName, decimal startBalance)
//     {
//         accountId = id;
//         OwnerName = ownerName;
//         balance = startBalance;
//         isFrozen = false;
//     }

//     public decimal GetBalance()
//     {
//         return balance;
//     }

//     public void Deposit(decimal amount)
//     {
//         if (isFrozen == true)
//         {
//             Console.WriteLine("Account is frozen. You cannot deposit money.");
//             return;
//         }

//         if (amount <= 0)
//         {
//             Console.WriteLine("Deposit amount must be positive!");
//             return;
//         }

//         balance = balance + amount;
//         Console.WriteLine($"Deposit successful. New balance: {balance}");
//     }

//     public void Withdraw(decimal amount)
//     {
//         if (isFrozen == true)
//         {
//             Console.WriteLine("Account is frozen. You cannot withdraw money.");
//             return;
//         }

//         if (amount <= 0)
//         {
//             Console.WriteLine("Withdraw amount must be positive!");
//             return;
//         }

//         if (amount > balance)
//         {
//             Console.WriteLine("Not enough money on balance!");
//             return;
//         }

//         balance = balance - amount;
//         Console.WriteLine($"Withdraw successful. New balance: {balance}");
//     }

//     public void FreezeAccount()
//     {
//         isFrozen = true;
//         Console.WriteLine("Account is now frozen.");
//     }

//     public void UnfreezeAccount()
//     {
//         isFrozen = false;
//         Console.WriteLine("Account is now unfrozen.");
//     }

//     public void ShowInfo()
//     {
//         Console.WriteLine($"Account ID: {accountId}");
//         Console.WriteLine($"Owner: {OwnerName}");
//         Console.WriteLine($"Balance: {balance}");
//         Console.WriteLine($"Frozen: {isFrozen}");
//     }
// }