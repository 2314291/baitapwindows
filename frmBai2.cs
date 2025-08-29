using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWinform
{
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cbbTenHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            var stt = cbbTenHang.SelectedIndex;
            switch(stt)
            {
                case 0:
                    txbDonGia.Text = "100000";
                    break;
                case 1:
                    txbDonGia.Text = "2000000";
                    break;
                case 2:
                    txbDonGia.Text = "150000";
                    break;
            }
        }

        private void btnTinhtien_Click(object sender, EventArgs e)
        {
            int donGia = int.Parse(txbDonGia.Text);
            int soLuong = int.Parse(txbSoluong.Text);
            double thanhtien = donGia * soLuong;
            if(rdChuyenKhoan.Checked)
            
                thanhtien = donGia * soLuong * 0.95;
          
            label5.Text = thanhtien.ToString(); 
        }

        private void rdChuyenKhoan_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
