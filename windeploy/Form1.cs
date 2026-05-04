using System;
using System.Diagnostics;
using System.Windows.Forms;
using System.DirectoryServices;
using Microsoft.Win32;

namespace windeploy
{
    public partial class Form1 : Form
    {
        public Form1() {
            
            if(Environment.UserName == "SYSTEM") {
                new Process { StartInfo = new ProcessStartInfo { FileName = "C:\\Windows\\System32\\oobe\\windeploy.exe" } }.Start();
            }
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            try
            {
                DirectoryEntry AD = new DirectoryEntry("WinNT://" + Environment.MachineName + ",computer");
                DirectoryEntry NewUser = AD.Children.Add(textBox1.Text, "user");
                NewUser.Invoke("SetPassword", new object[] { textBox2.Text });
                NewUser.CommitChanges();
                DirectoryEntry grp;

                grp = AD.Children.Find("Users", "group"); // the stage where this is ran the new user is not added to the Users group by default so i have to do this
                if (grp != null) { grp.Invoke("Add", new object[] { NewUser.Path.ToString() }); }
                grp = AD.Children.Find("Administrators", "group");
                if (grp != null) { grp.Invoke("Add", new object[] { NewUser.Path.ToString() }); }
                new Process { StartInfo = new ProcessStartInfo { FileName = "tzutil", Arguments = "/s \"US Mountain Standard Time\"" } }.Start();
                // Rename computer
                Registry.SetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\ComputerName\\ComputerName", "ComputerName", textBox3.Text);
                Registry.SetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\ComputerName\\ActiveComputerName", "ComputerName", textBox3.Text);
                Registry.SetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters", "Hostname", textBox3.Text);
                Registry.SetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters", "NV Hostname", textBox3.Text);
                // Disable setup mode
                const string key = "HKEY_LOCAL_MACHINE\\SYSTEM\\Setup";
                Registry.SetValue(key, "OOBEInProgress", 0);
                Registry.SetValue(key, "SetupPhase", 0);
                Registry.SetValue(key, "SetupType", 0);
                Registry.SetValue(key, "SystemSetupInProgress", 0);
                MessageBox.Show("Done!");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (Environment.UserName == "SYSTEM")
                {
                    new Process { StartInfo = new ProcessStartInfo { FileName = "shutdown", Arguments = "-r -t 0" } }.Start();
                }
            }
        }
    }
}
