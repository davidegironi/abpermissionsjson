#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AB.Permissions.Manager
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Program.isEditing)
                return;
        }

        private void FormMain_Load(object sender, EventArgs e)
        { }

        private void ShowForm(Type t)
        {
            bool loadme = true;
            Form f = null;
            foreach (Form fa in this.MdiChildren)
            {
                if (fa.GetType() == t)
                {
                    f = fa;
                    loadme = false;
                }
            }
            if (loadme)
            {
                f = (Form)Activator.CreateInstance(t);
                f.MdiParent = this;
                f.WindowState = FormWindowState.Minimized;
                f.Show();
                f.WindowState = FormWindowState.Maximized;
            }
            else
            {
                f.Show();
                f.WindowState = FormWindowState.Maximized;
            }
        }

        private void minimizeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.isEditing)
                return;

            foreach (Form fa in this.MdiChildren)
            {
                fa.WindowState = FormWindowState.Minimized;
            }
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.isEditing)
                return;

            foreach (Form fa in this.MdiChildren)
            {
                fa.Close();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.isEditing)
                return;

            if (MessageBox.Show("Exit this application?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.isEditing)
                return;

            new FormAbout().ShowDialog();
        }

        private void applicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.isEditing)
                return;

            ShowForm(typeof(FormApplications));
        }

        private void modulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.isEditing)
                return;

            ShowForm(typeof(FormModules));
        }

        private void permissionsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (Program.isEditing)
                return;

            ShowForm(typeof(FormPermissions));
        }
    }
}
