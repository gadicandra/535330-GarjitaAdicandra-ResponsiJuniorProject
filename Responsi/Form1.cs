using System.Data;
using static System.Windows.Forms.DataFormats;

namespace Responsi
{
    public partial class Form1 : Form
    {
        private DataTable devTable = new DataTable();
        private DataTable proyekTable = new DataTable();
        private int selectedId = 0;

        public Form1()
        {
            InitializeComponent();
            cbStatus.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                proyekTable = Db.Query("SELECT * FROM proyek ORDER BY id_proyek");
                dgvDeveloper.DataSource = proyekTable;

                cbProyek.DataSource = Db.Query("SELECT id_proyek, nama_proyek FROM proyek ORDER BY id_proyek");
                cbProyek.DisplayMember = "nama_proyek";
                cbProyek.ValueMember = "id_proyek";
                cbProyek.SelectedIndex = -1;

                devTable = Db.Query("SELECT * FROM dev_select()");
                devTable.Columns.Add("skor", typeof(double));
                devTable.Columns.Add("gaji", typeof(decimal));
                foreach (DataRow r in devTable.Rows)
                {
                    Developer d = ToDeveloper(r);
                    r["skor"] = Math.Round(d.HitungSkor(), 2);
                    r["gaji"] = d.HitungGaji();
                }
                dgvDeveloper.DataSource = devTable;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }

        private static Developer ToDeveloper(DataRow r)
        {
            Developer d = Developer.Create(r["status_kontrak"].ToString()!);
            d.Id = Convert.ToInt32(r["id_dev"]);
            d.Nama = r["nama_dev"].ToString()!;
            d.IdProyek = Convert.ToInt32(r["id_proyek"]);
            d.FiturSelesai = Convert.ToInt32(r["fitur_selesai"]);
            d.JumlahBug = Convert.ToInt32(r["jumlah_bug"]);
            return d;
        }

        private Developer FromInput(int id)
        {
            if (cbStatus.SelectedItem == null) throw new ArgumentException("Pilih status kontrak");
            if (cbProyek.SelectedValue == null) throw new ArgumentException("Pilih proyek");
            if (!int.TryParse(txtFitur.Text, out int fitur)) throw new ArgumentException("Fitur selesai harus angka");
            if (!int.TryParse(txtBug.Text, out int bug)) throw new ArgumentException("Jumlah bug harus angka");

            Developer d = Developer.Create(cbStatus.SelectedItem.ToString()!);
            d.Id = id;
            d.Nama = txtNama.Text;
            d.IdProyek = Convert.ToInt32(cbProyek.SelectedValue);
            d.FiturSelesai = fitur;
            d.JumlahBug = bug;
            return d;
        }

        private bool BudgetCukup(Developer baru)
        {
            decimal budget = 0;
            foreach (DataRow p in proyekTable.Rows)
                if (Convert.ToInt32(p["id_proyek"]) == baru.IdProyek)
                    budget = Convert.ToDecimal(p["budget"]);

            decimal total = baru.HitungGaji();
            foreach (DataRow r in devTable.Rows)
                if (Convert.ToInt32(r["id_proyek"]) == baru.IdProyek && Convert.ToInt32(r["id_dev"]) != baru.Id)
                    total += Convert.ToDecimal(r["gaji"]);

            return total <= budget;
        }

        private void Run(Func<string> aksi)
        {
            try
            {
                MessageBox.Show(aksi());
                LoadData();
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }

        private void btnInsert_Click(object sender, EventArgs e) => Run(() =>
        {
            Developer d = FromInput(0);
            if (!BudgetCukup(d)) return "Gagal: Under Budget (total gaji melebihi budget proyek)";
            int ok = Db.Exec("SELECT dev_insert(@nama, @proyek, @status, @fitur, @bug)",
                ("nama", d.Nama), ("proyek", d.IdProyek), ("status", d.Status),
                ("fitur", d.FiturSelesai), ("bug", d.JumlahBug));
            return ok == 1 ? "Data berhasil ditambahkan" : "Gagal menambahkan data";
        });

        private void btnUpdate_Click(object sender, EventArgs e) => Run(() =>
        {
            if (selectedId == 0) return "Pilih baris yang mau diupdate dulu";
            Developer d = FromInput(selectedId);
            if (!BudgetCukup(d)) return "Gagal: Under Budget (total gaji melebihi budget proyek)";
            int ok = Db.Exec("SELECT dev_update(@id, @nama, @proyek, @status, @fitur, @bug)",
                ("id", d.Id), ("nama", d.Nama), ("proyek", d.IdProyek), ("status", d.Status),
                ("fitur", d.FiturSelesai), ("bug", d.JumlahBug));
            return ok == 1 ? "Data berhasil diupdate" : "Data tidak ditemukan";
        });

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Pilih baris yang mau dihapus dulu"); return; }
            if (MessageBox.Show("Yakin hapus data ini?", "Konfirmasi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            Run(() => Db.Exec("SELECT dev_delete(@id)", ("id", selectedId)) == 1
                ? "Data berhasil dihapus" : "Data tidak ditemukan");
        }

        private void dgvDeveloper_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvDeveloper.Rows[e.RowIndex];
            if (row.IsNewRow) return;
            selectedId = Convert.ToInt32(row.Cells["id_dev"].Value);
            txtNama.Text = row.Cells["nama_dev"].Value?.ToString();
            cbProyek.SelectedValue = row.Cells["id_proyek"].Value!;
            cbStatus.SelectedItem = row.Cells["status_kontrak"].Value?.ToString();
            txtFitur.Text = row.Cells["fitur_selesai"].Value?.ToString();
            txtBug.Text = row.Cells["jumlah_bug"].Value?.ToString();
            lblSelected.Text = "Terpilih: ID " + selectedId;
        }

        private void ClearForm()
        {
            selectedId = 0;
            txtNama.Clear(); txtFitur.Clear(); txtBug.Clear();
            cbProyek.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;
            lblSelected.Text = "Terpilih: -";
        }
    }
}
