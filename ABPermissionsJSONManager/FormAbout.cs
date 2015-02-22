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
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();
        }

        private void FormAbout_Load(object sender, EventArgs e)
        {
            string info_s =
"---------------------------------------------" + Environment.NewLine +
Program.appProduct + Environment.NewLine +
"---------------------------------------------" + Environment.NewLine +
"version: " + Program.appVersion + Environment.NewLine +
"---------------------------------------------" + Environment.NewLine +
Program.appCopyright + Environment.NewLine +
Program.appWeblink + Environment.NewLine +
"---------------------------------------------" + Environment.NewLine +
"By loading or using the Software, you agree to the terms of the License provided." + Environment.NewLine +
"---------------------------------------------";

            this.textBox_info.Text = info_s;
            this.button_Ok.Select();
        }

        private void button_OK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
