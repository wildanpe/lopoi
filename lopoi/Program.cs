Imageprocessor imageprocessor = new Imageprocessor();

imageprocessor.Resize(-5);
imageprocessor.Resize(80);
imageprocessor.Resize(100);
imageprocessor.Resize(200);
imageprocessor.Resize(400, 600);
imageprocessor.Resize("A4");
class Imageprocessor
{
    public void Resize(int persen)
    {
        if (persen <= 0)
        {
            Console.WriteLine("eror tidak boleh nol ataau negatif");
        }
        else if (persen < 100)
        {
            Console.WriteLine($"mengecilkan sebesar {persen}%");
        }
        else if (persen > 100)
        {
            Console.WriteLine($"memper besar gamabar{persen}%");
        }
        else
        {
            Console.WriteLine("ukuran tetap (100%) tidak ada perubahan");
        }
    }
    public void Resize(int panjang, int lebar)
    {
        Console.WriteLine($"mengubah ukuran gamabar menjadi {panjang}px x {lebar}px ");
    }

    public void Resize(string ukurankertas)
    {
        Console.WriteLine($"menyesuaikan ke format kertas {ukurankertas}");
    }
}
