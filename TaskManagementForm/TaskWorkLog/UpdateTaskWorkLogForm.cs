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

namespace TaskManagementForm.TaskWorkLog
{
    public partial class UpdateTaskWorkLogForm : Form
    {
        private TaskWorkLogDto _taskworklogToUpdate;
        public UpdateTaskWorkLogForm(TaskWorkLogDto taskworklog)
        {
            InitializeComponent();
            _taskworklogToUpdate = taskworklog;
            this.Load += TaskWorkLogUpdate_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void TaskWorkLogUpdate_Load(object sender, EventArgs e)
        {

            textBox1.Text = _taskworklogToUpdate.Name;
            dateTimePicker1.Value = _taskworklogToUpdate.CreatedDateTime;
            dateTimePicker2.Value = _taskworklogToUpdate.WorkDate;
            textBox3.Text = _taskworklogToUpdate.Description;
            textBox2.Text = _taskworklogToUpdate.WorkTime.ToString();
            await LoadUsersAsync();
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

                    comboBox3.DataSource = users;
                    comboBox3.DisplayMember = "Name";
                    comboBox3.ValueMember = "Id";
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

                    comboBox2.DataSource = tasks;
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

            string input = textBox2.Text.Trim();

            // Kullanıcı nokta kullandıysa işlemi iptal et
            if (input.Contains("."))
            {
                MessageBox.Show("Ondalık ayırıcı olarak nokta (.) değil, virgül (,) kullanınız.\nÖrneğin: 1,5",
                                "Hatalı Giriş",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Virgüllü veya tam sayı geçerliyse işlem devam etsin
            if (!double.TryParse(input, out double workTime))
            {
                MessageBox.Show("WorkTime geçerli bir sayı olmalıdır.\nOndalık sayı girecekseniz virgül (,) kullanınız.\nÖrneğin: 1,5",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }




            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Description alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            _taskworklogToUpdate.Name = textBox1.Text.Trim();
            _taskworklogToUpdate.CreatedDateTime = dateTimePicker1.Value;
            _taskworklogToUpdate.WorkDate = dateTimePicker2.Value;
            _taskworklogToUpdate.Description = textBox3.Text.Trim();
            _taskworklogToUpdate.WorkTime = workTime;
            int selectedId = (int)comboBox1.SelectedValue;
            _taskworklogToUpdate.CreatedUserId = selectedId;
            int selectedId2 = (int)comboBox2.SelectedValue;
            _taskworklogToUpdate.TaskId = selectedId2;
            int selectedId3 = (int)comboBox3.SelectedValue;
            _taskworklogToUpdate.UserId = selectedId3;

            try
            {
                using HttpClient client = new HttpClient();

                string json = JsonConvert.SerializeObject(_taskworklogToUpdate);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url = $"https://localhost:7015/api/TaskWorkLog/{_taskworklogToUpdate.Id}";

                var response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("TaskWorkLog başarıyla güncellendi.");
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

