
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class ExtraFeatureForm : Form
    {
        private readonly Color magicBlue = Color.FromArgb(0, 200, 255);
        private readonly Color runeGold = Color.FromArgb(255, 215, 0);
        private readonly Color darkStone = Color.FromArgb(15, 15, 20);
        private readonly Font doomFont;

        private TableLayoutPanel mainPanel;
        private Button btnClose;
        private string selectedFeature = "NONE";

        // Feature panels
        private Panel investingPanel;
        private Panel cryptoPanel;
        private Panel forecastPanel;
        private Panel customPanel;
        private Button btnActivate;

        public ExtraFeatureForm()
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

        // Add any extra logic or event handlers here
    }
}
