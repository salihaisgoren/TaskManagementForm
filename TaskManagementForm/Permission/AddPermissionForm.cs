using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class AddPermissionForm : Form
    {
        public AddPermissionForm()
        {
            InitializeComponent();
            this.Load += PermissionAdd_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void PermissionAdd_Load(object sender, EventArgs e)
        {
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
        private void button2_Click(object sender, EventArgs e) //Back
        {
            this.Close();
        }

        private async void button1_Click(object sender, EventArgs e) //add
        {
            try
            {
                // ComboBox kontrolü
                if (comboBox1.SelectedValue == null || !(comboBox1.SelectedValue is int))
                {
                    MessageBox.Show("Lütfen bir user seçiniz.", "User Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ad alanı boş mu kontrolü
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Ad alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tarih doğru formatta mı? (yyyy-MM-dd)
                string dateInput = textBox2.Text.Trim();
                if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                {
                    MessageBox.Show("Tarihi 'yyyy-MM-dd' formatında giriniz. Örnek: 2025-07-27", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int selectedId = (int)comboBox1.SelectedValue;



                var newPermission = new PermissionDto
                {
                    Name = textBox1.Text.Trim(),
                    CreatedDateTime = parsedDate,
                    Status = true,
                    CreatedUserId = selectedId


                };

                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    string json = JsonConvert.SerializeObject(newPermission);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");


                    var url = $"https://localhost:7015/api/Permission";

                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Permission başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
