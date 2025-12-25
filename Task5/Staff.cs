using System;

public class Staff
{
    public string School {get; set;} = "";
    public double Pay {get; set;}

    public Staff(string school, double pay)
    {
        School = school;
        Pay = pay;
    }

    public void GetSchool()
    {
        System.Console.WriteLine(School);
    }
    public void SetSchool(string school)
    {
        System.Console.WriteLine(School);
    }
    public void GetPay()
    {
        System.Console.WriteLine(Pay);
    }
    public void SetPay(double pay)
    {
        System.Console.WriteLine(Pay);
    }
    public void ToString()
    {
        System.Console.WriteLine($"Person: {School}, {Pay}");
    }


}
