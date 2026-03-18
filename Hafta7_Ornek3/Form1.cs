namespace Hafta7_Ornek3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void renkDegistir(int kod)
        {

            if (kod == 1)
                panel1.BackColor = Color.Red;
            else if (kod == 2)
                panel1.BackColor = Color.Blue;
            else if (kod == 3)
                panel1.BackColor = Color.Green;
        }
        private void rbKirmizi_CheckedChanged(object sender, EventArgs e)
        {
            if (rbKirmizi.Checked)
                renkDegistir(1);

        }

        private void rbMavi_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMavi.Checked)
                renkDegistir(2);
        }

        private void rbYesil_CheckedChanged(object sender, EventArgs e)
        {
            if (rbYesil.Checked)
                renkDegistir(3);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string seciliolanlar = "";
            if (rbYesil.Checked)
                seciliolanlar+= rbYesil.Text + " ";
            listBox1.Items.Add(textBox1.Text+seciliolanlar);
            textBox1.Text = "";
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
                listBox1.Items.Add(checkBox3.Text);
               
        }
        private void silMetodu(string silinecek)
        {
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                if (listBox1.Items[i].ToString() == silinecek)
                {
                    listBox1.Items.RemoveAt(i);
                    break;
                }
            }
        }
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked) 
                listBox1.Items.Add(checkBox4.Text);
            else
                silMetodu(checkBox4.Text);

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
                listBox1.Items.Add(checkBox5.Text);
        }
    }
}
