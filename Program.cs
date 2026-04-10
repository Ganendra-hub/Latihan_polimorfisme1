class ImageProcessor
{
    public void Resize(int persen)
    {
        if (persen == 0)
        {
            Console.Write("Error! Persentase tidak boleh nol atau negatif");
        }
    else if (persen < 100)
        {
            Console.WriteLine($"mengecilkan gambar sebesar {persen}%");
        }
    else if (persen > 1000)
        {
            Console.WriteLine($"memperbesar gambar sebesar {persen}%");
        }
    else
        {
            Console.WriteLine("Ukuran tetap (100%) Tidak ada perubahan");
        }
    }
}

