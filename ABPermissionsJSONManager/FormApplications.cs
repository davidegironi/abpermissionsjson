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
    public partial class FormApplications : Form
    {
        private static bool _bindingSourceEnabled = false;
        private static bool _formReloadData = false;
        private enum Actions { C, R, U, D };

        PermissionsJSON permissionsjson = new PermissionsJSON();

        readonly string permissionsJSONFilename = "";
        readonly bool permissionsJSONCryptEnabled = false;
        readonly string permissionsJSONCryptFilename = "";
        readonly string permissionsJSONCryptPublicKey = "";
        readonly string permissionsJSONCryptPrivateKey = "";

        public FormApplications()
        {
            InitializeComponent();

            permissionsJSONFilename = ConfigurationManager.AppSettings["PermissionsJSONFilename"];
            permissionsJSONCryptFilename = ConfigurationManager.AppSettings["PermissionsJSONCryptFilename"];
            permissionsJSONCryptEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["PermissionsJSONCryptEnabled"]);
            permissionsJSONCryptPublicKey = ConfigurationManager.AppSettings["PermissionsJSONCryptPublicKey"];
            permissionsJSONCryptPrivateKey = ConfigurationManager.AppSettings["PermissionsJSONCryptPrivateKey"];
        }
        
        private void FormApplications_FormClosing(object sender, FormClosingEventArgs e)
        {
            //inhibit close if we are editing
            if (Program.isEditing)
                e.Cancel = true;
        }

        private void FormApplications_Activated(object sender, EventArgs e)
        {
            //reload on form activation
            if (_formReloadData)
            {
                FormApplications_Load(sender, e);
                _formReloadData = false;
            }
        }

        private void FormApplications_Deactivate(object sender, EventArgs e)
        {
            //arm reload on form activation
            _formReloadData = true;
        }

        private void FormApplications_Load(object sender, EventArgs e)
        {
            permissionsjson = ABPermissionsJSON.GetPermissionsJSON(permissionsJSONFilename);

            //build database if void
            try
            {
                permissionsjson.Applications.Count();
            }
            catch
            {
                permissionsjson.Applications = new List<PermissionsApplicationsJSON>();
                ABPermissionsJSON.SetPermissionsJSON(permissionsjson, permissionsJSONFilename);
                if(permissionsJSONCryptEnabled)
                    ABPermissionsJSON.SetCryptPermissionsJSON(permissionsjson, permissionsJSONCryptFilename, permissionsJSONCryptPrivateKey);
                permissionsjson = ABPermissionsJSON.GetPermissionsJSON(permissionsJSONFilename);
            }

            permissionsApplicationsJSONBindingSource.Sort = "Name";

            IEnumerable<PermissionsApplicationsJSON> abermissionsjson_applicationsL = permissionsjson.Applications.ToList();

            _bindingSourceEnabled = false;
            permissionsApplicationsJSONBindingSource.DataSource = ABDataUtils.ToDataTable<PermissionsApplicationsJSON>(abermissionsjson_applicationsL);
            permissionsApplicationsJSONBindingSource.RemoveFilter();
            _bindingSourceEnabled = true;
            permissionsApplicationsJSONBindingSource_CurrentChanged(null, null);

            SetEditingMode(Actions.R);
        }

        private string applications_name = null;

        private void permissionsApplicationsJSONBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (!_bindingSourceEnabled)
                return;

            applications_name = null;
            try
            {
                applications_name = (((DataRowView)permissionsApplicationsJSONBindingSource.Current).Row).Field<string>("Name");
            }
            catch { }
        }

        private static Actions _editingMode = Actions.R;
        private void SetEditingMode(Actions action)
        {
            if (action == Actions.C || action == Actions.R || action == Actions.U || action == Actions.D)
                _editingMode = action;

            if (action == Actions.U || action == Actions.C)
            {
                Program.isEditing = true;
                
                button_new.Enabled = false;
                button_edit.Enabled = false;
                button_delete.Enabled = false;

                button_save.Enabled = true;
                button_undo.Enabled = true;

                nameTextBox.ReadOnly = false;

                dataGridView_main.Enabled = false;
            }
            else if (action == Actions.R)
            {
                Program.isEditing = false;

                button_new.Enabled = true;
                button_edit.Enabled = true;
                button_delete.Enabled = true;

                button_save.Enabled = false;
                button_undo.Enabled = false;

                nameTextBox.ReadOnly = true;

                dataGridView_main.Enabled = true;
            }
        }

        private void button_new_Click(object sender, EventArgs e)
        {
            permissionsApplicationsJSONBindingSource.AddNew();

            SetEditingMode(Actions.C);
        }

        private void button_edit_Click(object sender, EventArgs e)
        {
            if (applications_name != null)
            {
                SetEditingMode(Actions.U);
            }
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (applications_name != null)
            {
                if (MessageBox.Show("Do you really want to delete this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    permissionsjson.Applications.RemoveAll(
                        x => x.Name == applications_name);

                    permissionsApplicationsJSONBindingSource.RemoveCurrent();

                    button_save_Click(null, null);
                }
            }
        }
        
        private void button_save_Click(object sender, EventArgs e)
        {
            if (_editingMode == Actions.C || _editingMode == Actions.U)
            {
                if ((((DataRowView)permissionsApplicationsJSONBindingSource.Current).Row).Field<string>("Name") == "")
                    return;

                int count = permissionsjson.Applications.Where(x => x.Name == (((DataRowView)permissionsApplicationsJSONBindingSource.Current).Row).Field<string>("Name")).Count();

                if (_editingMode == Actions.C && count > 0)
                    return;
                else if (_editingMode == Actions.U && count > 0 && (((DataRowView)permissionsApplicationsJSONBindingSource.Current).Row).Field<string>("Name") != applications_name)
                    return;

            }

            if (_editingMode == Actions.C)
            {
                permissionsjson.Applications.Add(
                        new PermissionsApplicationsJSON()
                        {
                            Name = (((DataRowView)permissionsApplicationsJSONBindingSource.Current).Row).Field<string>("Name"),
                            Modules = new List<PermissionsModulesJSON>()
                        });
            }
            else if (_editingMode == Actions.U)
            {
                permissionsjson.Applications.Where(
                    x => x.Name == applications_name).FirstOrDefault().Name = (((DataRowView)permissionsApplicationsJSONBindingSource.Current).Row).Field<string>("Name");
            }

            string current_id = "";
            try
            {
                current_id = (((DataRowView)permissionsApplicationsJSONBindingSource.Current).Row).Field<string>("Name");
            }
            catch { }

            permissionsApplicationsJSONBindingSource.EndEdit();

            ABPermissionsJSON.SetPermissionsJSON(permissionsjson, permissionsJSONFilename);
            if (permissionsJSONCryptEnabled)
                ABPermissionsJSON.SetCryptPermissionsJSON(permissionsjson, permissionsJSONCryptFilename, permissionsJSONCryptPrivateKey);

            SetEditingMode(Actions.R);

            permissionsApplicationsJSONBindingSource_CurrentChanged(null, null);

            permissionsApplicationsJSONBindingSource.Position = permissionsApplicationsJSONBindingSource.Find("Name", current_id);
        }

        private void button_undo_Click(object sender, EventArgs e)
        {
            permissionsApplicationsJSONBindingSource.CancelEdit();

            SetEditingMode(Actions.R);

            permissionsApplicationsJSONBindingSource_CurrentChanged(null, null);
        }

    }
}
