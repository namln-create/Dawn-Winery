using System.Data;
using DawnWinery.DTO;

namespace DawnWinery.DAL;

public class LoaiSanPhamDAL
{
    public List<LoaiSanPhamDTO> LayTatCa()
    {
        var dt = DataProvider.ExecuteQuery("SELECT MaLoai, TenLoai, Nhom FROM LoaiSanPham ORDER BY MaLoai");
        return dt.AsEnumerable().Select(r => new LoaiSanPhamDTO
        {
            MaLoai = (int)r["MaLoai"],
            TenLoai = (string)r["TenLoai"],
            Nhom = (string)r["Nhom"]
        }).ToList();
    }
}
