using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    private static readonly HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5004/SinhVien/") };

    static async Task Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("1. Xem danh sach");
            Console.WriteLine("2. Them moi");
            Console.WriteLine("3. Xoa");
            Console.WriteLine("4. Cap nhat");
            Console.WriteLine("5. Xem chi tiet");
            Console.WriteLine("Nhap lua chon: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var SinhVienList = await client.GetFromJsonAsync<SinhVien[]>("");
                    foreach (var ns in SinhVienList)
                        Console.WriteLine(JsonSerializer.Serialize(ns));
                    break;

                case "2":
                    SinhVien newSinhVien = new SinhVien();

                    Console.WriteLine("Ma sinh vien");
                    newSinhVien.MaSinhVien = Console.ReadLine();
                    Console.WriteLine("Ten sinh vien");
                    newSinhVien.HoTen = Console.ReadLine();
                    Console.WriteLine("So dien thoai");
                    newSinhVien.sdt = Console.ReadLine();
                    Console.WriteLine("Email");
                    newSinhVien.Email = Console.ReadLine();
                    Console.WriteLine("Gioi tinh");
                    newSinhVien.GioiTinh = Console.ReadLine();
                    Console.WriteLine("Ngay sinh");
                    newSinhVien.NgaySinh = DateTime.Parse(Console.ReadLine());
                    Console.WriteLine("Noi sinh");
                    newSinhVien.NoiSinh = Console.ReadLine();
                    Console.WriteLine("Nganh dao tao");
                    newSinhVien.Nganh = Console.ReadLine();

                    var add = await client.PostAsJsonAsync("", newSinhVien);
                    Console.WriteLine($"Kiem tra them: {add.IsSuccessStatusCode}");
                    break;
                case "3":
                    Console.WriteLine("nhap ma can xoa");
                    var idDelete = Console.ReadLine();

                    HttpResponseMessage delete = client.DeleteAsync($"delete/{idDelete}").Result;
                    if (delete.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Da xoa thanh cong.");
                    }
                    else
                    {
                        Console.WriteLine("Xoa khong thanh cong. loi: " + delete.StatusCode);
                    }
                    break;
                case "4":
                    Console.WriteLine("nhap ma cap nhat");
                    var id = Console.ReadLine();
                    HttpResponseMessage search = client.GetAsync($"getId/{id}").Result;

                    if (search.IsSuccessStatusCode)
                    {

                        SinhVien ns = new SinhVien();

                        Console.WriteLine("Ten sinh vien");
                        ns.HoTen = Console.ReadLine();
                        Console.WriteLine("So dien thoai");
                        ns.sdt = Console.ReadLine();
                        Console.WriteLine("Email");
                        ns.Email = Console.ReadLine();
                        Console.WriteLine("Gioi tinh");
                        ns.GioiTinh = Console.ReadLine();
                        Console.WriteLine("Ngay sinh");
                        ns.NgaySinh = DateTime.Parse(Console.ReadLine());
                        Console.WriteLine("Noi sinh");
                        ns.NoiSinh = Console.ReadLine();
                        Console.WriteLine("Nganh dao tao");
                        ns.Nganh = Console.ReadLine();

                        HttpResponseMessage update = client.PutAsJsonAsync($"update/{id}", ns).Result;
                        if (update.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Da cap nhat thanh cong");
                        }
                        else
                        {
                            Console.WriteLine(update.StatusCode);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ma khong ton tai. loi: " + search.StatusCode);
                    }
                    break;
                case "5":
                    Console.WriteLine("Nhap ma sinh vien can xem thong tin");
                    var idGet = Console.ReadLine();
                    HttpResponseMessage response = client.GetAsync($"getId/{idGet}").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var sv = response.Content.ReadFromJsonAsync<SinhVien>().Result;
                        Console.WriteLine("Ma sinh vien: " + sv.MaSinhVien);
                        Console.WriteLine("Ten sinh vien: " + sv.HoTen);
                        Console.WriteLine("So dien thoai: " + sv.sdt);
                        Console.WriteLine("Email: " + sv.Email);
                        Console.WriteLine("Gioi tinh: " + sv.GioiTinh);
                        Console.WriteLine("Ngay sinh: " + sv.NgaySinh.ToString());
                        Console.WriteLine("Noi sinh: " + sv.NoiSinh);
                        Console.WriteLine("Nganh dao tao: "+sv.Nganh);

                    }
                    else
                    {
                        Console.WriteLine("Khong ton tai.");
                    }
                    break;
            }
        }
    }
}
public class SinhVien
{
    public string? MaSinhVien { get; set; }
    public string HoTen { get; set; }
    public string sdt { get; set; }
    public string Email { get; set; }
    public string GioiTinh { get; set; }
    public DateTime NgaySinh { get; set; }
    public string NoiSinh { get; set; }
    public string Nganh { get; set; }
}

