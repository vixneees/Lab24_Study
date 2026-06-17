using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab24
{
    public partial class Form1 : Form
    {
        Thread thread1;
        Thread thread2;
        Thread thread3;

        public Form1()
        {
            InitializeComponent();

            thread1 = new Thread(new ThreadStart(Method1));
            thread2 = new Thread(new ThreadStart(Method2));
            thread3 = new Thread(new ThreadStart(Method3));
        }

        private void Method1()
        {
            try
            {
                Three_WAY cipher = new Three_WAY();

                string result =
                    cipher.Encrypt(textBox1.Text);

                richTextBox1.Invoke((MethodInvoker)delegate ()
                {
                    richTextBox1.Text = result;
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Method2()
        {
            try
            {
                SHA_Method sha = new SHA_Method();

                string result =
                    sha.GetHash(textBox2.Text);

                richTextBox2.Invoke((MethodInvoker)delegate ()
                {
                    richTextBox2.Text = result;
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Method3()
        {
            try
            {
                RipvanWinkle_Method cipher = new RipvanWinkle_Method();

                string result = cipher.Encrypt(textBox3.Text);

                richTextBox3.Invoke((MethodInvoker)delegate ()
                {
                    richTextBox3.Text = result;
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            thread1.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            thread2.Start();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            thread3.Start();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            thread1.Start();
            thread2.Start();
            thread3.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (thread1.IsAlive)
                thread1.Abort();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (thread2.IsAlive)
                thread2.Abort();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (thread3.IsAlive)
                thread3.Abort();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (thread1.IsAlive)
                thread1.Abort();

            if (thread2.IsAlive)
                thread2.Abort();

            if (thread3.IsAlive)
                thread3.Abort();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (thread1.IsAlive)
                thread1.Abort();

            if (thread2.IsAlive)
                thread2.Abort();

            if (thread3.IsAlive)
                thread3.Abort();
        }
    }
}
