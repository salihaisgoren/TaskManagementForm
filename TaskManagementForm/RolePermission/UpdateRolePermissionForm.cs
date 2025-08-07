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
    public partial class UpdateRolePermissionForm : Form
    {
        private RolePermissionListDto _rolepermissionToUpdate;
        public UpdateRolePermissionForm(RolePermissionListDto rolepermission)
        {
            InitializeComponent();
            _rolepermissionToUpdate = rolepermission;
            this.Load += RolePermissionUpdate_Load;
            checkBox1.Checked = true;
            checkBox1.AutoCheck = false;
        }

        private async void RolePermissionUpdate_Load(object sender, EventArgs e)
        {


            dateTimePicker1.Value = _rolepermissionToUpdate.CreatedDateTime;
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


        private async void button1_Click(object sender, EventArgs e) //UPDATE
        {
            _rolepermissionToUpdate.CreatedDateTime = dateTimePicker1.Value;
            int selectedId = (int)comboBox1.SelectedValue;
            _rolepermissionToUpdate.CreatedUserId = selectedId;
            int selectedId2 = (int)comboBox2.SelectedValue;
            _rolepermissionToUpdate.RoleId = selectedId2;
            int selectedId3 = (int)comboBox3.SelectedValue;
            _rolepermissionToUpdate.PermissionId = selectedId3;


            try
            {
                using HttpClient client = new HttpClient();

                string json = JsonConvert.SerializeObject(_rolepermissionToUpdate);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url = $"https://localhost:7015/api/RolePermissionList/{_rolepermissionToUpdate.Id}";

                var response = await client.PutAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("RolePermission başarıyla güncellendi.");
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
