using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorClient.CalculatorService;

namespace CalculatorClient
{
    public partial class Form1 : Form
    {
        private CalculatorWsImplClient client = new CalculatorWsImplClient();

        public Form1()
        {
            InitializeComponent();
        }

        private bool GetInputs(out int n1, out int n2)
        {
            n1 = 0; n2 = 0;
            if (!int.TryParse(txtNum1.Text, out n1) ||
                !int.TryParse(txtNum2.Text, out n2))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ",
                                "Lỗi nhập liệu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!GetInputs(out int n1, out int n2)) return;
            txtResult.Text = client.add(n1, n2).ToString();
        }
        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (!GetInputs(out int n1, out int n2)) return;
            txtResult.Text = client.subtract(n1, n2).ToString();
        }
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (!GetInputs(out int n1, out int n2)) return;
            txtResult.Text = client.multiply(n1, n2).ToString();
        }
        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (!GetInputs(out int n1, out int n2)) return;
            if (n2 == 0)
            {
                MessageBox.Show("Không thể thực hiện phép chia cho số 0",
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }
            txtResult.Text = client.divide(n1, n2).ToString();
        }

  
    }
}
