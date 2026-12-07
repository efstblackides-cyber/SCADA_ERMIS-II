Imports System.Diagnostics
Imports System.IO.Ports
Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports ErmisSensorStatusTool
Imports MQTTnet
Imports MQTTnet.Client
Imports MQTTnet.Protocol

Partial Public Class ErmisMonitorForm
    Inherits Form

    Private Const AckSequenceRegister As UShort = 36US
    Private Const CatchUpFifoThreshold As UShort = 20US
    Private Const CatchUpBatchSize As Integer = 10
    Private Const MaxConsoleCharacters As Integer = 500000
    Private Const AckEveryTelemetryFrames As Integer = 5
    Private Const HighBacklogFifoThreshold As UShort = 250US
    Private Const CriticalBacklogFifoThreshold As UShort = 1000US
    Private Const GovernorStableCyclesToIncrease As Integer = 10

    ' MQTT / Online telemetry constants
    Private Const OnlineTelemetryUrl As String =
        "myurl"
    Private Const MqttCommandHost As String = "mymqtt"
    Private Const MqttCommandPort As Integer = 7912
    Private Const MqttCommandUser As String = "myusers"
    Private Const MqttCommandPassword As String = "myPassword"
    Private Const MqttCommandTopic As String = "mytopic"

    Private _modbus As RobustModbusRtuMaster
    Private _cancel As CancellationTokenSource
    Private _pollTask As Task
    Private _onlineCancel As CancellationTokenSource
    Private _onlineTask As Task
    Private _lastDisplayedSequence As UInteger
    Private _lastOnlineSequence As UInteger
    Private _mqttCommandId As UShort
    Private _lastAckedSequence As UInteger
    Private _pendingAckFrames As Integer
    Private _catchUpBatchLimit As Integer = 1
    Private _stableCatchUpCycles As Integer
    Private _previousRemoteFifo As Integer = -1
    Private _lastKnownFifo As UShort = CatchUpFifoThreshold

    Private _ermisRecorder As ErmisFileRecorder
    Private _missionControl As MissionControlClient

    ' Spectrogram is read by the SAME PollLoopAsync that reads telemetry.
    ' This prevents two Modbus transactions from competing for the same serial link.
    Private _spectrogramRequested As Boolean = False
    Private _lastSpectrumFrame As UInteger = 0UI
    Private _spectrumRxCounter As UInteger = 0UI

    ' Spectrum is low-priority traffic. Telemetry keeps the old link behavior.
    Private Const SpectrumReadIntervalMs As Integer = 700
    Private _lastSpectrumReadTime As DateTime = DateTime.MinValue

    Private _closingAfterDisconnect As Boolean = False

    Private ReadOnly _rateTimer As Stopwatch = Stopwatch.StartNew()
    Private _rateBytes As Long
    Private _receiveKbps As Double
    Private Shared ReadOnly OnlineHttp As New HttpClient()

    Private ReadOnly _liveValues As New Dictionary(Of String, Label)()

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub StartOnlineTelemetryFeed()

        If _onlineTask IsNot Nothing Then
            Return
        End If

        _onlineCancel = New CancellationTokenSource()
        _onlineTask = OnlineTelemetryLoopAsync(_onlineCancel.Token)

    End Sub

    Private Async Function StopOnlineTelemetryFeedAsync() As Task

        Dim source As CancellationTokenSource = _onlineCancel
        Dim runningTask As Task = _onlineTask

        _onlineCancel = Nothing
        _onlineTask = Nothing

        If source IsNot Nothing Then
            source.Cancel()
        End If

        If runningTask IsNot Nothing Then
            Try
                Await runningTask
            Catch
            End Try
        End If

        If source IsNot Nothing Then
            source.Dispose()
        End If

    End Function

    Private Async Function OnlineTelemetryLoopAsync(
        token As CancellationToken
    ) As Task

        Dim missedCycles As Integer = 0

        While Not token.IsCancellationRequested

            Try
                Using response As HttpResponseMessage =
                    Await OnlineHttp.GetAsync(
                        OnlineTelemetryUrl,
                        token)

                    response.EnsureSuccessStatusCode()

                    Dim json As String =
                        Await response.Content.ReadAsStringAsync(token)

                    Dim record As TelemetryRecord = Nothing
                    Dim spectrum As New SpectrumFrame()
                    Dim audioPublic As Boolean? = Nothing

                    If TryParseOnlineTelemetry(
                        json,
                        record,
                        spectrum,
                        audioPublic) Then

                        BeginInvoke(
                            Sub()
                                ApplyOnlineTelemetry(
                                    record,
                                    spectrum,
                                    audioPublic)
                            End Sub)

                        missedCycles = 0

                    Else

                        missedCycles += 1
                        BeginInvoke(
                            Sub()
                                SetMqttBadge(
                                    "MQTT API INVALID",
                                    False)
                            End Sub)

                    End If

                End Using

            Catch ex As OperationCanceledException

                Return

            Catch ex As Exception

                missedCycles += 1

                If Not IsDisposed Then
                    BeginInvoke(
                        Sub()
                            SetMqttBadge(
                                "MQTT API OFFLINE",
                                False)

                            If _modbus Is Nothing Then
                                statusDot.BackColor =
                                    Color.FromArgb(145, 155, 165)
                                statusLabel.Text = "OFFLINE"
                                ApplyStatusLabelStyle(False)
                                linkStateValue.Text = "--"
                            End If

                            If missedCycles = 1 OrElse
                               (missedCycles Mod 20) = 0 Then

                                AppendConsole(
                                    "MQTT API: " & ex.Message)

                            End If
                        End Sub)
                End If

            End Try

            Try
                Await Task.Delay(500, token)
            Catch ex As OperationCanceledException
                Return
            End Try

        End While

    End Function

    Private Sub ApplyOnlineTelemetry(
        record As TelemetryRecord,
        spectrum As SpectrumFrame,
        audioPublic As Boolean?
    )

        SetMqttBadge("MQTT API ONLINE", True)

        If _modbus Is Nothing Then
            statusDot.BackColor = Color.FromArgb(0, 176, 117)
            statusLabel.Text = "MQTT ONLINE"
            ApplyStatusLabelStyle(True)
            linkStateValue.Text = "MQTT/API"
        End If

        If record IsNot Nothing AndAlso
           record.Sequence <> 0UI AndAlso
           record.Sequence <> _lastOnlineSequence Then

            _lastOnlineSequence = record.Sequence
            UpdateBufferStatus()
            ShowRecord(record, ShouldUseApiBuffer())

        End If

        If spectrum.FrameNumber <> 0UI Then
            liveSpectrogram.AddFrame(spectrum)

            spectrumStatusLabel.Text =
                "MQTT SPECTRUM FRAME " &
                spectrum.FrameNumber.ToString() &
                " | PEAK " &
                spectrum.PeakFrequencyHz.ToString("F1") &
                " Hz"
        End If

        If audioPublic.HasValue Then
            SetAudioBadge(audioPublic.Value)
        End If

    End Sub

    Private Function TryParseOnlineTelemetry(
        json As String,
        ByRef record As TelemetryRecord,
        ByRef spectrum As SpectrumFrame,
        ByRef audioPublic As Boolean?
    ) As Boolean

        record = Nothing
        spectrum = New SpectrumFrame()
        audioPublic = Nothing

        Using document As JsonDocument =
            JsonDocument.Parse(json)

            Dim root As JsonElement = document.RootElement
            Dim data As JsonElement

            If Not root.TryGetProperty("data", data) Then
                Return False
            End If

            Dim result As New TelemetryRecord()

            result.Sequence =
                GetUInt32(data, "sequence")

            result.TimestampMs =
                GetUInt64(data, "timestamp_ms")

            Dim validFlags As ValidFlags = ValidFlags.None

            Dim sen66 As JsonElement
            If data.TryGetProperty("sen66", sen66) AndAlso
               GetBoolean(sen66, "valid") Then

                validFlags = validFlags Or ValidFlags.Sen66
                result.SenPm1 = GetSingle(sen66, "pm1_0")
                result.SenPm25 = GetSingle(sen66, "pm2_5")
                result.SenPm4 = GetSingle(sen66, "pm4_0")
                result.SenPm10 = GetSingle(sen66, "pm10_0")
                result.SenTemperature = GetSingle(sen66, "temperature_c")
                result.SenHumidity = GetSingle(sen66, "humidity_rh")
                result.SenVoc = GetSingle(sen66, "voc_index")
                result.SenNox = GetSingle(sen66, "nox_index")
                result.SenCo2 = GetUInt16(sen66, "co2_ppm")

            End If

            Dim bmp280 As JsonElement
            If data.TryGetProperty("bmp280", bmp280) AndAlso
               GetBoolean(bmp280, "valid") Then

                validFlags = validFlags Or ValidFlags.Bmp280
                result.BmpTemperature = GetSingle(bmp280, "temperature_c")
                result.BmpPressurePa = GetSingle(bmp280, "pressure_pa")
                result.BmpAltitude = GetSingle(bmp280, "altitude_m")

            End If

            Dim sht21 As JsonElement
            If data.TryGetProperty("sht21", sht21) AndAlso
               GetBoolean(sht21, "valid") Then

                validFlags = validFlags Or ValidFlags.Sht21
                result.ShtTemperature = GetSingle(sht21, "temperature_c")
                result.ShtHumidity = GetSingle(sht21, "humidity_rh")

            End If

            Dim gps As JsonElement
            If data.TryGetProperty("gps", gps) AndAlso
               GetBoolean(gps, "valid") Then

                validFlags = validFlags Or ValidFlags.Gps
                result.GpsLatitude = GetDouble(gps, "latitude")
                result.GpsLongitude = GetDouble(gps, "longitude")
                result.GpsAltitudeM = GetSingle(gps, "altitude_m")
                result.GpsSatellites = GetUInt16(gps, "satellites")

            End If

            Dim p4 As JsonElement
            If data.TryGetProperty("p4", p4) AndAlso
               GetBoolean(p4, "online") Then

                result.HasAccel = True
                result.AccelXG = GetSingle(p4, "x_g")
                result.AccelYG = GetSingle(p4, "y_g")
                result.AccelZG = GetSingle(p4, "z_g")
                result.AccelTotalG = GetSingle(p4, "total_g")

            End If

            Dim mission As JsonElement
            If data.TryGetProperty("mission", mission) AndAlso
               HasProperty(mission, "audio_live_streaming") Then

                audioPublic =
                    GetBoolean(mission, "audio_live_streaming")

            End If

            Dim indunoise As JsonElement
            If data.TryGetProperty("indunoise", indunoise) AndAlso
               GetBoolean(indunoise, "valid") Then

                result.HasAcoustic = True
                result.AcousticLevelDbfs =
                    GetSingle(indunoise, "level_dbfs")

                spectrum =
                    BuildSpectrumFrameFromInduNoise(indunoise)

            ElseIf data.TryGetProperty("p4", p4) Then

                spectrum =
                    BuildSpectrumFrameFromP4(p4)

            End If

            result.ValidFlags = validFlags
            record = result

            Return True

        End Using

    End Function

    Private Function BuildSpectrumFrameFromInduNoise(
        indunoise As JsonElement
    ) As SpectrumFrame

        Dim frame As New SpectrumFrame()
        frame.FrameNumber = GetUInt32(indunoise, "sequence")
        frame.PeakFrequencyHz = GetPeakFrequency(indunoise)

        Dim binsElement As JsonElement
        If indunoise.TryGetProperty("spectrum_dbfs", binsElement) AndAlso
           binsElement.ValueKind = JsonValueKind.Array Then

            Dim values As New List(Of Byte)()

            For Each item As JsonElement In binsElement.EnumerateArray()
                values.Add(DbfsToByte(GetElementDouble(item)))
            Next

            frame.Bins = values.ToArray()

        End If

        Return frame

    End Function

    Private Function BuildSpectrumFrameFromP4(
        p4 As JsonElement
    ) As SpectrumFrame

        Dim frame As New SpectrumFrame()
        frame.FrameNumber = GetUInt32(p4, "spectrum_frame")
        frame.PeakFrequencyHz = GetDouble(p4, "peak_frequency_hz")

        Dim binsElement As JsonElement
        If p4.TryGetProperty("spectrum_bins", binsElement) AndAlso
           binsElement.ValueKind = JsonValueKind.Array Then

            Dim values As New List(Of Byte)()

            For Each item As JsonElement In binsElement.EnumerateArray()
                values.Add(
                    CByte(
                        Math.Max(
                            0,
                            Math.Min(
                                255,
                                CInt(GetElementDouble(item))))))
            Next

            frame.Bins = values.ToArray()

        End If

        Return frame

    End Function

    Private Function GetPeakFrequency(
        indunoise As JsonElement
    ) As Double

        Dim peaks As JsonElement
        If indunoise.TryGetProperty("peaks", peaks) AndAlso
           peaks.ValueKind = JsonValueKind.Array Then

            For Each peak As JsonElement In peaks.EnumerateArray()
                Return GetDouble(peak, "frequency_hz")
            Next

        End If

        Return 0.0

    End Function

    Private Function DbfsToByte(value As Double) As Byte

        Dim scaled As Integer =
            CInt(
                Math.Round(
                    ((value + 120.0) / 100.0) * 255.0))

        Return CByte(
            Math.Max(
                0,
                Math.Min(
                    255,
                    scaled)))

    End Function

    Private Function HasProperty(
        element As JsonElement,
        propertyName As String
    ) As Boolean

        Dim ignored As JsonElement
        Return element.TryGetProperty(propertyName, ignored)

    End Function

    Private Function GetBoolean(
        element As JsonElement,
        propertyName As String
    ) As Boolean

        Dim value As JsonElement
        If element.TryGetProperty(propertyName, value) Then
            If value.ValueKind = JsonValueKind.True Then
                Return True
            End If

            If value.ValueKind = JsonValueKind.False Then
                Return False
            End If

            If value.ValueKind = JsonValueKind.String Then
                Dim text As String = value.GetString()

                Return String.Equals(
                    text,
                    "true",
                    StringComparison.OrdinalIgnoreCase) OrElse
                    text = "1"
            End If
        End If

        Return False

    End Function

    Private Function GetUInt16(
        element As JsonElement,
        propertyName As String
    ) As UShort

        Return CUShort(
            Math.Max(
                0,
                Math.Min(
                    UShort.MaxValue,
                    CInt(GetDouble(element, propertyName)))))

    End Function

    Private Function GetUInt32(
        element As JsonElement,
        propertyName As String
    ) As UInteger

        Return CUInt(
            Math.Max(
                0,
                Math.Min(
                    CDbl(UInteger.MaxValue),
                    GetDouble(element, propertyName))))

    End Function

    Private Function GetUInt64(
        element As JsonElement,
        propertyName As String
    ) As ULong

        Return CULng(
            Math.Max(
                0,
                GetDouble(element, propertyName)))

    End Function

    Private Function GetSingle(
        element As JsonElement,
        propertyName As String
    ) As Single

        Return CSng(GetDouble(element, propertyName))

    End Function

    Private Function GetDouble(
        element As JsonElement,
        propertyName As String
    ) As Double

        Dim value As JsonElement
        If element.TryGetProperty(propertyName, value) Then
            Return GetElementDouble(value)
        End If

        Return 0.0

    End Function

    Private Function GetElementDouble(
        element As JsonElement
    ) As Double

        If element.ValueKind = JsonValueKind.Number Then
            Dim number As Double

            If element.TryGetDouble(number) Then
                Return number
            End If
        End If

        If element.ValueKind = JsonValueKind.String Then
            Dim text As String = element.GetString()
            Dim number As Double

            If Double.TryParse(
                text,
                Globalization.NumberStyles.Float,
                Globalization.CultureInfo.InvariantCulture,
                number) Then

                Return number

            End If
        End If

        Return 0.0

    End Function

    Private Sub SetMqttBadge(text As String, online As Boolean)

        If mqttModeLabel Is Nothing Then
            Return
        End If

        mqttModeLabel.Text = text
        mqttModeLabel.BackColor =
            If(
                online,
                Color.FromArgb(0, 176, 117),
                Color.FromArgb(229, 231, 235))

        mqttModeLabel.ForeColor =
            If(
                online,
                Color.White,
                Color.FromArgb(75, 85, 99))

    End Sub

    Private Sub SetLoraBadge(text As String, online As Boolean)

        If loraModeLabel Is Nothing Then
            Return
        End If

        loraModeLabel.Text = text
        loraModeLabel.BackColor =
            If(
                online,
                Color.FromArgb(0, 176, 117),
                Color.FromArgb(229, 231, 235))

        loraModeLabel.ForeColor =
            If(
                online,
                Color.White,
                Color.FromArgb(75, 85, 99))

    End Sub

    Private Sub SetAudioBadge(publicStreaming As Boolean)

        If audioModeLabel Is Nothing Then
            Return
        End If

        audioModeLabel.Text =
            If(publicStreaming, "AUDIO PUBLIC", "AUDIO PRIVATE")

        audioModeLabel.BackColor =
            If(
                publicStreaming,
                Color.FromArgb(238, 247, 244),
                Color.FromArgb(245, 247, 250))

        audioModeLabel.ForeColor =
            If(
                publicStreaming,
                Color.FromArgb(0, 104, 72),
                Color.FromArgb(69, 82, 95))

    End Sub

    Private Sub SetAccelBadge(record As TelemetryRecord)

        If accelStatusLabel Is Nothing Then
            Return
        End If

        If record IsNot Nothing AndAlso
           record.HasAccel Then

            accelStatusLabel.Text =
                "ACCEL " &
                record.AccelXG.ToString("F2") &
                " / " &
                record.AccelYG.ToString("F2") &
                " / " &
                record.AccelZG.ToString("F2") &
                " g"

            accelStatusLabel.BackColor =
                Color.FromArgb(238, 247, 244)
            accelStatusLabel.ForeColor =
                Color.FromArgb(0, 104, 72)

        Else

            accelStatusLabel.Text = "ACCEL --"
            accelStatusLabel.BackColor =
                Color.FromArgb(245, 247, 250)
            accelStatusLabel.ForeColor =
                Color.FromArgb(69, 82, 95)

        End If

    End Sub

    Private Sub SetLiveValue(
        key As String,
        value As String)

        If _liveValues Is Nothing OrElse
           Not _liveValues.ContainsKey(key) Then
            Return
        End If

        _liveValues(key).Text = value

    End Sub

    Private Sub InitializeDesignerBindings()

        _liveValues.Clear()
        _liveValues("senTemp") = senTempValue
        _liveValues("bmpTemp") = bmpTempValue
        _liveValues("shtTemp") = shtTempValue
        _liveValues("humidity") = humidityValue
        _liveValues("pressure") = pressureValue
        _liveValues("altitude") = altitudeValue
        _liveValues("co2") = co2Value
        _liveValues("voc") = vocValue
        _liveValues("pm") = pmValue
        _liveValues("accel") = accelValue
        _liveValues("audio") = audioValue
        _liveValues("gps") = gpsValue

        audioPublicButton.Enabled = True
        audioPrivateButton.Enabled = True

        SetAudioBadge(False)
        ApplyStatusLabelStyle(False)
        UpdateBufferStatus()

    End Sub

    Private Sub UpdateBufferStatus()

        If bufferSourceLabel Is Nothing Then
            Return
        End If

        Dim sourceText As String = "HYBRID"

        If loraBufferRadio IsNot Nothing AndAlso
           loraBufferRadio.Checked Then
            sourceText = "LORA ONLY"
        ElseIf apiBufferRadio IsNot Nothing AndAlso
              apiBufferRadio.Checked Then
            sourceText = "MQTT/API ONLY"
        End If

        bufferSourceLabel.Text = "Source: " & sourceText
        bufferMqttLabel.Text =
            "MQTT/API seq: " &
            If(_lastOnlineSequence = 0UI, "--", _lastOnlineSequence.ToString())

        bufferRecordLabel.Text =
            "Recording: " &
            If(
                sourceText = "LORA ONLY",
                "LoRa buffered samples",
                If(
                    sourceText = "MQTT/API ONLY",
                    "MQTT/API buffered samples",
                    "LoRa + MQTT/API buffered samples"))

    End Sub

    Private Sub BufferSourceRadio_CheckedChanged(
        sender As Object,
        e As EventArgs
    ) Handles hybridBufferRadio.CheckedChanged,
              loraBufferRadio.CheckedChanged,
              apiBufferRadio.CheckedChanged

        UpdateBufferStatus()

    End Sub

    Private Sub UpdateBufferProgress(
        fifoText As String)

        If bufferLoraLabel Is Nothing Then
            Return
        End If

        If String.IsNullOrWhiteSpace(fifoText) Then
            bufferLoraLabel.Text = "LoRa FIFO: --"

            If bufferProgress IsNot Nothing Then
                bufferProgress.Value = 0
            End If

            UpdateBufferStatus()
            Return
        End If

        bufferLoraLabel.Text = "LoRa FIFO: " & fifoText

        Dim parts As String() = fifoText.Split("/"c)

        If parts.Length = 2 AndAlso
           bufferProgress IsNot Nothing Then

            Dim count As Integer
            Dim capacity As Integer

            If Integer.TryParse(parts(0), count) AndAlso
               Integer.TryParse(parts(1), capacity) AndAlso
               capacity > 0 Then

                bufferProgress.Value =
                    Math.Max(
                        0,
                        Math.Min(
                            100,
                            CInt(Math.Round(count * 100.0 / capacity))))
            End If
        End If

        UpdateBufferStatus()

    End Sub

    Private Sub ApplyStatusLabelStyle(online As Boolean)

        If statusLabel Is Nothing Then
            Return
        End If

        statusLabel.AutoSize = False
        statusLabel.TextAlign = ContentAlignment.MiddleCenter
        statusLabel.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        statusLabel.Size = New Size(128, 28)
        statusLabel.BackColor =
            If(
                online,
                Color.FromArgb(0, 176, 117),
                Color.FromArgb(229, 231, 235))
        statusLabel.ForeColor =
            If(
                online,
                Color.White,
                Color.FromArgb(75, 85, 99))

    End Sub

    Private Sub ErmisMonitorForm_Load(
        sender As Object,
        e As EventArgs) Handles MyBase.Load

        InitializeDesignerBindings()
        RefreshPorts()
        AppendConsole("ERMIS II Compact LoRa monitor έτοιμο.")
        StartOnlineTelemetryFeed()

        Try
            Dim logDirectory As String =
                System.IO.Path.Combine(
                    Application.StartupPath,
                    "ERMIS_Data")

            System.IO.Directory.CreateDirectory(logDirectory)

            Dim fileName As String =
                "Flight_" &
                DateTime.Now.ToString("yyyy-MM-dd") &
                ".ERMIS"

            Dim filePath As String =
                System.IO.Path.Combine(
                    logDirectory,
                    fileName)

            _ermisRecorder =
                New ErmisFileRecorder(filePath)

            AppendConsole(
                "ERMIS recording: " &
                fileName)

        Catch ex As Exception
            AppendConsole(
                "ERMIS recorder error: " &
                ex.Message)
        End Try

    End Sub

    Private Sub RefreshButton_Click(
        sender As Object,
        e As EventArgs) Handles refreshButton.Click

        RefreshPorts()

    End Sub

    Private Sub ClearButton_Click(
        sender As Object,
        e As EventArgs) Handles clearButton.Click

        outputConsole.Clear()

    End Sub

    Private Async Sub ConnectButton_Click(
        sender As Object,
        e As EventArgs) Handles connectButton.Click

        If _modbus IsNot Nothing Then
            Await DisconnectAsync()
            Return
        End If

        Dim portName As String = TryCast(comList.SelectedItem, String)

        If String.IsNullOrWhiteSpace(portName) Then
            MessageBox.Show("Επίλεξε πρώτα COM.")
            Return
        End If

        Try
            _modbus = New RobustModbusRtuMaster(
                portName,
                Decimal.ToInt32(baudBox.Value),
                Decimal.ToByte(slaveBox.Value))

            _modbus.Open()

            Dim traceDirectory As String =
                System.IO.Path.Combine(
                    Application.StartupPath,
                    "ERMIS_Data",
                    "ModbusTrace")

            Dim tracePath As String =
                System.IO.Path.Combine(
                    traceDirectory,
                    "ModbusTrace_" &
                    DateTime.Now.ToString("yyyyMMdd_HHmmss") &
                    ".txt")

            _modbus.StartTrace(
                tracePath,
                TimeSpan.FromMinutes(5))

            _missionControl =
                New MissionControlClient(_modbus)

            _spectrogramRequested = False
            _lastSpectrumFrame = 0UI
            _spectrumRxCounter = 0UI
            _lastSpectrumReadTime = DateTime.MinValue
            liveSpectrogram.ClearSpectrogram()
            spectrumStatusLabel.Text = "SPECTRUM STOPPED"

            _cancel = New CancellationTokenSource()

            _lastDisplayedSequence = 0UI
            _lastAckedSequence = 0UI
            _lastKnownFifo = CatchUpFifoThreshold
            _pendingAckFrames = 0
            _catchUpBatchLimit = 1
            _stableCatchUpCycles = 0
            _previousRemoteFifo = -1

            _rateBytes = 0
            _receiveKbps = 0.0
            _rateTimer.Restart()
            UpdateLinkQuality(_modbus)

            _pollTask = PollLoopAsync(_cancel.Token)

            SetConnected(True)
            AppendConsole("Συνδέθηκε στη " & portName & ".")
            AppendConsole("MODBUS TRACE 5 min: " & tracePath)

        Catch ex As Exception

            If _modbus IsNot Nothing Then
                _modbus.Dispose()
            End If

            _modbus = Nothing
            SetConnected(False)
            AppendConsole("ΣΦΑΛΜΑ ΣΥΝΔΕΣΗΣ: " & ex.Message)

        End Try

    End Sub

    Private Async Function PollLoopAsync(
        token As CancellationToken) As Task

        Dim failedCycles As Integer = 0

        While Not token.IsCancellationRequested

            Dim success As Boolean = False
            Dim errorMessage As String = ""
            Dim processedRecords As Integer = 0

            Try
                Dim active As RobustModbusRtuMaster = _modbus

                If active Is Nothing Then
                    Return
                End If

                Dim automaticAck As Boolean = autoAckBox.Checked

                Dim requestedRecords As Integer

                If _lastKnownFifo >= CatchUpFifoThreshold Then
                    Dim pressureBatchLimit As Integer =
                        _catchUpBatchLimit

                    If _lastKnownFifo >= CriticalBacklogFifoThreshold Then
                        pressureBatchLimit =
                            Math.Max(
                                7,
                                pressureBatchLimit)
                    ElseIf _lastKnownFifo >= HighBacklogFifoThreshold Then
                        pressureBatchLimit =
                            Math.Max(
                                5,
                                pressureBatchLimit)
                    End If

                    requestedRecords =
                        Math.Max(
                            1,
                            Math.Min(
                                CatchUpBatchSize,
                                Math.Max(
                                    active.AdaptiveBatchSize,
                                    pressureBatchLimit)))
                Else
                    requestedRecords = 1
                End If

                Dim batch As TelemetryBatchResponse =
                    Nothing

                Dim telemetryError As String =
                    ""

                Dim telemetryOk As Boolean =
                    Await Task.Run(
                        Function() As Boolean

                            Return active.TryReadTelemetryBatch(
                                CByte(requestedRecords),
                                token,
                                batch,
                                telemetryError)

                        End Function,
                        token)


                If Not telemetryOk OrElse
                   batch Is Nothing Then

                    failedCycles += 1
                    RegisterGovernorFailure(
                        "telemetry miss")

                    Dim liveCounter As UShort = 0US
                    Dim liveError As String = ""
                    Dim liveOk As Boolean =
                        Await Task.Run(
                            Function() As Boolean
                                Return active.TryReadLiveCounter(
                                    token,
                                    liveCounter,
                                    liveError)
                            End Function,
                            token)

                    If liveOk Then
                        statusLabel.Text =
                            "HEARTBEAT"

                        UpdateLinkQuality(active)
                        UpdateLinkMetrics(
                            "HEARTBEAT",
                            Nothing,
                            _lastAckedSequence,
                            Nothing,
                            liveCounter,
                            active.LastRttMs)

                        If _statusTool IsNot Nothing Then
                            _statusTool.LoraLink.Description =
                                "Heartbeat OK | Live " &
                                liveCounter.ToString() &
                                " | RTT " &
                                active.LastRttMs.ToString() &
                                " ms"
                        End If

                        Await Task.Delay(
                            Math.Min(
                                800,
                                120 + failedCycles * 80
                            ),
                            token
                        )

                        Continue While
                    End If

                    statusLabel.Text =
                        "RECOVERY"

                    UpdateLinkQuality(active)
                    UpdateLinkMetrics(
                        "RECOVERY",
                        Nothing,
                        _lastAckedSequence,
                        active.LastRttMs,
                        Nothing,
                        Nothing)

                    If Not String.IsNullOrWhiteSpace(
                        telemetryError
                    ) Then

                        AppendConsole(
                            "TELEMETRY MISSED: " &
                            telemetryError
                        )

                    End If

                    If Not String.IsNullOrWhiteSpace(
                        liveError
                    ) Then

                        AppendConsole(
                            "HEARTBEAT MISSED: " &
                            liveError
                        )

                    End If

                    ' Do not terminate the polling loop.
                    ' The master has already reduced the adaptive batch.
                    Await Task.Delay(
                        Math.Min(
                            1000,
                            150 + failedCycles * 100
                        ),
                        token
                    )

                    Continue While

                End If

                Dim telemetryRttMs As Integer =
                    active.LastRttMs

                Dim lastSequence As UInteger = 0UI

                For Each record As TelemetryRecord In batch.Records

                    If record.Sequence <> 0UI AndAlso
                       record.Sequence <> _lastDisplayedSequence Then

                        _lastDisplayedSequence = record.Sequence
                        ShowRecord(record, ShouldUseLoraBuffer())
                    End If

                    processedRecords += 1
                    lastSequence = record.Sequence

                Next

                If automaticAck AndAlso
                   lastSequence <> 0UI AndAlso
                   lastSequence <> _lastAckedSequence Then

                    _pendingAckFrames +=
                        Math.Max(
                            1,
                            processedRecords
                        )

                    If _lastKnownFifo >= CatchUpFifoThreshold OrElse
                       _pendingAckFrames >= AckEveryTelemetryFrames Then

                        Dim ackError As String =
                            ""

                        Dim ackOk As Boolean =
                            Await Task.Run(
                                Function() As Boolean

                                    Return active.TryAcknowledgeTelemetry(
                                        lastSequence,
                                        token,
                                        ackError)

                                End Function,
                                token)


                        If ackOk Then

                            _lastAckedSequence =
                                lastSequence

                            _pendingAckFrames = 0

                        Else

                            ' Do not crash and do not advance the local ACK.
                            ' The same sequence can be acknowledged again on
                            ' the next successful cycle.
                            RegisterGovernorFailure(
                                "ack miss")

                            AppendConsole(
                                "ACK MISSED - retry next cycle: " &
                                ackError
                            )

                        End If

                    End If

                End If


                ' ============================================================
                ' LIVE SPECTROGRAM
                '
                ' IMPORTANT:
                ' Spectrum uses the SAME polling loop and the SAME
                ' RobustModbusRtuMaster as telemetry. There is no second
                ' background Modbus reader.
                ' ============================================================

                ' LOW PRIORITY SPECTRUM:
                ' do not compete with telemetry while FIFO has records.
                If _spectrogramRequested AndAlso
                   _missionControl IsNot Nothing AndAlso
                   _lastKnownFifo = 0US AndAlso
                   (
                       DateTime.UtcNow -
                       _lastSpectrumReadTime
                   ).TotalMilliseconds >= SpectrumReadIntervalMs Then

                    _lastSpectrumReadTime =
                        DateTime.UtcNow

                    Try

                        Dim spectrum As SpectrumFrame =
                            Await Task.Run(
                                Function() As SpectrumFrame
                                    Return _missionControl.ReadSpectrum(token)
                                End Function,
                                token)

                        If spectrum.FrameNumber <> 0UI AndAlso
                           spectrum.FrameNumber <> _lastSpectrumFrame Then

                            _lastSpectrumFrame =
                                spectrum.FrameNumber

                            _spectrumRxCounter += 1UI

                            liveSpectrogram.AddFrame(
                                spectrum)

                            Dim binCount As Integer =
                                If(
                                    spectrum.Bins Is Nothing,
                                    0,
                                    spectrum.Bins.Length)

                            spectrumStatusLabel.Text =
                                "FRAME " &
                                spectrum.FrameNumber.ToString() &
                                " | BINS " &
                                binCount.ToString() &
                                " | PEAK " &
                                spectrum.PeakFrequencyHz.ToString("F1") &
                                " Hz"

                            ' Log periodically, not every frame, so the
                            ' console is not flooded at ~6 fps.
                            If (_spectrumRxCounter Mod 10UI) = 0UI Then

                                AppendConsole(
                                    "SPECTRUM RX: Frame=" &
                                    spectrum.FrameNumber.ToString() &
                                    " Bins=" &
                                    binCount.ToString() &
                                    " Peak=" &
                                    spectrum.PeakFrequencyHz.ToString("F1") &
                                    " Hz")

                            End If

                            If binCount = 0 Then

                                AppendConsole(
                                    "SPECTRUM WARNING: Frame received but BinCount=0.")

                            End If

                        End If

                    Catch ex As OperationCanceledException

                        Return

                    Catch ex As Exception

                        spectrumStatusLabel.Text =
                            "SPECTRUM ERROR"

                        AppendConsole(
                            "SPECTRUM READ ERROR: " &
                            ex.Message)

                    End Try

                End If


                Dim estimatedRemaining As Integer =
                    Math.Max(
                        0,
                        CInt(batch.FifoCount) -
                        If(
                            automaticAck AndAlso
                            lastSequence <> 0UI AndAlso
                            lastSequence = _lastAckedSequence,
                            processedRecords,
                            0))

                _lastKnownFifo =
                    CUShort(
                        Math.Min(
                            estimatedRemaining,
                            65535))

                UpdateGovernorAfterSuccess(
                    CInt(batch.FifoCount),
                    requestedRecords,
                    telemetryRttMs)

                ' Real encoded bytes instead of old 68 bytes/record estimate.
                _rateBytes += CLng(batch.EncodedBytes)

                If _rateTimer.Elapsed.TotalSeconds >= 1.0 Then

                    _receiveKbps =
                        (_rateBytes * 8.0) /
                        _rateTimer.Elapsed.TotalSeconds /
                        1000.0

                    _rateBytes = 0
                    _rateTimer.Restart()

                End If

                statusLabel.Text =
                    "ONLINE"

                UpdateLinkQuality(active)
                UpdateLinkMetrics(
                    If(
                        _lastKnownFifo >= CatchUpFifoThreshold,
                        "CATCH-UP " & requestedRecords.ToString(),
                        "ONLINE"),
                    _lastKnownFifo.ToString() &
                    "/" &
                    batch.FifoCapacity.ToString(),
                    _lastAckedSequence,
                    telemetryRttMs,
                    Nothing,
                    Nothing)

                failedCycles = 0
                success = True

            Catch ex As OperationCanceledException

                Return

            Catch ex As Exception

                failedCycles += 1
                errorMessage = ex.Message

            End Try

            If Not success Then

                BeginInvoke(
                    Sub()
                        Dim retryRttMs As Integer? = Nothing

                        If _modbus IsNot Nothing Then
                            retryRttMs = _modbus.LastRttMs
                        End If

                        statusLabel.Text =
                            "RETRY " &
                            failedCycles.ToString()

                        UpdateLinkQuality(_modbus)
                        UpdateLinkMetrics(
                            "RETRY",
                            Nothing,
                            _lastAckedSequence,
                            retryRttMs,
                            Nothing,
                            Nothing)

                        AppendConsole(
                            "ΕΠΙΚΟΙΝΩΝΙΑ: " &
                            errorMessage)
                    End Sub)

            End If

            Try

                ' The RobustModbusRtuMaster owns the complete transaction timing.
                Await Task.Delay(
                    10,
                    token
                )

            Catch ex As OperationCanceledException

                Return

            End Try

        End While

    End Function

    Private Function ShouldUseApiBuffer() As Boolean

        If apiBufferRadio IsNot Nothing AndAlso
           apiBufferRadio.Checked Then
            Return True
        End If

        If loraBufferRadio IsNot Nothing AndAlso
           loraBufferRadio.Checked Then
            Return False
        End If

        Return True

    End Function

    Private Function ShouldUseLoraBuffer() As Boolean

        If apiBufferRadio IsNot Nothing AndAlso
           apiBufferRadio.Checked Then
            Return False
        End If

        Return True

    End Function

    Private Sub ShowRecord(
        r As TelemetryRecord,
        Optional persistAndLog As Boolean = True)

        If persistAndLog AndAlso
           _ermisRecorder IsNot Nothing Then
            Try
                _ermisRecorder.AddRecord(r)

                If _ermisRecorder.RecordCount Mod 20 = 0 Then
                    _ermisRecorder.Save()
                End If

            Catch ex As Exception
                AppendConsole(
                    "ERMIS SAVE ERROR: " &
                    ex.Message)
            End Try
        End If

        UpdateDashboard(r)

        If Not persistAndLog Then
            Return
        End If

        Dim sb As New StringBuilder()

        sb.AppendLine()
        sb.AppendLine(New String("="c, 82))

        sb.AppendLine(
            "SEQ: " &
            r.Sequence.ToString() &
            " | FIFO: " &
            r.FifoCount.ToString() &
            "/" &
            r.FifoCapacity.ToString() &
            " | ACK: " &
            r.LastAck.ToString())

        sb.AppendLine(
            "STATUS: 0x" &
            r.DeviceStatus.ToString("X4") &
            " | FLAGS: " &
            r.ValidFlags.ToString())

        If (r.ValidFlags And ValidFlags.Sen66) = ValidFlags.Sen66 Then

            sb.AppendLine(
                "SEN66 PM1=" &
                r.SenPm1.ToString("F1") &
                " PM2.5=" &
                r.SenPm25.ToString("F1") &
                " PM4=" &
                r.SenPm4.ToString("F1") &
                " PM10=" &
                r.SenPm10.ToString("F1"))

            sb.AppendLine(
                "      Temp=" &
                r.SenTemperature.ToString("F2") &
                " C RH=" &
                r.SenHumidity.ToString("F2") &
                "% VOC=" &
                r.SenVoc.ToString("F1") &
                " NOx=" &
                r.SenNox.ToString("F1") &
                " CO2=" &
                r.SenCo2.ToString())

        End If

        If (r.ValidFlags And ValidFlags.Bmp280) = ValidFlags.Bmp280 Then

            sb.AppendLine(
                "BMP280 Temp=" &
                r.BmpTemperature.ToString("F2") &
                " C Pressure=" &
                (r.BmpPressurePa / 100.0F).ToString("F2") &
                " hPa Altitude=" &
                r.BmpAltitude.ToString("F0") &
                " m")

        End If

        If (r.ValidFlags And ValidFlags.Sht21) = ValidFlags.Sht21 Then

            sb.AppendLine(
                "SHT21 Temp=" &
                r.ShtTemperature.ToString("F2") &
                " C RH=" &
                r.ShtHumidity.ToString("F2") &
                "%")

        End If

        If (r.ValidFlags And ValidFlags.Gps) = ValidFlags.Gps Then
            sb.AppendLine(
                "GPS Lat=" & r.GpsLatitude.ToString("F7") &
                " Lon=" & r.GpsLongitude.ToString("F7") &
                " Alt=" & r.GpsAltitudeM.ToString("F1") &
                " m Sat=" & r.GpsSatellites.ToString())
        End If

        AppendConsole(sb.ToString().TrimEnd())

    End Sub

    Private Sub UpdateDashboard(r As TelemetryRecord)

        SetAccelBadge(r)

        If telemetryTrend IsNot Nothing Then
            telemetryTrend.AddTelemetry(r)
        End If

        If motionTrend IsNot Nothing Then
            motionTrend.AddTelemetry(r)
        End If

        If audioTrend IsNot Nothing Then
            audioTrend.AddTelemetry(r)
        End If

        Dim hasSen As Boolean =
            (r.ValidFlags And ValidFlags.Sen66) = ValidFlags.Sen66

        Dim hasBmp As Boolean =
            (r.ValidFlags And ValidFlags.Bmp280) = ValidFlags.Bmp280

        Dim hasSht As Boolean =
            (r.ValidFlags And ValidFlags.Sht21) = ValidFlags.Sht21

        Dim hasGps As Boolean =
            (r.ValidFlags And ValidFlags.Gps) = ValidFlags.Gps

        SetLiveValue(
            "senTemp",
            If(hasSen, r.SenTemperature.ToString("F2") & " °C", "-- °C"))
        SetLiveValue(
            "bmpTemp",
            If(hasBmp, r.BmpTemperature.ToString("F2") & " °C", "-- °C"))
        SetLiveValue(
            "shtTemp",
            If(hasSht, r.ShtTemperature.ToString("F2") & " °C", "-- °C"))
        SetLiveValue(
            "humidity",
            If(
                hasSen,
                r.SenHumidity.ToString("F2") & " %RH",
                If(hasSht, r.ShtHumidity.ToString("F2") & " %RH", "-- %RH")))
        SetLiveValue(
            "pressure",
            If(hasBmp, (r.BmpPressurePa / 100.0F).ToString("F2") & " hPa", "-- hPa"))
        SetLiveValue(
            "altitude",
            If(hasBmp, r.BmpAltitude.ToString("F0") & " m", "-- m"))
        SetLiveValue(
            "co2",
            If(hasSen, r.SenCo2.ToString() & " ppm", "-- ppm"))
        SetLiveValue(
            "voc",
            If(hasSen, r.SenVoc.ToString("F1"), "--"))
        SetLiveValue(
            "pm",
            If(
                hasSen,
                r.SenPm1.ToString("F1") & " / " &
                r.SenPm25.ToString("F1") & " / " &
                r.SenPm10.ToString("F1"),
                "--"))
        SetLiveValue(
            "accel",
            If(
                r.HasAccel,
                r.AccelXG.ToString("F2") & " / " &
                r.AccelYG.ToString("F2") & " / " &
                r.AccelZG.ToString("F2") & " g",
                "--"))
        SetLiveValue(
            "audio",
            If(
                r.HasAcoustic,
                r.AcousticLevelDbfs.ToString("F1") & " dBFS",
                "-- dBFS"))
        SetLiveValue(
            "gps",
            If(
                hasGps,
                r.GpsLatitude.ToString("F5") & ", " &
                r.GpsLongitude.ToString("F5"),
                "NO FIX"))

        Temp1.Text = If(hasSen, r.SenTemperature.ToString("F2") & " °C", "-- °C")
        Temp2.Text = If(hasBmp, r.BmpTemperature.ToString("F2") & " °C", "-- °C")
        Temp3.Text = If(hasSht, r.ShtTemperature.ToString("F2") & " °C", "-- °C")

        Press1.Text = If(hasBmp, (r.BmpPressurePa / 100.0F).ToString("F2") & " hPa", "-- hPa")
        Press2.Text = If(hasBmp, r.BmpAltitude.ToString("F0") & " m", "-- m")
        Press3.Visible = False

        Pm1.Text = If(hasSen, r.SenPm1.ToString("F1") & " µg/m³", "-- µg/m³")
        Pm25.Text = If(hasSen, r.SenPm25.ToString("F1") & " µg/m³", "-- µg/m³")
        Pm5.Text = If(hasSen, r.SenPm4.ToString("F1") & " µg/m³", "-- µg/m³")
        Pm10.Text = If(hasSen, r.SenPm10.ToString("F1") & " µg/m³", "-- µg/m³")

        Label2.Text = If(hasSen, r.SenCo2.ToString() & " ppm", "-- ppm")
        VOC.Text = If(hasSen, r.SenVoc.ToString("F1"), "--")

        If hasSen Then
            RH.Text = r.SenHumidity.ToString("F2") & " %RH"
        ElseIf hasSht Then
            RH.Text = r.ShtHumidity.ToString("F2") & " %RH"
        Else
            RH.Text = "-- %RH"
        End If

        If hasGps Then
            X.Text = r.GpsLatitude.ToString("F7") & " °"
            Y.Text = r.GpsLongitude.ToString("F7") & " °"
            Z.Text = r.GpsAltitudeM.ToString("F1") & " m  ·  SAT " &
                     r.GpsSatellites.ToString()
            X.ForeColor = Color.FromArgb(0, 142, 90)
            Y.ForeColor = Color.FromArgb(0, 142, 90)
            Z.ForeColor = Color.FromArgb(0, 142, 90)
        Else
            X.Text = "NO FIX"
            Y.Text = "--"
            Z.Text = "--"
            X.ForeColor = Color.FromArgb(185, 62, 62)
            Y.ForeColor = Color.FromArgb(105, 119, 133)
            Z.ForeColor = Color.FromArgb(105, 119, 133)
        End If


        If _statusTool IsNot Nothing Then

            _statusTool.Sen66.State =
                If(hasSen, SensorState.Online, SensorState.Offline)

            _statusTool.Bmp280.State =
                If(hasBmp, SensorState.Online, SensorState.Offline)

            _statusTool.Sht21.State =
                If(hasSht, SensorState.Online, SensorState.Offline)

            If hasGps Then
                _statusTool.Gps.State = SensorState.Online
                _statusTool.Gps.Description =
                    "FIX · SAT " & r.GpsSatellites.ToString()

                _statusTool.Esp32P4.State = SensorState.Online
                _statusTool.Esp32P4.Description =
                    "GPS telemetry received"
            Else
                _statusTool.Gps.State = SensorState.Warning
                _statusTool.Gps.Description =
                    "Waiting for valid fix"

                _statusTool.Esp32P4.State = SensorState.Warning
                _statusTool.Esp32P4.Description =
                    "No GPS telemetry"
            End If

        End If

    End Sub

    Private Sub RefreshPorts()

        Dim ports As String() =
            SerialPort.GetPortNames().
            OrderBy(
                Function(p) p,
                StringComparer.OrdinalIgnoreCase).
            ToArray()

        comList.Items.Clear()
        comList.Items.AddRange(ports)

        If ports.Length > 0 Then
            comList.SelectedIndex = 0
        End If

        AppendConsole(
            If(
                ports.Length = 0,
                "Δεν βρέθηκαν COM.",
                "Βρέθηκαν: " &
                String.Join(", ", ports)))

    End Sub

    Private Async Function DisconnectAsync() As Task

        Dim source As CancellationTokenSource = _cancel
        Dim runningTask As Task = _pollTask

        _cancel = Nothing
        _pollTask = Nothing

        If source IsNot Nothing Then
            source.Cancel()
        End If

        If runningTask IsNot Nothing Then

            Try
                Await runningTask
            Catch
            End Try

        End If

        If source IsNot Nothing Then
            source.Dispose()
        End If

        _spectrogramRequested = False
        _lastSpectrumFrame = 0UI

        If _modbus IsNot Nothing Then
            _modbus.Dispose()
        End If

        _modbus = Nothing
        _missionControl = Nothing

        spectrumStatusLabel.Text =
            "SPECTRUM STOPPED"

        SetConnected(False)
        AppendConsole("Αποσυνδέθηκε.")

    End Function

    Private Async Sub ErmisMonitorForm_FormClosing(
        sender As Object,
        e As FormClosingEventArgs) Handles MyBase.FormClosing

        Await StopOnlineTelemetryFeedAsync()

        ' First closing pass: stop communication asynchronously,
        ' then call Close() again.
        If Not _closingAfterDisconnect AndAlso
           _modbus IsNot Nothing Then

            e.Cancel = True

            Await DisconnectAsync()

            _closingAfterDisconnect = True

            Close()

            Return

        End If


        ' Final save of the ERMIS flight file.
        If _ermisRecorder IsNot Nothing Then

            Try

                _ermisRecorder.Save()
                _ermisRecorder.Dispose()

            Catch ex As Exception

                AppendConsole(
                    "ERMIS FINAL SAVE ERROR: " &
                    ex.Message)

            Finally

                _ermisRecorder = Nothing

            End Try

        End If

    End Sub


    Private Sub SetConnected(value As Boolean)

        connectButton.Text =
            If(value, "Αποσύνδεση", "Σύνδεση")

        comList.Enabled = Not value
        refreshButton.Enabled = Not value
        baudBox.Enabled = Not value
        slaveBox.Enabled = Not value

        If value Then
            SetLoraBadge("LORA ONLINE", True)
            statusDot.BackColor = Color.FromArgb(219, 160, 0)
            statusLabel.Text = "CONNECTING"
            ApplyStatusLabelStyle(False)
            connectButton.BackColor = Color.FromArgb(204, 67, 67)
            UpdateLinkMetrics(
                "CONNECTING",
                Nothing,
                Nothing,
                Nothing,
                Nothing,
                Nothing)
        Else
            SetLoraBadge("LORA OFFLINE", False)
            statusLabel.Text = "OFFLINE"
            statusDot.BackColor = Color.FromArgb(145, 155, 165)
            ApplyStatusLabelStyle(False)
            connectButton.BackColor = Color.FromArgb(0, 122, 204)
            linkQualityBar.Value = 0
            linkQualityLabel.Text = "0%"
            linkQualityLabel.ForeColor = Color.FromArgb(69, 82, 95)
            UpdateLinkMetrics(
                "OFFLINE",
                Nothing,
                Nothing,
                Nothing,
                Nothing,
                Nothing)
        End If

        If audioPublicButton IsNot Nothing Then
            audioPublicButton.Enabled = True
        End If

        If audioPrivateButton IsNot Nothing Then
            audioPrivateButton.Enabled = True
        End If


        If _statusTool IsNot Nothing Then
            If value Then
                _statusTool.LoraLink.State = SensorState.Warning
                _statusTool.LoraLink.Description =
                    "Waiting for first response"
            Else
                _statusTool.LoraLink.State = SensorState.Offline
                _statusTool.LoraLink.Description =
                    "No ground station link"
            End If
        End If

    End Sub

    Private Sub UpdateLinkMetrics(
        stateText As String,
        fifoText As String,
        ackSequence As UInteger?,
        telemetryRttMs As Integer?,
        liveCounter As UShort?,
        liveRttMs As Integer?)

        If InvokeRequired Then

            BeginInvoke(
                Sub()
                    UpdateLinkMetrics(
                        stateText,
                        fifoText,
                        ackSequence,
                        telemetryRttMs,
                        liveCounter,
                        liveRttMs)
                End Sub)

            Return

        End If

        If Not String.IsNullOrWhiteSpace(stateText) Then
            linkStateValue.Text = stateText
        End If

        If fifoText IsNot Nothing Then
            fifoValue.Text = fifoText
            UpdateBufferProgress(fifoText)
        ElseIf stateText = "OFFLINE" OrElse
               stateText = "CONNECTING" Then
            fifoValue.Text = "--"
            UpdateBufferProgress(Nothing)
        End If

        If ackSequence.HasValue Then
            ackValue.Text = ackSequence.Value.ToString()
        ElseIf stateText = "OFFLINE" OrElse
               stateText = "CONNECTING" Then
            ackValue.Text = "--"
        End If

        If telemetryRttMs.HasValue Then
            telemetryRttValue.Text =
                telemetryRttMs.Value.ToString() &
                " ms"
        ElseIf stateText = "OFFLINE" OrElse
               stateText = "CONNECTING" Then
            telemetryRttValue.Text = "-- ms"
        End If

        If liveCounter.HasValue Then
            liveCounterValue.Text =
                liveCounter.Value.ToString()
        ElseIf stateText = "OFFLINE" OrElse
               stateText = "CONNECTING" Then
            liveCounterValue.Text = "--"
        End If

        If liveRttMs.HasValue Then
            liveRttValue.Text =
                liveRttMs.Value.ToString() &
                " ms"
        ElseIf stateText = "OFFLINE" OrElse
               stateText = "CONNECTING" Then
            liveRttValue.Text = "-- ms"
        End If

    End Sub

    Private Sub UpdateGovernorAfterSuccess(
        remoteFifo As Integer,
        requestedRecords As Integer,
        telemetryRttMs As Integer)

        If remoteFifo < CInt(CatchUpFifoThreshold) Then
            _catchUpBatchLimit = 1
            _stableCatchUpCycles = 0
            _previousRemoteFifo = remoteFifo
            Return
        End If

        Dim fifoDelta As Integer = 0

        If _previousRemoteFifo >= 0 Then
            fifoDelta = remoteFifo - _previousRemoteFifo
        End If

        _previousRemoteFifo = remoteFifo

        If fifoDelta > 2 Then
            RegisterGovernorFailure(
                "fifo rising")
            Return
        End If

        If fifoDelta <= 0 AndAlso
           telemetryRttMs <= 450 AndAlso
           requestedRecords >= _catchUpBatchLimit Then

            _stableCatchUpCycles += 1

        Else

            _stableCatchUpCycles =
                Math.Max(
                    0,
                    _stableCatchUpCycles - 1)

        End If

        If _stableCatchUpCycles <
           GovernorStableCyclesToIncrease Then
            Return
        End If

        Dim oldLimit As Integer =
            _catchUpBatchLimit

        If _catchUpBatchLimit < 3 Then
            _catchUpBatchLimit = 3
        ElseIf _catchUpBatchLimit < 5 Then
            _catchUpBatchLimit = 5
        ElseIf _catchUpBatchLimit < 7 Then
            _catchUpBatchLimit = 7
        ElseIf _catchUpBatchLimit < CatchUpBatchSize Then
            _catchUpBatchLimit = CatchUpBatchSize
        End If

        _stableCatchUpCycles = 0

        If _catchUpBatchLimit <> oldLimit Then
            AppendConsole(
                "GOVERNOR: catch-up batch " &
                oldLimit.ToString() &
                " -> " &
                _catchUpBatchLimit.ToString())
        End If

    End Sub

    Private Sub RegisterGovernorFailure(reason As String)

        Dim oldLimit As Integer =
            _catchUpBatchLimit

        If _catchUpBatchLimit > 7 Then
            _catchUpBatchLimit = 5
        ElseIf _catchUpBatchLimit > 5 Then
            _catchUpBatchLimit = 3
        ElseIf _catchUpBatchLimit > 3 Then
            _catchUpBatchLimit = 3
        Else
            _catchUpBatchLimit = 1
        End If

        _stableCatchUpCycles = 0

        If oldLimit <> _catchUpBatchLimit Then
            AppendConsole(
                "GOVERNOR: protect " &
                oldLimit.ToString() &
                " -> " &
                _catchUpBatchLimit.ToString() &
                " (" &
                reason &
                ")")
        End If

    End Sub

    Private Sub UpdateLinkQuality(
        active As RobustModbusRtuMaster)

        If InvokeRequired Then

            BeginInvoke(
                Sub()
                    UpdateLinkQuality(active)
                End Sub)

            Return

        End If

        Dim quality As Integer = 0
        Dim lastResponseUtc As DateTime = DateTime.MinValue

        If active IsNot Nothing Then
            quality = Math.Max(
                0,
                Math.Min(
                    100,
                    active.LinkQualityPercent))

            lastResponseUtc =
                active.LastSuccessfulResponseUtc
        End If

        linkQualityBar.Value = quality
        linkQualityLabel.Text = quality.ToString() & "%"

        If quality >= 70 Then
            statusDot.BackColor = Color.FromArgb(0, 176, 117)
            ApplyStatusLabelStyle(True)
            linkQualityLabel.ForeColor = Color.FromArgb(0, 122, 81)
        ElseIf quality > 0 Then
            statusDot.BackColor = Color.FromArgb(219, 160, 0)
            ApplyStatusLabelStyle(False)
            linkQualityLabel.ForeColor = Color.FromArgb(137, 93, 0)
        Else
            statusDot.BackColor = Color.FromArgb(185, 62, 62)
            ApplyStatusLabelStyle(False)
            linkQualityLabel.ForeColor = Color.FromArgb(145, 45, 45)
        End If

        If _statusTool IsNot Nothing Then
            If quality >= 70 Then
                _statusTool.LoraLink.State = SensorState.Online
            ElseIf quality > 0 Then
                _statusTool.LoraLink.State = SensorState.Warning
            Else
                _statusTool.LoraLink.State = SensorState.Offline
            End If

            If lastResponseUtc = DateTime.MinValue Then
                _statusTool.LoraLink.Description =
                    "No confirmed response"
            Else
                _statusTool.LoraLink.Description =
                    "Signal " &
                    quality.ToString() &
                    "% | Last " &
                    lastResponseUtc.ToLocalTime().ToString("HH:mm:ss")
            End If
        End If

    End Sub

    Private Sub AppendConsole(message As String)

        If InvokeRequired Then

            BeginInvoke(
                Sub()
                    AppendConsole(message)
                End Sub)

            Return

        End If

        If outputConsole.TextLength >
           MaxConsoleCharacters Then

            outputConsole.Select(
                0,
                MaxConsoleCharacters \ 2)

            outputConsole.SelectedText =
                String.Empty

        End If

        outputConsole.AppendText(
            "[" &
            DateTime.Now.ToString("HH:mm:ss.fff") &
            "] " &
            message &
            Environment.NewLine)

        outputConsole.SelectionStart =
            outputConsole.TextLength

        outputConsole.ScrollToCaret()

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles TempName.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles PressName.Click

    End Sub

    Private Sub Label2_Click_1(sender As Object, e As EventArgs) Handles PartName.Click

    End Sub

    Private Sub Label2_Click_2(sender As Object, e As EventArgs) Handles Pm1.Click

    End Sub

    Private Sub Label2_Click_3(sender As Object, e As EventArgs) Handles CO2Name.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles VOCName.Click

    End Sub

    Private Sub Label3_Click_1(sender As Object, e As EventArgs) Handles XName.Click

    End Sub

    Private Sub Label3_Click_2(sender As Object, e As EventArgs) Handles YName.Click

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub _statusTool_Load(sender As Object, e As EventArgs) Handles _statusTool.Load

    End Sub

    Private Async Sub startMeasurementButton_Click(
        sender As Object,
        e As EventArgs) Handles startMeasurementButton.Click

        Await SendMissionCommandAsync(
            MissionCommand.StartMeasurement)

    End Sub


    Private Async Sub stopMeasurementButton_Click(
        sender As Object,
        e As EventArgs) Handles stopMeasurementButton.Click

        Await SendMissionCommandAsync(
            MissionCommand.StopMeasurement)

    End Sub


    Private Async Sub singleMeasurementButton_Click(
        sender As Object,
        e As EventArgs) Handles singleMeasurementButton.Click

        Await SendMissionCommandAsync(
            MissionCommand.SingleMeasurement)

    End Sub


    Private Async Sub clearBufferButton_Click(
        sender As Object,
        e As EventArgs) Handles clearBufferButton.Click

        Await SendMissionCommandAsync(
            MissionCommand.ClearBuffer)

    End Sub


    Private Async Sub startSpectrumButton_Click(
        sender As Object,
        e As EventArgs) Handles startSpectrumButton.Click

        Dim sent As Boolean =
            Await SendMissionCommandAsync(
                MissionCommand.StartSpectrogram)

        If sent Then

            _spectrogramRequested = True
            _lastSpectrumFrame = 0UI
            _spectrumRxCounter = 0UI
            _lastSpectrumReadTime = DateTime.MinValue

            spectrumStatusLabel.Text =
                "WAITING FOR SPECTRUM..."

            AppendConsole(
                "SPECTROGRAM: polling enabled.")

        End If

    End Sub


    Private Async Sub stopSpectrumButton_Click(
        sender As Object,
        e As EventArgs) Handles stopSpectrumButton.Click

        ' Stop local reads first. The STOP command itself is still
        ' serialized by RobustModbusRtuMaster.SyncLock.
        _spectrogramRequested = False

        Dim sent As Boolean =
            Await SendMissionCommandAsync(
                MissionCommand.StopSpectrogram)

        spectrumStatusLabel.Text =
            "SPECTRUM STOPPED"

        If sent Then

            AppendConsole(
                "SPECTROGRAM: stopped.")

        End If

    End Sub


    Private Async Sub clearSpectrumButton_Click(
        sender As Object,
        e As EventArgs) Handles clearSpectrumButton.Click

        Await SendMissionCommandAsync(
            MissionCommand.ClearSpectrogram)

        liveSpectrogram.ClearSpectrogram()

        _lastSpectrumFrame = 0UI
        _spectrumRxCounter = 0UI

        spectrumStatusLabel.Text =
            If(
                _spectrogramRequested,
                "WAITING FOR SPECTRUM...",
                "SPECTRUM STOPPED")

    End Sub


    Private Async Sub resetAcquisitionButton_Click(
        sender As Object,
        e As EventArgs) Handles resetAcquisitionButton.Click

        _spectrogramRequested = False

        Await SendMissionCommandAsync(
            MissionCommand.ResetAcquisition)

        liveSpectrogram.ClearSpectrogram()

        _lastSpectrumFrame = 0UI
        _spectrumRxCounter = 0UI

        spectrumStatusLabel.Text =
            "SPECTRUM STOPPED"

    End Sub

    Private Async Sub AudioPublicButton_Click(
        sender As Object,
        e As EventArgs) Handles audioPublicButton.Click

        Dim sent As Boolean =
            Await SendMissionCommandAsync(
                MissionCommand.StartAudioLiveStreaming)

        If sent Then
            SetAudioBadge(True)
        End If

    End Sub

    Private Async Sub AudioPrivateButton_Click(
        sender As Object,
        e As EventArgs) Handles audioPrivateButton.Click

        Dim sent As Boolean =
            Await SendMissionCommandAsync(
                MissionCommand.StopAudioLiveStreaming)

        If sent Then
            SetAudioBadge(False)
        End If

    End Sub


    Private Async Function SendMissionCommandAsync(
        command As MissionCommand) As Task(Of Boolean)

        Dim mqttSent As Boolean =
            Await PublishMissionCommandMqttAsync(command)

        If mqttSent Then
            Return True
        End If

        If _missionControl Is Nothing Then

            AppendConsole(
                "MISSION: MQTT failed and no LoRa SCADA connection.")

            Return False

        End If


        Try

            Dim commandId As UShort =
                Await Task.Run(
                    Function() As UShort

                        Return _missionControl.SendCommand(
                            command)

                    End Function)


            AppendConsole(
                "MISSION COMMAND: " &
                command.ToString() &
                " | ID " &
                commandId.ToString())


            Return True


        Catch ex As Exception

            AppendConsole(
                "MISSION COMMAND ERROR: " &
                ex.Message)


            Return False

        End Try

    End Function

    Private Async Function PublishMissionCommandMqttAsync(
        command As MissionCommand
    ) As Task(Of Boolean)

        Try
            _mqttCommandId =
                CUShort((_mqttCommandId + 1US) And &HFFFFUS)

            If _mqttCommandId = 0US Then
                _mqttCommandId = 1US
            End If

            Dim payload As String =
                "{" &
                """schema"":""ermis.command.v1""," &
                """source"":""scada""," &
                """command"":" & CUShort(command).ToString() & "," &
                """command_name"":""" & command.ToString() & """," &
                """command_id"":" & _mqttCommandId.ToString() & "," &
                """argument1"":0," &
                """argument2"":0," &
                """timestamp_utc"":""" &
                DateTime.UtcNow.ToString("O") &
                """}"

            Dim factory As New MqttFactory()
            Using client As IMqttClient = factory.CreateMqttClient()
                Dim options =
                    New MqttClientOptionsBuilder().
                    WithTcpServer(
                        MqttCommandHost,
                        MqttCommandPort).
                    WithCredentials(
                        MqttCommandUser,
                        MqttCommandPassword).
                    Build()

                Await client.ConnectAsync(
                    options,
                    CancellationToken.None)

                Dim message =
                    New MqttApplicationMessageBuilder().
                    WithTopic(MqttCommandTopic).
                    WithPayload(payload).
                    WithQualityOfServiceLevel(
                        MqttQualityOfServiceLevel.AtLeastOnce).
                    Build()

                Await client.PublishAsync(
                    message,
                    CancellationToken.None)

                Await client.DisconnectAsync()
            End Using

            AppendConsole(
                "MQTT COMMAND: " &
                command.ToString() &
                " | ID " &
                _mqttCommandId.ToString())

            Return True

        Catch ex As Exception

            AppendConsole(
                "MQTT COMMAND ERROR: " &
                ex.Message)

            Return False

        End Try

    End Function

    Private Sub dashboardPanel_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub mainLayout_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Press2_Click(sender As Object, e As EventArgs) Handles Press2.Click

    End Sub
End Class


