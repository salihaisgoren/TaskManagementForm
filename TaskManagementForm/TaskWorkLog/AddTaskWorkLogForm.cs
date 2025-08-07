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

namespace TaskManagementForm.TaskWorkLog
{
    public partial class AddTaskWorkLogForm : Form
    {
        public AddTaskWorkLogForm()
        {
            InitializeComponent();
            this.Load += TaskWorkLogAdd_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }
        private async void TaskWorkLogAdd_Load(object sender, EventArgs e)
        {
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

        private async void button1_Click(object sender, EventArgs e) //add
        {
            try
            {
                // ComboBox kontrolü
                if (comboBox1.SelectedValue == null || !(comboBox1.SelectedValue is int))
                {
                    MessageBox.Show("Lütfen bir createduser seçiniz.", "CreatedUser Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox2.SelectedValue == null || !(comboBox2.SelectedValue is int))
                {
                    MessageBox.Show("Lütfen bir task seçiniz.", "Task Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox3.SelectedValue == null || !(comboBox3.SelectedValue is int))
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

               

                int selectedId = (int)comboBox1.SelectedValue;
                int selectedId2 = (int)comboBox2.SelectedValue;
                int selectedId3 = (int)comboBox3.SelectedValue;



                var newTaskWorkLog = new TaskWorkLogDto
                {
                    Name = textBox1.Text.Trim(),
                    CreatedDateTime = dateTimePicker1.Value,
                    Status = true,
                    CreatedUserId = selectedId,
                    WorkTime = workTime,
                    WorkDate=dateTimePicker2.Value,
                    Description = textBox3.Text.Trim(),
                    TaskId = selectedId2,
                    UserId=selectedId3
                };

                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (s, cert, chain, ssl) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    string json = JsonConvert.SerializeObject(newTaskWorkLog);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");


                    var url = $"https://localhost:7015/api/TaskWorkLog";

                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("TaskWorkLog başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        

        private void button2_Click(object sender, EventArgs e) //back
        {
            this.Close();
        }
    }
}
