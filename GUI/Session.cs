namespace WinFormsApp1
{
    public static class Session
    {
        public static string Role { get; set; }
        public static string FullName { get; set; }
        // Tạm dùng NV001 cho tới khi đăng nhập đọc tài khoản từ CSDL
        public static string MaNV { get; set; } = "NV001";
    }
}