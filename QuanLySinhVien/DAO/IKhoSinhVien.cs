using System.Collections.Generic;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.DAO
{
	public interface IKhoSinhVien
	{
		IEnumerable<SinhVien> LayTatCa();
		SinhVien LayTheoMa(string maSo);
		bool Them(SinhVien sinhVien);
		bool CapNhat(SinhVien sinhVien);
		bool Xoa(string maSo);
	}
}


