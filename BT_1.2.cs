using System;
class NguoiLaoDong
{

    public static int countID = 0;
    public int ID;
    public string Ten;
    private readonly int NamSinh;
    public double BacLuong;
    private static double LuongCoBan;
    public NguoiLaoDong(string ten, int namSinh, double bacLuong)
    {
        countID++;
        ID = countID;
        Ten = ten;
        NamSinh = namSinh;
        BacLuong = bacLuong;
    }
    public void HienThi()
    {
        Console.WriteLine("Id của công nhân: " + ID);
        Console.WriteLine("Tên của công nhân: " + Ten);
        Console.WriteLine("Năm sinh của công nhân: " + NamSinh);
        Console.WriteLine("Bậc lương của công nhân: " + BacLuong);
        Console.WriteLine("Lương cơ bản của công nhân: " + LuongCoBan);
    }
    public int getID()
    {
        return countID;
    }
    public string getTen()
    {
        return Ten;
    }
    public int getNamSinh()
    {
        return NamSinh;
    }
    public double getBacLuong()
    {
        return BacLuong;
    }
    public double getLuongCoBan()
    {
        return LuongCoBan;
    }
    public double Tong()
    {
        return BacLuong * LuongCoBan;
    }
    public void bacMoi(double bacLuongMoi)
    {
        BacLuong = bacLuongMoi;
    }

    public static void LuongMoi(double luongCoBanMoi)
    {
        LuongCoBan = luongCoBanMoi;
    }
}
class ThuNghiem
{
    static void Main()
    {
        NguoiLaoDong.LuongMoi(2000000);
        NguoiLaoDong CN1 = new NguoiLaoDong("Nguyễn Văn A", 2000, 2.5);

        CN1.HienThi();
        CN1.bacMoi(3);
        Console.WriteLine("Thu nhập mới của " + CN1.getTen() + " là: " + CN1.Tong());

    }
}

