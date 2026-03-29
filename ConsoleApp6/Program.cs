using System;
using System.Collections.Generic;

// Əsas class
class Vehicle
{
    public string Marka;
    public string Model;
    public int Il;

    public Vehicle(string marka, string model, int il)
    {
        Marka = marka;
        Model = model;
        Il = il;
    }

    public virtual string Melumat()
    {
        return $"Marka: {Marka}, Model: {Model}, İl: {Il}";
    }
}

// Car class
class Car : Vehicle
{
    public string YanacaqNovu;
    public int QapiSayi;

    public Car(string marka, string model, int il, string yanacaq, int qapi)
        : base(marka, model, il)
    {
        YanacaqNovu = yanacaq;
        QapiSayi = qapi;
    }

    public override string Melumat()
    {
        return base.Melumat() + $", Yanacaq: {YanacaqNovu}, Qapı sayı: {QapiSayi}";
    }
}

// Motorcycle class
class Motorcycle : Vehicle
{
    public string YanacaqNovu;
    public int MühərrikHecmi;

    public Motorcycle(string marka, string model, int il, string yanacaq, int hecm)
        : base(marka, model, il)
    {
        YanacaqNovu = yanacaq;
        MühərrikHecmi = hecm;
    }

    public override string Melumat()
    {
        return base.Melumat() + $", Yanacaq: {YanacaqNovu}, Mühərrik: {MühərrikHecmi}cc";
    }
}

// Truck class
class Truck : Vehicle
{
    public int YükTutumu;

    public Truck(string marka, string model, int il, int tutum)
        : base(marka, model, il)
    {
        YükTutumu = tutum;
    }

    public override string Melumat()
    {
        return base.Melumat() + $", Yük tutumu: {YükTutumu}kg";
    }
}

// Garage class
class Garage
{
    public List<Vehicle> Vasiteler = new List<Vehicle>();

    public void ElaveEt(Vehicle v)
    {
        Vasiteler.Add(v);
    }

    public void Goster()
    {
        foreach (var v in Vasiteler)
        {
            Console.WriteLine(v.Melumat());
        }
    }
}

// Main
class Program
{
    static void Main()
    {
        Garage garaj = new Garage();

        // Sadə input
        Console.WriteLine("Maşın daxil et:");
        string marka = Console.ReadLine();
        string model = Console.ReadLine();
        int il = int.Parse(Console.ReadLine());
        string yanacaq = Console.ReadLine();
        int qapi = int.Parse(Console.ReadLine());
        Car car = new Car(marka, model, il, yanacaq, qapi);
        garaj.ElaveEt(car);

        Console.WriteLine("Motosiklet daxil et:");
        string mMarka = Console.ReadLine();
        string mModel = Console.ReadLine();
        int mIl = int.Parse(Console.ReadLine());
        string mYanacaq = Console.ReadLine();
        int mHecm = int.Parse(Console.ReadLine());
        Motorcycle moto = new Motorcycle(mMarka, mModel, mIl, mYanacaq, mHecm);
        garaj.ElaveEt(moto);

        Console.WriteLine("Yük maşını daxil et:");
        string tMarka = Console.ReadLine();
        string tModel = Console.ReadLine();
        int tIl = int.Parse(Console.ReadLine());
        int tutum = int.Parse(Console.ReadLine());
        Truck truck = new Truck(tMarka, tModel, tIl, tutum);
        garaj.ElaveEt(truck);

        Console.WriteLine("\nGarajdakı vasitələr:");
        garaj.Goster();
    }
}

