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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TaskManagementForm.RolePermission
{
    public partial class AddRolePermissionForm : Form
    {
        public AddRolePermissionForm()
        {
            InitializeComponent();
            this.Load += RolePermissionAdd_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void RolePermissionAdd_Load(object sender, EventArgs e)
        {
            await LoadUsersAsync();
            await LoadRolesAsync();
            await LoadPermissionsAsync();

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


        private async ValueTask LoadPermissionsAsync()
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

            using (HttpClient client = new HttpClient(handler))
            {
                var response = await client.GetAsync("https://localhost:7015/api/Permission");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var permissions = JsonConvert.DeserializeObject<List<PermissionDto>>(json);

                    comboBox3.DataSource = permissions;
                    comboBox3.DisplayMember = "Name";
                    comboBox3.ValueMember = "Id";
                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e) // Add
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

                if (comboBox3.SelectedValue == null || !(comboBox3.SelectedValue is int))
                {
                    MessageBox.Show("Lütfen bir permission seçiniz.", "Permission Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

              

                int selectedId = (int)comboBox1.SelectedValue;
                int selectedId2 = (int)comboBox2.SelectedValue;
                int selectedId3 = (int)comboBox3.SelectedValue;



                var newRolePermission = new RolePermissionListDto
                {

                    CreatedDateTime = dateTimePicker1.Value,
                    Status = true,
                    CreatedUserId = selectedId,
                    RoleId=selectedId2,
                    PermissionId=selectedId3,
                    
                };

                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    string json = JsonConvert.SerializeObject(newRolePermission);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");


                    var url = $"https://localhost:7015/api/RolePermissionList";

                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("RolePermission başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void button2_Click(object sender, EventArgs e)  //Back
        {
            this.Close();
        }
    }
}
