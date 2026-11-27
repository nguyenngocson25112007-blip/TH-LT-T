using System;
class Diem
{
    private int x; private int y;
    public Diem()
    {
        x = 0; y = 0;
    }
    public void Hienthi()
    {
        Console.WriteLine($"({x},{y}) ");
    }
    public double KhoangCach(Diem d)
    {
        double dx = x - d.x;
        double dy = y - d.y;
        double tong = dx * dx + dy * dy;
        return Math.Sqrt(tong);
    }
    public void Nhap()
    {
        Console.WriteLine("nhập số x: ");
        x = int.Parse(Console.ReadLine());
        Console.WriteLine("nhập số y:");
        y = int.Parse(Console.ReadLine());
    }
}
class test
{
    static void Main()
    {
        Diem d1 = new Diem();
        Diem d2 = new Diem();
        Console.WriteLine("Nhập điểm 1:");
        d1.Nhap();
        Console.WriteLine("Nhập điểm 2:");
        d2.Nhap();
        Console.WriteLine("khoảng cách là: " + d1.KhoangCach(d2));
    }
}
