using ChairCounter.Forms;

namespace ChairCounter
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            using (Icon resourceIcon = Icon.FromHandle(Properties.Resources.Group_146.GetHicon()))
            {
                Icon = (Icon)resourceIcon.Clone();
            }

            DashboardControl dashboard = new DashboardControl();
            dashboard.Dock = DockStyle.Fill;

            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(dashboard);
        }
        public void ShowDashboard()
        {
            mainPanel.Controls.Clear();

            DashboardControl dashboard = new DashboardControl();

            dashboard.Dock = DockStyle.Fill;

            mainPanel.Controls.Add(dashboard);
        }
        public void ShowCountChairs()
        {
            mainPanel.Controls.Clear();

            CountChairsControl countScreen = new CountChairsControl();

            countScreen.Dock = DockStyle.Fill;

            mainPanel.Controls.Add(countScreen);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
