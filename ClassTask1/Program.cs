using System.Diagnostics.Metrics;
using System;
using System.Reflection.Metadata;
using System.Data;
using ClassTask1.Models;

//Person: İnsanların əsas məlumatlarını saxlayır. Name və Age private field -lərdir.Getter və setter metodları vasitəsilə onlara çıxış verilir. DisplayInfo() metodu ad və yaşı ekrana çap edir.

//Student: Person - dan miras alır. Grade private field -dir, getter / setter metodları ilə idarə olunur. Study() metodu tələbənin dərs oxuduğunu göstərəcək.

//Teacher: Person - dan miras alır. Subject private field -dir, getter / setter metodları ilə idarə olunur. Teach() metodu müəllimin dərs dediyini göstərəcək.

class Program
{
    static void Main(string[] args)
    {

        Person p1 = new Person();

        p1.Name = "Yusif";
        p1.Surname = "Kerimov";
        p1.Age = 20;

        p1.DisplayInfo();

        Student st1 = new Student();

        st1.Name = "Riad";
        st1.Surname = "Memishov";
        st1.Age = 20;
        st1.Grade = 99;
        st1.DisplayInfo();
        st1.Study();

        Teacher tr1 = new Teacher();

        tr1.Name = "EliAbbas";
        tr1.Surname = "Haxiyev";
        tr1.Age = 87;
        tr1.Subject = "Riyazi Analiz";
        tr1.DisplayInfo();
        tr1.Teach();


        //2.1 Verilən iki ədədin yerini dəyişdirən metod yazın.(üçüncü dəyişən yaradılmamalıdır)

        int a = 5;
        int b = 10;
        Replace(ref a, ref b);

        //2.2 Verilmiş radius üçün dairənin sahəsini və çevrəsini out parametr vasitəsilə qaytaran metod yazın.
        
        double r = 2;
        double s, l;

        CalCircle(r, out s, out l);

        //2.3 Metod bir int qəbul edir və ref ilə onun dəyərini 10 % artırır.

        double k = 2;
        
        Percentage(ref k);

        //2.4 Verilmiş ədəd üçün out parametr vasitəsilə rəqəmlərin tərsini qaytarın.(Məsələn, 123 → 321.)

        int t = 123;
        int reverse;

        Console.WriteLine(t);

        Reverse(t, out reverse);

        Console.WriteLine(reverse);


        //2.5 Bir metod yazın ki, birinci string-i ref ilə qəbul etsin və params string[] istifadə edərək istədiyiniz qədər əlavə string-i birləşdirib nəticəni ilk string-də saxlasın(string.Concat kimi işləsin)

        string f="";
        Plus(ref f,"rrr");








    }

    static void Plus(ref string f, params string[] k)
    {
        string d = f;
        foreach (string s in k) { 
            d+= s;

        
        }

        Console.WriteLine(d);
    }

    static void Reverse(int t, out int reverse)
    {
        int value = t;
        reverse = 0;
        while (value > 0)
        {
            int digit = value % 10;
            reverse = reverse * 10 + digit;
            value = value / 10;
        }
        
    }

    static void Replace(ref int a, ref int b)
    {
        Console.WriteLine($"a={a} b={b}");
        a = a + b;
        b = a - b;
        a = a - b;
        Console.WriteLine($"a={a} b={b}");

    }

    static void CalCircle(double r,out double s,out double l)
    {
        s = 3 * r * r;
        l = 6 * r;
        Console.WriteLine($"Sahe: {s}\nCevrenin Uzunlgu: {l}");
    }

    static void Percentage(ref double k)
    {
        k = k * 1.1;
        Console.WriteLine(k);
    }

}




