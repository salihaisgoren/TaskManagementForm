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
    public partial class AddUserForm : Form
    {
        public AddUserForm()
        {
            InitializeComponent();
            this.Load += UserAdd_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void UserAdd_Load(object sender, EventArgs e)
        {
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

        private async void button1_Click(object sender, EventArgs e) //Add
        {
            try
            {
                // ComboBox kontrolü
                if (comboBox1.SelectedValue == null || !(comboBox1.SelectedValue is int))
                {
                    MessageBox.Show("Lütfen bir user seçiniz.", "User Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox2.SelectedValue == null || !(comboBox2.SelectedValue is int))
                {
                    MessageBox.Show("Lütfen bir role seçiniz.", "Role Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ad alanı boş mu kontrolü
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

                int selectedId = (int)comboBox1.SelectedValue;
                int selectedId2 = (int)comboBox2.SelectedValue;



                var newUser = new UserDto
                {
                    Name = textBox1.Text.Trim(),
                    CreatedDateTime = CreatedDateTime,
                    Status = true,
                    CreatedUserId = selectedId,
                    Email = textBox3.Text.Trim(),
                    Password = textBox4.Text.Trim(),
                    RoleId=selectedId2
                };

                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    string json = JsonConvert.SerializeObject(newUser);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");


                    var url = $"https://localhost:7015/api/User";

                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("User başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Hata: {response.StatusCode}\nSunucu cevabı: {responseBody}", "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "İstisna", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e) //BAck
        {
            this.Close();
        }
    }
}
