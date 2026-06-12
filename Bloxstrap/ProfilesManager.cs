using Bloxstrap.Models.Persistable;
using System.Collections.ObjectModel;
using System.Xml.Linq;

namespace Bloxstrap
{
    public class ProfilesManager : JsonManager<ObservableCollection<Profile>>
    {
        public override string ClassName => nameof(ProfilesManager);

        public override string LOG_IDENT_CLASS => ClassName;

        public Profile? GetProfile(string name)
        {
            return Prop.FirstOrDefault(p => p.Name == name);
        }

        public void CreateProfile(string name)
        {
            if (GetProfile(name) is not null)
                return;

            // Create a new profile with current settings
            var profile = new Profile
            {
                Name = name,
                Settings = new Settings(),
                FastFlags = new Dictionary<string, object>(App.FastFlags.Prop),
                GlobalSettingsXml = App.GlobalSettings.Document?.ToString()
            };

            // Copy current settings into profile
            foreach (var prop in typeof(Settings).GetProperties())
            {
                prop.SetValue(profile.Settings, prop.GetValue(App.Settings.Prop));
            }

            Prop.Add(profile);
            Save();
        }

        public void SwitchToProfile(string name)
        {
            var profile = GetProfile(name);
            if (profile is null)
                return;

            // Switch to this profile
            App.Settings.Prop.ActiveProfileName = name;

            // Restore Settings
            foreach (var prop in typeof(Settings).GetProperties())
            {
                prop.SetValue(App.Settings.Prop, prop.GetValue(profile.Settings));
            }

            // Restore FastFlags
            App.FastFlags.Prop.Clear();
            foreach (var kvp in profile.FastFlags)
            {
                App.FastFlags.Prop[kvp.Key] = kvp.Value;
            }

            // Restore GlobalSettings
            if (!string.IsNullOrEmpty(profile.GlobalSettingsXml))
            {
                App.GlobalSettings.Document = XDocument.Parse(profile.GlobalSettingsXml);
            }

            App.Settings.Save();
            App.FastFlags.Save();
            App.GlobalSettings.Save();
        }

        public void SaveCurrentProfile()
        {
            var profile = GetProfile(App.Settings.Prop.ActiveProfileName);
            if (profile is null)
            {
                CreateProfile(App.Settings.Prop.ActiveProfileName);
                return;
            }

            // Update profile with current settings
            foreach (var prop in typeof(Settings).GetProperties())
            {
                prop.SetValue(profile.Settings, prop.GetValue(App.Settings.Prop));
            }

            // Update FastFlags
            profile.FastFlags = new Dictionary<string, object>(App.FastFlags.Prop);

            // Update GlobalSettings
            profile.GlobalSettingsXml = App.GlobalSettings.Document?.ToString();

            Save();
        }

        public void DeleteProfile(string name)
        {
            var profile = GetProfile(name);
            if (profile is not null)
            {
                Prop.Remove(profile);
                Save();
            }
        }
    }
}
