namespace QuanLyCongViec.Moduls
{
    public class MChiTietCV
    {
        public int Id { get; set; }
        public string Ten { get; set; }
        public string MoTa { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public int NguoiThucHienId { get; set; }
        public int CongViecId { get; set; }

    }
}
