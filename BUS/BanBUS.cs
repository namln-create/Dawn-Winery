using DawnWinery.DAL;
using DawnWinery.DTO;

namespace DawnWinery.BUS;

public class BanBUS
{
    private readonly BanDAL dal = new();

    /// <summary>khuVuc = null là tất cả khu vực.</summary>
    public List<BanDTO> LayTatCa(string? khuVuc = null) => dal.LayTatCa(khuVuc);

    public List<string> LayKhuVuc() => dal.LayKhuVuc();
}
