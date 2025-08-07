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

namespace TaskManagementForm.Role
{
    public partial class UpdateRoleForm : Form
    {
        private RoleDto _roleToUpdate;
        public UpdateRoleForm(RoleDto role)
        {
            InitializeComponent();
            _roleToUpdate = role;
            this.Load += RoleUpdate_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void RoleUpdate_Load(object sender, EventArgs e)
        {

            textBox1.Text = _roleToUpdate.Name;
            textBox2.Text = _roleToUpdate.CreatedDateTime.ToString("yyyy.MM.dd");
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

        private async void button1_Click(object sender, EventArgs e) //UPdate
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

            _roleToUpdate.Name = textBox1.Text.Trim();
            _roleToUpdate.CreatedDateTime = CreatedDateTime;
            int selectedId = (int)comboBox1.SelectedValue;
            _roleToUpdate.CreatedUserId = selectedId;

            try
            {
                using HttpClient client = new HttpClient();

                string json = JsonConvert.SerializeObject(_roleToUpdate);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url = $"https://localhost:7015/api/Role/{_roleToUpdate.Id}";

                var response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Role başarıyla güncellendi.");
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
        

        private void button2_Click(object sender, EventArgs e) //BACk
        {
            this.Close();
        }
    }
}
