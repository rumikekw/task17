namespace task17
{
    public partial class Form1 : Form
    {
        bool xNovbesidir = true;
        int gedisSayi = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void OyunDüyməsi_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Text != "")
                return;

            if (xNovbesidir)
            {
                btn.Text = "X";
                label2.Text = "O";
            }
            else
            {
                btn.Text = "O";
                label2.Text = "X";
            }

            xNovbesidir = !xNovbesidir;
            gedisSayi++;

            QalibiYoxla();
        }
        private void QalibiYoxla()
        {
            Button[,] kombinasiyalar = new Button[,]
            {
                { button1, button2, button3 },
                { button4, button5, button6 },
                { button7, button8, button9 },
                { button1, button4, button7 },
                { button2, button5, button8 },
                { button3, button6, button9 },
                { button1, button5, button9 },
                { button3, button5, button7 }
            };

            for (int i = 0; i < 8; i++)
            {
                Button b1 = kombinasiyalar[i, 0];
                Button b2 = kombinasiyalar[i, 1];
                Button b3 = kombinasiyalar[i, 2];

                if (b1.Text != "" && b1.Text == b2.Text && b2.Text == b3.Text)
                {
                    b1.BackColor = Color.Cyan;
                    b2.BackColor = Color.Cyan;
                    b3.BackColor = Color.Cyan;

                    MessageBox.Show(b1.Text + " qalib");
                    OyunTaxtasiniKilidle();
                    return;
                }
            }

            if (gedisSayi == 9)
            {
                MessageBox.Show("Heç-heçə!");
            }
        }

        private void OyunTaxtasiniKilidle()
        {
            Button[] duymeler = { button1, button2, button3, button4, button5, button6, button7, button8, button9 };
            foreach (Button b in duymeler)
            {
                b.Enabled = false;
            }
        }


        private void OyunDuymesi_Click(object sender, EventArgs e)
        {
            xNovbesidir = true;
            gedisSayi = 0;
            label2.Text = "X";

            Button[] duymeler = { button1, button2, button3, button4, button5, button6, button7, button8, button9 };
            foreach (Button b in duymeler)
            {
                b.Enabled = true;
                b.Text = "";
                b.BackColor = Color.White;
            }
        }
    }
}
