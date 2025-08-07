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

namespace TaskManagementForm.Permission
{
    public partial class UpdatePermissionForm : Form
    {
        private PermissionDto _permissionToUpdate;
        public UpdatePermissionForm(PermissionDto permission)
        {
            InitializeComponent();
            _permissionToUpdate = permission;
            this.Load += PermissionUpdate_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void PermissionUpdate_Load(object sender, EventArgs e)
        {

            textBox1.Text = _permissionToUpdate.Name;
            textBox2.Text = _permissionToUpdate.CreatedDateTime.ToString("yyyy.MM.dd");
            await LoadUsersAsync();

        }

        private async ValueTask LoadUsersAsync()
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

            using (HttpClient client = new HttpClient(handler))
            {
                var response = await client.GetAsync("https://localhost:7015/api/User");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var users = JsonConvert.DeserializeObject<List<UserDto>>(json);

                    comboBox1.DataSource = users;
                    comboBox1.DisplayMember = "Name";
                    comboBox1.ValueMember = "Id";
                }
            }
        }

        private async void button1_Click(object sender, EventArgs e) //update
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("İsim boş olamaz.");
                return;
            }


            if (!DateTime.TryParseExact(textBox2.Text, "yyyy.MM.dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime CreatedDateTime))
            {
                MessageBox.Show("Tarih geçerli değil. Lütfen yyyy.MM.dd formatında giriniz.");
                return;
            }

            _permissionToUpdate.Name = textBox1.Text.Trim();
            _permissionToUpdate.CreatedDateTime = CreatedDateTime;
            int selectedId = (int)comboBox1.SelectedValue;
            _permissionToUpdate.CreatedUserId = selectedId;

            try
            {
                using HttpClient client = new HttpClient();

                string json = JsonConvert.SerializeObject(_permissionToUpdate);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url = $"https://localhost:7015/api/Permission/{_permissionToUpdate.Id}";

                var response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Permission başarıyla güncellendi.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Güncelleme sırasında hata oluştu: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e) //back
        {
            this.Close();
        }
    }
}
