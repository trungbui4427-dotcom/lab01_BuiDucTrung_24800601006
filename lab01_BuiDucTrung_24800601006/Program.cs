Console.WriteLine("Chuong trinh nhap 3 so");
Console.WriteLine("nhap so a:");
int a = int.Parse(Console.ReadLine());
Console.WriteLine("nhap so b:");
int b = int.Parse(Console.ReadLine());
Console.WriteLine("nhap so c:");
int c = int.Parse(Console.ReadLine());
//tong 3 so
int sum = a + b + c;
//trung binh 3 so
float average = (float)sum / 3;
//tim so lon nhat va nho nhat
int max = Math.Max(a, Math.Max(b, c));
int min = Math.Min(a, Math.Min(b, c));

Console.WriteLine("Tong 3 so la: " + sum);
Console.WriteLine("Trung binh 3 so la: " + average);
Console.WriteLine("So lon nhat la: " + max);
Console.WriteLine("So nho nhat la: " + min);