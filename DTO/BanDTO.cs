namespace DawnWinery.DTO;

public class BanDTO
{
    public const string Trong = "Trống";
    public const string DaDat = "Đã đặt";
    public const string DangDung = "Đang dùng";

    public string MaBan { get; set; } = "";
    public string KhuVuc { get; set; } = "";
    public int SoGhe { get; set; }
    public string TrangThai { get; set; } = Trong;

    public override string ToString() => $"{MaBan} – {TrangThai}";
}
