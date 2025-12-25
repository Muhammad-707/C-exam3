using System;


public class Student
{
    public string Program {get; set;} = "";
    public int Year {get; set;}
    public double Fee {get; set;}

    public Student(string program, int year, double fee)
    {
        Program = program;
        Year = year;
        Fee = fee;
    }

    public void GetProgram()
    {
        System.Console.WriteLine(Program);
    }
    public void SetProgram(string program)
    {
        System.Console.WriteLine(Program);
    }
    public void GetYear()
    {
        System.Console.WriteLine(Year);
    }
    public void GetFee()
    {
        System.Console.WriteLine(Fee);
    }
    public void GetFee(double fee)
    {
        System.Console.WriteLine(Fee);
    }
    public void ToString()
    {
        System.Console.WriteLine($"Person: {Program}, {Year}, {Fee}");
    }

}

