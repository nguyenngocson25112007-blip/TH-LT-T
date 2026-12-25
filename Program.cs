using System;

class ComplexNumber
{
    private double thuc;
    private double ao;
    public ComplexNumber(double thuc, double ao)
    {
        this.thuc = thuc;
        this.ao = ao;
    }

    // 3. Hiển thị số phức ra màn hình
    public void HienThi()
    {
        if (ao >= 0)
        {
            Console.WriteLine($"{thuc} + {ao}i");
        }
        else
        {
            Console.WriteLine($"{thuc} - {Math.Abs(ao)}i");
        }
    }

    public ComplexNumber Tong(ComplexNumber t2)
    {
        double thucMoi = this.thuc + t2.thuc;
        double aoMoi = this.ao + t2.ao;
        return new ComplexNumber(thucMoi, aoMoi);
    }
    public ComplexNumber Hieu(ComplexNumber t2)
    {
        double thucMoi = this.thuc - t2.thuc;
        double aoMoi = this.ao - t2.ao;
        return new ComplexNumber(thucMoi, aoMoi);
    }
}
class Program
{
    static void Main()
    {
        ComplexNumber z1 = new ComplexNumber(3, 4);
        ComplexNumber z2 = new ComplexNumber(1, -2);

        Console.Write("So phuc 1: ");
        z1.HienThi();

        Console.Write("So phuc 2: ");
        z2.HienThi();

        ComplexNumber kqTong = z1.Tong(z2);
        Console.Write("Tong hai so phuc: ");
        kqTong.HienThi();

        // Trừ hai số phức
        ComplexNumber kqHieu = z1.Hieu(z2);
        Console.Write("Hieu hai so phuc: ");
        kqHieu.HienThi();
    }
}
