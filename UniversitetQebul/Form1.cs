namespace UniversitetQebul
{
    public partial class Form1 : Form
    {
        // Bütün tələbələr bu siyahıda saxlanılır
        private List<Telebe> telebeler = new List<Telebe>();
        // Cədvəldə seçilmiş tələbə (seçim yoxdursa null)
        private Telebe? secilen = null;

        public Form1()
        {
            InitializeComponent();
            dtpDogum.MaxDate = DateTime.Today;
            Temizle();
        }

        private void btnElaveEt_Click(object? sender, EventArgs e)
        {
            if (!XanalarDoludur()) return;
            Telebe yeni = new Telebe();
            FormdanOxu(yeni);
            if (TekrarVar(yeni, null)) return;
            telebeler.Add(yeni);
            Temizle();
            Goster(telebeler);
        }

        private void btnYenile_Click(object? sender, EventArgs e)
        {
            if (secilen == null)
            {
                MessageBox.Show("Əvvəlcə cədvəldən tələbə seçin.");
                return;
            }
            if (!XanalarDoludur()) return;
            // Əvvəlcə müvəqqəti obyektlə təkrarı yoxlayırıq
            Telebe yoxlama = new Telebe();
            FormdanOxu(yoxlama);
            if (TekrarVar(yoxlama, secilen)) return;
            FormdanOxu(secilen);
            Temizle();
            Goster(telebeler);
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (secilen == null)
            {
                MessageBox.Show("Əvvəlcə cədvəldən tələbə seçin.");
                return;
            }
            DialogResult cavab = MessageBox.Show("Tələbə silinsin?", "Təsdiq", MessageBoxButtons.YesNo);
            if (cavab == DialogResult.Yes)
            {
                telebeler.Remove(secilen);
                Temizle();
                Goster(telebeler);
            }
        }

        private void btnAxtar_Click(object? sender, EventArgs e)
        {
            string soz = txtAxtar.Text.Trim();
            List<Telebe> tapilanlar = new List<Telebe>();
            foreach (Telebe t in telebeler)
            {
                string tamAd = t.Ad + " " + t.Soyad;
                if (tamAd.Contains(soz, StringComparison.CurrentCultureIgnoreCase))
                    tapilanlar.Add(t);
            }
            Temizle();
            Goster(tapilanlar);
            if (tapilanlar.Count == 0) MessageBox.Show("Tələbə tapılmadı.");
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            Temizle();
            txtAxtar.Clear();
            Goster(telebeler);
        }

        private void dgvTelebeler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // başlığa klik edilib
            secilen = (Telebe)dgvTelebeler.Rows[e.RowIndex].Tag!;
            txtAd.Text = secilen.Ad;
            txtSoyad.Text = secilen.Soyad;
            txtAtaAdi.Text = secilen.AtaAdi;
            dtpDogum.Value = secilen.DogumTarixi;
            cmbCins.Text = secilen.Cins;
            txtTelefon.Text = secilen.Telefon;
            nudBal.Value = secilen.Bal;
            cmbIxtisas.Text = secilen.Ixtisas;
            StatusGoster();
        }

        private void nudBal_ValueChanged(object? sender, EventArgs e)
        {
            StatusGoster();
        }

        // Bala görə "Qəbul olundu" və ya "Qəbul olunmadı" qaytarır
        private string Status(decimal bal)
        {
            if (bal >= Telebe.KecidBali) return "Qəbul olundu";
            return "Qəbul olunmadı";
        }

        private void StatusGoster()
        {
            lblStatus.Text = Status(nudBal.Value);
            lblStatus.ForeColor = nudBal.Value >= Telebe.KecidBali ? Color.Green : Color.Firebrick;
        }

        private bool XanalarDoludur()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtAtaAdi.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                cmbCins.SelectedIndex == -1 || cmbIxtisas.SelectedIndex == -1)
            {
                MessageBox.Show("* ilə işarələnmiş bütün xanaları doldurun.", "Xəbərdarlıq");
                return false;
            }
            return true;
        }

        // Formdakı məlumatları tələbə obyektinə yazır
        private void FormdanOxu(Telebe t)
        {
            t.Ad = txtAd.Text.Trim();
            t.Soyad = txtSoyad.Text.Trim();
            t.AtaAdi = txtAtaAdi.Text.Trim();
            t.DogumTarixi = dtpDogum.Value.Date;
            t.Cins = cmbCins.Text;
            t.Telefon = txtTelefon.Text.Trim();
            t.Bal = nudBal.Value;
            t.Ixtisas = cmbIxtisas.Text;
        }

        // Ad, soyad, ata adı və doğum tarixi eynidirsə, təkrardır
        private bool TekrarVar(Telebe yeni, Telebe? nezereAlma)
        {
            foreach (Telebe t in telebeler)
            {
                if (t != nezereAlma &&
                    string.Equals(t.Ad, yeni.Ad, StringComparison.CurrentCultureIgnoreCase) &&
                    string.Equals(t.Soyad, yeni.Soyad, StringComparison.CurrentCultureIgnoreCase) &&
                    string.Equals(t.AtaAdi, yeni.AtaAdi, StringComparison.CurrentCultureIgnoreCase) &&
                    t.DogumTarixi == yeni.DogumTarixi)
                {
                    MessageBox.Show("Bu tələbə artıq əlavə edilib.", "Xəbərdarlıq");
                    return true;
                }
            }
            return false;
        }

        // Verilən siyahını cədvəldə göstərir
        private void Goster(List<Telebe> siyahi)
        {
            dgvTelebeler.Rows.Clear();
            foreach (Telebe t in siyahi)
            {
                int i = dgvTelebeler.Rows.Add(t.Ad, t.Soyad, t.AtaAdi, t.DogumTarixi.ToShortDateString(),
                    t.Cins, t.Telefon, t.Bal, t.Ixtisas, Status(t.Bal));
                dgvTelebeler.Rows[i].Tag = t; // sətri tələbə ilə əlaqələndirir
            }
            dgvTelebeler.ClearSelection();
        }

        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtAtaAdi.Clear();
            txtTelefon.Clear();
            dtpDogum.Value = DateTime.Today;
            cmbCins.SelectedIndex = -1;
            cmbIxtisas.SelectedIndex = -1;
            nudBal.Value = 0;
            secilen = null;
            dgvTelebeler.ClearSelection();
            StatusGoster();
        }
    }
}
