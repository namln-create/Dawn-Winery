using System.Drawing.Drawing2D;

namespace WinFormsApp1;

/// <summary>Bảng màu và các hàm định dạng dùng chung cho mọi màn hình.</summary>
public static class Theme
{
    // ---- Màu thương hiệu ----
    public static readonly Color Maroon = Color.FromArgb(92, 26, 43);
    public static readonly Color MaroonLight = Color.FromArgb(122, 41, 62);
    public static readonly Color Orange = Color.FromArgb(243, 156, 74);
    public static readonly Color Cream = Color.FromArgb(255, 247, 237);
    public static readonly Color Red = Color.FromArgb(192, 57, 43);

    // ---- Màu nút theo chức năng (thống nhất toàn app) ----
    public static readonly Color Green = Color.FromArgb(46, 125, 80);    // Thêm / Đặt / Thanh toán
    public static readonly Color Blue = Color.FromArgb(31, 94, 168);     // Sửa / Cập nhật
    public static readonly Color Beige = Color.FromArgb(232, 223, 208);  // Làm mới / Hủy (phụ)
    public static readonly Color TextDark = Color.FromArgb(40, 20, 20);  // chữ trên nền cam / be
    public static readonly Color TextGray = Color.FromArgb(90, 90, 90);  // nhãn
    public static readonly Color ImageBack = Color.FromArgb(237, 227, 211);

    // ---- Màu trạng thái bàn ----
    public static readonly Color BanTrong = Green;
    public static readonly Color BanDaDat = Color.FromArgb(176, 96, 26);
    public static readonly Color BanDangDung = Red;

    public static Color MauTrangThaiBan(string trangThai) => trangThai switch
    {
        "Đang dùng" => BanDangDung,
        "Đã đặt" => BanDaDat,
        _ => BanTrong
    };

    public static void StyleGrid(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Color.White;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersDefaultCellStyle.BackColor = Maroon;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Maroon;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 40;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        g.RowHeadersVisible = false;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(252, 228, 200);
        g.DefaultCellStyle.SelectionForeColor = Color.Black;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Color.FromArgb(235, 230, 222);
        g.RowTemplate.Height = 36;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    /// <summary>Thêm một cột chữ vào DataGridView (dùng khi AutoGenerateColumns = false).</summary>
    public static DataGridViewTextBoxColumn AddColumn(DataGridView g, string property, string header,
        float weight = 100, string? format = null, bool canPhai = false)
    {
        var c = new DataGridViewTextBoxColumn
        {
            Name = property,
            DataPropertyName = property,
            HeaderText = header,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format != null)
        {
            c.DefaultCellStyle.Format = format;
            c.DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("vi-VN");
        }
        if (canPhai) c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        g.Columns.Add(c);
        return c;
    }

    /// <summary>Ảnh giữ chỗ hình chai rượu khi sản phẩm chưa có ảnh.</summary>
    public static Bitmap AnhChai(int width, int height)
    {
        var bmp = new Bitmap(width, height);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(ImageBack);
        int w = Math.Max(10, width / 7), h = (int)(height * 0.75);
        var r = new Rectangle((width - w) / 2, (height - h) / 2, w, h);
        using var path = new GraphicsPath();
        int d = w;  // bo tròn hai đầu
        path.AddArc(r.X, r.Y, d, d, 180, 180);
        path.AddArc(r.X, r.Bottom - d, d, d, 0, 180);
        path.CloseFigure();
        using var br = new SolidBrush(Maroon);
        g.FillPath(br, path);
        return bmp;
    }

    /// <summary>Hiển thị ảnh từ file (không khóa file); không có ảnh thì vẽ ảnh giữ chỗ.</summary>
    public static void HienAnh(PictureBox pic, string? duongDan)
    {
        var cu = pic.Image;
        if (duongDan != null && File.Exists(duongDan))
        {
            using var fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read);
            using var tmp = Image.FromStream(fs);
            pic.Image = new Bitmap(tmp);
        }
        else
        {
            pic.Image = AnhChai(Math.Max(pic.Width, 40), Math.Max(pic.Height, 40));
        }
        cu?.Dispose();
    }
}
