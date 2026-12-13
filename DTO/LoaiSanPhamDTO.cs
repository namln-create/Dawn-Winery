namespace DawnWinery.DTO;

public class LoaiSanPhamDTO
{
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = "";
    /// <summary>Rượu vang / Rượu mạnh / Món nhắm / Đồ uống khác</summary>
    public string Nhom { get; set; } = "";
}
