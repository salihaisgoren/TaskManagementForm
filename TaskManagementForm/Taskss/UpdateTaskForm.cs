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
    public partial class UpdateTaskForm : Form
    {
        private TaskDto _taskToUpdate;
        public UpdateTaskForm(TaskDto task)
        {
            InitializeComponent();
            _taskToUpdate = task;
            this.Load += TasksUpdate_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;

        }

        private async void TasksUpdate_Load(object sender, EventArgs e)
        {

            textBox1.Text = _taskToUpdate.Name;
            textBox2.Text = _taskToUpdate.CreatedDateTime.ToString("yyyy.MM.dd");
            textBox3.Text = _taskToUpdate.Description;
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

        private async void button1_Click(object sender, EventArgs e) //UPDATE
        {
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
            string dateInput = textBox2.Text.Trim();
            if (!DateTime.TryParseExact(dateInput, "yyyy.MM.dd", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime CreatedDateTime))
            {
                MessageBox.Show("Tarihi 'yyyy.MM.dd' formatında giriniz. Örnek: 2025.08.07", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _taskToUpdate.Name = textBox1.Text.Trim();
            _taskToUpdate.CreatedDateTime = CreatedDateTime;
            _taskToUpdate.Description = textBox3.Text.Trim();
            int selectedId = (int)comboBox1.SelectedValue;
            _taskToUpdate.CreatedUserId = selectedId;
            int selectedId2 = (int)comboBox2.SelectedValue;
            _taskToUpdate.ProjectId = selectedId2;
            int selectedId3 = (int)comboBox3.SelectedValue;
            _taskToUpdate.AssignedId = selectedId3;
            int selectedId4 = (int)comboBox4.SelectedValue;
            _taskToUpdate.AuthorId = selectedId4;

            try
            {
                using HttpClient client = new HttpClient();

                string json = JsonConvert.SerializeObject(_taskToUpdate);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url = $"https://localhost:7015/api/Task/{_taskToUpdate.Id}";

                var response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Task başarıyla güncellendi.");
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
        

        private void button2_Click(object sender, EventArgs e) //BACK
        {
            this.Close();
        }
    }
}
