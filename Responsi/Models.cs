using System;
using System.Collections.Generic;
using System.Text;

namespace Responsi
{
    // Abstraksi
    public abstract class Developer
    {
        // Enkapsulasi
        private string _nama = "";
        private int _fitur;
        private int _bug;

        public int Id { get; set; }
        public int IdProyek { get; set; }

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama developer wajib diisi");
                _nama = value.Trim();
            }
        }

        public int FiturSelesai
        {
            get { return _fitur; }
            set
            {
                if (value < 0) throw new ArgumentException("Fitur selesai tidak boleh negatif");
                _fitur = value;
            }
        }

        public int JumlahBug
        {
            get { return _bug; }
            set
            {
                if (value < 0) throw new ArgumentException("Jumlah bug tidak boleh negatif");
                _bug = value;
            }
        }

        public abstract string Status { get; }
        public abstract double HitungSkor();
        public abstract decimal HitungGaji();

        public static Developer Create(string status)
        {
            if (status == "Fulltime") return new DeveloperFulltime();
            if (status == "Freelance") return new DeveloperFreelance();
            throw new ArgumentException("Status kontrak tidak dikenal: " + status);
        }
    }

    // Inheritance + Polimorfisme
    public class DeveloperFulltime : Developer
    {
        public override string Status => "Fulltime";

        public override double HitungSkor() => Math.Max(0, 10 * FiturSelesai - 5 * JumlahBug);

        public override decimal HitungGaji() => 5_000_000m + (decimal)HitungSkor() * 20_000m;
    }

    public class DeveloperFreelance : Developer
    {
        public override string Status => "Freelance";

        public override double HitungSkor()
        {
            if (FiturSelesai == 0) return 0;
            return Math.Max(0, 100 * (1 - (2.0 * JumlahBug) / (3.0 * FiturSelesai)));
        }

        public override decimal HitungGaji()
        {
            double skor = HitungSkor();
            decimal rate = skor >= 80 ? 500_000m : skor >= 50 ? 400_000m : 250_000m;
            return rate * FiturSelesai;
        }
    }
}
