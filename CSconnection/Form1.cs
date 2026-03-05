using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace CSconnection
{
    public partial class Form1 : Form
    {
        // 既定の接続文字列。必要に応じて変更してください。
        private readonly string _connectionString = "Server=localhost;Database=connectiontest;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // コンソールを割り当てて起動時に接続状態を表示します
            AllocConsole();
            var dbConnected = CheckDatabaseConnection();

            try
            {
                EnsureTableExists();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初期読み込みに失敗しました:\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Console.WriteLine($"DB接続確認: {(dbConnected ? "成功" : "失敗")}");
        }

        private void EnsureTableExists()
        {
            // テーブルは既に作成済みとのことなので、ここでは何もしません。
            // 必要なら存在確認だけを行う場合は SELECT を使ってください。
            // 例: using var conn = new SqlConnection(_connectionString); ... SELECT TOP 1 id FROM Table_1
            return;
        }

        private void LoadData()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, name FROM Table_2 ORDER BY id";
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        private bool CheckDatabaseConnection()
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                Console.WriteLine("データベースに接続しました。");
                System.Diagnostics.Debug.WriteLine("データベース接続: 成功");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"データベースへの接続に失敗しました: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"データベース接続: 失敗 - {ex}");
                return false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void add_Click(object sender, EventArgs e)
        {
            var name = nametextBox.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("名前を入力してください。", "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Table_2 (Name) VALUES (@name)";
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"追加に失敗しました:\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void remove_Click(object sender, EventArgs e)
        {
            var id = (int)this.id.Value;
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Table_2 WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                var rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    MessageBox.Show("指定したIDのデータは存在しません。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"削除に失敗しました:\n{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
