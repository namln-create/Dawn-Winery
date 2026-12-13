using System.Text.RegularExpressions;
using DawnWinery.DAL;
using DawnWinery.DTO;

namespace DawnWinery.BUS;

public class DatBanBUS
{
    /// <summary>Hai lượt đặt cùng bàn phải cách nhau ít nhất 120 phút.</summary>
    public const int KhoangCachPhut = 120;

    private readonly DatBanDAL dal = new();
    private readonly BanDAL banDal = new();

    public List<DatBanDTO> TimKiem(string tuKhoa, string? khuVuc) => dal.TimKiem(tuKhoa.Trim(), khuVuc);

    public DatBanDTO? LayTheoMa(int maDatBan) => dal.LayTheoMa(maDatBan);

    public int Dat(DatBanDTO d)
    {
        KiemTra(d);
        return dal.Them(d);
    }

    public void Sua(DatBanDTO d)
    {
        if (d.MaDatBan <= 0) throw new ArgumentException("Hãy chọn một lượt đặt trong danh sách để sửa.");
        KiemTra(d);
        dal.Sua(d);
    }

    public void Huy(int maDatBan)
    {
        if (maDatBan <= 0) throw new ArgumentException("Hãy chọn một lượt đặt trong danh sách.");
        dal.Huy(maDatBan);
    }

    public void NhanBan(int maDatBan)
    {
        if (maDatBan <= 0) throw new ArgumentException("Hãy chọn một lượt đặt trong danh sách.");
        var d = dal.LayTheoMa(maDatBan) ?? throw new ArgumentException("Không tìm thấy lượt đặt.");
        if (d.ThoiGian.Date != DateTime.Today) throw new ArgumentException("Chỉ nhận bàn cho lượt đặt của hôm nay.");
        var ban = banDal.LayTatCa().First(b => b.MaBan == d.MaBan);
        if (ban.TrangThai == BanDTO.DangDung)
            throw new ArgumentException($"Bàn {d.MaBan} đang có khách, chưa thể nhận.");
        dal.NhanBan(maDatBan);
    }

    /// <summary>Chuẩn hóa SĐT: bỏ khoảng trắng, dấu chấm, gạch ngang.</summary>
    public static string ChuanHoaSdt(string sdt) => Regex.Replace(sdt, @"[\s.\-]", "");

    private void KiemTra(DatBanDTO d)
    {
        d.TenKhach = d.TenKhach.Trim();
        d.SoDienThoai = ChuanHoaSdt(d.SoDienThoai);
        d.GhiChu = string.IsNullOrWhiteSpace(d.GhiChu) ? null : d.GhiChu.Trim();

        if (d.TenKhach == "") throw new ArgumentException("Vui lòng nhập tên khách.");
        if (!Regex.IsMatch(d.SoDienThoai, @"^0\d{9}$"))
            throw new ArgumentException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.");
        if (d.ThoiGian < DateTime.Now.AddMinutes(-5))
            throw new ArgumentException("Thời gian đặt phải từ hiện tại trở đi.");
        if (string.IsNullOrEmpty(d.MaBan)) throw new ArgumentException("Vui lòng chọn bàn.");

        var ban = banDal.LayTatCa().FirstOrDefault(b => b.MaBan == d.MaBan)
                  ?? throw new ArgumentException($"Không tìm thấy bàn {d.MaBan}.");
        if (d.SoNguoi <= 0) throw new ArgumentException("Số người phải lớn hơn 0.");
        if (d.SoNguoi > ban.SoGhe) throw new ArgumentException($"Bàn {ban.MaBan} chỉ có {ban.SoGhe} ghế.");
        if (dal.TrungLich(d.MaBan, d.ThoiGian, d.MaDatBan, KhoangCachPhut))
            throw new ArgumentException(
                $"Bàn {d.MaBan} đã có lượt đặt trong khoảng ±{KhoangCachPhut / 60} giờ quanh {d.ThoiGian:HH:mm dd/MM}.");
    }
}
