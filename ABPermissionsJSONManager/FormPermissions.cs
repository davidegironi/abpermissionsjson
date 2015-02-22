#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AB.Permissions;
using AB.Permissions.Objects;
using AB.Utils.Data;

namespace AB.Permissions.Manager
{
    public partial class FormPermissions : Form
    {
        private static bool _bindingSourceEnabled = false;
        private static bool _formReloadData = false;
        private enum Actions { C, R, U, D, parentC, parentR, parentU, parentD, childC, childR, childU, childD };

        PermissionsJSON permissionsjson = new PermissionsJSON();

        readonly string permissionsJSONFilename = "";
        readonly bool permissionsJSONCryptEnabled = false;
        readonly string permissionsJSONCryptFilename = "";
        readonly string permissionsJSONCryptPublicKey = "";
        readonly string permissionsJSONCryptPrivateKey = "";

        public FormPermissions()
        {
            InitializeComponent();

            permissionsJSONFilename = ConfigurationManager.AppSettings["PermissionsJSONFilename"];
            permissionsJSONCryptFilename = ConfigurationManager.AppSettings["PermissionsJSONCryptFilename"];
            permissionsJSONCryptEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["PermissionsJSONCryptEnabled"]);
            permissionsJSONCryptPublicKey = ConfigurationManager.AppSettings["PermissionsJSONCryptPublicKey"];
            permissionsJSONCryptPrivateKey = ConfigurationManager.AppSettings["PermissionsJSONCryptPrivateKey"];
        }

        private void FormPermissions_FormClosing(object sender, FormClosingEventArgs e)
        {
            //inhibit close if we are editing
            if (Program.isEditing)
                e.Cancel = true;
        }

        private void FormPermissions_Activated(object sender, EventArgs e)
        {
            //reload on form activation
            if (_formReloadData)
            {
                FormPermissions_Load(sender, e);
                _formReloadData = false;
            }
        }

        private void FormPermissions_Deactivate(object sender, EventArgs e)
        {
            //arm reload on form activation
            _formReloadData = true;
        }

        private void FormPermissions_Load(object sender, EventArgs e)
        {
            permissionsjson = ABPermissionsJSON.GetPermissionsJSON(permissionsJSONFilename);

            comboBox_search_applications.Items.Clear();
            foreach (PermissionsApplicationsJSON r in permissionsjson.Applications.OrderBy(x => x.Name))
            {
                comboBox_search_applications.Items.Add(r.Name);
            }
            comboBox_search_applications.SelectedIndex = -1;
            comboBox_search_applications_SelectedIndexChanged(null, null);

            permissionsPermissionsJSONBindingSource.Sort = "Name";
            permissionsUsersJSONBindingSource.Sort = "Username";

            SetEditingMode(Actions.R);
        }

        private void comboBox_search_applications_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_search_applications.SelectedIndex != -1)
            {
                comboBox_search_modules.Items.Clear();
                foreach (PermissionsModulesJSON r in permissionsjson.Applications.Where(x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.OrderBy(x => x.Name))
                {
                    comboBox_search_modules.Items.Add(r.Name);
                }
                comboBox_search_modules.SelectedIndex = -1;
                comboBox_search_modules_SelectedIndexChanged(null, null);
            }
            else
            {
                comboBox_search_modules.Items.Clear();
                comboBox_search_modules_SelectedIndexChanged(null, null);
            }
        }

        private void comboBox_search_modules_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_search_modules.SelectedIndex != -1)
            {
                IEnumerable<PermissionsPermissionsJSON> abermissionsjson_permissionsL = permissionsjson.Applications.Where(
                    x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                    x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.ToList();

                _bindingSourceEnabled = false;
                permissionsPermissionsJSONBindingSource.DataSource = ABDataUtils.ToDataTable<PermissionsPermissionsJSON>(abermissionsjson_permissionsL);
                permissionsPermissionsJSONBindingSource.RemoveFilter();
                _bindingSourceEnabled = true;
                permissionsPermissionsJSONBindingSource_CurrentChanged(null, null);
            }
            else
            {
                permissionsPermissionsJSONBindingSource.Filter = "Name = 'null999'";
            }
        }

        private string permissions_name = null;

        private void permissionsPermissionsJSONBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (!_bindingSourceEnabled)
                return;

            permissions_name = null;
            try
            {
                permissions_name = (((DataRowView)permissionsPermissionsJSONBindingSource.Current).Row).Field<string>("Name");
            }
            catch { }

            if (permissions_name != null && comboBox_search_applications.SelectedIndex != -1 && comboBox_search_modules.SelectedIndex != -1)
            {
                IEnumerable<PermissionsUsersJSON> abermissionsjson_usersL = permissionsjson.Applications.Where(
                    x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                    x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.Where(
                    x => x.Name == permissions_name).FirstOrDefault().Users.ToList();

                _bindingSourceEnabled = false;
                permissionsUsersJSONBindingSource.DataSource = ABDataUtils.ToDataTable<PermissionsUsersJSON>(abermissionsjson_usersL);
                permissionsUsersJSONBindingSource.RemoveFilter();
                _bindingSourceEnabled = true;
                permissionsUsersJSONBindingSource_CurrentChanged(null, null);
            }
            else
            {
                permissionsUsersJSONBindingSource.Filter = "Username = 'null999'";
            }
        }

        private static Actions _editingMode = Actions.R;
        private void SetEditingMode(Actions action)
        {
            if (action == Actions.C || action == Actions.R || action == Actions.U || action == Actions.D)
                _editingMode = action;

            if (action == Actions.U || action == Actions.C)
            {
                Program.isEditing = true;

                comboBox_search_applications.Enabled = false;
                comboBox_search_modules.Enabled = false;

                button_new.Enabled = false;
                button_edit.Enabled = false;
                button_delete.Enabled = false;

                button_save.Enabled = true;
                button_undo.Enabled = true;

                nameTextBox.ReadOnly = false;

                dataGridView_main.Enabled = false;

                SetEditingMode_users(Actions.parentU);
            }
            else if (action == Actions.R || action == Actions.childR)
            {
                Program.isEditing = false;

                comboBox_search_applications.Enabled = true;
                comboBox_search_modules.Enabled = true;

                button_new.Enabled = true;
                button_edit.Enabled = true;
                button_delete.Enabled = true;

                button_save.Enabled = false;
                button_undo.Enabled = false;

                nameTextBox.ReadOnly = true;

                dataGridView_main.Enabled = true;

                SetEditingMode_users(Actions.parentR);
            }
            else if (action == Actions.childU)
            {
                Program.isEditing = false;

                comboBox_search_applications.Enabled = false;
                comboBox_search_modules.Enabled = false;

                button_new.Enabled = false;
                button_edit.Enabled = false;
                button_delete.Enabled = false;

                button_save.Enabled = false;
                button_undo.Enabled = false;

                nameTextBox.ReadOnly = true;

                dataGridView_main.Enabled = false;

                SetEditingMode_users(Actions.parentR);
            }
        }

        private void button_new_Click(object sender, EventArgs e)
        {
            if (comboBox_search_applications.SelectedIndex != -1 && comboBox_search_modules.SelectedIndex != -1)
            {
                permissionsPermissionsJSONBindingSource.AddNew();

                SetEditingMode(Actions.C);
            }
        }

        private void button_edit_Click(object sender, EventArgs e)
        {
            if (permissions_name != null)
            {
                SetEditingMode(Actions.U);
            }
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (permissions_name != null)
            {
                if (MessageBox.Show("Do you really want to delete this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    permissionsjson.Applications.Where(
                        x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                        x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.RemoveAll(
                            x => x.Name == permissions_name);

                    permissionsPermissionsJSONBindingSource.RemoveCurrent();

                    button_save_Click(null, null);
                }
            }
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            if (_editingMode == Actions.C || _editingMode == Actions.U)
            {
                if ((((DataRowView)permissionsPermissionsJSONBindingSource.Current).Row).Field<string>("Name") == "")
                    return;

                int count = permissionsjson.Applications.Where(
                        x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                        x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.Where(
                            x => x.Name == (((DataRowView)permissionsPermissionsJSONBindingSource.Current).Row).Field<string>("Name")).Count();

                if (_editingMode == Actions.C && count > 0)
                    return;
                else if (_editingMode == Actions.U && count > 0 && (((DataRowView)permissionsPermissionsJSONBindingSource.Current).Row).Field<string>("Name") != permissions_name)
                    return;
            }

            if (_editingMode == Actions.C)
            {
                permissionsjson.Applications.Where(
                    x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                    x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.Add(
                        new PermissionsPermissionsJSON()
                        {
                            Name = (((DataRowView)permissionsPermissionsJSONBindingSource.Current).Row).Field<string>("Name"),
                            Users = new List<PermissionsUsersJSON>()
                        });
            }
            else if (_editingMode == Actions.U)
            {
                permissionsjson.Applications.Where(
                    x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                    x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.Where(
                    x => x.Name == permissions_name).FirstOrDefault().Name = (((DataRowView)permissionsPermissionsJSONBindingSource.Current).Row).Field<string>("Name");
            }

            string current_id = "";
            try
            {
                current_id = (((DataRowView)permissionsPermissionsJSONBindingSource.Current).Row).Field<string>("Name");
            }
            catch { }

            permissionsPermissionsJSONBindingSource.EndEdit();

            ABPermissionsJSON.SetPermissionsJSON(permissionsjson, permissionsJSONFilename);
            if (permissionsJSONCryptEnabled)
                ABPermissionsJSON.SetCryptPermissionsJSON(permissionsjson, permissionsJSONCryptFilename, permissionsJSONCryptPrivateKey);

            SetEditingMode(Actions.R);

            permissionsPermissionsJSONBindingSource_CurrentChanged(null, null);

            permissionsPermissionsJSONBindingSource.Position = permissionsPermissionsJSONBindingSource.Find("Name", current_id);
        }

        private void button_undo_Click(object sender, EventArgs e)
        {
            permissionsPermissionsJSONBindingSource.CancelEdit();

            SetEditingMode(Actions.R);

            permissionsPermissionsJSONBindingSource_CurrentChanged(null, null);
        }

        private string users_username = null;

        private void permissionsUsersJSONBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (!_bindingSourceEnabled)
                return;

            users_username = null;
            try
            {
                users_username = (((DataRowView)permissionsUsersJSONBindingSource.Current).Row).Field<string>("Username");
            }
            catch { }
        }

        private static Actions _editingMode_users = Actions.R;
        private void SetEditingMode_users(Actions action)
        {
            if (action == Actions.C || action == Actions.R || action == Actions.U || action == Actions.D)
                _editingMode_users = action;

            if (action == Actions.U || action == Actions.C)
            {
                SetEditingMode(Actions.childU);

                button_users_new.Enabled = false;
                button_users_edit.Enabled = false;
                button_users_delete.Enabled = false;

                button_users_save.Enabled = true;
                button_users_undo.Enabled = true;

                usernameTextBox.ReadOnly = false;

                dataGridView_users_main.Enabled = false;
            }
            else if (action == Actions.R || action == Actions.parentR)
            {
                if (action == Actions.R)
                    SetEditingMode(Actions.childR);

                button_users_new.Enabled = true;
                button_users_edit.Enabled = true;
                button_users_delete.Enabled = true;

                button_users_save.Enabled = false;
                button_users_undo.Enabled = false;

                usernameTextBox.ReadOnly = true;

                dataGridView_users_main.Enabled = true;
            }
            else if (action == Actions.parentU)
            {
                button_users_new.Enabled = false;
                button_users_edit.Enabled = false;
                button_users_delete.Enabled = false;

                button_users_save.Enabled = false;
                button_users_undo.Enabled = false;

                usernameTextBox.ReadOnly = true;

                dataGridView_users_main.Enabled = false;
            }
        }

        private void button_users_new_Click(object sender, EventArgs e)
        {
            if (permissions_name != null)
            {
                permissionsUsersJSONBindingSource.AddNew();

                SetEditingMode_users(Actions.C);
            }
        }

        private void button_users_edit_Click(object sender, EventArgs e)
        {
            if (users_username != null)
            {
                SetEditingMode_users(Actions.U);
            }
        }

        private void button_users_delete_Click(object sender, EventArgs e)
        {
            if (users_username != null)
            {
                if (MessageBox.Show("Do you really want to delete this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    permissionsjson.Applications.Where(
                        x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                        x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.Where(
                        x => x.Name == permissions_name).FirstOrDefault().Users.RemoveAll(
                        x => x.Username == users_username);

                    permissionsUsersJSONBindingSource.RemoveCurrent();

                    button_users_save_Click(null, null);
                }
            }
        }

        private void button_users_save_Click(object sender, EventArgs e)
        {
            if (_editingMode_users == Actions.C || _editingMode_users == Actions.U)
            {
                if ((((DataRowView)permissionsUsersJSONBindingSource.Current).Row).Field<string>("Username") == "")
                    return;

                int count = permissionsjson.Applications.Where(
                        x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                        x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.Where(
                        x => x.Name == permissions_name).FirstOrDefault().Users.Where(
                            x => x.Username == (((DataRowView)permissionsUsersJSONBindingSource.Current).Row).Field<string>("Username")).Count();

                if (_editingMode_users == Actions.C && count > 0)
                    return;
                else if (_editingMode_users == Actions.U && count > 0 && (((DataRowView)permissionsUsersJSONBindingSource.Current).Row).Field<string>("Username") != users_username)
                    return;
            }

            if (_editingMode_users == Actions.C)
            {
                permissionsjson.Applications.Where(
                    x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                    x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.Where(
                    x => x.Name == permissions_name).FirstOrDefault().Users.Add(
                        new PermissionsUsersJSON()
                        {
                            Username = (((DataRowView)permissionsUsersJSONBindingSource.Current).Row).Field<string>("Username")
                        });
            }
            else if (_editingMode_users == Actions.U)
            {
                permissionsjson.Applications.Where(
                    x => x.Name == comboBox_search_applications.SelectedItem.ToString()).FirstOrDefault().Modules.Where(
                    x => x.Name == comboBox_search_modules.SelectedItem.ToString()).FirstOrDefault().Permissions.Where(
                    x => x.Name == permissions_name).FirstOrDefault().Users.Where(
                    x => x.Username == users_username).FirstOrDefault().Username = (((DataRowView)permissionsUsersJSONBindingSource.Current).Row).Field<string>("Username");
            }

            string current_id = "";
            try
            {
                current_id = (((DataRowView)permissionsUsersJSONBindingSource.Current).Row).Field<string>("Username");
            }
            catch { }

            permissionsUsersJSONBindingSource.EndEdit();

            ABPermissionsJSON.SetPermissionsJSON(permissionsjson, permissionsJSONFilename);
            if (permissionsJSONCryptEnabled)
                ABPermissionsJSON.SetCryptPermissionsJSON(permissionsjson, permissionsJSONCryptFilename, permissionsJSONCryptPrivateKey);

            SetEditingMode_users(Actions.R);

            permissionsUsersJSONBindingSource_CurrentChanged(null, null);

            permissionsUsersJSONBindingSource.Position = permissionsUsersJSONBindingSource.Find("Username", current_id);
        }

        private void button_users_undo_Click(object sender, EventArgs e)
        {
            permissionsUsersJSONBindingSource.CancelEdit();

            SetEditingMode_users(Actions.R);

            permissionsUsersJSONBindingSource_CurrentChanged(null, null);
        }

    }
}
