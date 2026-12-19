using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OzenIletisim_Tools_CSharp
{
    public partial class musteritakip : UserControl
    {
        public musteritakip()
        {
            InitializeComponent();

        }

        //sql baglantısı
        SqlConnection baglan = new SqlConnection("Data Source=USER\\SQLEXPRESS01;Initial Catalog=musteritakip;Integrated Security=True");


        //global alan
        private void verilerigörüntüle()
        {
            listView1.Items.Clear();
            baglan.Open();
            SqlCommand komut = new SqlCommand("Select *From musteriler", baglan);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = oku["id"].ToString();
                ekle.SubItems.Add(oku["isim"].ToString());
                ekle.SubItems.Add(oku["soyisim"].ToString());
                ekle.SubItems.Add(oku["cihaz"].ToString());
                ekle.SubItems.Add(oku["arıza"].ToString());
                ekle.SubItems.Add(oku["tarih"].ToString());
                ekle.SubItems.Add(oku["durum"].ToString());

                listView1.Items.Add(ekle);
            }
            baglan.Close();
        }



        //form ayarları
        private void musteritakip_Load(object sender, EventArgs e)
        {
            verilerigörüntüle();
        }





        //kaydet
        private void bunifuFlatButton1_Click(object sender, EventArgs e)
        {
            baglan.Open();
            SqlCommand komut = new SqlCommand("Insert into musteriler (id,isim,soyisim,cihaz,arıza,tarih,durum) Values (@id,@isim,@soyisim,@cihaz,@arıza,@tarih,@durum) ", baglan);
            komut.Parameters.AddWithValue("@durum", comboBox1.Text);
            komut.Parameters.AddWithValue("@id", bunifuMaterialTextbox1.Text);
            komut.Parameters.AddWithValue("@isim", bunifuMaterialTextbox2.Text);
            komut.Parameters.AddWithValue("@soyisim", bunifuMaterialTextbox3.Text);
            komut.Parameters.AddWithValue("@cihaz", bunifuMaterialTextbox4.Text);
            komut.Parameters.AddWithValue("@arıza", bunifuMaterialTextbox5.Text);
            komut.Parameters.AddWithValue("@tarih", bunifuMaterialTextbox6.Text);

            komut.ExecuteNonQuery();
            baglan.Close();
            verilerigörüntüle();
        }

        int id = 0;

        //dobule click
        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            id = int.Parse(listView1.SelectedItems[0].SubItems[0].Text);
            bunifuMaterialTextbox1.Text = listView1.SelectedItems[0].SubItems[0].Text;
            bunifuMaterialTextbox2.Text = listView1.SelectedItems[0].SubItems[1].Text;
            bunifuMaterialTextbox3.Text = listView1.SelectedItems[0].SubItems[2].Text;
            bunifuMaterialTextbox4.Text = listView1.SelectedItems[0].SubItems[3].Text;
            bunifuMaterialTextbox5.Text = listView1.SelectedItems[0].SubItems[4].Text;
            bunifuMaterialTextbox6.Text = listView1.SelectedItems[0].SubItems[5].Text;
            comboBox1.Text = listView1.SelectedItems[0].SubItems[6].Text;

        }

        //güncelleme
        private void bunifuFlatButton2_Click(object sender, EventArgs e)
        {
            baglan.Open();
            SqlCommand komut = new SqlCommand(" Update musteriler set id='" + bunifuMaterialTextbox1.Text.ToString() + "',isim='" + bunifuMaterialTextbox2.Text.ToString() + "',soyisim='" + bunifuMaterialTextbox3.Text.ToString() + "',cihaz='" + bunifuMaterialTextbox4.Text.ToString() + "',arıza='" + bunifuMaterialTextbox5.Text.ToString() + "',tarih='" + bunifuMaterialTextbox6.Text.ToString() + "',durum='" + comboBox1.Text.ToString() + "' where id=(" + id + ")", baglan);
            komut.ExecuteNonQuery();
            baglan.Close();
            verilerigörüntüle();
        }


        //silme
        private void bunifuFlatButton3_Click(object sender, EventArgs e)
        {
            baglan.Open();
            SqlCommand komut = new SqlCommand("Delete From musteriler where id = (" + id + ")", baglan);
            komut.ExecuteNonQuery();
            baglan.Close();
            verilerigörüntüle();

        }

    }
}





// Data Source=USER\SQLEXPRESS01;Initial Catalog=musteritakip;Integrated Security=True

