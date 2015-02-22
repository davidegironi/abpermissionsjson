#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using AB.Utils.Crypto.RSA;
using AB.Permissions.Objects;
using Newtonsoft.Json;

namespace AB.Permissions
{
    public class ABPermissionsJSON
    {
        private List<string> permissions = new List<string>();

        /// <summary>
        /// ABPermissionsJSON costructor
        /// </summary>
        public ABPermissionsJSON()
        {
        }

        /// <summary>
        /// Load a model
        /// </summary>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="username"></param>
        /// <param name="permissionsJSONFileName"></param>
        public ABPermissionsJSON(string application, string module, string username, string permissionsJSONFileName)
        {
            PermissionsJSON permissionsjson = GetPermissionsJSON(permissionsJSONFileName);
            permissions = GetPermissions(application, module, username, permissionsjson).ToList();
        }


        /// <summary>
        /// Load an encrypted model
        /// </summary>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="username"></param>
        /// <param name="permissionsJSONFileName"></param>
        public ABPermissionsJSON(string application, string module, string username, string permissionsJSONFileName, string publicKeyRSA)
        {
            PermissionsJSON permissionsjson = GetCryptPermissionsJSON(permissionsJSONFileName, publicKeyRSA);
            permissions = GetPermissions(application, module, username, permissionsjson).ToList();
        }

        
        /// <summary>
        /// Check the permission
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public bool CheckPermission(string permissionName)
        {
            if (permissions.Any(s => s == permissionName))
                return true;
            else
                return false;
        }


        /// <summary>
        /// Load a configuration file
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static PermissionsJSON GetPermissionsJSON(string filename)
        {
            PermissionsJSON permissionsjson = new PermissionsJSON();
            try
            {
                string jsontext = System.IO.File.ReadAllText(filename);

                permissionsjson = DeserializePermissionsJSON(jsontext);
            }
            catch { }

            return permissionsjson;
        }


        /// <summary>
        /// Save to a configuration file
        /// </summary>
        /// <param name="permissionsJSON"></param>
        /// <param name="filename"></param>
        public static void SetPermissionsJSON(PermissionsJSON permissionsJSON, string filename)
        {
            try
            {
                string jsontext = SerializePermissionsJSON(permissionsJSON);

                System.IO.StreamWriter file = new System.IO.StreamWriter(filename);
                file.WriteLine(jsontext);
                file.Close();
            }
            catch { }
        }

        
        /// <summary>
        /// Load a crypted configuration file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="publicKeyRSA"></param>
        /// <returns></returns>
        public static PermissionsJSON GetCryptPermissionsJSON(string filename, string publicKeyRSA)
        {
            PermissionsJSON permissionsjson = new PermissionsJSON();
            try
            {
                string jsontext = System.IO.File.ReadAllText(filename);

                ABRSAHelper.PublicKey publicKey = (ABRSAHelper.PublicKey)ABRSAHelper.GetPublicKey(publicKeyRSA);
                byte[] dec_jsontextb = ABRSAHelper.Decrypt(publicKey, Convert.FromBase64String(jsontext));
                string dec_jsontext = System.Text.Encoding.Unicode.GetString(dec_jsontextb);

                permissionsjson = DeserializePermissionsJSON(dec_jsontext);
            }
            catch { }

            return permissionsjson;
        }


        /// <summary>
        /// Save to a crypted configuration file
        /// </summary>
        /// <param name="permissionsJSON"></param>
        /// <param name="filename"></param>
        /// <param name="privateKeyRSA"></param>
        public static void SetCryptPermissionsJSON(PermissionsJSON permissionsJSON, string filename, string privateKeyRSA)
        {
            try
            {
                string jsontext = SerializePermissionsJSON(permissionsJSON);

                ABRSAHelper.PrivateKey privateKey = (ABRSAHelper.PrivateKey)ABRSAHelper.GetPrivateKey(privateKeyRSA);
                byte[] enc_jsontextb = ABRSAHelper.Encrypt(privateKey, System.Text.Encoding.Unicode.GetBytes(jsontext));
                string enc_jsontext = Convert.ToBase64String(enc_jsontextb);

                System.IO.StreamWriter file = new System.IO.StreamWriter(filename);
                file.WriteLine(enc_jsontext);
                file.Close();
            }
            catch { }
        }


        /// <summary>
        /// Load permissions given a model
        /// user "*" means, every user
        /// </summary>
        /// <param name="permissionsJSON"></param>
        /// <returns></returns>
        private IList<string> GetPermissions(string application, string module, string username, PermissionsJSON permissionsJSON)
        {
            List<string> permissions = new List<string>();

            try
            {
                //load permissions
                permissions = permissionsJSON.Applications.Where(
                                         x => x.Name == application).FirstOrDefault().Modules.Where(
                                         x => x.Name == module).FirstOrDefault().Permissions.Where(
                                         x => x.Users.Any(q => q.Username.ToLower() == username.ToLower()) || x.Users.Any(q => q.Username == "*")).Select(
                                         x => x.Name).ToList();
            }
            catch { }

            return permissions;
        }


        /// <summary>
        /// Get a model by a json string
        /// </summary>
        /// <param name="jsontext"></param>
        /// <returns></returns>
        private static PermissionsJSON DeserializePermissionsJSON(string jsontext)
        {
            PermissionsJSON permissionsjson = new PermissionsJSON();
            try
            {
                permissionsjson = JsonConvert.DeserializeObject<PermissionsJSON>(jsontext);
            }
            catch { }
            return permissionsjson;
        }


        /// <summary>
        /// Get the json string of a model
        /// </summary>
        /// <param name="permissionsJSON"></param>
        /// <returns></returns>
        private static string SerializePermissionsJSON(PermissionsJSON permissionsJSON)
        {
            string jsontext = "";
            try
            {
                jsontext = JsonConvert.SerializeObject(permissionsJSON, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Include });
            }
            catch { }
            return jsontext;
        }

    }
}
