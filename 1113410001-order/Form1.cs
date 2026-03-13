using System.Diagnostics.Eventing.Reader;

namespace _1113410001_order
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult UserReturn;
            if (textBox1.Text == "漢堡")
            {
                UserReturn = MessageBox.Show("漢堡賣完了!要不要試試看薯條?", "漢堡賣完了!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            }
            else if (textBox1.Text == "")
            {
                UserReturn = MessageBox.Show("請輸入餐點名稱!", "請輸入正確的資訊", MessageBoxButtons.CancelTryContinue, MessageBoxIcon.Warning);
            }
            else
            {
                UserReturn = MessageBox.Show("好的，正在為您準備：" + textBox1.Text, "訂單確認", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
