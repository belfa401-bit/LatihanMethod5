using System.ComponentModel.Design;
using System.Threading.Channels;
string Pilihan, Ulang;
decimal Hasil;

decimal KonversiSuhu(decimal celcius)
{
    return 1.8m * celcius + 32;
}

decimal KonversiJarak(decimal Km)
{
    return Km * 0.62m;
}

decimal KonversiMataUang(decimal idr, decimal rate = 16000)
{
    return idr / rate;
}

while (true)
{
    Console.Clear();

    Console.WriteLine("Smart Unit Converter");
    Console.WriteLine("[1] Konversi Celcius - Fahrenheit");
    Console.WriteLine("[2] Konversi Kilometer - Miles");
    Console.WriteLine("[3] Konversi IDR - USD");
    Console.WriteLine("[4] Exit");
    Console.WriteLine("Pilihan Anda: ");
    Pilihan = Console.ReadLine();

    if (Pilihan == "1")
    {
        Console.WriteLine("Masukkan Suhu Celcius: ");
        decimal celcius = decimal.Parse(Console.ReadLine());

        Hasil = KonversiSuhu(celcius);
        Console.WriteLine($"Hasil: {Hasil} F");
    }
    else if (Pilihan == "2")
    {
        Console.Write("Masukkan Kilometer: ");
        decimal km = decimal.Parse(Console.ReadLine());

        Hasil = KonversiJarak(km);
        Console.WriteLine($"Hasil: {Hasil} Miles");
    }
    else if (Pilihan == "3")
    {
        Console.Write("Masukkan IDR: ");
        decimal IDR = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Nilai Rate Saat Ini Rp 16000. Tekan 'Y' Jika Ingin Mengubah Rate: ");
        Pilihan = Console.ReadLine();
        if (Pilihan.ToUpper() == "Y")
        {
            Console.Write("Rate Yang Diinginkan: Rp ");
            decimal rate = decimal.Parse(Console.ReadLine());

            Hasil = KonversiMataUang(IDR, rate);
        }
        else

            Hasil = KonversiMataUang(IDR);
        Console.WriteLine($"Hasil: {Hasil} USD");
    }
    else if (Pilihan == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Pilihan Invalid");
    }

    Console.ReadLine();
}
