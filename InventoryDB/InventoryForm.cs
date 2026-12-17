using System;
using System.Collections;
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
    public partial class InventoryForm : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";

        public InventoryForm()
        {
            InitializeComponent();

            LoadProducts();
            LoadLocations();
            LoadStock();
            LoadCurrentStock();
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT ProductID, Name
                           FROM Products
                           ORDER BY Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(sql, conn))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        productBox.DisplayMember = "Name";
                        productBox.ValueMember = "ProductID";
                        productBox.DataSource = table;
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

                    string sql = @"SELECT LocationID, Name
                           FROM Locations
                           ORDER BY Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(sql, conn))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        locationBox.DisplayMember = "Name";
                        locationBox.ValueMember = "LocationID";
                        locationBox.DataSource = table;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void LoadStock()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT
                    s.ProductID,
                    p.Name AS ProductName,
                    s.LocationID,
                    l.Name AS Location,
                    s.Quantity
                FROM StockOnHand s
                INNER JOIN Products p
                    ON s.ProductID = p.ProductID
                INNER JOIN Locations l
                    ON s.LocationID = l.LocationID
                ORDER BY p.Name, l.Name";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(sql, conn))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        stockGrid.DataSource = table;

                        stockGrid.Columns["LocationID"].Visible = false;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void LoadCurrentStock()
        {
            if (!(productBox.SelectedValue is int productID) ||
                !(locationBox.SelectedValue is int locationID))
            {
                currentStockBox.Clear();
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT Quantity
                           FROM StockOnHand
                           WHERE ProductID = @ProductID
                           AND LocationID = @LocationID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ProductID", productID);

                        cmd.Parameters.AddWithValue(
                            "@LocationID", locationID);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            currentStockBox.Text = "0";
                        }
                        else
                        {
                            currentStockBox.Text = result.ToString();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                currentStockBox.Clear();
                MessageBox.Show("Database error: " + ex.Message);
            }
        }


        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void productBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadCurrentStock();
        }

        private void locationBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadCurrentStock();
        }

        private void stockGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = stockGrid.Rows[e.RowIndex];

                productBox.SelectedValue =
                    Convert.ToInt32(row.Cells["ProductID"].Value);

                locationBox.SelectedValue =
                    Convert.ToInt32(row.Cells["LocationID"].Value);

                LoadCurrentStock();
            }
        }
        private bool ValidateStock()
        {
            if (!(productBox.SelectedValue is int))
            {
                MessageBox.Show("Please select a product.");
                return false;
            }

            if (!(locationBox.SelectedValue is int))
            {
                MessageBox.Show("Please select a location.");
                return false;
            }

            if (!int.TryParse(quantityBox.Text, out int quantity)
                || quantity <= 0)
            {
                MessageBox.Show("Please enter a positive whole number.");
                return false;
            }

            return true;
        }
        private void AddStock(StockOnHand stock)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction =
                    conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    string sql = @"
                UPDATE StockOnHand
                SET Quantity = Quantity + @Quantity
                WHERE ProductID = @ProductID
                AND LocationID = @LocationID;

                IF @@ROWCOUNT = 0
                BEGIN
                    INSERT INTO StockOnHand
                    (ProductID, LocationID, Quantity)
                    VALUES
                    (@ProductID, @LocationID, @Quantity);
                END";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ProductID", stock.ProductID);

                        cmd.Parameters.AddWithValue(
                            "@LocationID", stock.LocationID);

                        cmd.Parameters.AddWithValue(
                            "@Quantity", stock.Quantity);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateStock())
            {
                return;
            }

            StockOnHand stock = new StockOnHand(
                Convert.ToInt32(productBox.SelectedValue),
                Convert.ToInt32(locationBox.SelectedValue),
                int.Parse(quantityBox.Text)
            );

            try
            {
                AddStock(stock);

                MessageBox.Show("Stock successfully added!");

                LoadStock();
                LoadCurrentStock();

                quantityBox.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private bool RemoveStock(StockOnHand stock)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
            UPDATE StockOnHand
            SET Quantity = Quantity - @Quantity
            WHERE ProductID = @ProductID
            AND LocationID = @LocationID
            AND Quantity >= @Quantity";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@ProductID", stock.ProductID);

                    cmd.Parameters.AddWithValue(
                        "@LocationID", stock.LocationID);

                    cmd.Parameters.AddWithValue(
                        "@Quantity", stock.Quantity);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        private void removeStockBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateStock())
            {
                return;
            }

            StockOnHand stock = new StockOnHand(
                Convert.ToInt32(productBox.SelectedValue),
                Convert.ToInt32(locationBox.SelectedValue),
                int.Parse(quantityBox.Text)
            );

            try
            {
                if (RemoveStock(stock))
                {
                    MessageBox.Show("Stock successfully removed!");
                }
                else
                {
                    MessageBox.Show("Insufficient stock available.");
                }

                LoadStock();
                LoadCurrentStock();

                quantityBox.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void ClearFields()
        {
            productBox.SelectedIndex = -1;
            locationBox.SelectedIndex = -1;

            currentStockBox.Clear();
            quantityBox.Clear();

            stockGrid.ClearSelection();

            productBox.Focus();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
