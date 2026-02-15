using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MachineKeyLockGenerator
{
    public partial class MainCode : Form
    {
        public MainCode()
        {
            InitializeComponent();
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            if (!driveList.Text.Equals("No removable drives found."))
            {
                File.WriteAllText(Path.Combine(driveList.Text, "KEYLOCK.k"), "KEYLOCK:" + Environment.MachineName);
            }
        }

        private void MainCode_Load(object sender, EventArgs e)
        {
            var usbDrives = DriveInfo.GetDrives().Where(drive => drive.IsReady && drive.DriveType == DriveType.Removable);
            if (usbDrives.Count() > 0)
            {
                foreach (var drive in usbDrives)
                {
                    driveList.Items.Add(drive.Name);
                }
            }
            else
            {
                driveList.Items.Add("No removable drives found.");
            }
            driveList.SelectedIndex = 0;
        }
    }
}
