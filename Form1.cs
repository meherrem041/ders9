using System.Diagnostics.Eventing.Reader;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int count1 = 1;
            int count5 = 1;
            int count10 = 1;
            int count20 = 1;
            int count50 = 1;
            int count100 = 1;
            int count200 = 1;
            int count500 = 1;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            pictureBox7.Visible = false;
            pictureBox8.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
            label9.Visible = false;
            label10.Visible = false;
            int money = Convert.ToInt32(textBox1.Text);
            while (money > 0)
            {
                if (money >= 500)
                {
                    money -= 500;
                    pictureBox7.Visible = true;
                    label10.Text = count500++.ToString();
                    label10.Visible = true;

                }
                else if (money >= 200)
                {
                    money -= 200;
                    pictureBox8.Visible = true;
                    label6.Text = count200++.ToString();
                    label6.Visible = true;
                }
                else if(money >= 100)
                {
                    money -= 100;
                    pictureBox5.Visible = true;
                    label9.Text = count100++.ToString();
                    label9.Visible = true;
                }
                else if (money >= 50)
                {
                    money -= 50;
                    pictureBox6.Visible = true;
                    label5.Text = count50++.ToString();
                    label5.Visible = true;
                }
                else if (money >= 20)
                {
                    money -= 20;
                    pictureBox3.Visible = true;
                    label8.Text = count20++.ToString();
                    label8.Visible = true;
                }
                else if (money >= 10)
                {
                    money -= 10;
                    pictureBox4.Visible = true;
                    label4.Text = count10++.ToString();
                    label4.Visible = true;
                }
                else if (money >= 5)
                {
                    money -= 5;
                    pictureBox2.Visible = true;
                    label7.Text = count5++.ToString();
                    label7.Visible = true;
                }
                else if (money >= 1)
                {
                    money -= 1;
                    pictureBox1.Visible = true;
                    label3.Text = count1++.ToString();
                    label3.Visible = true;
                }
            }
        }
    }
}
