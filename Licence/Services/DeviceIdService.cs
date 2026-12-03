using System;
using System.IO;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace Licence.Services
{
    public class DeviceIdService
    {
        private readonly string _directoryPath;
        private readonly string _filePath;

        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("Inteko.DeviceId.v1");

        public DeviceIdService()
        {
            _directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Inteko");

            _filePath = Path.Combine(_directoryPath, "device.id");
        }

        public string GetOrCreateDeviceId()
        {
            EnsureDirectory();

            // 1. Əvvəl lokal cache-dən oxumağa çalışırıq.
            var savedDeviceId = ReadDeviceId();

            if (IsValidGuid(savedDeviceId))
                return savedDeviceId;

            // 2. Fayl yoxdur və ya oxuna bilmir.
            // Hardware məlumatlarından eyni DeviceId-ni yenidən yaradırıq.
            var deviceId = CreateDeviceIdFromHardware();

            // 3. Sonrakı açılışların sürətli olması üçün saxlayırıq.
            SaveDeviceId(deviceId);

            return deviceId;
        }

        private void EnsureDirectory()
        {
            if (!Directory.Exists(_directoryPath))
                Directory.CreateDirectory(_directoryPath);
        }

        private string CreateDeviceIdFromHardware()
        {
            var machineGuid = GetMachineGuid();
            var biosSerial = GetBiosSerialNumber();
            var baseBoardSerial = GetBaseBoardSerialNumber();

            var source = Normalize(machineGuid) + "|" + Normalize(biosSerial) + "|" + Normalize(baseBoardSerial);

            if (string.IsNullOrWhiteSpace(source.Replace("|", string.Empty)))
            {
                throw new InvalidOperationException("Cihaz identifikatorunu yaratmaq üçün sistem məlumatları əldə edilə bilmədi.");
            }

            using (var sha256 = SHA256.Create())
            {
                var sourceBytes = Encoding.UTF8.GetBytes(source);

                var hash = sha256.ComputeHash(sourceBytes);

                // GUID 16 byte tələb edir.
                var guidBytes = new byte[16];

                Array.Copy(hash, guidBytes, guidBytes.Length);

                return new Guid(guidBytes).ToString();
            }
        }

        private string GetMachineGuid()
        {
            string registryPath = @"SOFTWARE\Microsoft\Cryptography";

            try
            {
                using (var key = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                using (var subKey = key.OpenSubKey(registryPath))
                {
                    var value = subKey?.GetValue("MachineGuid");
                    if (value != null)
                        return value.ToString();
                }
            }
            catch
            {
                // 64-bit registry oxunmazsa aşağıdakı fallback işləyəcək.
            }

            try
            {
                using (var key = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default))
                using (var subKey = key.OpenSubKey(registryPath))
                    return subKey?.GetValue("MachineGuid")?.ToString();
            }
            catch
            {
                return null;
            }
        }

        private string GetBiosSerialNumber()
        {
            return GetWmiValue("Win32_BIOS", "SerialNumber");
        }

        private string GetBaseBoardSerialNumber()
        {
            return GetWmiValue("Win32_BaseBoard", "SerialNumber");
        }

        private string GetWmiValue(string className, string propertyName)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher($"SELECT {propertyName} FROM {className}"))
                    foreach (ManagementObject item in searcher.Get())
                    {
                        var value = item[propertyName];
                        if (value == null)
                            continue;

                        var result = value.ToString().Trim();
                        if (!IsUsableHardwareValue(result))
                            continue;

                        return result;
                    }
            }
            catch
            {
                // Bəzi kompüterlərdə BIOS/WMI məlumatı
                // mövcud olmaya bilər.
            }

            return null;
        }

        private bool IsUsableHardwareValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var normalized = value.Trim().ToUpperInvariant();

            if (normalized == "DEFAULT STRING")
                return false;

            if (normalized == "TO BE FILLED BY O.E.M.")
                return false;

            if (normalized == "NONE")
                return false;

            if (normalized == "UNKNOWN")
                return false;

            return true;
        }

        private string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return value.Trim().ToUpperInvariant();
        }

        private void SaveDeviceId(string deviceId)
        {
            var plainBytes = Encoding.UTF8.GetBytes(deviceId);
            var protectedBytes = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.LocalMachine);

            File.WriteAllBytes(_filePath, protectedBytes);
        }

        private string ReadDeviceId()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return null;

                var protectedBytes = File.ReadAllBytes(_filePath);
                var plainBytes = ProtectedData.Unprotect(protectedBytes, Entropy, DataProtectionScope.LocalMachine);

                return Encoding.UTF8.GetString(plainBytes).Trim();
            }
            catch
            {
                return null;
            }
        }

        private bool IsValidGuid(string value)
        {
            Guid guid;
            return Guid.TryParse(value, out guid);
        }
    }
}