using System;
using System.Windows.Forms;

namespace Pr_18
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel1.LinkVisited = true;
            System.Diagnostics.Process.Start("https://vkvideo.ru/video-1980_456246417");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
