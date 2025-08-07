using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagementForm.Model;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace TaskManagementForm.Permission
{
    public partial class UIPermissionForm : Form
    {
        public UIPermissionForm()
        {
            InitializeComponent();
            this.Load += UIPermissionList_Load;
        }

        private async void UIPermissionList_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async ValueTask LoadDataAsync()
        {
            try
            {

                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    string url = "https://localhost:7015/api/Permission";

                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        var permissions = JsonConvert.DeserializeObject<List<PermissionDto>>(json);


                        dataGridView1.AutoGenerateColumns = true;
                        dataGridView1.DataSource = permissions;
                    }
                    else
                    {
                        MessageBox.Show($"API Hatası: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private async void button1_Click(object sender, EventArgs e)  //Detail
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Detay için satır seçiniz.");
                return;
            }

            var selected = dataGridView1.SelectedRows[0].DataBoundItem;
            var json = JsonSerializer.Serialize(selected, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            MessageBox.Show(json, "Detay");
        }

        private async void button2_Click(object sender, EventArgs e) //Delete
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek bir Permission seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dataGridView1.SelectedRows[0];
            if (selectedRow.Cells["Id"].Value is int PermissionId)
            {
                var confirm = MessageBox.Show($"Seçilen Permission'ı silmek istediğinizden emin misiniz? (ID: {PermissionId})",
                                              "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        var handler = new HttpClientHandler();
                        handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

                        using (HttpClient client = new HttpClient(handler))
                        {
                            string url = $"https://localhost:7015/api/Permission/soft/{PermissionId}";

                            var response = await client.DeleteAsync(url);

                            if (response.IsSuccessStatusCode)
                            {
                                MessageBox.Show("Permission başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                await LoadDataAsync(); // Listeyi yenile
                            }
                            else
                            {
                                MessageBox.Show($"Silme işlemi başarısız: {response.StatusCode}", "API Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Geçerli bir Permission seçilemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button3_Click(object sender, EventArgs e) //Update
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dataGridView1.SelectedRows[0];

            if (selectedRow.Cells["Id"].Value == null)
            {
                MessageBox.Show("Seçilen satır geçersiz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var permission = new PermissionDto
            {
                Id = Convert.ToInt32(selectedRow.Cells["Id"].Value),
                Name = selectedRow.Cells["Name"].Value.ToString(),
                CreatedDateTime = Convert.ToDateTime(selectedRow.Cells["CreatedDateTime"].Value),
                Status = Convert.ToBoolean(selectedRow.Cells["Status"].Value)
            };

            var updateForm = new UpdatePermissionForm(permission);
            updateForm.ShowDialog();
        }

        private async void button4_Click(object sender, EventArgs e) //Add
        {
            AddPermissionForm listForm = new AddPermissionForm();
            listForm.Show();
        }

        private async void button5_Click(object sender, EventArgs e)  //Refresh
        {
            await LoadDataAsync();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cellValue = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            }
        }
    }
}
