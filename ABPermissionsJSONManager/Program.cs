#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;

namespace AB.Permissions.Manager
{
    static class Program
    {
        public static bool isEditing = false;

        public static string appVersion = "";
        public static string appName = "";
        public static string appProduct = "";
        public static string appCopyright = "";
        public static string appWeblink = "";
        
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //get app info
            appVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
            appName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name.ToString();
            appProduct = ((System.Reflection.AssemblyProductAttribute)Attribute.GetCustomAttribute(System.Reflection.Assembly.GetExecutingAssembly(), typeof(System.Reflection.AssemblyProductAttribute), false)).Product;
            appCopyright = ((System.Reflection.AssemblyCopyrightAttribute)Attribute.GetCustomAttribute(System.Reflection.Assembly.GetExecutingAssembly(), typeof(System.Reflection.AssemblyCopyrightAttribute), false)).Copyright;
            appWeblink = "http://www.aviobrain.com";

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                //backup the previous configuration file
                System.IO.File.Copy(ConfigurationManager.AppSettings["permissionsJSONFilename"], ConfigurationManager.AppSettings["permissionsJSONFilename"] + ".bak", true);
            }
            catch{ }

            Application.Run(new FormMain());
        }
    }
}
