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

namespace TaskManagementForm.User
{
    public partial class UpdateUserForm : Form
    {
        private UserDto _userToUpdate;
        public UpdateUserForm(UserDto user)
        {
            InitializeComponent();
            _userToUpdate = user;
            this.Load += UserUpdate_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void UserUpdate_Load(object sender, EventArgs e)
        {

            textBox1.Text = _userToUpdate.Name;
            textBox2.Text = _userToUpdate.CreatedDateTime.ToString("yyyy-MM-dd");
            textBox3.Text = _userToUpdate.Email;
            textBox4.Text= _userToUpdate.Password;
            await LoadUsersAsync();
            await LoadRolesAsync();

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

        private async ValueTask LoadRolesAsync()
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

            using (HttpClient client = new HttpClient(handler))
            {
                var response = await client.GetAsync("https://localhost:7015/api/Role");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var roles = JsonConvert.DeserializeObject<List<RoleDto>>(json);

                    comboBox2.DataSource = roles;
                    comboBox2.DisplayMember = "Name";
                    comboBox2.ValueMember = "Id";
                }
            }
        }

        private async void button1_Click(object sender, EventArgs e) //Update
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Ad alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Email alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Password alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tarih doğru formatta mı? (yyyy-MM-dd)
            string dateInput = textBox2.Text.Trim();
            if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime CreatedDateTime))
            {
                MessageBox.Show("Tarihi 'yyyy-MM-dd' formatında giriniz. Örnek: 2025-07-27", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _userToUpdate.Name = textBox1.Text.Trim();
            _userToUpdate.CreatedDateTime = CreatedDateTime;
            _userToUpdate.Email = textBox3.Text.Trim();
            _userToUpdate.Password = textBox4.Text.Trim();
            int selectedId = (int)comboBox1.SelectedValue;
            _userToUpdate.CreatedUserId = selectedId;
            int selectedId2 = (int)comboBox2.SelectedValue;
            _userToUpdate.RoleId = selectedId2;

            try
            {
                using HttpClient client = new HttpClient();

                string json = JsonConvert.SerializeObject(_userToUpdate);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url = $"https://localhost:7015/api/User/{_userToUpdate.Id}";

                var response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("User başarıyla güncellendi.");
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
