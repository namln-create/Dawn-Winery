namespace DawnWinery.DTO;

/// <summary>Phiếu nhập kho cho một sản phẩm.</summary>
public class PhieuNhapDTO
{
    public string MaSP { get; set; } = "";
    public string MaNV { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal GiaNhap { get; set; }
    public string? GhiChu { get; set; }
}
