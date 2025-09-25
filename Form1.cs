using System;
using System.Text;
using System.Windows.Forms;

namespace Second_IP_ISRPO
{
    public partial class Form1 : Form
    {
        private bool includeSpecial = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add(6);
            comboBox1.Items.Add(8);
            comboBox1.Items.Add(12);

            comboBox1.SelectedIndex = 0;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private string GeneratePassword(int length, bool includeSpecial)
        {
            string letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string digits = "0123456789";
            string specials = "!@#$%^&*()-_=+[]{};:,.<>/?";

            string allChars = letters + digits;
            if(includeSpecial) allChars += specials;

            StringBuilder sb = new StringBuilder();
            Random rnd = new Random();

            for (int i = 0; i < length; i++)
            {
                int index = rnd.Next(allChars.Length);
                sb.Append(allChars[index]);
            }

            return sb.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите длину пароля!");
                return;
            }

            int length = Convert.ToInt32(comboBox1.SelectedItem);
            textBox1.Text = GeneratePassword(length, includeSpecial);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                includeSpecial = true;
                checkBox2.Checked = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                includeSpecial = false;
                checkBox1.Checked = false; 
            }
        }
    }
}
