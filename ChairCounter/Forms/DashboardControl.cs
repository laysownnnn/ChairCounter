using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ChairCounter.Forms
{
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
        }

        private void DashboardControl_Load(object sender, EventArgs e)
        {

        }

        private void btnCountChairs_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.FindForm();

            main.ShowCountChairs();
        }
    }
}
