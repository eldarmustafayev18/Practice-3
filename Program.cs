#region task 1
/*
  Student
Student adli class yarat.
Asagidaki property-leri elave et:
- FullName
- Age
- Group
Introduce() adli method yarat.Method telebenin melumatlarini ekrana cixarsin.
Proqramda 3 ferqli Student obyekti yarat ve melumatlarini goster.
*/


//using System;

//class Student
//{
//    public string FullName { get; set; }
//    public int Age { get; set; }
//    public string Group { get; set; }

//    public void Introduce()
//    {
//        Console.WriteLine($"Ad Soyad: {FullName}, Yaş: {Age}, Qrup: {Group}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Student student1 = new Student();
//        student1.FullName = "Eldar Mustafayev";
//        student1.Age = 21;
//        student1.Group = "SE-201";

//        Student student2 = new Student();
//        student2.FullName = "Orxan Eliyev";
//        student2.Age = 22;
//        student2.Group = "SE-202";

//        Student student3 = new Student();
//        student3.FullName = "Ayxan Memmedov";
//        student3.Age = 20;
//        student3.Group = "SE-203";

//        student1.Introduce();
//        student2.Introduce();
//        student3.Introduce();
//    }
//}
#endregion

#region task 2
/*
  Car adli class yarat.
Property-ler
- Brand
- Model
- Year
- Color
Method-lar:
- Start() - avtomobilin ise dumeyini bildirsin.
- Stop() - avtomobilin dayandigini bildirsin.
- ShowInfo() - avtomobil haqqinda melumat gpstersin.
3 ferqli avtomobil obyekti yarat ve mehtod-lari cagir.
*/

//using System;

//class Car
//{
//    public string Brand { get; set; }
//    public string Model { get; set; }
//    public int Year { get; set; }
//    public string Color { get; set; }

//    public void Start()
//    {
//        Console.WriteLine($"{Brand} {Model} işe düşdü.");
//    }

//    public void Stop()
//    {
//        Console.WriteLine($"{Brand} {Model} dayandı.");
//    }

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Marka: {Brand}, Model: {Model}, İl: {Year}, Reng: {Color}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Car car1 = new Car();
//        car1.Brand = "Toyota";
//        car1.Model = "Camry";
//        car1.Year = 2020;
//        car1.Color = "Ag";

//        Car car2 = new Car();
//        car2.Brand = "BMW";
//        car2.Model = "X5";
//        car2.Year = 2022;
//        car2.Color = "Qara";

//        Car car3 = new Car();
//        car3.Brand = "Mercedes";
//        car3.Model = "C300";
//        car3.Year = 2019;
//        car3.Color = "Gumusu";


//        car1.ShowInfo();
//        car1.Start();
//        car1.Stop();
//        Console.WriteLine();

//        car2.ShowInfo();
//        car2.Start();
//        car2.Stop();
//        Console.WriteLine();

//        car3.ShowInfo();
//        car3.Start();
//        car3.Stop();

//    }
//}
#endregion

#region task 3
/*
  BankAccount adli class yarat.
Property-ler:
- AccountHolder
- Balance
Method-lar:
- Deposit(decimal amount) - hesaba pul elave etsin.
- Withdraw(decimal amount) - hesabdan pul cixarsin.
ShowBalance() - balansi gosterin
Qeyd: Helelik Balance property-sinin encapsulation ile qorunmasi teleb olunmur.Bunu novbeti hissede edeceyik.
*/

//using System;

//class BankAccount
//{
//    public string AccountHolder { get; set; }
//    public decimal Balance { get; set; }

//    public void Deposit(decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Mebleg 0-dan boyuj olmalidir.");
//                return;
//        }
//        Balance += amount;
//        Console.WriteLine($"{amount} AZN hesaba elave edildi.");
//    }

//    public void Withdraw(decimal amount)
//    {
//        if ( amount <= 0)
//        {
//            Console.WriteLine("Mebleg 0-dan boyuk olmalidir.");
//            return ;
//        }

//        if (amount > Balance)
//        {
//            Console.WriteLine("Hesabda kifayet qeder vesait yoxdur.");
//            return ;
//        }

//        Balance -= amount;
//        Console.WriteLine($"{amount} AZN hesabdan çıxarıldı.");
//    }

//    public void ShowBalance()
//    {
//        Console.WriteLine($"{AccountHolder} - Balans: {Balance} AZN");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        BankAccount account = new BankAccount();
//        account.AccountHolder = "Orxan Eliyev";
//        account.Balance = 500;

//        account.ShowBalance();

//        account.Deposit(200);
//        account.ShowBalance();

//        account.Withdraw(150);
//        account.ShowBalance();

//        account.Withdraw(1000);
//        account.ShowBalance();

//    }
//}
#endregion

#region task 4
/*
   Encapsulation
Meqsed: Class daxilindeki melumatlari qorumaq ver onlara nezaretli sekilde giris temin etmek.

Person adli class yarat.

Property:
- Name
- Age
Telebler:
- Age menfi ola bilmez.
- Yas yalniz 0 ve daha boyuk olmaqla deyisdirile bilsin.
- Yanlis yas daxil edilerse, ekrana xeberdarliq verilsin.
*/


//using System;

//class Person
//{
//    private int age;
//    public string Name { get; set; }
//    public int Age
//    {
//        get { return this.age; }
//        set
//        {
//            if (value >= 0)

//            {
//                this.age = value;
//            }
//        else
//            {
//                Console.WriteLine("Xeberdarliq: Yas menfi ola bilmez!");
//            }
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Person person = new Person();
//        person.Name = "Orxan";

//        person.Age = 20;
//        Console.WriteLine($"{person.Name}, yas: {person.Age}");

//        person.Age = -5;
//        Console.WriteLine($"{person.Name}, yas: {person.Age}");
//    }
//}

#endregion

#region task 5
/*
   Birinci hissede yaratdigin BankAccount class-ini yenile.

Telebler;
- Balance birbasa deyisdirile bilsin.
- Balans yalniz Deposit() ve Withdraw() method-lari vasitesile deyissin.
- Hesabda kifayet qeder pul yoxdursa, pul cixarilmasin.
- Menfi mebleg elave etmek ve ya cixarmaq mumkun olmasin.
*/

//using System;

//class BankAccount
//{
//    public string AccountHolder { get; set; }
//    public decimal Balance { get; private set; }

//    public void Deposit(decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Xeberdarliq: Elave olunan mebleg 0-dan boyuk olmalidir!");
//            return;
//        }
//        Balance += amount;
//        Console.WriteLine($"{amount} AZN hesaba elave edildi.");
//    }

//    public void Withdraw(decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Xeberdarliq: Cixarilan mebleg 0-dan boyuk olmalidir!");
//            return;
//        }

//        if (amount > Balance)
//        {
//            Console.WriteLine("Xeberdarliq: Hesabda kifayet qeder vesait yoxdur!");
//            return;
//        }

//        Balance -= amount;
//        Console.WriteLine($"{amount} AZN hesabdan çıxarıldı.");
//    }

//    public void ShowBalance()
//    {
//        Console.WriteLine($"{AccountHolder} - Balans: {Balance} AZN");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        BankAccount account = new BankAccount();
//        account.AccountHolder = "Orxan Eliyev";

//        account.ShowBalance();

//        account.Deposit(500);
//        account.ShowBalance();

//        account.Withdraw(200);
//        account.ShowBalance();

//        account.Withdraw(1000);
//        account.Deposit(-50);
//        account.Withdraw(-30);
//        account.ShowBalance();
//    }
//}
#endregion



