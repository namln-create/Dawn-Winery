namespace DawnWinery.DTO;

/// <summary>Một sản phẩm trong kho / thực đơn: rượu, món nhắm hoặc đồ uống.</summary>
public class SanPhamDTO
{
    public const int NguongSapHet = 5;

    public string MaSP { get; set; } = "";
    public string TenSP { get; set; } = "";
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = "";
    public string Nhom { get; set; } = "";
    public string? XuatXu { get; set; }
    public int? NamSX { get; set; }
    public decimal? DoCon { get; set; }
    public decimal GiaNhap { get; set; }
    public decimal GiaBan { get; set; }
    public int SoLuongTon { get; set; }
    public string? HinhAnh { get; set; }
    public bool NgungBan { get; set; }

    public bool SapHet => !NgungBan && SoLuongTon <= NguongSapHet;

    public string TinhTrang =>
        NgungBan ? "Ngừng bán" :
        SoLuongTon == 0 ? "Hết hàng" :
        SoLuongTon <= NguongSapHet ? "Sắp hết" : "Còn hàng";
}
