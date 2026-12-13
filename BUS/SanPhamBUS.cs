using System.Text.RegularExpressions;
using DawnWinery.DAL;
using DawnWinery.DTO;

namespace DawnWinery.BUS;

/// <summary>Nghiệp vụ Kho &amp; Thực đơn.</summary>
public class SanPhamBUS
{
    public static readonly string[] DsNhom = { "Rượu vang", "Rượu mạnh", "Món nhắm", "Đồ uống khác" };
    public static readonly string[] DsTinhTrang = { "Tất cả tình trạng", "Còn hàng", "Sắp hết", "Hết hàng", "Ngừng bán" };

    /// <summary>Thư mục chứa ảnh sản phẩm, nằm cạnh file .exe.</summary>
    public static string ThuMucAnh => Path.Combine(AppContext.BaseDirectory, "Images");

    private readonly SanPhamDAL dal = new();
    private readonly LoaiSanPhamDAL loaiDal = new();

    public List<LoaiSanPhamDTO> LayLoai() => loaiDal.LayTatCa();

    /// <summary>Màn Kho: lọc theo từ khóa, loại (null = tất cả) và tình trạng (chỉ số trong DsTinhTrang).</summary>
    public List<SanPhamDTO> TimKiem(string tuKhoa, int? maLoai, int tinhTrang)
    {
        var ds = dal.TimKiem(tuKhoa.Trim(), maLoai, null, chiDangBan: false);
        return tinhTrang <= 0 ? ds : ds.Where(s => s.TinhTrang == DsTinhTrang[tinhTrang]).ToList();
    }

    /// <summary>Màn Gọi món: chỉ sản phẩm đang bán và còn hàng; nhom = null là tất cả.</summary>
    public List<SanPhamDTO> LayThucDon(string tuKhoa, string? nhom) =>
        dal.TimKiem(tuKhoa.Trim(), null, nhom, chiDangBan: true);

    public SanPhamDTO? LayTheoMa(string maSP) => dal.LayTheoMa(maSP);

    public void Them(SanPhamDTO s)
    {
        KiemTra(s);
        if (s.SoLuongTon < 0) throw new ArgumentException("Tồn kho ban đầu không được âm.");
        if (dal.TonTai(s.MaSP)) throw new ArgumentException($"Mã sản phẩm \"{s.MaSP}\" đã tồn tại.");
        dal.Them(s);
    }

    public void Sua(SanPhamDTO s)
    {
        KiemTra(s);
        if (!dal.Sua(s)) throw new ArgumentException($"Không tìm thấy sản phẩm \"{s.MaSP}\".");
    }

    public void Xoa(string maSP)
    {
        if (dal.DaPhatSinhGiaoDich(maSP))
            throw new ArgumentException("Sản phẩm đã có trong hóa đơn hoặc phiếu nhập nên không thể xóa.\n" +
                                        "Hãy đánh dấu \"Ngừng bán\" thay vì xóa.");
        if (!dal.Xoa(maSP)) throw new ArgumentException($"Không tìm thấy sản phẩm \"{maSP}\".");
    }

    public void NhapKho(PhieuNhapDTO pn)
    {
        var sp = dal.LayTheoMa(pn.MaSP) ?? throw new ArgumentException("Không tìm thấy sản phẩm.");
        if (pn.SoLuong <= 0) throw new ArgumentException("Số lượng nhập phải lớn hơn 0.");
        if (pn.GiaNhap < 0) throw new ArgumentException("Giá nhập không được âm.");
        if (pn.GiaNhap > sp.GiaBan)
            throw new ArgumentException($"Giá nhập ({pn.GiaNhap:N0}) không được cao hơn giá bán ({sp.GiaBan:N0}).");
        if (string.IsNullOrEmpty(pn.MaNV)) throw new ArgumentException("Chưa xác định nhân viên nhập kho.");
        dal.NhapKho(pn);
    }

    /// <summary>Chép ảnh người dùng chọn vào thư mục Images, trả về đường dẫn tương đối để lưu CSDL.</summary>
    public static string LuuAnh(string fileNguon, string maSP)
    {
        Directory.CreateDirectory(ThuMucAnh);
        string ten = maSP + Path.GetExtension(fileNguon).ToLowerInvariant();
        File.Copy(fileNguon, Path.Combine(ThuMucAnh, ten), overwrite: true);
        return Path.Combine("Images", ten);
    }

    /// <summary>Đường dẫn tuyệt đối của ảnh, null nếu không có / file không tồn tại.</summary>
    public static string? DuongDanAnh(string? hinhAnh)
    {
        if (string.IsNullOrWhiteSpace(hinhAnh)) return null;
        string p = Path.Combine(AppContext.BaseDirectory, hinhAnh);
        return File.Exists(p) ? p : null;
    }

    private static void KiemTra(SanPhamDTO s)
    {
        s.MaSP = s.MaSP.Trim().ToUpperInvariant();
        s.TenSP = s.TenSP.Trim();
        s.XuatXu = string.IsNullOrWhiteSpace(s.XuatXu) ? null : s.XuatXu.Trim();

        if (!Regex.IsMatch(s.MaSP, @"^[A-Z0-9]{2,10}$"))
            throw new ArgumentException("Mã sản phẩm gồm 2–10 ký tự chữ/số, không dấu, không khoảng trắng.");
        if (s.TenSP == "") throw new ArgumentException("Tên sản phẩm không được để trống.");
        if (s.MaLoai <= 0) throw new ArgumentException("Vui lòng chọn loại sản phẩm.");
        if (s.NamSX is int nam && (nam < 1900 || nam > DateTime.Today.Year))
            throw new ArgumentException($"Năm sản xuất phải trong khoảng 1900–{DateTime.Today.Year}.");
        if (s.DoCon is decimal dc && (dc < 0 || dc > 100)) throw new ArgumentException("Độ cồn phải từ 0 đến 100%.");
        if (s.GiaNhap < 0) throw new ArgumentException("Giá nhập không được âm.");
        if (s.GiaBan <= 0) throw new ArgumentException("Giá bán phải lớn hơn 0.");
        if (s.GiaBan < s.GiaNhap) throw new ArgumentException("Giá bán không được thấp hơn giá nhập.");
    }
}
