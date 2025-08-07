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

namespace TaskManagementForm.Task
{
    public partial class AddTaskForm : Form
    {
        public AddTaskForm()
        {
            InitializeComponent();
            this.Load += TaskAdd_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void TaskAdd_Load(object sender, EventArgs e)
        {
            await LoadUsersAsync();
            await LoadProjectsAsync();
            await LoadTasksAsync();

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

        private async ValueTask LoadProjectsAsync()
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

            using (HttpClient client = new HttpClient(handler))
            {
                var response = await client.GetAsync("https://localhost:7015/api/Project");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var projects = JsonConvert.DeserializeObject<List<ProjectDto>>(json);

                    comboBox2.DataSource = projects;
                    comboBox2.DisplayMember = "Name";
                    comboBox2.ValueMember = "Id";
                }
            }
        }

        private async ValueTask LoadTasksAsync()
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

            using (HttpClient client = new HttpClient(handler))
            {
                var response = await client.GetAsync("https://localhost:7015/api/Task");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var tasks = JsonConvert.DeserializeObject<List<TaskDto>>(json);

                    comboBox3.DataSource = tasks;
                    comboBox3.DisplayMember = "Name";
                    comboBox3.ValueMember = "Id";

                    comboBox4.DataSource = tasks;
                    comboBox4.DisplayMember = "Name";
                    comboBox4.ValueMember = "Id";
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
                    MessageBox.Show("Lütfen bir project seçiniz.", "Project Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox3.SelectedValue == null || !(comboBox3.SelectedValue is int))
                {
                    MessageBox.Show("Lütfen bir assignee seçiniz.", "Assignee Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox4.SelectedValue == null || !(comboBox4.SelectedValue is int))
                {
                    MessageBox.Show("Lütfen bir author seçiniz.", "Author Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    MessageBox.Show("Description alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tarih doğru formatta mı? (yyyy-MM-dd)
                //if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                //    System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                //{
                //    MessageBox.Show("Tarihi 'yyyy-MM-dd' formatında giriniz. Örnek: 2025-07-27", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}


                int selectedId = (int)comboBox1.SelectedValue;
                int selectedId2 = (int)comboBox2.SelectedValue;
                int selectedId3 = (int)comboBox3.SelectedValue;
                int selectedId4 = (int)comboBox4.SelectedValue;


                var newTask = new TaskDto
                {
                    Name = textBox1.Text.Trim(),
                    CreatedDateTime = dateTimePicker1.Value,
                    Status = true,
                    CreatedUserId = selectedId,
                    ProjectId = selectedId2,
                    Description = textBox3.Text.Trim(),
                    AssignedId=selectedId3,
                    AuthorId=selectedId4
                    
                };

                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    string json = JsonConvert.SerializeObject(newTask);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");


                    var url = $"https://localhost:7015/api/Task";

                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Task başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        
        

        private void button2_Click(object sender, EventArgs e) //Back
        {
            this.Close();
        }
    }
}
