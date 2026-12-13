namespace WinFormsApp1;

public static class Theme
{
    public static readonly Color Maroon = Color.FromArgb(92, 26, 43);
    public static readonly Color MaroonLight = Color.FromArgb(122, 41, 62);
    public static readonly Color Orange = Color.FromArgb(243, 156, 74);
    public static readonly Color Cream = Color.FromArgb(255, 247, 237);
    public static readonly Color Red = Color.FromArgb(192, 57, 43);

    public static void StyleGrid(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Color.White;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersDefaultCellStyle.BackColor = Maroon;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Maroon;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        g.ColumnHeadersHeight = 40;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.RowHeadersVisible = false;
        g.AllowUserToAddRows = false;
        g.ReadOnly = true;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(252, 228, 200);
        g.DefaultCellStyle.SelectionForeColor = Color.Black;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Color.FromArgb(235, 230, 222);
        g.RowTemplate.Height = 36;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }
}