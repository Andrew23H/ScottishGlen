using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using ScottishGlen.Models;

namespace ScottishGlen.Forms
{
    public partial class SoftwareAssetForm : Form
    {
        public SoftwareAssetForm()
        {
            InitializeComponent();
            LoadSoftwareAssets();
        }
        // this will collect the software info and fill in the relevent fields, https://learn.microsoft.com/en-us/powershell/scripting/samples/working-with-registry-entries?view=powershell-7.5 was used to help understand
        private void CollectSoftwareBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        OSNameBox.Text = key.GetValue("ProductName")?.ToString();
                        VersionBox.Text = key.GetValue("DisplayVersion")?.ToString();
                        ManufacturerBox.Text = "Microsoft";
                    }
                }
                if (string.IsNullOrWhiteSpace(OSNameBox.Text) || string.IsNullOrWhiteSpace(VersionBox.Text))
                {
                    MessageBox.Show("Unable to collect Software Information", "Collection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error has occured: " + ex.Message);
            }
        }

        private void AddSoftwareBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(OSNameBox.Text) || string.IsNullOrWhiteSpace(VersionBox.Text) || string.IsNullOrWhiteSpace(ManufacturerBox.Text))
            {
                MessageBox.Show("Please collect Software info first before adding", "Missing information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = Program.CreateDbContext())
                {
                    SoftwareAsset software = new SoftwareAsset
                    {
                        OSName = OSNameBox.Text,
                        Version = VersionBox.Text,
                        Manufacturer = ManufacturerBox.Text,
                    };
                    context.SoftwareAssets.Add(software);
                    context.SaveChanges();
                }
                MessageBox.Show("Successfully added software", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSoftwareAssets();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSoftwareAssets()
        {
            try
            {
                using (var context = Program.CreateDbContext())
                {
                    ViewSoftwareGrid.DataSource = context.SoftwareAssets.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occured: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void editSoftwareBtn_Click(object sender, EventArgs e)
        {
            if (ViewSoftwareGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a software asset to edit");
                return;
            }
            if (string.IsNullOrWhiteSpace(OSNameBox.Text) || string.IsNullOrWhiteSpace(VersionBox.Text) || string.IsNullOrWhiteSpace(ManufacturerBox.Text))
            {
                MessageBox.Show("All fields must be filled");
                return;
            }
            try
            {
                int softwareId = Convert.ToInt32(ViewSoftwareGrid.SelectedRows[0].Cells["SoftwareAssetId"].Value);
                using (var context = Program.CreateDbContext())
                {
                    var software = context.SoftwareAssets.Find(softwareId);
                    if (software != null)
                    {
                        software.OSName = OSNameBox.Text;
                        software.Version = VersionBox.Text;
                        software.Manufacturer = ManufacturerBox.Text;
                        context.SaveChanges();
                        MessageBox.Show("updated successfully");
                        LoadSoftwareAssets();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error has occurred: " + ex.Message);
            }
        }

        private void ViewSoftwareGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = ViewSoftwareGrid.Rows[e.RowIndex];
                OSNameBox.Text = row.Cells["OSName"].Value.ToString();
                VersionBox.Text = row.Cells["Version"].Value.ToString();
                ManufacturerBox.Text = row.Cells["Manufacturer"].Value.ToString();
            }
        }

        private void DeleteSoftwareBtn_Click(object sender, EventArgs e)
        {
            if (ViewSoftwareGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a software asset to delete.");
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this software asset?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int softwareId = Convert.ToInt32(ViewSoftwareGrid.SelectedRows[0].Cells["SoftwareAssetId"].Value);

                    using (var context = Program.CreateDbContext())
                    {
                        var software = context.SoftwareAssets.Find(softwareId);
                        if (software != null)
                        {
                            context.SoftwareAssets.Remove(software);
                            context.SaveChanges();

                            MessageBox.Show("Deleted successfully.");

                            LoadSoftwareAssets();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }
    }
}
