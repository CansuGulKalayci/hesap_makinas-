using System.Data;
using System.Globalization;

namespace HesapMakinesi
{
    public partial class Form1 : Form
    {
        string ifade = "";                  // ekrandaki işlem, örn. "12+3*4"
        bool sonucGosteriliyor = false;     // "=" ye basıldıktan hemen sonra true

        public Form1()
        {
            InitializeComponent();
            lstGecmis.Visible = false;      // geçmiş listesi başta gizli, H tuşuyla açılır
        }

        // ---------- Yardımcı metotlar ----------

        void EkraniGuncelle() => txtEkran.Text = ifade;

        bool SonKarakterOperatorMu() => ifade.Length > 0 && "+-*/".Contains(ifade[^1]);

        // "=" ye basıldıktan sonra yeni bir rakama basılırsa sonucun yanına yazmak yerine baştan başla
        void SonucuTemizle()
        {
            if (sonucGosteriliyor)
            {
                ifade = "";
                sonucGosteriliyor = false;
            }
        }

        void Hata(string mesaj)
        {
            txtEkran.Text = mesaj;
            ifade = "";
            sonucGosteriliyor = false;
        }

        // ---------- Tuşlar ----------

        // 0-9 tuşlarının hepsi bu metodu kullanır; hangi rakam olduğunu tuşun yazısından alırız
        void Rakam_Click(object sender, EventArgs e)
        {
            SonucuTemizle();
            ifade += ((Button)sender).Text;
            EkraniGuncelle();
        }

        // + - * / tuşlarının hepsi bu metodu kullanır
        void Islem_Click(object sender, EventArgs e)
        {
            string islem = ((Button)sender).Text;
            sonucGosteriliyor = false;

            if (ifade == "-") return;                    // sadece eksi varken başka işlem eklenmez
            if (ifade == "" && islem != "-") return;     // boşken sadece eksi (negatif sayı) yazılabilir

            if (SonKarakterOperatorMu())
                ifade = ifade[..^1] + islem;             // arka arkaya operatör: sonuncusu geçerli olur
            else
                ifade += islem;

            EkraniGuncelle();
        }

        void btnNokta_Click(object sender, EventArgs e)
        {
            SonucuTemizle();

            string sonSayi = ifade.Split('+', '-', '*', '/').Last();   // yazılmakta olan sayı
            if (sonSayi.Contains('.')) return;                         // bir sayıda iki nokta olmaz

            ifade += sonSayi == "" ? "0." : ".";
            EkraniGuncelle();
        }

        void btnSil_Click(object sender, EventArgs e)
        {
            if (ifade.Length > 0)
            {
                ifade = ifade[..^1];
                sonucGosteriliyor = false;
                EkraniGuncelle();
            }
        }

        void btnC_Click(object sender, EventArgs e)
        {
            ifade = "";
            sonucGosteriliyor = false;
            EkraniGuncelle();
        }

        void btnesittir_Click(object sender, EventArgs e)
        {
            if (sonucGosteriliyor || ifade == "" || SonKarakterOperatorMu()) return;     // eksik işlem hesaplanmaz

            try
            {
                double sonuc = Convert.ToDouble(new DataTable().Compute(ifade, null));

                if (double.IsInfinity(sonuc) || double.IsNaN(sonuc))
                {
                    Hata("Sıfıra bölünemez");
                    return;
                }

                // Noktalı yazıyoruz (Türkçe sistemde virgül yazılırsa sonraki işlem bozulur)
                string sonucMetni = Math.Round(sonuc, 10).ToString("0.##########", CultureInfo.InvariantCulture);

                lstGecmis.Items.Add(ifade + " = " + sonucMetni);
                ifade = sonucMetni;              // sonuçla devam edebilmek için
                sonucGosteriliyor = true;
                EkraniGuncelle();
            }
            catch (DivideByZeroException)
            {
                Hata("Sıfıra bölünemez");
            }
            catch
            {
                Hata("Hata");
            }
        }

        void btnGecmis_Click(object sender, EventArgs e)
        {
            lstGecmis.Visible = !lstGecmis.Visible;
            lstGecmis.BringToFront();
        }
    }
}
