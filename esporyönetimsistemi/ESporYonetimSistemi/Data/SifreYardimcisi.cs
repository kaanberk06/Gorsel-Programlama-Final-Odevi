using System.Security.Cryptography;
using System.Text;

namespace ESporYonetimSistemi.Data
{
    public static class SifreYardimcisi
    {
        public static string Hashle(string sifre)
        {
            if (string.IsNullOrEmpty(sifre)) return string.Empty;
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(sifre));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (var b in bytes)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        public static bool Dogrula(string girilenSifre, string kayitliHash)
        {
            return Hashle(girilenSifre) == kayitliHash;
        }
    }
}
