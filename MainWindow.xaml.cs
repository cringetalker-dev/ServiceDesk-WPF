using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace ServiceDesk
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
    }

    public partial class MainWindow : Window
    {
        string db = "data.db";

        public MainWindow()
        {
            InitializeComponent();
            InitDb();
            ShowTickets();
        }

        void InitDb()
        {
            if (!File.Exists(db))
            {
                SQLiteConnection.CreateFile(db);
            }

            using (var con = new SQLiteConnection("Data Source=" + db))
            {
                con.Open();
                string sql = "CREATE TABLE IF NOT EXISTS Tickets (" +
                             "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                             "Title TEXT, " +
                             "Priority TEXT, " +
                             "Status TEXT);";

                using (var cmd = new SQLiteCommand(sql, con))
                {
                    cmd.ExecuteNonQuery();
                }

                string countSql = "SELECT COUNT(*) FROM Tickets";
                using (var cmd = new SQLiteCommand(countSql, con))
                {
                    long count = (long)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        string insert = "INSERT INTO Tickets (Title, Priority, Status) VALUES " +
                                        "('Не печатает принтер', 'Высокий', 'Новая'), " +
                                        "('Установить браузер', 'Низкий', 'В работе');";
                        using (var insCmd = new SQLiteCommand(insert, con))
                        {
                            insCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        void ShowTickets()
        {
            List<Ticket> list = new List<Ticket>();

            using (var con = new SQLiteConnection("Data Source=" + db))
            {
                con.Open();
                string sql = "SELECT * FROM Tickets";

                using (var cmd = new SQLiteCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Ticket
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            Priority = reader["Priority"].ToString(),
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }

            gridTickets.ItemsSource = list;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Заполните поле проблемы");
                return;
            }

            string pr = ((ComboBoxItem)cmbPriority.SelectedItem).Content.ToString();

            using (var con = new SQLiteConnection("Data Source=" + db))
            {
                con.Open();
                string sql = "INSERT INTO Tickets (Title, Priority, Status) VALUES (@t, @p, 'Новая')";
                using (var cmd = new SQLiteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@t", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@p", pr);
                    cmd.ExecuteNonQuery();
                }
            }

            txtTitle.Clear();
            ShowTickets();
        }

        private void BtnWork_Click(object sender, RoutedEventArgs e)
        {
            var item = gridTickets.SelectedItem as Ticket;
            if (item == null) return;

            UpdateStatus(item.Id, "В работе");
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            var item = gridTickets.SelectedItem as Ticket;
            if (item == null) return;

            UpdateStatus(item.Id, "Закрыта");
        }

        void UpdateStatus(int id, string newStatus)
        {
            using (var con = new SQLiteConnection("Data Source=" + db))
            {
                con.Open();
                string sql = "UPDATE Tickets SET Status = @s WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@s", newStatus);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            ShowTickets();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var item = gridTickets.SelectedItem as Ticket;
            if (item == null) return;

            using (var con = new SQLiteConnection("Data Source=" + db))
            {
                con.Open();
                string sql = "DELETE FROM Tickets WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", item.Id);
                    cmd.ExecuteNonQuery();
                }
            }

            ShowTickets();
        }
    }
}