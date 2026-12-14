
using Renci.SshNet;

string host = "155.117.41.149";
int port = 22;
string username = "Administrator";

string privateKeyPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".ssh",
    "vps_deploy");

string localFile = @"C:\Deploy\test.txt";
string remoteFile = "/C:/Temp/test.txt";

Console.Write("Enter SSH key passphrase: ");
string passphrase = ReadPassword();

try
{
    using var privateKey = new PrivateKeyFile(privateKeyPath, passphrase);

    var authentication = new PrivateKeyAuthenticationMethod(username, privateKey);

    var connectionInfo = new ConnectionInfo(
        host,
        port,
        username,
        authentication);

    using var sftp = new SftpClient(connectionInfo);

    Console.WriteLine("Connecting to VPS...");
    sftp.Connect();

    Console.WriteLine("Connected!");

    using var fileStream = File.OpenRead(localFile);

    Console.WriteLine($"Uploading {localFile}...");

    sftp.UploadFile(
        fileStream,
        remoteFile,
        canOverride: true);

    Console.WriteLine("Upload completed!");

    sftp.Disconnect();
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

static string ReadPassword()
{
    var password = new System.Text.StringBuilder();

    while (true)
    {
        var key = Console.ReadKey(intercept: true);

        if (key.Key == ConsoleKey.Enter)
            break;

        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
                password.Length--;

            continue;
        }

        password.Append(key.KeyChar);
    }

    Console.WriteLine();
    return password.ToString();
}
