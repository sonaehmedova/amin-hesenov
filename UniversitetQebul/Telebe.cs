namespace UniversitetQebul
{
    public class Telebe
    {
        // Keçid balını dəyişmək üçün yalnız bu rəqəmi dəyişin
        public const int KecidBali = 200;

        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string AtaAdi { get; set; } = "";
        public DateTime DogumTarixi { get; set; }
        public string Cins { get; set; } = "";
        public string Telefon { get; set; } = "";
        public decimal Bal { get; set; }
        public string Ixtisas { get; set; } = "";
    }
}
