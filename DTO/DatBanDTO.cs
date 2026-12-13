namespace DawnWinery.DTO;

public class DatBanDTO
{
    public const string DaDat = "Đã đặt";
    public const string DaNhan = "Đã nhận";
    public const string DaHuy = "Đã hủy";

    public int MaDatBan { get; set; }
    public string MaBan { get; set; } = "";
    public string KhuVuc { get; set; } = "";
    public string TenKhach { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public DateTime ThoiGian { get; set; }
    public int SoNguoi { get; set; }
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = DaDat;

    public string MaHienThi => "DB" + MaDatBan.ToString("D3");
}
