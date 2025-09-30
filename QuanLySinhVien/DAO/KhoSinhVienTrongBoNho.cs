using System;
using System.Collections.Generic;
using System.Linq;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.DAO
{
	public class KhoSinhVienTrongBoNho : IKhoSinhVien
	{
		private readonly List<SinhVien> danhSach;

		public KhoSinhVienTrongBoNho()
		{
			danhSach = new List<SinhVien>();
		}

		public IEnumerable<SinhVien> LayTatCa()
		{
			return danhSach.OrderBy(s => s.MaSo).ToList();
		}

		public SinhVien LayTheoMa(string maSo)
		{
			return danhSach.FirstOrDefault(s => string.Equals(s.MaSo, maSo, StringComparison.OrdinalIgnoreCase));
		}

		public bool Them(SinhVien sinhVien)
		{
			if (sinhVien == null || string.IsNullOrWhiteSpace(sinhVien.MaSo)) return false;
			if (LayTheoMa(sinhVien.MaSo) != null) return false;
			danhSach.Add(sinhVien);
			return true;
		}

		public bool CapNhat(SinhVien sinhVien)
		{
			if (sinhVien == null || string.IsNullOrWhiteSpace(sinhVien.MaSo)) return false;
			var hienTai = LayTheoMa(sinhVien.MaSo);
			if (hienTai == null) return false;
			hienTai.HoTen = sinhVien.HoTen;
			hienTai.NgaySinh = sinhVien.NgaySinh;
			hienTai.Lop = sinhVien.Lop;
			hienTai.DiemTrungBinh = sinhVien.DiemTrungBinh;
			return true;
		}

		public bool Xoa(string maSo)
		{
			var hienTai = LayTheoMa(maSo);
			if (hienTai == null) return false;
			danhSach.Remove(hienTai);
			return true;
		}
	}
}


