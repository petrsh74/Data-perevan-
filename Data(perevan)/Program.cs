using System;

class Date
{
    private int day;
    private int month;
    private int year;
    
    public int Day
    {
        get { return day; }
        set { day = value; }
    }

    public int Month
    {
        get { return month; }
        set { month = value; }
    }

    public int Year
    {
        get { return year; }
        set { year = value; }
    }


    public Date(int d = 1, int m = 1, int y = 2000)
    {
        day = d;
        month = m;
        year = y;
    }

    private int ToDays()
    {
        return (year - 1) * 365 + (month - 1) * 30 + day;
    }

    private void fday(int totalDays)
    {
        year = totalDays / 365 + 1;
        totalDays %= 365;
        month = totalDays / 30 + 1;
        day = totalDays % 30;
        if (day == 0) day = 30;
    }

    public static int operator -(Date a, Date b)
    {
        return Math.Abs(a.ToDays() - b.ToDays());
    }

    public static Date operator +(Date a, int n)
    {
        Date result = new Date(a.day, a.month, a.year);
        result.fday(result.ToDays() + n);
        return result;
    }

    public static Date operator ++(Date a)
    {
        a.fday(a.ToDays() + 1);
        return a;
    }

    public static Date operator --(Date a)
    {
        a.fday(a.ToDays() - 1);
        return a;
    }

    public static bool operator >(Date a, Date b) => a.ToDays() > b.ToDays();
    public static bool operator <(Date a, Date b) => a.ToDays() < b.ToDays();
    public static bool operator ==(Date a, Date b) => a.ToDays() == b.ToDays();
    public static bool operator !=(Date a, Date b) => a.ToDays() != b.ToDays();

    public override bool Equals(object obj)
    {
        if (obj is Date other) return this == other;
        return false;
    }
    public void Print()
    {
        Console.WriteLine($"{Day:D2}.{Month:D2}.{Year}");
    }
}

class Program
{
    static void Main()
    {
        Date d1 = new Date(1, 1, 2000);
        Date d2 = new Date(15, 4, 2026);

        d1.Print();
        d2.Print();

        Console.WriteLine("Різниця у днях: " + (d2 - d1));

        Date d3 = d1 + 40;
        Console.WriteLine("Дата після додавання 40 днів:");
        d3.Print();

        d3++;
        Console.WriteLine("Після ++ :");
        d3.Print();

        Console.WriteLine("Порівняння > : " + (d2 > d1));
        Console.WriteLine("Порівняння == : " + (d1 == d3));
    }
}
