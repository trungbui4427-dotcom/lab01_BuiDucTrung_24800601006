using System;
using System.Collections.Generic;
using System.Text;

namespace bai02_quanlysinhvien
{
    internal class Student
    {
        public Student(string maSo, string hoTen, string khoa, double diemTB, string soDienThoai)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
        public string SoDienThoai { get; set; }
        public override string ToString()
        {
            return $"Mã số: {MaSo}, Họ tên: {HoTen}, Khoa: {Khoa}, Điểm TB: {DiemTB}, Số điện thoại: {SoDienThoai}";
        }
    }
}
