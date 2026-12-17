using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryDB
{
    public partial class LocationsForm : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";

        public LocationsForm()
        {
            InitializeComponent();
            LoadLocations();
            ValidateLocation();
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
                        SELECT LocationID,
                               Name,
                               Address,
                               Type
                        FROM Locations
                        ORDER BY Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(sql, conn))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        locationsGrid.DataSource = table;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message);
            }
        }
        private void AddLocation(Location location)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO Locations
                       (Name, Address, Type)
                       VALUES
                       (@Name, @Address, @Type)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", location.Name);
                    cmd.Parameters.AddWithValue("@Address", location.Address);
                    cmd.Parameters.AddWithValue("@Type", location.Type);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        private bool ValidateLocation()
        {
            if (string.IsNullOrWhiteSpace(locationNameBox.Text))
            {
                MessageBox.Show("Location name is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(addressBox.Text))
            {
                MessageBox.Show("Address is required.");
                return false;
            }

            if (typeBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a location type.");
                return false;
            }

            return true;
        }
        private bool UpdateLocation(Location location)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"UPDATE Locations
                       SET Name = @Name,
                           Address = @Address,
                           Type = @Type
                       WHERE LocationID = @ID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", location.LocationID);
                    cmd.Parameters.AddWithValue("@Name", location.Name);
                    cmd.Parameters.AddWithValue("@Address", location.Address);
                    cmd.Parameters.AddWithValue("@Type", location.Type);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        private bool DeleteLocation(int locationID)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"DELETE FROM Locations
                       WHERE LocationID = @ID
                       AND NOT EXISTS
                       (
                           SELECT 1
                           FROM StockOnHand
                           WHERE LocationID = @ID
                       )";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", locationID);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateLocation())
            {
                return;
            }

            Location location = new Location(
                locationNameBox.Text.Trim(),
                addressBox.Text.Trim(),
                typeBox.Text
            );

            try
            {
                AddLocation(location);

                MessageBox.Show("Location successfully added!");

                LoadLocations();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void ClearFields()
        {
            locationIdBox.Clear();
            locationNameBox.Clear();
            addressBox.Clear();

            typeBox.SelectedIndex = -1;

            locationsGrid.ClearSelection();

            locationNameBox.Focus();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void locationsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    locationsGrid.Rows[e.RowIndex];

                locationIdBox.Text =
                    Convert.ToString(row.Cells["LocationID"].Value);

                locationNameBox.Text =
                    Convert.ToString(row.Cells["Name"].Value);

                addressBox.Text =
                    Convert.ToString(row.Cells["Address"].Value);

                typeBox.SelectedItem =
                    Convert.ToString(row.Cells["Type"].Value);
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(locationIdBox.Text, out int locationID))
            {
                MessageBox.Show("Please select a location to update.");
                return;
            }

            if (!ValidateLocation())
            {
                return;
            }

            Location location = new Location(
                locationNameBox.Text.Trim(),
                addressBox.Text.Trim(),
                typeBox.Text
            );

            location.LocationID = locationID;

            try
            {
                if (UpdateLocation(location))
                {
                    MessageBox.Show("Location successfully updated!");
                }
                else
                {
                    MessageBox.Show("Location was not found.");
                }

                LoadLocations();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(locationIdBox.Text, out int locationID))
            {
                MessageBox.Show("Please select a location to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this location?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (DeleteLocation(locationID))
                {
                    MessageBox.Show("Location successfully deleted!");

                    LoadLocations();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show(
                        "Location does not exist or has assigned stock.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}
