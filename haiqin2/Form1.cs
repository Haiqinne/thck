using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace haiqin2
{
    public partial class Form1 : Form
    {
        HttpClient client = new HttpClient();
        public Form1()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("http://192.168.0.105/apisv/api/");
        }
        private async Task getalldata()
        {
            HttpResponseMessage respone = await client.GetAsync("getall");
            string js = await respone.Content.ReadAsStringAsync();
            List<SV> data_getall = JsonConvert.DeserializeObject<List<SV>>(js);
            dgvData.DataSource = data_getall;
            cbxlop.DataSource = data_getall.Select(x => x.Lop).Distinct().ToList();
            dgvData.ReadOnly = true;
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            await getalldata();
        }

        private async void btnadd_Click(object sender, EventArgs e)
        {
            SV new_sv = new SV
            {
               MaSV = txtmasv.Text,
                HoTen = txthoten.Text,
                Lop = cbxlop.Text,
                DiemTB = float.Parse(txtdiemtb.Text),
            };
            string js = JsonConvert.SerializeObject(new_sv, Formatting.Indented);
            var send = new StringContent(js, UnicodeEncoding.UTF8 ,"application/json");
            HttpResponseMessage respone = await client.PostAsync("post", send);
            MessageBox.Show(await respone.Content.ReadAsStringAsync(), "Thong bao");
            await getalldata();
        }

        private async void btnsua_Click(object sender, EventArgs e)
        {
            SV new_sv = new SV
            {
                MaSV = txtmasv.Text,
                HoTen = txthoten.Text,
                Lop = cbxlop.Text,
                DiemTB = float.Parse(txtdiemtb.Text),
            };
            string js = JsonConvert.SerializeObject(new_sv, Formatting.Indented);
            var send = new StringContent(js, UnicodeEncoding.UTF8, "application/json");
            HttpResponseMessage respone = await client.PutAsync("put", send);
            MessageBox.Show(await respone.Content.ReadAsStringAsync(), "Thong bao");
            await getalldata();
        }

        private void CeiClick(object sender, DataGridViewCellEventArgs e)
        {
            SV choose = (SV)dgvData.CurrentRow.DataBoundItem;
            txtmasv.Text = choose.MaSV;
            txthoten.Text = choose.HoTen;
            txtdiemtb.Text = choose.DiemTB.ToString();
            cbxlop.Text = choose.Lop;
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            string id = txtmasv.Text;
           DialogResult d = MessageBox.Show($"ban co chac muon xoa sinh vien co ma la  {id} khong",
               "xac nhan", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                HttpResponseMessage respone = await client.DeleteAsync($"delete/{id}");
                MessageBox.Show(await respone.Content.ReadAsStringAsync(), "Thong bao");
                await getalldata();
            }
        }
    }
}
