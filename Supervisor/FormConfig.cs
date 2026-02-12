using System;
using System.Collections.Generic;
using System.Globalization;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Supervisor
{
    public partial class FormConfig : Form
    {
        private enum ModoComunicacao
        {
            Desconhecido = 0,
            ApiModo2 = 1,
            ApiModo1 = 2,
            AtTexto = 3
        }

        private const string PlaceholderNetworkId = "ID";
        private const string PlaceholderNodeIdentifier = "Text";
        private const int NodeIdentifierTamanhoMaximo = 20;
        private const int TimeoutApiPadraoMs = 3500;
        private const int TimeoutApiConfiguracaoMs = 5500;
        private const int TimeoutConexaoMs = 4500;
        private const int TentativasComandoApi = 2;
        private const int TentativasComandoApiConfiguracao = 3;
        private SerialPort portaSerial;
        private readonly Dictionary<string, string> portaMapeada = new Dictionary<string, string>();
        private readonly object serialSync = new object();
        private readonly AsyncLocal<CancellationToken> tokenOperacaoSerial = new AsyncLocal<CancellationToken>();
        private CancellationTokenSource operacoesSeriaisCts = new CancellationTokenSource();
        private System.Windows.Forms.Timer monitoramentoTimer;
        private System.Windows.Forms.Timer atualizacaoAutomaticaTimer;
        private bool atualizacaoAutomaticaEmExecucao;
        private int operacoesPendentes;
        private byte proximoFrameId = 1;
        private ModoComunicacao modoAtual = ModoComunicacao.Desconhecido;

        public FormConfig(FormPrincipal principal)
        {
            InitializeComponent();
            Owner = principal;

            comboBoxPortaCOM.DropDown += comboBoxPortaCOM_DropDown;
            ConectarPortaCOM.Click += ConectarPortaCOM_Click;
            ConfigRedeZB.Click += ConfigRedeZB_Click;
            ConfigNodeIdentifier.Click += ConfigNodeIdentifier_Click;
            CarregarPortasCOM();
            AtualizarEstadoConexao(false);
            InicializarPlaceholdersEntrada();
            LimparCamposDataCallAtual();
            AtualizarModoNaTela();
            InicializarAtualizacaoAutomatica();
            AdicionarDiagnostico("Aplicacao iniciada.");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DesconectarDataCall();
            base.OnFormClosing(e);
        }

        private void CarregarPortasCOM()
        {
            comboBoxPortaCOM.Items.Clear();
            portaMapeada.Clear();

            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'"))
                {
                    foreach (var device in searcher.Get())
                    {
                        string name = device["Name"]?.ToString();
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            continue;
                        }

                        int indexInicio = name.IndexOf("(COM", StringComparison.OrdinalIgnoreCase);
                        int indexFim = name.IndexOf(")", indexInicio, StringComparison.OrdinalIgnoreCase);
                        if (indexInicio < 0 || indexFim <= indexInicio)
                        {
                            continue;
                        }

                        string comPort = name.Substring(indexInicio + 1, indexFim - indexInicio - 1);
                        string descricaoSemRepeticao = name.Substring(0, indexInicio).TrimEnd();
                        string entradaFormatada = $"{comPort} - {descricaoSemRepeticao}";

                        comboBoxPortaCOM.Items.Add(entradaFormatada);
                        portaMapeada[entradaFormatada] = comPort;
                    }
                }
            }
            catch (ManagementException ex)
            {
                AdicionarDiagnostico($"Falha ao consultar portas COM via WMI: {ex.Message}");
                CarregarPortasFallback();
            }
            catch (PlatformNotSupportedException ex)
            {
                AdicionarDiagnostico($"WMI indisponivel na plataforma atual: {ex.Message}");
                CarregarPortasFallback();
            }

            if (comboBoxPortaCOM.Items.Count > 0)
            {
                comboBoxPortaCOM.SelectedIndex = 0;
            }
        }

        private void CarregarPortasFallback()
        {
            foreach (string porta in SerialPort.GetPortNames().OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
            {
                comboBoxPortaCOM.Items.Add(porta);
                portaMapeada[porta] = porta;
            }
        }

        private void InicializarAtualizacaoAutomatica()
        {
            atualizacaoAutomaticaTimer = new System.Windows.Forms.Timer
            {
                Interval = 3000
            };

            atualizacaoAutomaticaTimer.Tick += async (s, e) =>
            {
                if (!ConexaoAtiva() || atualizacaoAutomaticaEmExecucao)
                {
                    return;
                }

                try
                {
                    atualizacaoAutomaticaEmExecucao = true;
                    await AtualizarDiagnosticoDataCallAsync();
                    await AtualizarConfiguracaoZigBeeAtualAsync();
                }
                catch (Exception ex)
                {
                    AdicionarDiagnostico($"Falha na atualizacao automatica: {ex.Message}");
                }
                finally
                {
                    atualizacaoAutomaticaEmExecucao = false;
                }
            };
        }

        private void comboBoxPortaCOM_DropDown(object sender, EventArgs e)
        {
            CarregarPortasCOM();
        }

        private async void ConectarPortaCOM_Click(object sender, EventArgs e)
        {
            if (portaSerial != null && portaSerial.IsOpen)
            {
                DesconectarDataCall();
                return;
            }

            string exibicaoSelecionada = comboBoxPortaCOM.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(exibicaoSelecionada) || !portaMapeada.TryGetValue(exibicaoSelecionada, out string portaSelecionada))
            {
                MessageBox.Show("Selecione uma porta COM valida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (IniciarOperacaoUi("Conectando ao DataCall..."))
                {
                    await ConectarDataCallAsync(portaSelecionada);
                }

                MessageBox.Show($"Conectado ao DataCall em {portaSelecionada}.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                DesconectarDataCall();
                MessageBox.Show("A porta COM esta em uso ou foi bloqueada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (TimeoutException ex)
            {
                DesconectarDataCall();
                MessageBox.Show(ex.Message, "Timeout de conexao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                DesconectarDataCall();
                MessageBox.Show($"Falha ao conectar no DataCall: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ConectarDataCallAsync(string portaSelecionada)
        {
            AdicionarDiagnostico($"Tentando conectar em {portaSelecionada}...");
            portaSerial = new SerialPort(portaSelecionada, 9600, Parity.None, 8, StopBits.One)
            {
                Handshake = Handshake.None,
                ReadTimeout = 350,
                WriteTimeout = 350,
                DtrEnable = true,
                RtsEnable = true
            };

            await ExecutarSerialComTimeoutAsync(() =>
            {
                portaSerial.Open();
                return true;
            }, TimeoutConexaoMs, "A abertura da porta serial expirou.");

            AdicionarDiagnostico("Porta serial aberta.");
            IniciarMonitoramento(portaSelecionada);
            AtualizarEstadoConexao(true);

            modoAtual = await ExecutarSerialComTimeoutAsync(
                () => DetectarModoComunicacao(),
                TimeoutConexaoMs,
                "Nao foi possivel detectar o modo de comunicacao dentro do tempo limite.");

            AtualizarModoNaTela();
            AdicionarDiagnostico($"Modo detectado: {modoAtual}.");

            await AtualizarDiagnosticoDataCallAsync();
            await AtualizarConfiguracaoZigBeeAtualAsync();
            atualizacaoAutomaticaTimer?.Start();
        }

        private void DesconectarDataCall()
        {
            CancelarOperacoesSeriaisPendentes();
            if (monitoramentoTimer != null)
            {
                monitoramentoTimer.Stop();
                monitoramentoTimer.Dispose();
                monitoramentoTimer = null;
            }

            if (atualizacaoAutomaticaTimer != null)
            {
                atualizacaoAutomaticaTimer.Stop();
            }

            if (portaSerial != null)
            {
                try
                {
                    if (portaSerial.IsOpen)
                    {
                        AdicionarDiagnostico("Fechando porta serial.");
                        portaSerial.Close();
                    }
                }
                catch
                {
                    // Ignora erros de fechamento da porta.
                }
                finally
                {
                    portaSerial.Dispose();
                    portaSerial = null;
                }
            }

            modoAtual = ModoComunicacao.Desconhecido;
            AtualizarModoNaTela();
            AtualizarEstadoConexao(false);
            LimparCamposDataCallAtual();
        }

        private void IniciarMonitoramento(string porta)
        {
            monitoramentoTimer?.Stop();
            monitoramentoTimer?.Dispose();

            monitoramentoTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };

            monitoramentoTimer.Tick += (s, e) =>
            {
                if (!SerialPort.GetPortNames().Contains(porta, StringComparer.OrdinalIgnoreCase))
                {
                    monitoramentoTimer.Stop();
                    AdicionarDiagnostico("Porta COM desconectada fisicamente.");
                    DesconectarDataCall();
                    MessageBox.Show("A porta COM foi desconectada fisicamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            monitoramentoTimer.Start();
        }

        private void AtualizarEstadoConexao(bool conectado)
        {
            ConectarPortaCOM.Text = conectado ? "Desconectar" : "Conectar";
            (Owner as FormPrincipal)?.AtualizarStatusDataCall(conectado);
        }

        private static bool RespostaComunicacaoOk(string resposta)
        {
            return resposta != null
                && !resposta.Equals("N/A", StringComparison.OrdinalIgnoreCase)
                && !resposta.StartsWith("Erro", StringComparison.OrdinalIgnoreCase)
                && !resposta.StartsWith("Cancelado", StringComparison.OrdinalIgnoreCase);
        }

        private static bool RespostaComDadoValida(string resposta)
        {
            return !string.IsNullOrWhiteSpace(resposta)
                && RespostaComunicacaoOk(resposta);
        }

        private async Task AtualizarDiagnosticoDataCallAsync()
        {
            AdicionarDiagnostico("Lendo SH/SL/AP...");
            try
            {
                var resultado = await ExecutarSerialComTimeoutAsync(() =>
                {
                    using (SuspenderAtualizacaoAutomatica())
                    {
                        return new
                        {
                            SH = EnviarComandoAT("SH"),
                            SL = EnviarComandoAT("SL"),
                            AP = EnviarComandoAT("AP")
                        };
                    }
                }, TimeoutApiPadraoMs * 2, "Timeout ao ler SH/SL/AP.");

                EndAlto.Text = RespostaComDadoValida(resultado.SH) ? resultado.SH : "N/A";
                EndBaixo.Text = RespostaComDadoValida(resultado.SL) ? resultado.SL : "N/A";
                APIMode.Text = $"AP: {(RespostaComDadoValida(resultado.AP) ? resultado.AP : "N/A")}";
            }
            catch
            {
                AdicionarDiagnostico("Falha ao ler SH/SL/AP.");
                LimparCabecalhoDataCall();
            }
        }

        private async Task AtualizarConfiguracaoZigBeeAtualAsync()
        {
            AdicionarDiagnostico("Lendo ID/NI...");
            try
            {
                var resultado = await ExecutarSerialComTimeoutAsync(() =>
                {
                    using (SuspenderAtualizacaoAutomatica())
                    {
                        return new
                        {
                            Id = EnviarComandoAT("ID"),
                            Ni = EnviarComandoAT("NI")
                        };
                    }
                }, TimeoutApiPadraoMs * 2, "Timeout ao ler ID/NI.");

                RedeZB.Text = RespostaComDadoValida(resultado.Id) ? resultado.Id.PadLeft(4, '0') : "N/A";
                NodeIdentifierAtual.Text = RespostaComDadoValida(resultado.Ni) ? resultado.Ni : "N/A";
            }
            catch
            {
                AdicionarDiagnostico("Falha ao ler ID/NI.");
                RedeZB.Text = "N/A";
                NodeIdentifierAtual.Text = "N/A";
            }
        }

        private async void ConfigRedeZB_Click(object sender, EventArgs e)
        {
            if (!ConexaoAtiva())
            {
                MessageBox.Show("Conecte o DataCall antes de configurar a rede ZigBee.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryParseNetworkId(ObterTextoDigitado(EntradaRedeZB), out ushort networkId))
            {
                MessageBox.Show("Informe um Network ID valido (hexadecimal ate 4 digitos).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (IniciarOperacaoUi("Configurando Network ID..."))
                {
                    string networkIdAtual = await ExecutarSerialComTimeoutAsync(() =>
                    {
                        using (SuspenderAtualizacaoAutomatica())
                        {
                            byte[] idBytes = { (byte)(networkId >> 8), (byte)(networkId & 0xFF) };
                            string respostaSet = EnviarComandoAT("ID", idBytes, TimeoutApiConfiguracaoMs, TentativasComandoApiConfiguracao);
                            if (!RespostaComunicacaoOk(respostaSet))
                            {
                                string leituraPosFalha = EnviarComandoAT("ID", null, TimeoutApiConfiguracaoMs, TentativasComandoApiConfiguracao);
                                if (!NetworkIdCorresponde(leituraPosFalha, networkId))
                                {
                                    throw new InvalidOperationException($"Falha ao enviar o comando ID (retorno: {respostaSet}, leitura apos falha: {leituraPosFalha}).");
                                }

                                AdicionarDiagnostico("ATID retornou falha, mas o valor foi aplicado no modulo apos nova leitura.");
                            }

                            string respostaWrite = EnviarComandoAT("WR", null, TimeoutApiConfiguracaoMs, TentativasComandoApiConfiguracao);
                            if (!RespostaComunicacaoOk(respostaWrite))
                            {
                                throw new InvalidOperationException($"Falha ao persistir configuracao no DataCall (retorno: {respostaWrite}).");
                            }

                            return EnviarComandoAT("ID", null, TimeoutApiConfiguracaoMs, TentativasComandoApiConfiguracao);
                        }
                    }, TimeoutApiConfiguracaoMs * 4, "Timeout ao configurar o Network ID.");

                    RedeZB.Text = RespostaComDadoValida(networkIdAtual) ? networkIdAtual.PadLeft(4, '0') : "N/A";
                    AdicionarDiagnostico($"Network ID configurado para {RedeZB.Text}.");
                }
            }
            catch (Exception ex)
            {
                AdicionarDiagnostico($"Erro ao configurar ID: {ex.Message}");
                MessageBox.Show($"Falha ao configurar Network ID: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ConfigNodeIdentifier_Click(object sender, EventArgs e)
        {
            if (!ConexaoAtiva())
            {
                MessageBox.Show("Conecte o DataCall antes de configurar o Node Identifier.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nodeIdentifier = ObterTextoDigitado(EntradaNodeIdentifier);
            if (string.IsNullOrWhiteSpace(nodeIdentifier))
            {
                MessageBox.Show("Informe um Node Identifier valido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarNodeIdentifier(nodeIdentifier, out string erroValidacaoNode))
            {
                MessageBox.Show(erroValidacaoNode, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (IniciarOperacaoUi("Configurando Node Identifier..."))
                {
                    string nodeIdentifierAtual = await ExecutarSerialComTimeoutAsync(() =>
                    {
                        using (SuspenderAtualizacaoAutomatica())
                        {
                            byte[] niBytes = Encoding.ASCII.GetBytes(nodeIdentifier);
                            string respostaSet = EnviarComandoAT("NI", niBytes, TimeoutApiConfiguracaoMs, TentativasComandoApiConfiguracao);
                            if (!RespostaComunicacaoOk(respostaSet))
                            {
                                throw new InvalidOperationException($"Falha ao enviar o comando NI (retorno: {respostaSet}).");
                            }

                            string respostaWrite = EnviarComandoAT("WR", null, TimeoutApiConfiguracaoMs, TentativasComandoApiConfiguracao);
                            if (!RespostaComunicacaoOk(respostaWrite))
                            {
                                throw new InvalidOperationException($"Falha ao persistir configuracao no DataCall (retorno: {respostaWrite}).");
                            }

                            return EnviarComandoAT("NI", null, TimeoutApiConfiguracaoMs, TentativasComandoApiConfiguracao);
                        }
                    }, TimeoutApiConfiguracaoMs * 4, "Timeout ao configurar Node Identifier.");

                    NodeIdentifierAtual.Text = RespostaComDadoValida(nodeIdentifierAtual) ? nodeIdentifierAtual : "N/A";
                    AdicionarDiagnostico($"Node Identifier configurado para {NodeIdentifierAtual.Text}.");
                }
            }
            catch (Exception ex)
            {
                AdicionarDiagnostico($"Erro ao configurar NI: {ex.Message}");
                MessageBox.Show($"Falha ao configurar Node Identifier: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ConexaoAtiva()
        {
            return portaSerial != null && portaSerial.IsOpen;
        }

        private static bool TryParseNetworkId(string input, out ushort networkId)
        {
            networkId = 0;
            string valor = (input ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(valor))
            {
                return false;
            }

            if (valor.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                valor = valor.Substring(2);
            }

            if (ushort.TryParse(valor, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out networkId))
            {
                return true;
            }

            return ushort.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out networkId);
        }

        private static bool ValidarNodeIdentifier(string nodeIdentifier, out string erro)
        {
            erro = null;
            if (string.IsNullOrWhiteSpace(nodeIdentifier))
            {
                erro = "Informe um Node Identifier valido.";
                return false;
            }

            if (nodeIdentifier.Length > NodeIdentifierTamanhoMaximo)
            {
                erro = $"Node Identifier deve ter no maximo {NodeIdentifierTamanhoMaximo} caracteres.";
                return false;
            }

            if (nodeIdentifier.Any(c => c < 32 || c > 126))
            {
                erro = "Node Identifier deve conter apenas caracteres ASCII imprimiveis.";
                return false;
            }

            return true;
        }

        private void InicializarPlaceholdersEntrada()
        {
            ConfigurarPlaceholder(EntradaRedeZB, PlaceholderNetworkId);
            ConfigurarPlaceholder(EntradaNodeIdentifier, PlaceholderNodeIdentifier);
        }

        private void ConfigurarPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Tag = placeholder;
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;
            textBox.Enter += EntradaTextBox_Enter;
            textBox.Leave += EntradaTextBox_Leave;
        }

        private void EntradaTextBox_Enter(object sender, EventArgs e)
        {
            if (!(sender is TextBox textBox))
            {
                return;
            }

            string placeholder = textBox.Tag as string;
            if (!string.IsNullOrEmpty(placeholder) && string.Equals(textBox.Text, placeholder, StringComparison.Ordinal))
            {
                textBox.Text = string.Empty;
                textBox.ForeColor = Color.Black;
            }
            else
            {
                textBox.ForeColor = Color.Black;
            }
        }

        private void EntradaTextBox_Leave(object sender, EventArgs e)
        {
            if (!(sender is TextBox textBox))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                string placeholder = textBox.Tag as string;
                textBox.Text = placeholder ?? string.Empty;
                textBox.ForeColor = Color.Gray;
            }
            else
            {
                textBox.ForeColor = Color.Black;
            }
        }

        private static string ObterTextoDigitado(TextBox textBox)
        {
            string placeholder = textBox.Tag as string;
            string texto = (textBox.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(placeholder) && string.Equals(texto, placeholder, StringComparison.Ordinal))
            {
                return string.Empty;
            }

            return texto;
        }

        private void LimparCamposDataCallAtual()
        {
            LimparCabecalhoDataCall();
            RedeZB.Text = "N/A";
            NodeIdentifierAtual.Text = "N/A";
        }

        private void LimparCabecalhoDataCall()
        {
            EndAlto.Text = "N/A";
            EndBaixo.Text = "N/A";
            APIMode.Text = "AP: N/A";
        }

        private string EnviarComandoAT(string comando)
        {
            return EnviarComandoAT(comando, null);
        }

        private string EnviarComandoAT(string comando, byte[] parametros)
        {
            return EnviarComandoAT(comando, parametros, TimeoutApiPadraoMs, TentativasComandoApi);
        }

        private string EnviarComandoAT(string comando, byte[] parametros, int timeoutMs, int tentativas)
        {
            lock (serialSync)
            {
                if (portaSerial == null || !portaSerial.IsOpen)
                {
                    throw new InvalidOperationException("Porta serial nao esta aberta.");
                }

                if (modoAtual == ModoComunicacao.AtTexto)
                {
                    return EnviarComandoATTexto(comando, parametros);
                }

                if (modoAtual == ModoComunicacao.ApiModo2)
                {
                    return EnviarComandoATApi(comando, parametros, usarEscape: true, timeoutMs: timeoutMs, tentativas: tentativas);
                }

                if (modoAtual == ModoComunicacao.ApiModo1)
                {
                    return EnviarComandoATApi(comando, parametros, usarEscape: false, timeoutMs: timeoutMs, tentativas: tentativas);
                }

                // Fallback quando ainda nao detectado: API2 -> API1 -> AT texto
                string resposta = EnviarComandoATApi(comando, parametros, usarEscape: true, timeoutMs: timeoutMs, tentativas: tentativas);
                if (RespostaComunicacaoOk(resposta))
                {
                    modoAtual = ModoComunicacao.ApiModo2;
                    return resposta;
                }

                resposta = EnviarComandoATApi(comando, parametros, usarEscape: false, timeoutMs: timeoutMs, tentativas: tentativas);
                if (RespostaComunicacaoOk(resposta))
                {
                    modoAtual = ModoComunicacao.ApiModo1;
                    return resposta;
                }

                resposta = EnviarComandoATTexto(comando, parametros);
                if (RespostaComunicacaoOk(resposta))
                {
                    modoAtual = ModoComunicacao.AtTexto;
                    AtualizarModoNaTela();
                }

                AdicionarDiagnostico($"[{modoAtual}] AT{comando} -> {resposta}");
                return resposta;
            }
        }

        private ModoComunicacao DetectarModoComunicacao()
        {
            AdicionarDiagnostico("Detectando modo de comunicacao...");
            string respostaApi2 = EnviarComandoATApi("SH", null, usarEscape: true, timeoutMs: 800, tentativas: 1);
            AdicionarDiagnostico($"Teste API2 SH -> {respostaApi2}");
            if (RespostaComDadoValida(respostaApi2))
            {
                return ModoComunicacao.ApiModo2;
            }

            string respostaApi1 = EnviarComandoATApi("SH", null, usarEscape: false, timeoutMs: 800, tentativas: 1);
            AdicionarDiagnostico($"Teste API1 SH -> {respostaApi1}");
            if (RespostaComDadoValida(respostaApi1))
            {
                return ModoComunicacao.ApiModo1;
            }

            AdicionarDiagnostico("Modo nao identificado durante o bootstrap rapido. Fallback sera aplicado sob demanda.");
            return ModoComunicacao.Desconhecido;
        }

        private string EnviarComandoATApi(string comando, byte[] parametros, bool usarEscape, int timeoutMs, int tentativas)
        {
            string resposta = "N/A";
            bool entradaDescartada = false;
            for (int tentativa = 1; tentativa <= tentativas; tentativa++)
            {
                LancarSeOperacaoSerialCancelada();
                byte frameId = ObterFrameId();
                byte[] frame = MontarFrameAT(comando, frameId, parametros, usarEscape);

                if (!entradaDescartada)
                {
                    portaSerial.DiscardInBuffer();
                    entradaDescartada = true;
                }

                portaSerial.Write(frame, 0, frame.Length);
                AdicionarDiagnostico($"TX API{(usarEscape ? "2" : "1")} AT{comando} tentativa {tentativa}/{tentativas} [{BitConverter.ToString(frame)}]");

                resposta = LerRespostaAT(comando, frameId, TimeSpan.FromMilliseconds(timeoutMs), usarEscape);
                AdicionarDiagnostico($"RX API{(usarEscape ? "2" : "1")} AT{comando} tentativa {tentativa}/{tentativas} -> {resposta}");
                if (RespostaComunicacaoOk(resposta))
                {
                    return resposta;
                }

                if (tentativa < tentativas)
                {
                    if (tokenOperacaoSerial.Value.WaitHandle.WaitOne(100))
                    {
                        LancarSeOperacaoSerialCancelada();
                    }
                }
            }

            return resposta;
        }

        private IDisposable SuspenderAtualizacaoAutomatica()
        {
            bool estavaAtivo = false;
            Action pausar = () =>
            {
                estavaAtivo = atualizacaoAutomaticaTimer != null && atualizacaoAutomaticaTimer.Enabled;
                if (estavaAtivo)
                {
                    atualizacaoAutomaticaTimer.Stop();
                }
            };

            if (InvokeRequired)
            {
                Invoke((MethodInvoker)(() => pausar()));
            }
            else
            {
                pausar();
            }

            return new AutoReativacaoTimer(() =>
            {
                Action retomar = () =>
                {
                    if (estavaAtivo && ConexaoAtiva())
                    {
                        atualizacaoAutomaticaTimer?.Start();
                    }
                };

                if (InvokeRequired)
                {
                    BeginInvoke((MethodInvoker)(() => retomar()));
                    return;
                }

                retomar();
            });
        }

        private string EnviarComandoATTexto(string comando, byte[] parametros)
        {
            try
            {
                string parametroTexto = ConverterParametrosParaTexto(comando, parametros);
                if (!EntrarModoComandoTexto())
                {
                    AdicionarDiagnostico("Falha ao entrar em modo AT texto.");
                    return "N/A";
                }

                string retorno = EnviarLinhaATTexto($"AT{comando}{parametroTexto}", 1500);
                EnviarLinhaATTexto("ATCN", 700);
                AdicionarDiagnostico($"RX AT TXT AT{comando} -> {retorno}");
                return retorno;
            }
            catch (Exception ex)
            {
                AdicionarDiagnostico($"Erro AT texto AT{comando}: {ex.Message}");
                return $"Erro: {ex.Message}";
            }
        }

        private static string ConverterParametrosParaTexto(string comando, byte[] parametros)
        {
            if (parametros == null || parametros.Length == 0)
            {
                return string.Empty;
            }

            if (string.Equals(comando, "NI", StringComparison.OrdinalIgnoreCase))
            {
                return Encoding.ASCII.GetString(parametros);
            }

            return BitConverter.ToString(parametros).Replace("-", string.Empty);
        }

        private bool EntrarModoComandoTexto()
        {
            portaSerial.DiscardInBuffer();
            portaSerial.DiscardOutBuffer();

            Thread.Sleep(1100);
            portaSerial.Write("+++");
            string resposta = LerRespostaTextoBruta(1200);
            Thread.Sleep(1100);
            AdicionarDiagnostico($"RX +++ -> {SanitizarResposta(resposta)}");

            return resposta.IndexOf("OK", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private string EnviarLinhaATTexto(string linha, int timeoutMs)
        {
            portaSerial.DiscardInBuffer();
            AdicionarDiagnostico($"TX AT TXT: {linha}");
            portaSerial.Write(linha + "\r");

            string respostaBruta = LerRespostaTextoBruta(timeoutMs);
            AdicionarDiagnostico($"RX AT TXT RAW: {SanitizarResposta(respostaBruta)}");
            if (string.IsNullOrWhiteSpace(respostaBruta))
            {
                return "N/A";
            }

            string[] linhas = respostaBruta
                .Replace("\r", "\n")
                .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToArray();

            if (linhas.Length == 0)
            {
                return "N/A";
            }

            if (linhas.Any(x => x.Equals("ERROR", StringComparison.OrdinalIgnoreCase)))
            {
                return "Erro";
            }

            if (linhas.Length == 1)
            {
                return linhas[0];
            }

            if (linhas.Last().Equals("OK", StringComparison.OrdinalIgnoreCase))
            {
                return linhas[0];
            }

            return linhas[0];
        }

        private string LerRespostaTextoBruta(int timeoutMs)
        {
            DateTime limite = DateTime.UtcNow.AddMilliseconds(timeoutMs);
            StringBuilder sb = new StringBuilder();
            DateTime ultimoByte = DateTime.MinValue;

            while (DateTime.UtcNow < limite)
            {
                LancarSeOperacaoSerialCancelada();
                while (portaSerial != null && portaSerial.IsOpen && portaSerial.BytesToRead > 0)
                {
                    int b = portaSerial.ReadByte();
                    if (b >= 0)
                    {
                        sb.Append((char)b);
                        ultimoByte = DateTime.UtcNow;
                    }
                }

                if (sb.Length > 0 && ultimoByte != DateTime.MinValue && (DateTime.UtcNow - ultimoByte).TotalMilliseconds > 120)
                {
                    break;
                }

                if (tokenOperacaoSerial.Value.WaitHandle.WaitOne(10))
                {
                    LancarSeOperacaoSerialCancelada();
                }
            }

            return sb.ToString();
        }

        private byte ObterFrameId()
        {
            if (proximoFrameId == 0)
            {
                proximoFrameId = 1;
            }

            return proximoFrameId++;
        }

        private static byte[] MontarFrameAT(string comando, byte frameId, byte[] parametros, bool usarEscape)
        {
            byte frameType = 0x08;
            byte cmd1 = (byte)comando[0];
            byte cmd2 = (byte)comando[1];
            List<byte> payload = new List<byte> { frameType, frameId, cmd1, cmd2 };
            if (parametros != null && parametros.Length > 0)
            {
                payload.AddRange(parametros);
            }

            byte checksum = 0;
            foreach (byte b in payload)
            {
                checksum += b;
            }
            checksum = (byte)(0xFF - checksum);

            List<byte> frame = new List<byte> { 0x7E, (byte)(payload.Count >> 8), (byte)(payload.Count & 0xFF) };
            frame.AddRange(payload);
            frame.Add(checksum);

            byte[] frameRaw = frame.ToArray();
            return usarEscape ? EscaparDadosParaApiMode2(frameRaw) : frameRaw;
        }

        private static byte[] EscaparDadosParaApiMode2(byte[] input)
        {
            List<byte> escaped = new List<byte> { input[0] };

            for (int i = 1; i < input.Length; i++)
            {
                byte b = input[i];
                if (b == 0x7E || b == 0x7D || b == 0x11 || b == 0x13)
                {
                    escaped.Add(0x7D);
                    escaped.Add((byte)(b ^ 0x20));
                }
                else
                {
                    escaped.Add(b);
                }
            }

            return escaped.ToArray();
        }

        private string LerRespostaAT(string comando, byte frameId, TimeSpan timeout, bool usarEscape)
        {
            DateTime limite = DateTime.UtcNow.Add(timeout);

            while (DateTime.UtcNow < limite)
            {
                byte[] payload = LerFrameApi(limite, usarEscape);
                if (payload == null || payload.Length < 5)
                {
                    continue;
                }

                if (payload[0] != 0x88)
                {
                    continue;
                }

                byte frameIdResposta = payload[1];
                string comandoResposta = Encoding.ASCII.GetString(payload, 2, 2);
                byte status = payload[4];

                if (frameIdResposta != frameId || !string.Equals(comandoResposta, comando, StringComparison.Ordinal))
                {
                    continue;
                }

                if (status != 0x00)
                {
                    return $"Erro status 0x{status:X2}";
                }

                byte[] dados = payload.Skip(5).ToArray();
                return FormatarDadosAt(comando, dados);
            }

            return "N/A";
        }

        private static bool NetworkIdCorresponde(string resposta, ushort esperado)
        {
            if (!RespostaComDadoValida(resposta))
            {
                return false;
            }

            if (!ushort.TryParse(resposta, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort valorLido))
            {
                return false;
            }

            return valorLido == esperado;
        }

        private byte[] LerFrameApi(DateTime limite, bool usarEscape)
        {
            while (DateTime.UtcNow < limite)
            {
                LancarSeOperacaoSerialCancelada();
                if (!TentarLerByteCru(limite, out byte startDelimiter))
                {
                    return null;
                }

                if (startDelimiter != 0x7E)
                {
                    continue;
                }

                if (!TentarLerByteProtocolo(limite, usarEscape, out byte lengthMsb)
                    || !TentarLerByteProtocolo(limite, usarEscape, out byte lengthLsb))
                {
                    return null;
                }

                int length = (lengthMsb << 8) | lengthLsb;
                if (length <= 0 || length > 512)
                {
                    continue;
                }

                byte[] payload = new byte[length];
                for (int i = 0; i < length; i++)
                {
                    if (!TentarLerByteProtocolo(limite, usarEscape, out byte payloadByte))
                    {
                        return null;
                    }
                    payload[i] = payloadByte;
                }

                if (!TentarLerByteProtocolo(limite, usarEscape, out byte checksum))
                {
                    return null;
                }

                if (ChecksumValido(payload, checksum))
                {
                    return payload;
                }
            }

            return null;
        }

        private bool TentarLerByteProtocolo(DateTime limite, bool usarEscape, out byte valor)
        {
            if (!usarEscape)
            {
                return TentarLerByteCru(limite, out valor);
            }

            return TentarLerByteDesescapado(limite, out valor);
        }

        private bool TentarLerByteCru(DateTime limite, out byte valor)
        {
            valor = 0;
            while (DateTime.UtcNow < limite)
            {
                LancarSeOperacaoSerialCancelada();
                if (portaSerial != null && portaSerial.IsOpen && portaSerial.BytesToRead > 0)
                {
                    int leitura = portaSerial.ReadByte();
                    if (leitura >= 0)
                    {
                        valor = (byte)leitura;
                        return true;
                    }
                }

                if (tokenOperacaoSerial.Value.WaitHandle.WaitOne(5))
                {
                    LancarSeOperacaoSerialCancelada();
                }
            }

            return false;
        }

        private bool TentarLerByteDesescapado(DateTime limite, out byte valor)
        {
            valor = 0;
            if (!TentarLerByteCru(limite, out byte atual))
            {
                return false;
            }

            if (atual != 0x7D)
            {
                valor = atual;
                return true;
            }

            if (!TentarLerByteCru(limite, out byte escaped))
            {
                return false;
            }

            valor = (byte)(escaped ^ 0x20);
            return true;
        }

        private static bool ChecksumValido(byte[] payload, byte checksum)
        {
            int soma = checksum;
            foreach (byte b in payload)
            {
                soma += b;
            }

            return (soma & 0xFF) == 0xFF;
        }

        private static string FormatarDadosAt(string comando, byte[] dados)
        {
            if (dados == null || dados.Length == 0)
            {
                return string.Empty;
            }

            if (string.Equals(comando, "AP", StringComparison.OrdinalIgnoreCase))
            {
                return dados[0].ToString();
            }

            if (string.Equals(comando, "NI", StringComparison.OrdinalIgnoreCase))
            {
                return Encoding.ASCII.GetString(dados).Trim('\0');
            }

            return BitConverter.ToString(dados).Replace("-", string.Empty);
        }

        private void AtualizarModoNaTela()
        {
            if (LabelModoComunicacao == null)
            {
                return;
            }

            LabelModoComunicacao.Text = $"Modo: {modoAtual}";
        }

        private void AdicionarDiagnostico(string mensagem)
        {
            if (string.IsNullOrWhiteSpace(mensagem))
            {
                return;
            }

            string linha = $"[{DateTime.Now:HH:mm:ss.fff}] {mensagem}";
            if (txtDiagnostico == null)
            {
                return;
            }

            if (txtDiagnostico.InvokeRequired)
            {
                txtDiagnostico.Invoke((MethodInvoker)(() =>
                {
                    txtDiagnostico.AppendText(linha + Environment.NewLine);
                }));
                return;
            }

            txtDiagnostico.AppendText(linha + Environment.NewLine);
        }

        private async Task<T> ExecutarSerialComTimeoutAsync<T>(Func<T> operacao, int timeoutMs, string mensagemTimeout)
        {
            return await ExecutarSerialComTimeoutAsync(operacao, timeoutMs, mensagemTimeout, CancellationToken.None);
        }

        private async Task<T> ExecutarSerialComTimeoutAsync<T>(Func<T> operacao, int timeoutMs, string mensagemTimeout, CancellationToken cancellationToken)
        {
            using (var timeoutCts = new CancellationTokenSource(timeoutMs))
            using (var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(timeoutCts.Token, cancellationToken, operacoesSeriaisCts.Token))
            {
                Task<T> task = Task.Run(() =>
                {
                    CancellationToken anterior = tokenOperacaoSerial.Value;
                    tokenOperacaoSerial.Value = linkedCts.Token;
                    try
                    {
                        linkedCts.Token.ThrowIfCancellationRequested();
                        return operacao();
                    }
                    finally
                    {
                        tokenOperacaoSerial.Value = anterior;
                    }
                }, linkedCts.Token);

                try
                {
                    return await task;
                }
                catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
                {
                    throw new TimeoutException(mensagemTimeout);
                }
            }
        }

        private void CancelarOperacoesSeriaisPendentes()
        {
            CancellationTokenSource atual = Interlocked.Exchange(ref operacoesSeriaisCts, new CancellationTokenSource());
            try
            {
                atual.Cancel();
            }
            catch
            {
                // Ignora falha ao cancelar operacoes antigas.
            }
            finally
            {
                atual.Dispose();
            }
        }

        private void LancarSeOperacaoSerialCancelada()
        {
            CancellationToken token = tokenOperacaoSerial.Value;
            if (token.CanBeCanceled && token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
        }

        private IDisposable IniciarOperacaoUi(string status)
        {
            if (InvokeRequired)
            {
                return (IDisposable)Invoke(new Func<IDisposable>(() => IniciarOperacaoUi(status)));
            }

            operacoesPendentes++;
            progressOperacao.Visible = true;
            progressOperacao.Style = ProgressBarStyle.Marquee;
            progressOperacao.MarqueeAnimationSpeed = 25;
            labelStatusOperacao.Visible = true;
            labelStatusOperacao.Text = status;
            ConectarPortaCOM.Enabled = false;

            return new AutoReativacaoTimer(() =>
            {
                if (InvokeRequired)
                {
                    BeginInvoke((MethodInvoker)(() => EncerrarOperacaoUi()));
                    return;
                }

                EncerrarOperacaoUi();
            });
        }

        private void EncerrarOperacaoUi()
        {
            operacoesPendentes = Math.Max(0, operacoesPendentes - 1);
            bool ocupado = operacoesPendentes > 0;
            progressOperacao.Visible = ocupado;
            labelStatusOperacao.Visible = ocupado;
            if (!ocupado)
            {
                labelStatusOperacao.Text = "Pronto";
            }

            ConectarPortaCOM.Enabled = !ocupado;
        }

        private static string SanitizarResposta(string resposta)
        {
            if (string.IsNullOrEmpty(resposta))
            {
                return "<vazio>";
            }

            return resposta
                .Replace("\r", "\\r")
                .Replace("\n", "\\n");
        }

        private sealed class AutoReativacaoTimer : IDisposable
        {
            private readonly Action aoLiberar;
            private bool descartado;

            public AutoReativacaoTimer(Action aoLiberar)
            {
                this.aoLiberar = aoLiberar;
            }

            public void Dispose()
            {
                if (descartado)
                {
                    return;
                }

                descartado = true;
                aoLiberar?.Invoke();
            }
        }
    }
}
