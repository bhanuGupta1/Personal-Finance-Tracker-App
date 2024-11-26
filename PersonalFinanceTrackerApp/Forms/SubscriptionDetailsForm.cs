
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class SubscriptionDetailsForm : Form
    {
        // Colors
        private readonly Color embersGlow = Color.FromArgb(255, 146, 0);
        private readonly Color ashGray = Color.FromArgb(140, 140, 140);
        private readonly Color darkStone = Color.FromArgb(20, 20, 22);

        // Fonts
        private readonly Font doomFont;

        // Form state
        private string selectedPlan = "HOLLO";

        // Controls
        private Button btnClose;
        private TableLayoutPanel mainPanel;
        private TableLayoutPanel subscriptionPanel;
        private Button btnSubscribe;
        private Label lblTitle;
        private Label lblSubTitle;

        // Radio Buttons
        private RadioButton rdoHollo;
        private RadioButton rdoKnight;
        private RadioButton rdoLord;

        public SubscriptionDetailsForm()
        {
            InitializeComponent();

            try
            {
                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile("assets/doom.ttf");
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

        // Additional logic can go here
    }
}
