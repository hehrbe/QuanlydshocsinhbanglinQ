using System;
using System.Linq;

public abstract class Person
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public abstract string ds();
}
public class Student : Person
{
    public override string ds()
    {
        return $"ma {Id},ten{Name}, tuoi{Age}";
    }
}
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Student> dshocsinh = new List<Student>
        {
            new Student { Id = 1, Name = "An", Age = 16 },
            new Student { Id = 2, Name = "Bình", Age = 14 },
            new Student { Id = 3, Name = "Anh", Age = 18 },
            new Student { Id = 4, Name = "Cường", Age = 15 },
            new Student { Id = 5, Name = "Dũng", Age = 19 } ,

            new Student {Id = 6, Name = "Cong", Age = 18}
        };
        //a
        Console.WriteLine("Danh sách toàn bộ học sinh :");
        var dshocsinh1 = dshocsinh.Select(hs => hs.ds());
        foreach (var hs in dshocsinh1)
        {
            Console.WriteLine(hs);
        }
        //b
        Console.WriteLine("\nDanh sách học sinh có tuổi từ 15 đến 18 :");
        var dshocsinh2 = dshocsinh.Where(hs => hs.Age >= 15 && hs.Age <= 18).Select(hs => hs.ds());
        foreach (var hs in dshocsinh2)
        {
            Console.WriteLine(hs);
        }
        //c
        Console.WriteLine("\nDanh sách học sinh có tên bắt đầu bằng chữ A :");
        var dshocsinh3 = dshocsinh.Where(hs => hs.Name.StartsWith("A")).Select(hs => hs.ds());
        foreach (var hs in dshocsinh3)
        {
            Console.WriteLine(hs);
        }
        //d	 
        Console.WriteLine("\nTong tuoi:");
        var dshocsinh4 = dshocsinh.Sum(hs => hs.Age);
        {
            Console.WriteLine(dshocsinh4);
        }
        //e 
        Console.WriteLine("\nTuoi lon nhat:");
        int tuoimax = dshocsinh.Max(hs => hs.Age);
        var dshocsinh5 = dshocsinh.Where(hs => hs.Age == tuoimax).Select(hs => hs.ds());
        foreach (var hs in dshocsinh5)
        {
            Console.WriteLine(hs);
        }
        //f
        Console.WriteLine("\nSap Xep Tang dan:");
        var dshocsinh6 = dshocsinh.OrderBy(hs => hs.Age).Select(hs => hs.ds());
        foreach (var hs in dshocsinh6)
        {
            Console.WriteLine(hs);
        }
    }
}