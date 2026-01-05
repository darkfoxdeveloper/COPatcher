using IniParser;
using IniParser.Model;
using System.Diagnostics;
using System.Globalization;
using System.Text;

class Program
{
    // ConquerExePatcher: Used for patch Conquer executable of V5187 for bypass screen height lock and 'set ScreenModeRecord=2 in GameSetup.ini' and 'modify some parameters of x and y in GUI.ini'
    static void Main(string[] args)
    {
        string quality = "high";
        if (args.Length < 1)
        {
            if (Debugger.IsAttached)
            {
                Console.WriteLine("Debugger mode. Using default path for test: C:\\Users\\crist\\OneDrive\\Escritorio\\COOfficial5187\\Conquer.exe");
                args = new string[] { "C:\\Users\\crist\\OneDrive\\Escritorio\\COOfficial5187\\Conquer.exe" };
            }
            else
            {
                Console.WriteLine("Usage: Patcher.exe <executable_name> <quality> (quality is optional)");
                return;
            }
        } else
        {
            if (args.Length > 1)
            {
                quality = args[1].ToLower();
            }
        }
        string filePath = args[0];
        string mask = "xxxxxxx??xxxx?x??xxxx?x????x?xxxxxx";
        string oldHex = @"\x6A\x01\x68\x8D\x00\x00\x00\xFF\x15\xF4\xD9\x67\x00\x50\xFF\x15\xEC\xD9\x67\x00\x2D\x8D\x00\x00\x00\x8D\x8E\xE0\x04\x00\x00\x50\x53";
        string newHex = @"\x6A\x01\x68\x8D\x00\x00\x00\xFF\x15\xF4\xD9\x67\x00\x50\x68\xE7\x03\x00\x00\x68\xE7\x03\x00\x00\x8D\x8E\xE0\x04\x00\x00\x90\x90\x90";
        try
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: File '{filePath}' not found.");
                return;
            }

            if (quality == "high")
            {
                Console.WriteLine("[GUI Patcher] Patching GUI.ini and GameSetUp.ini");
                string pathGameSetupIni = Path.Combine(Path.GetDirectoryName(filePath), "ini", "GameSetUp.ini");
                string pathGUI = Path.Combine(Path.GetDirectoryName(filePath), "ini", "GUI.ini");
                var parser = new FileIniDataParser();
                IniData data = parser.ReadFile(pathGameSetupIni);
                data["ScreenMode"]["ScreenModeRecord"] = "2";
                var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
                using var writer = new StreamWriter(pathGameSetupIni, false, utf8NoBom);
                parser.WriteData(writer, data);
                GuiIniTextPatcher.Apply(pathGUI);
            }

            byte[] oldPattern = HexStringToBytes(oldHex);
            byte[] replacement = HexStringToBytes(newHex);
            byte[] fileData = File.ReadAllBytes(filePath);
            bool success = false;

            Console.WriteLine("[ExePatcher] Scanning file for pattern...");

            for (int i = 0; i <= fileData.Length - oldPattern.Length; i++)
            {
                if (IsMatch(fileData, oldPattern, mask, i))
                {
                    Console.WriteLine($"[ExePatcher] Pattern found at offset: 0x{i:X}");

                    // Apply the patch
                    for (int j = 0; j < replacement.Length; j++)
                    {
                        fileData[i + j] = replacement[j];
                    }

                    // Save the patched file
                    File.WriteAllBytes(filePath, fileData);
                    Console.WriteLine("[ExePatcher]Patch applied successfully!");
                    success = true;
                    break;
                }
            }

            if (!success)
            {
                Console.WriteLine("[ExePatcher] Pattern not found. Check if the file is already patched or if it's a different version.");
            }
        }
        catch (IOException)
        {
            Console.WriteLine("[ExePatcher] Error: Access denied. Close the game and run as Administrator.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ExePatcher] Unexpected error: {ex.Message}");
        }
    }

    static byte[] HexStringToBytes(string hex)
    {
        string cleanHex = hex.Replace("\\x", "").Replace(" ", "");
        byte[] bytes = new byte[cleanHex.Length / 2];
        for (int i = 0; i < cleanHex.Length; i += 2)
        {
            bytes[i / 2] = byte.Parse(cleanHex.Substring(i, 2), NumberStyles.HexNumber);
        }
        return bytes;
    }

    static bool IsMatch(byte[] data, byte[] pattern, string mask, int start)
    {
        for (int i = 0; i < pattern.Length; i++)
        {
            if (i < mask.Length && mask[i] == '?') continue;
            if (data[start + i] != pattern[i]) return false;
        }
        return true;
    }
}