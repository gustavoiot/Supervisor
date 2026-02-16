using System.Text.Json;
using Supervisor.Core.Models;
using Supervisor.Core.Services;

namespace Supervisor.Maui;

public partial class MainPage : ContentPage
{
    private readonly ZigLogReader _zigLogReader;
    private readonly ZigEquipmentPositionService _positionService;
    private readonly IDataCallConfigService _dataCallConfigService;
    private IDispatcherTimer? _monitorTimer;
    private bool _mapReady;
    private IReadOnlyList<EquipmentPosition> _lastPositions = Array.Empty<EquipmentPosition>();

    public MainPage()
    {
        InitializeComponent();
        _zigLogReader = new ZigLogReader();
        _positionService = new ZigEquipmentPositionService();
        _dataCallConfigService = new EmulatedDataCallConfigService();

        StatusLabel.Text = "Supervisor pronto. Carregue a base ou inicie monitoramento.";
        HarvesterCountLabel.Text = "Colhedoras: 0";
        TransshipmentCountLabel.Text = "Transbordos: 0";
        TotalCountLabel.Text = "Equip: 0";

        MapLayerPicker.ItemsSource = new[] { "Mapa", "Satelite" };
        MapLayerPicker.SelectedIndex = 1;

        MapWebView.Source = new HtmlWebViewSource { Html = SupervisorMapHtmlBuilder.BuildInteractive() };
    }

    private async void OnOpenDataCallConfigClicked(object? sender, EventArgs e)
    {
        DataCallPopupOverlay.IsVisible = true;
        DataCallStatusLabel.Text = "Carregando portas COM...";
        DataCallFramesLabel.Text = string.Empty;

        var ports = await _dataCallConfigService.GetAvailablePortsAsync();
        DataCallComPicker.ItemsSource = ports.ToList();
        if (ports.Count > 0)
        {
            DataCallComPicker.SelectedIndex = 0;
        }

        if (_dataCallConfigService.IsConnected)
        {
            CurrentNetworkEntry.Text = (await _dataCallConfigService.ReadCurrentNetworkIdAsync()).NetworkId;
            DataCallStatusLabel.Text = $"Conectado em {_dataCallConfigService.ConnectedPort}.";
        }
        else
        {
            CurrentNetworkEntry.Text = string.Empty;
            DataCallStatusLabel.Text = "Datacall nao conectado.";
        }
    }

    private void OnCloseDataCallConfigClicked(object? sender, EventArgs e)
    {
        DataCallPopupOverlay.IsVisible = false;
    }

    private async void OnDataCallConnectClicked(object? sender, EventArgs e)
    {
        try
        {
            var selectedPort = DataCallComPicker.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selectedPort))
            {
                DataCallStatusLabel.Text = "Selecione uma porta COM.";
                return;
            }

            DataCallStatusLabel.Text = $"Conectando em {selectedPort}...";
            await _dataCallConfigService.ConnectAsync(selectedPort);

            var current = await _dataCallConfigService.ReadCurrentNetworkIdAsync();
            CurrentNetworkEntry.Text = current.NetworkId;
            DataCallFramesLabel.Text = $"TX: {current.TxHex}\nRX: {current.RxHex}";
            DataCallStatusLabel.Text = $"Conectado em {current.PortName}. Rede atual: {current.NetworkId}.";
            StatusLabel.Text = $"Datacall conectado em {current.PortName} (rede {current.NetworkId}).";
        }
        catch (Exception ex)
        {
            DataCallStatusLabel.Text = $"Falha na conexao: {ex.Message}";
        }
    }

    private async void OnDataCallSaveClicked(object? sender, EventArgs e)
    {
        try
        {
            var newNetwork = NewNetworkEntry.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(newNetwork))
            {
                DataCallStatusLabel.Text = "Informe a nova rede ZigBee (hex).";
                return;
            }

            var result = await _dataCallConfigService.SaveNetworkIdAsync(newNetwork);
            CurrentNetworkEntry.Text = result.NetworkId;
            DataCallFramesLabel.Text = $"TX: {result.TxHex}\nRX: {result.RxHex}";
            DataCallStatusLabel.Text = $"Rede ZigBee salva com sucesso: {result.NetworkId}.";
            StatusLabel.Text = $"Datacall atualizado para rede {result.NetworkId} em {result.PortName}.";
        }
        catch (Exception ex)
        {
            DataCallStatusLabel.Text = $"Falha ao salvar rede: {ex.Message}";
        }
    }

    private async void OnStartMonitoringClicked(object? sender, EventArgs e)
    {
        if (_monitorTimer is null)
        {
            _monitorTimer = Dispatcher.CreateTimer();
            _monitorTimer.Interval = TimeSpan.FromSeconds(5);
            _monitorTimer.Tick += async (_, _) => await RefreshMapFromTelemetryAsync();
        }

        if (_monitorTimer.IsRunning)
        {
            _monitorTimer.Stop();
            StatusLabel.Text = "Monitoramento pausado.";
            return;
        }

        _monitorTimer.Start();
        await RefreshMapFromTelemetryAsync();
        StatusLabel.Text = "Monitoramento ativo (simulado por tramas legadas).";
    }

    private async void OnRefreshMapClicked(object? sender, EventArgs e)
    {
        await RefreshMapFromTelemetryAsync();
    }

    private async void OnLoadLegacyClicked(object? sender, EventArgs e)
    {
        await RefreshMapFromTelemetryAsync();
    }

    private async Task RefreshMapFromTelemetryAsync()
    {
        try
        {
            var logText = await ReadRawAssetAsync("LegacyData/logzb_060722_165733.txt");
            var entries = _zigLogReader.ReadEntries(logText);
            var positions = _positionService.ExtractLatestPositions(entries);
            _lastPositions = positions;

            await PushPositionsToMapAsync(positions);

            var harvesters = positions.Count(x => x.SourceMessageType.Equals("ZIG1Q", StringComparison.OrdinalIgnoreCase));
            var transshipments = positions.Count(x => x.SourceMessageType.Equals("ZIG2Q", StringComparison.OrdinalIgnoreCase));

            HarvesterCountLabel.Text = $"Colhedoras: {harvesters}";
            TransshipmentCountLabel.Text = $"Transbordos: {transshipments}";
            TotalCountLabel.Text = $"Equip: {positions.Count}";
            StatusLabel.Text = $"Comunicacao ZigBee detectada. Ultima atualizacao: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Falha ao atualizar mapa: {ex.Message}";
        }
    }

    private async void OnMapLayerChanged(object? sender, EventArgs e)
    {
        await ApplySelectedLayerAsync();
    }

    private async void OnMapNavigated(object? sender, WebNavigatedEventArgs e)
    {
        _mapReady = true;
        await ApplySelectedLayerAsync();
        await PushPositionsToMapAsync(_lastPositions);
    }

    private async Task ApplySelectedLayerAsync()
    {
        if (!_mapReady)
        {
            return;
        }

        try
        {
            var selected = (MapLayerPicker.SelectedItem?.ToString() ?? "Satelite").Equals("Mapa", StringComparison.OrdinalIgnoreCase)
                ? "street"
                : "satellite";
            await MapWebView.EvaluateJavaScriptAsync($"window.supervisorSetBaseLayer && window.supervisorSetBaseLayer('{selected}');");
        }
        catch
        {
        }
    }

    private async Task PushPositionsToMapAsync(IReadOnlyList<EquipmentPosition> positions)
    {
        if (!_mapReady)
        {
            return;
        }

        try
        {
            var payload = positions.Select(p => new
            {
                equipmentId = p.EquipmentId,
                sourceMessageType = p.SourceMessageType,
                latitude = p.Latitude,
                longitude = p.Longitude,
                state = p.State,
                heading = p.Heading,
                lastSeen = p.LastSeen?.ToString("HH:mm:ss") ?? string.Empty
            }).ToList();

            var json = JsonSerializer.Serialize(payload);
            await MapWebView.EvaluateJavaScriptAsync($"window.supervisorUpdatePositions && window.supervisorUpdatePositions({json});");
        }
        catch
        {
        }
    }

    private static async Task<string> ReadRawAssetAsync(string path)
    {
        await using var stream = await FileSystem.OpenAppPackageFileAsync(path);
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }
}
