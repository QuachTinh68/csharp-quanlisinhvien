using System;

namespace QuanLySinhVien.Models
{
	public class SinhVien
	{
		public string MaSo { get; set; }
		public string HoTen { get; set; }
		public DateTime NgaySinh { get; set; }
		public string Lop { get; set; }
		public double DiemTrungBinh { get; set; }

		public override string ToString()
		{
			return $"{MaSo}\t{HoTen}\t{NgaySinh:dd/MM/yyyy}\t{Lop}\t{DiemTrungBinh:F2}";
		}
	}
}


