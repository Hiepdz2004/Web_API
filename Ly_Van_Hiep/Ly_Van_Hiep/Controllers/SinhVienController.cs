using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

[ApiController]
[Route("[controller]")]
public class SinhVienController : ControllerBase
{
    private string dataFilePath = "data.json";

    [HttpGet]
    public IActionResult GetAll()
    {
        var data = System.IO.File.ReadAllText(dataFilePath);
        var SinhVienList = JsonConvert.DeserializeObject<List<SinhVien>>(data);
        return Ok(SinhVienList);
    }

    [HttpPost]
    public IActionResult Add(SinhVien SinhVien)
    {
        var data = System.IO.File.ReadAllText(dataFilePath);
        var SinhVienList = JsonConvert.DeserializeObject<List<SinhVien>>(data);
        SinhVienList.Add(SinhVien);
        System.IO.File.WriteAllText(dataFilePath, JsonConvert.SerializeObject(SinhVienList));

        return Ok(SinhVien);
    }

    [HttpDelete("delete/{id}")]
    public IActionResult Delete(string id)
    {
        var data = System.IO.File.ReadAllText(dataFilePath);
        var SinhVienList = JsonConvert.DeserializeObject<List<SinhVien>>(data);
        var item = SinhVienList.FirstOrDefault(x => x.MaSinhVien == id);
        if (item == null) return NotFound();
        SinhVienList.Remove(item);
        System.IO.File.WriteAllText(dataFilePath, JsonConvert.SerializeObject(SinhVienList));
        return Ok(item);
    }

    [HttpGet("getId/{id}")]
    public IActionResult GetId(string id)
    {
        var data = System.IO.File.ReadAllText(dataFilePath);
        var SinhVienId = JsonConvert.DeserializeObject<List<SinhVien>>(data);
        var item = SinhVienId.FirstOrDefault(x => x.MaSinhVien == id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPut("update/{id}")]
    public IActionResult Update(string id, SinhVien updatedSinhVien)
    {
        var data = System.IO.File.ReadAllText(dataFilePath);
        var SinhVienList = JsonConvert.DeserializeObject<List<SinhVien>>(data);
        var item = SinhVienList.FirstOrDefault(x => x.MaSinhVien == id);
        if (item == null) return NotFound();
        item.HoTen = updatedSinhVien.HoTen;
        item.sdt = updatedSinhVien.sdt;
        item.Email = updatedSinhVien.Email;
        item.GioiTinh = updatedSinhVien.GioiTinh;
        item.NgaySinh = updatedSinhVien.NgaySinh;
        item.NoiSinh = updatedSinhVien.NoiSinh;
        item.Nganh = updatedSinhVien.Nganh;
        System.IO.File.WriteAllText(dataFilePath, JsonConvert.SerializeObject(SinhVienList));
        return Ok(item);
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



