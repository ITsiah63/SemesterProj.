using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventoryDB
{
    public partial class DashboardForm : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";

        public DashboardForm()
        {
            InitializeComponent();
            LoadInventory();
            LoadLocations();
        }
        public DashboardForm(string username) : this()
        {
            welcomeLabel.Text = "Welcome, " + username + "!";
        }
        private void LoadInventory(int locationID = 0)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT
                    p.ProductID,
                    p.Name AS ProductName,
                    p.Category,
                    l.Name AS Location,
                    p.UnitPrice,
                    s.Quantity
                FROM StockOnHand s
                INNER JOIN Products p
                    ON s.ProductID = p.ProductID
                INNER JOIN Locations l
                    ON s.LocationID = l.LocationID
                WHERE (@LocationID = 0
                    OR s.LocationID = @LocationID)
                ORDER BY p.Name, l.Name";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@LocationID", locationID);

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();

                            adapter.Fill(table);

                            inventoryGrid.DataSource = table;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void LoadLocations()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT LocationID, Name
                FROM Locations
                ORDER BY Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(sql, conn))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        DataRow row = table.NewRow();

                        row["LocationID"] = 0;
                        row["Name"] = "All Locations";

                        table.Rows.InsertAt(row, 0);

                        locationBox.DisplayMember = "Name";
                        locationBox.ValueMember = "LocationID";
                        locationBox.DataSource = table;

                        locationBox.SelectedIndex = 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            if (locationBox.SelectedValue is int locationID)
            {
                LoadInventory(locationID);
            }
            else
            {
                LoadInventory();
            }
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void locationBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
            if (locationBox.SelectedValue is int locationID)
            {
                LoadInventory(locationID);
            }
        
        }

        private void productsBtn_Click(object sender, EventArgs e)
        {
            using (ProductsForm products = new ProductsForm())
            {
                products.ShowDialog();
            }

            LoadLocations();

            if (locationBox.SelectedValue is int locationID)
            {
                LoadInventory(locationID);
            }
            else
            {
                LoadInventory();
            }
        }

        private void locationsBtn_Click(object sender, EventArgs e)
        {
            using (LocationsForm locations = new LocationsForm())
            {
                locations.ShowDialog();
            }

            LoadLocations();
            LoadInventory();

        }

        private void stocksBtn_Click(object sender, EventArgs e)
        {
            using (InventoryForm inventory = new InventoryForm())
            {
                inventory.ShowDialog();
            }

            if (locationBox.SelectedValue is int locationID)
            {
                LoadInventory(locationID);
            }
            else
            {
                LoadInventory();
            }
        }
    }
}
