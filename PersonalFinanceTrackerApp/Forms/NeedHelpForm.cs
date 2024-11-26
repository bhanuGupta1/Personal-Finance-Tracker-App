
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class NeedHelpForm : Form
    {
        private readonly Color neonBlue = Color.FromArgb(0, 255, 255);
        private Button btnClose;
        private readonly Font doomFont;
        private Panel mainPanel;
        private TableLayoutPanel contentTable;
        private TextBox txtName, txtEmail, txtMessage;
        private Button btnSubmit;

        public NeedHelpForm()
        {
            InitializeComponent();
            try
            {
                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile("assets/cyberpunk.ttf");
                doomFont = new Font(pfc.Families[0], 16);
            }
            catch
            {
                doomFont = new Font("Arial", 16, FontStyle.Bold);
            }

            SetupForm();
            CreateCloseButton();
            CreateMainLayout();
        }

        // Add any additional methods or event handlers here
    }
}
