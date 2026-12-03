using Bai3;

Console.OutputEncoding = System.Text.Encoding.UTF8;
List<Person> danhSach = new List<Person>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("===== QUẢN LÝ SINH VIÊN VÀ GIẢNG VIÊN =====");
    Console.WriteLine("1. Thêm sinh viên");
    Console.WriteLine("2. Thêm giáo viên");
    Console.WriteLine("3. Xuất danh sách sinh viên");
    Console.WriteLine("4. Xuất danh sách giáo viên");
    Console.WriteLine("5. Số lượng từng danh sách (tổng số sinh viên, tổng số giáo viên)");
    Console.WriteLine("6. Xuất danh sách sinh viên thuộc khoa \"CNTT\"");
    Console.WriteLine("7. Xuất danh sách giáo viên có chuyên môn chứa \"Lập trình\"");
    Console.WriteLine("8. Xuất sinh viên có điểm trung bình cao nhất và thuộc khoa \"CNTT\"");
    Console.WriteLine("9. Thống kê số lượng theo từng xếp loại học lực");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn chức năng: ");
    string? luaChon = Console.ReadLine();

    switch (luaChon)
    {
        case "1": ThemSinhVien(); break;
        case "2": ThemGiaoVien(); break;
        case "3": XuatDanhSachSV(danhSach.OfType<Student>()); break;
        case "4": XuatDanhSachGV(danhSach.OfType<Teacher>()); break;
        case "5": ThongKeSoLuong(); break;
        case "6": XuatSinhVienCNTT(); break;
        case "7": XuatGiaoVienLapTrinh(); break;
        case "8": XuatSinhVienDiemCaoNhatCNTT(); break;
        case "9": ThongKeTheoXepLoai(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("=> Lựa chọn không hợp lệ!"); break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
        Console.ReadKey();
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THÊM SINH VIÊN ---");

    string maSo;
    while (true)
    {
        Console.Write("Mã số: ");
        maSo = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(maSo))
        {
            Console.WriteLine("=> Mã số không được để trống!");
            continue;
        }
        if (danhSach.OfType<Student>().Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("=> Mã số sinh viên đã tồn tại, vui lòng nhập mã khác!");
            continue;
        }
        break;
    }

    Console.Write("Họ tên: ");
    string hoTen = Console.ReadLine() ?? "";

    Console.Write("Khoa: ");
    string khoa = Console.ReadLine() ?? "";

    double diemTB = NhapSoThuc("Điểm trung bình (0-10): ", 0, 10);

    Console.Write("Số điện thoại (có thể bỏ trống): ");
    string? sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput;

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Thêm sinh viên thành công!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THÊM GIÁO VIÊN ---");

    string maSo;
    while (true)
    {
        Console.Write("Mã số: ");
        maSo = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(maSo))
        {
            Console.WriteLine("=> Mã số không được để trống!");
            continue;
        }
        if (danhSach.OfType<Teacher>().Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("=> Mã số giáo viên đã tồn tại, vui lòng nhập mã khác!");
            continue;
        }
        break;
    }

    Console.Write("Họ tên: ");
    string hoTen = Console.ReadLine() ?? "";

    Console.Write("Khoa: ");
    string khoa = Console.ReadLine() ?? "";

    Console.Write("Chuyên môn: ");
    string chuyenMon = Console.ReadLine() ?? "";

    danhSach.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
    Console.WriteLine("=> Thêm giáo viên thành công!");
}

void XuatDanhSachSV(IEnumerable<Student> dsSV)
{
    Console.WriteLine("\n--- DANH SÁCH SINH VIÊN ---");
    if (!dsSV.Any())
    {
        Console.WriteLine("(Không có dữ liệu)");
        return;
    }
    foreach (var sv in dsSV)
        Console.WriteLine(sv);
}

void XuatDanhSachGV(IEnumerable<Teacher> dsGV)
{
    Console.WriteLine("\n--- DANH SÁCH GIÁO VIÊN ---");
    if (!dsGV.Any())
    {
        Console.WriteLine("(Không có dữ liệu)");
        return;
    }
    foreach (var gv in dsGV)
        Console.WriteLine(gv);
}

void ThongKeSoLuong()
{
    Console.WriteLine("\n--- SỐ LƯỢNG TỪNG DANH SÁCH ---");
    int tongSV = danhSach.OfType<Student>().Count();
    int tongGV = danhSach.OfType<Teacher>().Count();
    Console.WriteLine($"Tổng số sinh viên: {tongSV}");
    Console.WriteLine($"Tổng số giáo viên: {tongGV}");
}

void XuatSinhVienCNTT()
{
    var ketQua = danhSach.OfType<Student>()
        .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachSV(ketQua);
}

void XuatGiaoVienLapTrinh()
{
    var ketQua = danhSach.OfType<Teacher>()
        .Where(x => x.ChuyenMon.Contains("Lập trình", StringComparison.OrdinalIgnoreCase)
                 || x.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachGV(ketQua);
}

void XuatSinhVienDiemCaoNhatCNTT()
{
    Console.WriteLine("\n--- SINH VIÊN ĐIỂM TB CAO NHẤT KHOA CNTT ---");
    var dsCNTT = danhSach.OfType<Student>()
        .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));

    if (!dsCNTT.Any())
    {
        Console.WriteLine("(Không có sinh viên thuộc khoa CNTT)");
        return;
    }

    var svCaoNhat = dsCNTT.OrderByDescending(x => x.DiemTB).First();
    Console.WriteLine(svCaoNhat);
}

string XepLoai(double diemTB)
{
    if (diemTB >= 9.0) return "Xuất sắc";
    if (diemTB >= 8.0) return "Giỏi";
    if (diemTB >= 6.5) return "Khá";
    if (diemTB >= 5.0) return "Trung bình";
    return "Yếu";
}

void ThongKeTheoXepLoai()
{
    Console.WriteLine("\n--- THỐNG KÊ THEO XẾP LOẠI HỌC LỰC ---");
    var dsSV = danhSach.OfType<Student>();

    if (!dsSV.Any())
    {
        Console.WriteLine("(Không có dữ liệu sinh viên)");
        return;
    }

    var thongKe = dsSV
        .GroupBy(x => XepLoai(x.DiemTB))
        .Select(g => new
        {
            XepLoai = g.Key,
            SoLuong = g.Count()
        });

    foreach (var nhom in thongKe)
    {
        Console.WriteLine("Xếp loại: {0,-12} | Số lượng: {1,3}", nhom.XepLoai, nhom.SoLuong);
    }
}

double NhapSoThuc(string thongBao, double min, double max)
{
    double gtri;
    while (true)
    {
        Console.Write(thongBao);
        if (double.TryParse(Console.ReadLine(), out gtri) && gtri >= min && gtri <= max)
            return gtri;
        Console.WriteLine("=> Giá trị không hợp lệ, nhập lại (từ " + min + " đến " + max + ").");
    }
}