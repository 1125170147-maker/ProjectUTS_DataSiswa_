using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Bisa dibiarkan kosong jika label tidak memiliki fungsi saat diklik
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
                txtNIS.Text,
                txtNama.Text,
                txtKelas.Text,
                cmbJK.Text,
                dtpTanggal.Value.ToShortDateString()
            );
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Pilih data yang ingin dihapus!");
            }
        }

        private void btnBersih_Click(object sender, EventArgs e)
        {
            txtNIS.Clear();
            txtNama.Clear();
            txtKelas.Clear();
            cmbJK.SelectedIndex = -1;
            dtpTanggal.Value = DateTime.Now;
        }
    }
}