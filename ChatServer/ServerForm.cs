using System.Net;
using System.Net.Sockets;

namespace ChatServer;

/// <summary>Bağlı bir istemcinin bilgileri.</summary>
public class ClientInfo
{
    public string Name { get; set; } = "";
    public string Endpoint { get; init; } = "";
    public TcpClient Tcp { get; init; } = null!;
    public StreamWriter Writer { get; init; } = null!;
    public DateTime ConnectedAt { get; } = DateTime.Now;

    // Listede görünecek metin
    public override string ToString() => $"{Name}  ({Endpoint})  {ConnectedAt:HH:mm:ss}";
}

public class ServerForm : Form
{
    private readonly TextBox _txtPort;
    private readonly Button _btnStart, _btnStop;
    private readonly Label _lblStatus, _lblClients;
    private readonly ListBox _lstClients, _lstLog;
    private readonly List<ClientInfo> _clients = new List<ClientInfo>();

    private TcpListener? _listener;
    private CancellationTokenSource? _cts;

    public ServerForm()
    {
        Text = "Chat Sunucusu";
        ClientSize = new Size(700, 480);
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(new Label { Text = "Port:", AutoSize = true, Location = new Point(10, 16) });
        _txtPort = new TextBox { Text = "5000", Location = new Point(55, 12), Width = 70 };
        _btnStart = new Button { Text = "Başlat", Location = new Point(140, 10), Size = new Size(100, 30) };
        _btnStop = new Button { Text = "Durdur", Location = new Point(250, 10), Size = new Size(100, 30) };
        _lblStatus = new Label { AutoSize = true, Location = new Point(365, 16), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        _lblClients = new Label { AutoSize = true, Location = new Point(10, 52) };
        _lstClients = new ListBox { Location = new Point(10, 75), Size = new Size(300, 395) };
        Controls.Add(new Label { Text = "Sunucu günlüğü", AutoSize = true, Location = new Point(330, 52) });
        _lstLog = new ListBox { Location = new Point(330, 75), Size = new Size(360, 395) };

        _btnStart.Click += (s, e) => StartServer();
        _btnStop.Click += (s, e) => StopServer();

        Controls.AddRange(new Control[] { _txtPort, _btnStart, _btnStop, _lblStatus, _lblClients, _lstClients, _lstLog });
        RefreshClients();
        SetRunning(false);
    }

    private void SetRunning(bool on)
    {
        _btnStart.Enabled = !on;
        _btnStop.Enabled = on;
        _txtPort.Enabled = !on;
        _lblStatus.Text = on ? "● ÇALIŞIYOR" : "● DURDU";
        _lblStatus.ForeColor = on ? Color.Green : Color.Firebrick;
    }

    private async void StartServer()
    {
        if (!int.TryParse(_txtPort.Text, out int port) || port < 1024 || port > 65535)
        {
            MessageBox.Show("Port 1024 ile 65535 arasında bir sayı olmalı.", "Hata");
            return;
        }

        TcpListener listener;
        try
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Sunucu başlatılamadı: " + ex.Message, "Hata");
            return;
        }

        _listener = listener;
        _cts = new CancellationTokenSource();
        CancellationToken token = _cts.Token;
        SetRunning(true);
        Log($"Sunucu {port} portunda başlatıldı.");

        try
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient tcp = await listener.AcceptTcpClientAsync(token);
                _ = HandleClientAsync(tcp, token);   // her istemci kendi döngüsünde
            }
        }
        catch (OperationCanceledException) { }
        catch (ObjectDisposedException) { }
        catch (Exception ex) { Log("Hata: " + ex.Message); }
    }

    private async Task HandleClientAsync(TcpClient tcp, CancellationToken token)
    {
        ClientInfo? info = null;
        try
        {
            var stream = tcp.GetStream();
            var reader = new StreamReader(stream);
            var writer = new StreamWriter(stream) { AutoFlush = true };

            // İlk satır kullanıcı adıdır
            string? name = await reader.ReadLineAsync(token);
            if (string.IsNullOrWhiteSpace(name)) return;

            info = new ClientInfo
            {
                Name = name.Trim(),
                Tcp = tcp,
                Writer = writer,
                Endpoint = tcp.Client.RemoteEndPoint?.ToString() ?? "?"
            };
            _clients.Add(info);
            RefreshClients();
            Log($"{info.Name} bağlandı.");
            Broadcast($"* {info.Name} sohbete katıldı");

            string? line;
            while ((line = await reader.ReadLineAsync(token)) != null)
            {
                Log($"{info.Name}: {line}");
                Broadcast($"{info.Name}: {line}");
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (Exception ex) { Log("İstemci hatası: " + ex.Message); }
        finally
        {
            if (info != null && _clients.Remove(info))
            {
                RefreshClients();
                Log($"{info.Name} ayrıldı.");
                Broadcast($"* {info.Name} ayrıldı");
            }
            tcp.Close();
        }
    }

    /// <summary>Mesajı bağlı tüm istemcilere gönderir.</summary>
    private void Broadcast(string message)
    {
        foreach (ClientInfo c in _clients.ToList())
        {
            try { c.Writer.WriteLine(message); }
            catch { /* bağlantısı kopan istemciyi kendi döngüsü temizler */ }
        }
    }

    private void StopServer()
    {
        if (_listener == null) return;

        _cts?.Cancel();
        _listener.Stop();
        _listener = null;

        foreach (ClientInfo c in _clients.ToList()) c.Tcp.Close();
        _clients.Clear();
        RefreshClients();
        SetRunning(false);
        Log("Sunucu durduruldu.");
    }

    private void RefreshClients()
    {
        if (IsDisposed) return;
        _lstClients.Items.Clear();
        foreach (ClientInfo c in _clients) _lstClients.Items.Add(c);
        _lblClients.Text = $"Bağlı istemciler ({_clients.Count})";
    }

    private void Log(string text)
    {
        if (IsDisposed) return;
        _lstLog.Items.Add($"{DateTime.Now:HH:mm:ss}  {text}");
        _lstLog.TopIndex = _lstLog.Items.Count - 1;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        StopServer();
        base.OnFormClosing(e);
    }
}