using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace RDP_Portal {
    public class Profile {
        private string _name = "";

        public string Name {
            get {
                if (!string.IsNullOrWhiteSpace(_name)) {
                    return _name;
                }
                if (!string.IsNullOrWhiteSpace(Computer)) {
                    return Computer.Trim();
                }
                return Language.T("NewProfilePlaceholder");
            }
            set => _name = (value ?? "").Trim();
        }

        /**
         * The name explicitly stored for this profile (empty means "use Computer").
         */
        [JsonIgnore]
        public string StoredName => _name;

        public string Filename { get; set; } = "";
        public string Computer { get; set; } = "";
        public string Username { get; set; } = "";

        /**
         * Encrypted Password used by mstsc.exe
         */
        public string GetRDPEncryptedPassword() {
            var mstscpw = new Mstscpw();
            return mstscpw.encryptpw(this.Password);
        }

        /**
         * Encrypted Password in config.json
         */
        public string EncryptedPassword { get; set; } = "";

        [JsonIgnore]
        public string Password {
            get {
                if (EncryptedPassword == "") {
                    return EncryptedPassword;
                }
                try {
                    return EncryptedPassword.Decrypt();
                } catch {
                    return "";
                }
            }
            set => EncryptedPassword = (value ?? "").Encrypt();
        }

        public string Domain { get; set; } = "";

        public void PrepareRdpFile() {
            if (string.IsNullOrEmpty(Filename)) {
                string name;
                while (true) {
                    name = Config.rdpDir + "\\" + StringUtil.GenerateName(8) + ".rdp";
                    if (!File.Exists(name)) {
                        break;
                    }
                }
                Filename = name;
            }

            var lines = File.Exists(Filename) ? File.ReadAllLines(Filename) : new string[0];

            // These settings are always managed by RDP Portal so the connection opens
            // full screen and fits the current monitor, even for old .rdp files.
            var removeList = new[] {
                "full address:",
                "username:",
                "password",
                "domain:",
                "winposstr",
                "screen mode id:",
                "desktopwidth:",
                "desktopheight:",
                "use multimon:",
                "smart sizing:",
                "dynamic resolution:",
                "selectedmonitors:",
            };

            var result = new List<string>();

            foreach (var line in lines) {
                var ok = true;

                foreach (var startKeyword in removeList) {
                    if (line.StartsWith(startKeyword)) {
                        ok = false;
                        break;
                    }
                }

                if (ok && line.Trim().Length > 0) {
                    result.Add(line);
                }
            }

            if (!string.IsNullOrWhiteSpace(Computer)) {
                result.Add("full address:s:" + Computer.Trim());
            }

            if (!string.IsNullOrWhiteSpace(Username)) {
                result.Add("username:s:" + Username.Trim());
            }

            if (!string.IsNullOrWhiteSpace(Password)) {
                result.Add("password 51:b:" + GetRDPEncryptedPassword());
            }

            if (!string.IsNullOrWhiteSpace(Domain)) {
                result.Add("domain:s:" + Domain.Trim());
            }

            // Full screen, using the current primary display resolution.
            var bounds = Screen.PrimaryScreen.Bounds;
            result.Add("screen mode id:i:2");
            result.Add("use multimon:i:0");
            result.Add("desktopwidth:i:" + bounds.Width);
            result.Add("desktopheight:i:" + bounds.Height);
            result.Add("dynamic resolution:i:1");
            result.Add("smart sizing:i:1");
            result.Add("authentication level:i:0");
            result.Add("prompt for credentials:i:0");
            result.Add("promptcredentialonce:i:0");

            File.WriteAllLines(Filename, result);
        }

        [JsonIgnore] public bool JustAdded { get; set; } = false;

        public void Delete() {
            try {
                if (!string.IsNullOrEmpty(Filename) && File.Exists(Filename)) {
                    File.Delete(Filename);
                }
            } catch (Exception) {

            }
        }
    }
}
