imageProcessor imageProcessor = new imageProcessor();

imageProcessor.Resize(-20);
imageProcessor.Resize(67);
imageProcessor.Resize(211);
imageProcessor.Resize(100);
imageProcessor.Resize(500, 700);
imageProcessor.Resize("A4");

class imageProcessor
{
    public void Resize(int persen)
    {
        if (persen <= 0)
        {
            Console.WriteLine("Error! Persentase tidak boleh nol atau negatif");
        }
        else if (persen <= 100)
        {
            Console.WriteLine($"Mengecilkan gambar sebesar {persen}%");
        }
        else if (persen > 100)
        {
            Console.WriteLine($"Memperbesar gambar sebesar {persen}%");
        }
        else
        {
            Console.WriteLine("Ukuran tetap (100%)! Tidak ada perubahan!");
        }
    }
    public void Resize(int lebar, int tinggi)
    {
        Console.WriteLine($"Mengubah ukuran gambar menjadi {lebar} px X {tinggi}");
    }

    public void Resize(string ukuranKertas)
    {
        Console.WriteLine($"Menyesuaikan ke format kertas {ukuranKertas}");
    }
}