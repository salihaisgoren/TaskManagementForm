using TaskManagementForm.Permission;
using TaskManagementForm.Project;
using TaskManagementForm.Role;
using TaskManagementForm.RolePermission;
using TaskManagementForm.Task;
using TaskManagementForm.TaskWorkLog;
using TaskManagementForm.User;

namespace TaskManagementForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)  //Role
        {
            UIRoleForm listForm = new UIRoleForm();
            listForm.Show();
        }

        private void button6_Click(object sender, EventArgs e) //RolePermission
        {
            UIRolePermissionForm listForm = new UIRolePermissionForm();
            listForm.Show();
        }

        private void button4_Click(object sender, EventArgs e) //TaskWorkLogForm
        {
            UITaskWorkLogForm listForm = new UITaskWorkLogForm();
            listForm.Show();
        }

        private void button7_Click(object sender, EventArgs e)  //Permission
        {

            UIPermissionForm listForm = new UIPermissionForm();
            listForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)  //Project
        {

            UIProjectForm listForm = new UIProjectForm();
            listForm.Show();
        }

        private void button2_Click(object sender, EventArgs e) //Task
        {
            UITaskForm listForm = new UITaskForm();
            listForm.Show();
        }

        private void button1_Click(object sender, EventArgs e) //User
        {
            UIUserForm listForm = new UIUserForm();
            listForm.Show();
        }
    }
}
