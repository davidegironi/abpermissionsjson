#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion


using System.Collections.Generic;

namespace AB.Permissions.Objects
{
    public class PermissionsApplicationsJSON
    {
        public string Name { get; set; }
        public List<PermissionsModulesJSON> Modules { get; set; }
    }
}
