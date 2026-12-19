using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OzenIletisim_Tools_CSharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bunifuImageButton1_Click(object sender, EventArgs e) //kapatma
        {
            this.Close();
            Application.Exit();
        }

        private void bunifuImageButton2_Click(object sender, EventArgs e) //küçültme
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void bunifuImageButton3_Click(object sender, EventArgs e) // Menü buton
        {
            if (panel2.Width==75)
            {
                panel2.Visible = false;
                panel2.Width = 428;
                PanelAnimator.ShowSync(panel2);
                LogoAnimator.ShowSync(logo);
            }
            else
            {
                LogoAnimator.HideSync(logo);
                panel2.Visible = false;
                panel2.Width = 75;
                PanelAnimator.ShowSync(panel2);
            }
        }

        private void bunifuFlatButton1_Click(object sender, EventArgs e) // menü anasayfa
        {
            anaSayfa1.BringToFront();
        }

        private void anaSayfa1_Load(object sender, EventArgs e)
        {

        }

        private void bunifuFlatButton2_Click(object sender, EventArgs e) // menü müşteri takip
        {
            musteritakip1.BringToFront();
        }

        private void bunifuFlatButton3_Click(object sender, EventArgs e) // Kontör yükle
        {
            System.Diagnostics.Process.Start("//www.cetkontor.net");
        }

        private void swtTema_OnValueChange(object sender, EventArgs e) // Tema değiştir 
        {
            //   header_panel_1.BackColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // header panel 
            //      panel2.BackColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // menü panel 

            //    this.BackColor = System.Drawing.ColorTranslator.FromHtml("#B3B4B7"); // Ana form rengi

            // Ana Sayfa
            //    bunifuFlatButton1.BackColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9");  // Arka plan rengi
            //      bunifuFlatButton1.OnHoverTextColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // İmleç üzeri text
            //      bunifuFlatButton1.Activecolor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // Aktif renk

            // Müşteri Takip
            //   bunifuFlatButton2.BackColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9");  // Arka plan rengi
            //   bunifuFlatButton2.OnHoverTextColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // İmleç üzeri text
            //       bunifuFlatButton2.Activecolor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // Aktif renk


            // Kontör 
            //  bunifuFlatButton3.BackColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // Arka plan rengi
            // bunifuFlatButton3.OnHoverTextColor = System.Drawing.ColorTranslator.FromHtml("#1B2029"); // İmleç üzeri text
            //   bunifuFlatButton3.Activecolor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // Aktif renk

            // Destek
            //  bunifuFlatButton4.BackColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9");  // Arka plan rengi
            //  bunifuFlatButton4.OnHoverTextColor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // İmleç üzeri text
            //  bunifuFlatButton4.Activecolor = System.Drawing.ColorTranslator.FromHtml("#3C7EF9"); // Aktif renk

            MessageBox.Show("Tema seçenekleri şu anda bakımdadır.","Bakım!");

        }
    }
}
