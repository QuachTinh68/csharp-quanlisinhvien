using System;
using System.Globalization;
using System.Linq;
using QuanLySinhVien.DAO;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.View
{
	public class MenuBangConsole
	{
		private readonly IKhoSinhVien kho;

		public MenuBangConsole(IKhoSinhVien kho)
		{
			this.kho = kho;
		}

		public void Chay()
		{
			while (true)
			{
				HienThiMenu();
				Console.Write("Chon chuc nang: ");
				var luaChon = Console.ReadLine();
				Console.WriteLine();
				switch (luaChon)
				{
					case "1":
						DanhSachSinhVien();
						break;
					case "2":
						ThemSinhVien();
						break;
					case "3":
						SuaSinhVien();
						break;
					case "4":
						XoaSinhVien();
						break;
					case "0":
						return;
					default:
						Console.WriteLine("Lựa chọn không hợp lệ.\n");
						break;
				}
			}
		}

		private static void HienThiMenu()
		{
			Console.WriteLine("==== QUAN LY SINH VIEN ====");
			Console.WriteLine("1. Danh sach sinh vien");
			Console.WriteLine("2. Them sinh vien");
			Console.WriteLine("3. Sua sinh vien");
			Console.WriteLine("4. Xoa sinh vien");
			Console.WriteLine("0. Thoat");
		}

		private void DanhSachSinhVien()
		{
			var ds = kho.LayTatCa();
			if (!ds.Any())
			{
				Console.WriteLine("Chua co sinh vien nao.\n");
				return;
			}
			Console.WriteLine("Ma\tHo ten\tNgay sinh\tLop\tDTB");
			foreach (var s in ds)
			{
				Console.WriteLine(s);
			}
			Console.WriteLine();
		}

		private void ThemSinhVien()
		{
			var sv = NhapSinhVien();
			if (kho.Them(sv))
			{
				Console.WriteLine("Them thanh cong.\n");
			}
			else
			{
				Console.WriteLine("Them that bai (trung ma?).\n");
			}
		}

		private void SuaSinhVien()
		{
			Console.Write("Nhap ma sinh vien can sua: ");
			var ma = Console.ReadLine();
			var hienTai = kho.LayTheoMa(ma);
			if (hienTai == null)
			{
				Console.WriteLine("Khong tim thay sinh vien.\n");
				return;
			}
			var capNhat = NhapSinhVien(ma);
			if (kho.CapNhat(capNhat))
			{
				Console.WriteLine("Cap nhat thanh cong.\n");
			}
			else
			{
				Console.WriteLine("Cap nhat that bai.\n");
			}
		}

		private void XoaSinhVien()
		{
			Console.Write("Nhap ma sinh vien can xoa: ");
			var ma = Console.ReadLine();
			if (kho.Xoa(ma))
			{
				Console.WriteLine("Da xoa.\n");
			}
			else
			{
				Console.WriteLine("Xoa that bai.\n");
			}
		}

		private static SinhVien NhapSinhVien(string maCoDinh = null)
		{
			var sv = new SinhVien();
			if (string.IsNullOrWhiteSpace(maCoDinh))
			{
				Console.Write("Ma sinh vien: ");
				sv.MaSo = Console.ReadLine();
			}
			else
			{
				sv.MaSo = maCoDinh;
			}

			Console.Write("Ho ten: ");
			sv.HoTen = Console.ReadLine();

			Console.Write("Ngay sinh (dd/MM/yyyy): ");
			var strNgay = Console.ReadLine();
			DateTime ngay;
			if (!DateTime.TryParseExact(strNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngay))
			{
				Console.WriteLine("Ngay sinh khong hop le, mac dinh 01/01/2000.");
				ngay = new DateTime(2000, 1, 1);
			}
			sv.NgaySinh = ngay;

			Console.Write("Lop: ");
			sv.Lop = Console.ReadLine();

			Console.Write("Diem trung binh: ");
			double dtb;
			if (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out dtb))
			{
				Console.WriteLine("Diem khong hop le, mac dinh 0.");
				dtb = 0.0;
			}
			sv.DiemTrungBinh = dtb;

			return sv;
		}
	}
}


