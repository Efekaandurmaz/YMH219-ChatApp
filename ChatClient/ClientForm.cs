using System.Net.Sockets;

namespace ChatClient;

public class ClientForm : Form
{
    private readonly TextBox _txtName, _txtHost, _txtPort, _txtMessage;
    private readonly Button _btnConnect, _btnDisconnect, _btnSend;
    private readonly Label _lblStatus;
    private readonly ListBox _lstMessages;

    private TcpClient? _tcp;
    private StreamWriter? _writer;
    private CancellationTokenSource? _cts;

    public ClientForm()
    {
        Text = "Chat İstemcisi";
        ClientSize = new Size(700, 470);
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(new Label { Text = "Ad:", AutoSize = true, Location = new Point(10, 16) });
        _txtName = new TextBox { Location = new Point(40, 12), Width = 100 };
        Controls.Add(new Label { Text = "Sunucu:", AutoSize = true, Location = new Point(155, 16) });
        _txtHost = new TextBox { Text = "127.0.0.1", Location = new Point(210, 12), Width = 110 };
        Controls.Add(new Label { Text = "Port:", AutoSize = true, Location = new Point(330, 16) });
        _txtPort = new TextBox { Text = "5000", Location = new Point(365, 12), Width = 55 };

        _btnConnect = new Button { Text = "Bağlan", Location = new Point(435, 10), Size = new Size(90, 30) };
        _btnDisconnect = new Button { Text = "Bağlantıyı Kes", Location = new Point(535, 10), Size = new Size(140, 30) };

        _lblStatus = new Label { AutoSize = true, Location = new Point(10, 50), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        _lstMessages = new ListBox
        {
            Location = new Point(10, 75),
            Size = new Size(680, 340),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };

        _txtMessage = new TextBox
        {
            Location = new Point(10, 428),
            Width = 570,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        _btnSend = new Button
        {
            Text = "Mesaj Gönder",
            Location = new Point(590, 426),
            Size = new Size(100, 28),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right
        };

        _btnConnect.Click += (s, e) => Connect();
        _btnDisconnect.Click += (s, e) => Disconnect();
        _btnSend.Click += (s, e) => SendMessage();
        AcceptButton = _btnSend;   // Enter tuşu mesaj gönderir

        Controls.AddRange(new Control[]
        {
            _txtName, _txtHost, _txtPort, _btnConnect, _btnDisconnect,
            _lblStatus, _lstMessages, _txtMessage, _btnSend
        });
        SetConnected(false);
    }

    private void SetConnected(bool on)
    {
        _btnConnect.Enabled = !on;
        _btnDisconnect.Enabled = on;
        _btnSend.Enabled = on;
        _txtMessage.Enabled = on;
        _txtName.Enabled = _txtHost.Enabled = _txtPort.Enabled = !on;
        _lblStatus.Text = on ? "● BAĞLI" : "● BAĞLI DEĞİL";
        _lblStatus.ForeColor = on ? Color.Green : Color.Firebrick;
    }

    private async void Connect()
    {
        string name = _txtName.Text.Trim();
        if (name == "")
        {
            MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı");
            return;
        }
        if (!int.TryParse(_txtPort.Text, out int port))
        {
            MessageBox.Show("Port bir sayı olmalı.", "Uyarı");
            return;
        }

        var tcp = new TcpClient();
        try
        {
            _lblStatus.Text = "● BAĞLANIYOR...";
            _lblStatus.ForeColor = Color.DarkOrange;
            await tcp.ConnectAsync(_txtHost.Text.Trim(), port);
        }
        catch (Exception ex)
        {
            tcp.Close();
            SetConnected(false);
            MessageBox.Show("Sunucuya bağlanılamadı: " + ex.Message, "Bağlantı hatası");
            return;
        }

        var stream = tcp.GetStream();
        var reader = new StreamReader(stream);
        var cts = new CancellationTokenSource();

        _tcp = tcp;
        _cts = cts;
        _writer = new StreamWriter(stream) { AutoFlush = true };
        SetConnected(true);
        AddMessage("Sunucuya bağlanıldı.");

        try
        {
            await _writer.WriteLineAsync(name);   // ilk satır kullanıcı adı

            string? line;
            while ((line = await reader.ReadLineAsync(cts.Token)) != null)
                AddMessage(line);

            AddMessage("Sunucu bağlantıyı kapattı.");
        }
        catch (OperationCanceledException) { }
        catch (ObjectDisposedException) { }
        catch (IOException) { if (!cts.IsCancellationRequested) AddMessage("Bağlantı koptu."); }
        catch (Exception ex) when (!cts.IsCancellationRequested) { AddMessage("Hata: " + ex.Message); }
        finally
        {
            if (_tcp == tcp) Disconnect();
        }
    }

    private async void SendMessage()
    {
        string text = _txtMessage.Text.Trim();
        if (text == "" || _writer == null) return;

        try
        {
            await _writer.WriteLineAsync(text);
            _txtMessage.Clear();
        }
        catch (Exception ex)
        {
            AddMessage("Mesaj gönderilemedi: " + ex.Message);
            Disconnect();
        }
        _txtMessage.Focus();
    }

    private void Disconnect()
    {
        if (_tcp == null) return;

        _cts?.Cancel();
        _writer = null;
        _tcp.Close();
        _tcp = null;
        SetConnected(false);
        AddMessage("Bağlantı kesildi.");
    }

    private void AddMessage(string text)
    {
        if (IsDisposed) return;
        _lstMessages.Items.Add($"[{DateTime.Now:HH:mm:ss}] {text}");
        _lstMessages.TopIndex = _lstMessages.Items.Count - 1;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        Disconnect();
        base.OnFormClosing(e);
    }
}