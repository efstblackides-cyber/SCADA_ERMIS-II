Imports System.Drawing
Imports System.Windows.Forms
Imports ErmisSensorStatusTool

Partial Public Class ErmisMonitorForm

    Private components As System.ComponentModel.IContainer

    Friend WithEvents mainLayout As TableLayoutPanel

    Friend WithEvents topArea As Panel
    Friend WithEvents headerPanel As Panel
    Friend WithEvents titleLabel As Label
    Friend WithEvents subtitleLabel As Label

    Friend WithEvents connectionPanel As Panel
    Friend WithEvents comList As ListBox
    Friend WithEvents refreshButton As Button
    Friend WithEvents connectButton As Button
    Friend WithEvents clearButton As Button
    Friend WithEvents baudBox As NumericUpDown
    Friend WithEvents slaveBox As NumericUpDown
    Friend WithEvents autoAckBox As CheckBox
    Friend WithEvents statusLabel As Label
    Friend WithEvents statusDot As Label
    Friend WithEvents linkQualityCaption As Label
    Friend WithEvents linkQualityBar As ProgressBar
    Friend WithEvents linkQualityLabel As Label
    Friend WithEvents linkStateCaption As Label
    Friend WithEvents linkStateValue As Label
    Friend WithEvents fifoCaption As Label
    Friend WithEvents fifoValue As Label
    Friend WithEvents ackCaption As Label
    Friend WithEvents ackValue As Label
    Friend WithEvents telemetryRttCaption As Label
    Friend WithEvents telemetryRttValue As Label
    Friend WithEvents liveCounterCaption As Label
    Friend WithEvents liveCounterValue As Label
    Friend WithEvents liveRttCaption As Label
    Friend WithEvents liveRttValue As Label
    Friend WithEvents portLabel As Label
    Friend WithEvents baudLabel As Label
    Friend WithEvents slaveLabel As Label

    Friend WithEvents contentLayout As TableLayoutPanel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rightLayout As TableLayoutPanel
    Friend WithEvents rightStatusTabs As TabControl
    Friend WithEvents gpsTab As TabPage
    Friend WithEvents statusTab As TabPage
    Friend WithEvents bufferTab As TabPage
    Friend WithEvents GPSBox As GroupBox
    Friend WithEvents statusGroup As GroupBox
    Friend WithEvents _statusTool As SensorStatusPanel

    Friend WithEvents TempName As Label
    Friend WithEvents Temp3 As Label
    Friend WithEvents Temp2 As Label
    Friend WithEvents Temp1 As Label
    Friend WithEvents PressName As Label
    Friend WithEvents PartName As Label
    Friend WithEvents Press3 As Label
    Friend WithEvents Press2 As Label
    Friend WithEvents Press1 As Label
    Friend WithEvents Pm1 As Label
    Friend WithEvents Pm25 As Label
    Friend WithEvents CO2Name As Label
    Friend WithEvents Pm10 As Label
    Friend WithEvents Pm5 As Label
    Friend WithEvents VOCName As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents RH As Label
    Friend WithEvents RHName As Label
    Friend WithEvents VOC As Label
    Friend WithEvents Label1 As Label

    Friend WithEvents XName As Label
    Friend WithEvents YName As Label
    Friend WithEvents Y As Label
    Friend WithEvents X As Label
    Friend WithEvents ZName As Label
    Friend WithEvents Z As Label

    Friend WithEvents tempHeader1 As Label
    Friend WithEvents tempHeader2 As Label
    Friend WithEvents tempHeader3 As Label
    Friend WithEvents pmHeader1 As Label
    Friend WithEvents pmHeader25 As Label
    Friend WithEvents pmHeader4 As Label
    Friend WithEvents pmHeader10 As Label
    Friend WithEvents pressureUnit As Label
    Friend WithEvents altitudeUnit As Label

    Friend WithEvents consolePanel As Panel
    Friend WithEvents consoleTitle As Label
    Friend WithEvents outputConsole As RichTextBox

    Friend WithEvents dashboardPanel As Panel

    Friend WithEvents missionGroup As GroupBox
    Friend WithEvents observationLayout As TableLayoutPanel
    Friend WithEvents centerLayout As TableLayoutPanel
    Friend WithEvents spectrumGroup As GroupBox
    Friend WithEvents startMeasurementButton As Button
    Friend WithEvents stopMeasurementButton As Button
    Friend WithEvents singleMeasurementButton As Button
    Friend WithEvents clearBufferButton As Button
    Friend WithEvents startSpectrumButton As Button
    Friend WithEvents stopSpectrumButton As Button
    Friend WithEvents clearSpectrumButton As Button
    Friend WithEvents resetAcquisitionButton As Button
    Friend WithEvents liveSpectrogram As LiveSpectrogramControl
    Friend WithEvents spectrumStatusLabel As Label
    Friend WithEvents loraModeLabel As Label
    Friend WithEvents mqttModeLabel As Label
    Friend WithEvents accelStatusLabel As Label
    Friend WithEvents audioModeLabel As Label
    Friend WithEvents audioPublicButton As Button
    Friend WithEvents audioPrivateButton As Button
    Friend WithEvents liveCardsPanel As TableLayoutPanel
    Friend WithEvents senTempValue As Label
    Friend WithEvents bmpTempValue As Label
    Friend WithEvents shtTempValue As Label
    Friend WithEvents humidityValue As Label
    Friend WithEvents pressureValue As Label
    Friend WithEvents altitudeValue As Label
    Friend WithEvents co2Value As Label
    Friend WithEvents vocValue As Label
    Friend WithEvents pmValue As Label
    Friend WithEvents accelValue As Label
    Friend WithEvents audioValue As Label
    Friend WithEvents gpsValue As Label
    Friend WithEvents telemetryTrend As TelemetryTrendControl
    Friend WithEvents graphsLayout As TableLayoutPanel
    Friend WithEvents motionTrend As TelemetryTrendControl
    Friend WithEvents audioTrend As TelemetryTrendControl
    Friend WithEvents trendGroup As GroupBox
    Friend WithEvents bufferGroup As GroupBox
    Friend WithEvents bufferSourceLabel As Label
    Friend WithEvents bufferLoraLabel As Label
    Friend WithEvents bufferMqttLabel As Label
    Friend WithEvents bufferRecordLabel As Label
    Friend WithEvents bufferProgress As ProgressBar
    Friend WithEvents bottomTabs As TabControl
    Friend WithEvents logTab As TabPage
    Friend WithEvents settingsTab As TabPage
    Friend WithEvents commandsTab As TabPage
    Friend WithEvents hybridBufferRadio As RadioButton
    Friend WithEvents loraBufferRadio As RadioButton
    Friend WithEvents apiBufferRadio As RadioButton
    Friend WithEvents commandHintLabel As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        mainLayout = New TableLayoutPanel()
        topArea = New Panel()
        connectionPanel = New Panel()
        portLabel = New Label()
        comList = New ListBox()
        refreshButton = New Button()
        connectButton = New Button()
        baudLabel = New Label()
        baudBox = New NumericUpDown()
        slaveLabel = New Label()
        slaveBox = New NumericUpDown()
        autoAckBox = New CheckBox()
        clearButton = New Button()
        statusDot = New Label()
        statusLabel = New Label()
        linkQualityCaption = New Label()
        linkQualityBar = New ProgressBar()
        linkQualityLabel = New Label()
        linkStateCaption = New Label()
        linkStateValue = New Label()
        fifoCaption = New Label()
        fifoValue = New Label()
        ackCaption = New Label()
        ackValue = New Label()
        telemetryRttCaption = New Label()
        telemetryRttValue = New Label()
        liveCounterCaption = New Label()
        liveCounterValue = New Label()
        liveRttCaption = New Label()
        liveRttValue = New Label()
        headerPanel = New Panel()
        titleLabel = New Label()
        subtitleLabel = New Label()
        missionGroup = New GroupBox()
        startMeasurementButton = New Button()
        stopMeasurementButton = New Button()
        singleMeasurementButton = New Button()
        clearBufferButton = New Button()
        startSpectrumButton = New Button()
        stopSpectrumButton = New Button()
        clearSpectrumButton = New Button()
        resetAcquisitionButton = New Button()
        spectrumStatusLabel = New Label()
        liveSpectrogram = New LiveSpectrogramControl()
        dashboardPanel = New Panel()
        contentLayout = New TableLayoutPanel()
        trendGroup = New GroupBox()
        graphsLayout = New TableLayoutPanel()
        telemetryTrend = New TelemetryTrendControl()
        motionTrend = New TelemetryTrendControl()
        audioTrend = New TelemetryTrendControl()
        GroupBox1 = New GroupBox()
        TempName = New Label()
        tempHeader1 = New Label()
        tempHeader2 = New Label()
        tempHeader3 = New Label()
        Temp1 = New Label()
        Temp2 = New Label()
        Temp3 = New Label()
        PressName = New Label()
        pressureUnit = New Label()
        altitudeUnit = New Label()
        Press1 = New Label()
        Press2 = New Label()
        PartName = New Label()
        pmHeader1 = New Label()
        pmHeader25 = New Label()
        pmHeader4 = New Label()
        pmHeader10 = New Label()
        Pm1 = New Label()
        Pm25 = New Label()
        Pm5 = New Label()
        Pm10 = New Label()
        CO2Name = New Label()
        VOCName = New Label()
        RHName = New Label()
        Label2 = New Label()
        VOC = New Label()
        RH = New Label()
        rightLayout = New TableLayoutPanel()
        rightStatusTabs = New TabControl()
        gpsTab = New TabPage()
        GPSBox = New GroupBox()
        XName = New Label()
        X = New Label()
        YName = New Label()
        Y = New Label()
        ZName = New Label()
        Z = New Label()
        statusTab = New TabPage()
        statusGroup = New GroupBox()
        _statusTool = New SensorStatusPanel()
        bufferTab = New TabPage()
        bufferGroup = New GroupBox()
        bufferSourceLabel = New Label()
        bufferLoraLabel = New Label()
        bufferMqttLabel = New Label()
        bufferRecordLabel = New Label()
        bufferProgress = New ProgressBar()
        consolePanel = New Panel()
        bottomTabs = New TabControl()
        logTab = New TabPage()
        outputConsole = New RichTextBox()
        settingsTab = New TabPage()
        hybridBufferRadio = New RadioButton()
        loraBufferRadio = New RadioButton()
        apiBufferRadio = New RadioButton()
        commandsTab = New TabPage()
        commandHintLabel = New Label()
        consoleTitle = New Label()
        observationLayout = New TableLayoutPanel()
        centerLayout = New TableLayoutPanel()
        spectrumGroup = New GroupBox()
        loraModeLabel = New Label()
        mqttModeLabel = New Label()
        accelStatusLabel = New Label()
        audioModeLabel = New Label()
        audioPublicButton = New Button()
        audioPrivateButton = New Button()
        liveCardsPanel = New TableLayoutPanel()
        senTempValue = New Label()
        bmpTempValue = New Label()
        shtTempValue = New Label()
        humidityValue = New Label()
        pressureValue = New Label()
        altitudeValue = New Label()
        co2Value = New Label()
        vocValue = New Label()
        pmValue = New Label()
        accelValue = New Label()
        audioValue = New Label()
        gpsValue = New Label()
        Press3 = New Label()
        Label1 = New Label()
        mainLayout.SuspendLayout()
        topArea.SuspendLayout()
        connectionPanel.SuspendLayout()
        CType(baudBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(slaveBox, System.ComponentModel.ISupportInitialize).BeginInit()
        headerPanel.SuspendLayout()
        missionGroup.SuspendLayout()
        dashboardPanel.SuspendLayout()
        contentLayout.SuspendLayout()
        trendGroup.SuspendLayout()
        graphsLayout.SuspendLayout()
        GroupBox1.SuspendLayout()
        rightLayout.SuspendLayout()
        rightStatusTabs.SuspendLayout()
        gpsTab.SuspendLayout()
        GPSBox.SuspendLayout()
        statusTab.SuspendLayout()
        statusGroup.SuspendLayout()
        bufferTab.SuspendLayout()
        bufferGroup.SuspendLayout()
        consolePanel.SuspendLayout()
        bottomTabs.SuspendLayout()
        logTab.SuspendLayout()
        settingsTab.SuspendLayout()
        commandsTab.SuspendLayout()
        SuspendLayout()
        ' 
        ' mainLayout
        ' 
        mainLayout.BackColor = Color.FromArgb(CByte(242), CByte(245), CByte(249))
        mainLayout.ColumnCount = 1
        mainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        mainLayout.Controls.Add(topArea, 0, 0)
        mainLayout.Controls.Add(missionGroup, 0, 1)
        mainLayout.Controls.Add(dashboardPanel, 0, 2)
        mainLayout.Controls.Add(consolePanel, 0, 3)
        mainLayout.Dock = DockStyle.Fill
        mainLayout.Location = New Point(0, 0)
        mainLayout.Margin = New Padding(0)
        mainLayout.Name = "mainLayout"
        mainLayout.RowCount = 4
        mainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 205F))
        mainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 230F))
        mainLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        mainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 120F))
        mainLayout.Size = New Size(1721, 900)
        mainLayout.TabIndex = 0
        ' 
        ' topArea
        ' 
        topArea.BackColor = Color.FromArgb(CByte(242), CByte(245), CByte(249))
        topArea.Controls.Add(connectionPanel)
        topArea.Controls.Add(headerPanel)
        topArea.Dock = DockStyle.Fill
        topArea.Location = New Point(3, 3)
        topArea.Name = "topArea"
        topArea.Padding = New Padding(14, 12, 14, 8)
        topArea.Size = New Size(1715, 199)
        topArea.TabIndex = 0
        ' 
        ' connectionPanel
        ' 
        connectionPanel.BackColor = Color.White
        connectionPanel.Controls.Add(portLabel)
        connectionPanel.Controls.Add(comList)
        connectionPanel.Controls.Add(refreshButton)
        connectionPanel.Controls.Add(connectButton)
        connectionPanel.Controls.Add(baudLabel)
        connectionPanel.Controls.Add(baudBox)
        connectionPanel.Controls.Add(slaveLabel)
        connectionPanel.Controls.Add(slaveBox)
        connectionPanel.Controls.Add(autoAckBox)
        connectionPanel.Controls.Add(clearButton)
        connectionPanel.Controls.Add(statusDot)
        connectionPanel.Controls.Add(statusLabel)
        connectionPanel.Controls.Add(linkQualityCaption)
        connectionPanel.Controls.Add(linkQualityBar)
        connectionPanel.Controls.Add(linkQualityLabel)
        connectionPanel.Controls.Add(linkStateCaption)
        connectionPanel.Controls.Add(linkStateValue)
        connectionPanel.Controls.Add(fifoCaption)
        connectionPanel.Controls.Add(fifoValue)
        connectionPanel.Controls.Add(ackCaption)
        connectionPanel.Controls.Add(ackValue)
        connectionPanel.Controls.Add(telemetryRttCaption)
        connectionPanel.Controls.Add(telemetryRttValue)
        connectionPanel.Controls.Add(liveCounterCaption)
        connectionPanel.Controls.Add(liveCounterValue)
        connectionPanel.Controls.Add(liveRttCaption)
        connectionPanel.Controls.Add(liveRttValue)
        connectionPanel.Dock = DockStyle.Fill
        connectionPanel.Location = New Point(14, 80)
        connectionPanel.Name = "connectionPanel"
        connectionPanel.Size = New Size(1687, 111)
        connectionPanel.TabIndex = 0
        ' 
        ' portLabel
        ' 
        portLabel.AutoSize = True
        portLabel.Font = New Font("Segoe UI Semibold", 8.5F)
        portLabel.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        portLabel.Location = New Point(18, 8)
        portLabel.Name = "portLabel"
        portLabel.Size = New Size(84, 20)
        portLabel.TabIndex = 0
        portLabel.Text = "COM PORT"
        ' 
        ' comList
        ' 
        comList.BorderStyle = BorderStyle.FixedSingle
        comList.Font = New Font("Segoe UI", 9.5F)
        comList.Location = New Point(18, 30)
        comList.Name = "comList"
        comList.Size = New Size(142, 44)
        comList.TabIndex = 1
        ' 
        ' refreshButton
        ' 
        refreshButton.BackColor = Color.White
        refreshButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(210), CByte(218), CByte(226))
        refreshButton.FlatStyle = FlatStyle.Flat
        refreshButton.Font = New Font("Segoe UI Semibold", 9F)
        refreshButton.ForeColor = Color.FromArgb(CByte(45), CByte(60), CByte(75))
        refreshButton.Location = New Point(18, 79)
        refreshButton.Name = "refreshButton"
        refreshButton.Size = New Size(142, 37)
        refreshButton.TabIndex = 2
        refreshButton.Text = "Refresh"
        refreshButton.UseVisualStyleBackColor = False
        ' 
        ' connectButton
        ' 
        connectButton.BackColor = Color.FromArgb(CByte(0), CByte(122), CByte(204))
        connectButton.FlatAppearance.BorderSize = 0
        connectButton.FlatStyle = FlatStyle.Flat
        connectButton.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        connectButton.ForeColor = Color.White
        connectButton.Location = New Point(166, 79)
        connectButton.Name = "connectButton"
        connectButton.Size = New Size(96, 34)
        connectButton.TabIndex = 3
        connectButton.Text = "Connect"
        connectButton.UseVisualStyleBackColor = False
        ' 
        ' baudLabel
        ' 
        baudLabel.AutoSize = True
        baudLabel.Font = New Font("Segoe UI Semibold", 8.5F)
        baudLabel.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        baudLabel.Location = New Point(166, 23)
        baudLabel.Name = "baudLabel"
        baudLabel.Size = New Size(88, 20)
        baudLabel.TabIndex = 4
        baudLabel.Text = "BAUD RATE"
        ' 
        ' baudBox
        ' 
        baudBox.BorderStyle = BorderStyle.FixedSingle
        baudBox.Increment = New Decimal(New Integer() {9600, 0, 0, 0})
        baudBox.Location = New Point(166, 46)
        baudBox.Maximum = New Decimal(New Integer() {921600, 0, 0, 0})
        baudBox.Minimum = New Decimal(New Integer() {1200, 0, 0, 0})
        baudBox.Name = "baudBox"
        baudBox.Size = New Size(116, 27)
        baudBox.TabIndex = 5
        baudBox.Value = New Decimal(New Integer() {115200, 0, 0, 0})
        ' 
        ' slaveLabel
        ' 
        slaveLabel.AutoSize = True
        slaveLabel.Font = New Font("Segoe UI Semibold", 8.5F)
        slaveLabel.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        slaveLabel.Location = New Point(290, 15)
        slaveLabel.Name = "slaveLabel"
        slaveLabel.Size = New Size(70, 20)
        slaveLabel.TabIndex = 6
        slaveLabel.Text = "SLAVE ID"
        ' 
        ' slaveBox
        ' 
        slaveBox.BorderStyle = BorderStyle.FixedSingle
        slaveBox.Location = New Point(290, 38)
        slaveBox.Maximum = New Decimal(New Integer() {247, 0, 0, 0})
        slaveBox.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        slaveBox.Name = "slaveBox"
        slaveBox.Size = New Size(76, 27)
        slaveBox.TabIndex = 7
        slaveBox.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' autoAckBox
        ' 
        autoAckBox.AutoSize = True
        autoAckBox.Checked = True
        autoAckBox.CheckState = CheckState.Checked
        autoAckBox.Font = New Font("Segoe UI", 9F)
        autoAckBox.ForeColor = Color.FromArgb(CByte(45), CByte(60), CByte(75))
        autoAckBox.Location = New Point(390, 40)
        autoAckBox.Name = "autoAckBox"
        autoAckBox.Size = New Size(95, 24)
        autoAckBox.TabIndex = 8
        autoAckBox.Text = "Auto ACK"
        ' 
        ' clearButton
        ' 
        clearButton.BackColor = Color.White
        clearButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(210), CByte(218), CByte(226))
        clearButton.FlatStyle = FlatStyle.Flat
        clearButton.Font = New Font("Segoe UI Semibold", 9F)
        clearButton.ForeColor = Color.FromArgb(CByte(45), CByte(60), CByte(75))
        clearButton.Location = New Point(290, 79)
        clearButton.Name = "clearButton"
        clearButton.Size = New Size(96, 34)
        clearButton.TabIndex = 9
        clearButton.Text = "Clear log"
        clearButton.UseVisualStyleBackColor = False
        ' 
        ' statusDot
        ' 
        statusDot.BackColor = Color.FromArgb(CByte(145), CByte(155), CByte(165))
        statusDot.Location = New Point(894, 32)
        statusDot.Name = "statusDot"
        statusDot.Size = New Size(10, 10)
        statusDot.TabIndex = 10
        ' 
        ' statusLabel
        ' 
        statusLabel.Font = New Font("Segoe UI Semibold", 9F)
        statusLabel.ForeColor = Color.FromArgb(CByte(69), CByte(82), CByte(95))
        statusLabel.Location = New Point(914, 25)
        statusLabel.Name = "statusLabel"
        statusLabel.Size = New Size(110, 24)
        statusLabel.TabIndex = 11
        statusLabel.Text = "OFFLINE"
        ' 
        ' linkQualityCaption
        ' 
        linkQualityCaption.AutoSize = True
        linkQualityCaption.Font = New Font("Segoe UI Semibold", 8F)
        linkQualityCaption.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        linkQualityCaption.Location = New Point(894, 63)
        linkQualityCaption.Name = "linkQualityCaption"
        linkQualityCaption.Size = New Size(40, 19)
        linkQualityCaption.TabIndex = 12
        linkQualityCaption.Text = "LINK"
        ' 
        ' linkQualityBar
        ' 
        linkQualityBar.Location = New Point(936, 64)
        linkQualityBar.Name = "linkQualityBar"
        linkQualityBar.Size = New Size(150, 14)
        linkQualityBar.Style = ProgressBarStyle.Continuous
        linkQualityBar.TabIndex = 13
        ' 
        ' linkQualityLabel
        ' 
        linkQualityLabel.AutoSize = True
        linkQualityLabel.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        linkQualityLabel.ForeColor = Color.FromArgb(CByte(69), CByte(82), CByte(95))
        linkQualityLabel.Location = New Point(1096, 59)
        linkQualityLabel.Name = "linkQualityLabel"
        linkQualityLabel.Size = New Size(30, 20)
        linkQualityLabel.TabIndex = 14
        linkQualityLabel.Text = "0%"
        ' 
        ' linkStateCaption
        ' 
        linkStateCaption.Font = New Font("Segoe UI Semibold", 7.2F)
        linkStateCaption.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        linkStateCaption.Location = New Point(1150, 12)
        linkStateCaption.Name = "linkStateCaption"
        linkStateCaption.Size = New Size(70, 16)
        linkStateCaption.TabIndex = 15
        linkStateCaption.Text = "STATE"
        ' 
        ' linkStateValue
        ' 
        linkStateValue.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        linkStateValue.ForeColor = Color.FromArgb(CByte(69), CByte(82), CByte(95))
        linkStateValue.Location = New Point(1150, 30)
        linkStateValue.Name = "linkStateValue"
        linkStateValue.Size = New Size(92, 22)
        linkStateValue.TabIndex = 16
        linkStateValue.Text = "--"
        ' 
        ' fifoCaption
        ' 
        fifoCaption.Font = New Font("Segoe UI Semibold", 7.2F)
        fifoCaption.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        fifoCaption.Location = New Point(1250, 12)
        fifoCaption.Name = "fifoCaption"
        fifoCaption.Size = New Size(70, 16)
        fifoCaption.TabIndex = 17
        fifoCaption.Text = "FIFO"
        ' 
        ' fifoValue
        ' 
        fifoValue.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        fifoValue.ForeColor = Color.FromArgb(CByte(69), CByte(82), CByte(95))
        fifoValue.Location = New Point(1250, 30)
        fifoValue.Name = "fifoValue"
        fifoValue.Size = New Size(96, 22)
        fifoValue.TabIndex = 18
        fifoValue.Text = "--"
        ' 
        ' ackCaption
        ' 
        ackCaption.Font = New Font("Segoe UI Semibold", 7.2F)
        ackCaption.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        ackCaption.Location = New Point(1352, 12)
        ackCaption.Name = "ackCaption"
        ackCaption.Size = New Size(70, 16)
        ackCaption.TabIndex = 19
        ackCaption.Text = "ACK"
        ' 
        ' ackValue
        ' 
        ackValue.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        ackValue.ForeColor = Color.FromArgb(CByte(69), CByte(82), CByte(95))
        ackValue.Location = New Point(1352, 30)
        ackValue.Name = "ackValue"
        ackValue.Size = New Size(110, 22)
        ackValue.TabIndex = 20
        ackValue.Text = "--"
        ' 
        ' telemetryRttCaption
        ' 
        telemetryRttCaption.Font = New Font("Segoe UI Semibold", 7.2F)
        telemetryRttCaption.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        telemetryRttCaption.Location = New Point(1150, 61)
        telemetryRttCaption.Name = "telemetryRttCaption"
        telemetryRttCaption.Size = New Size(74, 16)
        telemetryRttCaption.TabIndex = 21
        telemetryRttCaption.Text = "TEL RTT"
        ' 
        ' telemetryRttValue
        ' 
        telemetryRttValue.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        telemetryRttValue.ForeColor = Color.FromArgb(CByte(69), CByte(82), CByte(95))
        telemetryRttValue.Location = New Point(1150, 79)
        telemetryRttValue.Name = "telemetryRttValue"
        telemetryRttValue.Size = New Size(92, 22)
        telemetryRttValue.TabIndex = 22
        telemetryRttValue.Text = "-- ms"
        ' 
        ' liveCounterCaption
        ' 
        liveCounterCaption.Font = New Font("Segoe UI Semibold", 7.2F)
        liveCounterCaption.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        liveCounterCaption.Location = New Point(1250, 61)
        liveCounterCaption.Name = "liveCounterCaption"
        liveCounterCaption.Size = New Size(70, 16)
        liveCounterCaption.TabIndex = 23
        liveCounterCaption.Text = "LIVE"
        ' 
        ' liveCounterValue
        ' 
        liveCounterValue.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        liveCounterValue.ForeColor = Color.FromArgb(CByte(69), CByte(82), CByte(95))
        liveCounterValue.Location = New Point(1250, 79)
        liveCounterValue.Name = "liveCounterValue"
        liveCounterValue.Size = New Size(96, 22)
        liveCounterValue.TabIndex = 24
        liveCounterValue.Text = "--"
        ' 
        ' liveRttCaption
        ' 
        liveRttCaption.Font = New Font("Segoe UI Semibold", 7.2F)
        liveRttCaption.ForeColor = Color.FromArgb(CByte(92), CByte(108), CByte(124))
        liveRttCaption.Location = New Point(1352, 61)
        liveRttCaption.Name = "liveRttCaption"
        liveRttCaption.Size = New Size(74, 16)
        liveRttCaption.TabIndex = 25
        liveRttCaption.Text = "LIVE RTT"
        ' 
        ' liveRttValue
        ' 
        liveRttValue.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        liveRttValue.ForeColor = Color.FromArgb(CByte(69), CByte(82), CByte(95))
        liveRttValue.Location = New Point(1352, 79)
        liveRttValue.Name = "liveRttValue"
        liveRttValue.Size = New Size(110, 22)
        liveRttValue.TabIndex = 26
        liveRttValue.Text = "-- ms"
        ' 
        ' headerPanel
        ' 
        headerPanel.BackColor = Color.FromArgb(CByte(20), CByte(32), CByte(48))
        headerPanel.Controls.Add(titleLabel)
        headerPanel.Controls.Add(subtitleLabel)
        headerPanel.Dock = DockStyle.Top
        headerPanel.Location = New Point(14, 12)
        headerPanel.Name = "headerPanel"
        headerPanel.Size = New Size(1687, 68)
        headerPanel.TabIndex = 1
        ' 
        ' titleLabel
        ' 
        titleLabel.AutoSize = True
        titleLabel.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        titleLabel.ForeColor = Color.White
        titleLabel.Location = New Point(22, 8)
        titleLabel.Name = "titleLabel"
        titleLabel.Size = New Size(85, 25)
        titleLabel.TabIndex = 0
        titleLabel.Text = "ERMIS II"
        ' 
        ' subtitleLabel
        ' 
        subtitleLabel.AutoSize = True
        subtitleLabel.Font = New Font("Segoe UI", 9F)
        subtitleLabel.ForeColor = Color.FromArgb(CByte(173), CByte(190), CByte(207))
        subtitleLabel.Location = New Point(24, 42)
        subtitleLabel.Name = "subtitleLabel"
        subtitleLabel.Size = New Size(474, 20)
        subtitleLabel.TabIndex = 1
        subtitleLabel.Text = "Hybrid LoRa + MQTT/API Telemetry · Environmental & Flight Monitoring"
        ' 
        ' missionGroup
        ' 
        missionGroup.BackColor = Color.White
        missionGroup.Controls.Add(startMeasurementButton)
        missionGroup.Controls.Add(stopMeasurementButton)
        missionGroup.Controls.Add(singleMeasurementButton)
        missionGroup.Controls.Add(clearBufferButton)
        missionGroup.Controls.Add(startSpectrumButton)
        missionGroup.Controls.Add(stopSpectrumButton)
        missionGroup.Controls.Add(clearSpectrumButton)
        missionGroup.Controls.Add(resetAcquisitionButton)
        missionGroup.Controls.Add(spectrumStatusLabel)
        missionGroup.Controls.Add(liveSpectrogram)
        missionGroup.Dock = DockStyle.Fill
        missionGroup.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        missionGroup.ForeColor = Color.FromArgb(CByte(33), CByte(49), CByte(64))
        missionGroup.Location = New Point(14, 209)
        missionGroup.Margin = New Padding(14, 4, 14, 4)
        missionGroup.Name = "missionGroup"
        missionGroup.Padding = New Padding(12)
        missionGroup.Size = New Size(1693, 222)
        missionGroup.TabIndex = 1
        missionGroup.TabStop = False
        missionGroup.Text = "  MISSION CONTROL  "
        ' 
        ' startMeasurementButton
        ' 
        startMeasurementButton.BackColor = Color.FromArgb(CByte(238), CByte(247), CByte(244))
        startMeasurementButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(190), CByte(210), CByte(224))
        startMeasurementButton.FlatStyle = FlatStyle.Flat
        startMeasurementButton.ForeColor = Color.FromArgb(CByte(0), CByte(104), CByte(72))
        startMeasurementButton.Location = New Point(18, 34)
        startMeasurementButton.Name = "startMeasurementButton"
        startMeasurementButton.Size = New Size(97, 36)
        startMeasurementButton.TabIndex = 0
        startMeasurementButton.Text = "START MEASUREMENT"
        startMeasurementButton.UseVisualStyleBackColor = False
        ' 
        ' stopMeasurementButton
        ' 
        stopMeasurementButton.BackColor = Color.FromArgb(CByte(252), CByte(244), CByte(244))
        stopMeasurementButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(224), CByte(196), CByte(196))
        stopMeasurementButton.FlatStyle = FlatStyle.Flat
        stopMeasurementButton.ForeColor = Color.FromArgb(CByte(142), CByte(45), CByte(45))
        stopMeasurementButton.Location = New Point(121, 34)
        stopMeasurementButton.Name = "stopMeasurementButton"
        stopMeasurementButton.Size = New Size(97, 36)
        stopMeasurementButton.TabIndex = 1
        stopMeasurementButton.Text = "STOP MEASUREMENT"
        stopMeasurementButton.UseVisualStyleBackColor = False
        ' 
        ' singleMeasurementButton
        ' 
        singleMeasurementButton.BackColor = Color.White
        singleMeasurementButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(210), CByte(218), CByte(226))
        singleMeasurementButton.FlatStyle = FlatStyle.Flat
        singleMeasurementButton.ForeColor = Color.FromArgb(CByte(45), CByte(60), CByte(75))
        singleMeasurementButton.Location = New Point(18, 76)
        singleMeasurementButton.Name = "singleMeasurementButton"
        singleMeasurementButton.Size = New Size(97, 36)
        singleMeasurementButton.TabIndex = 2
        singleMeasurementButton.Text = "SINGLE SAMPLE"
        singleMeasurementButton.UseVisualStyleBackColor = False
        ' 
        ' clearBufferButton
        ' 
        clearBufferButton.BackColor = Color.White
        clearBufferButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(210), CByte(218), CByte(226))
        clearBufferButton.FlatStyle = FlatStyle.Flat
        clearBufferButton.ForeColor = Color.FromArgb(CByte(45), CByte(60), CByte(75))
        clearBufferButton.Location = New Point(121, 76)
        clearBufferButton.Name = "clearBufferButton"
        clearBufferButton.Size = New Size(97, 36)
        clearBufferButton.TabIndex = 3
        clearBufferButton.Text = "CLEAR BUFFER"
        clearBufferButton.UseVisualStyleBackColor = False
        ' 
        ' startSpectrumButton
        ' 
        startSpectrumButton.BackColor = Color.FromArgb(CByte(238), CByte(247), CByte(244))
        startSpectrumButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(190), CByte(210), CByte(224))
        startSpectrumButton.FlatStyle = FlatStyle.Flat
        startSpectrumButton.ForeColor = Color.FromArgb(CByte(0), CByte(104), CByte(72))
        startSpectrumButton.Location = New Point(12, 138)
        startSpectrumButton.Name = "startSpectrumButton"
        startSpectrumButton.Size = New Size(97, 36)
        startSpectrumButton.TabIndex = 4
        startSpectrumButton.Text = "START SPECTRUM"
        startSpectrumButton.UseVisualStyleBackColor = False
        ' 
        ' stopSpectrumButton
        ' 
        stopSpectrumButton.BackColor = Color.FromArgb(CByte(252), CByte(244), CByte(244))
        stopSpectrumButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(224), CByte(196), CByte(196))
        stopSpectrumButton.FlatStyle = FlatStyle.Flat
        stopSpectrumButton.ForeColor = Color.FromArgb(CByte(142), CByte(45), CByte(45))
        stopSpectrumButton.Location = New Point(115, 138)
        stopSpectrumButton.Name = "stopSpectrumButton"
        stopSpectrumButton.Size = New Size(97, 36)
        stopSpectrumButton.TabIndex = 5
        stopSpectrumButton.Text = "STOP SPECTRUM"
        stopSpectrumButton.UseVisualStyleBackColor = False
        ' 
        ' clearSpectrumButton
        ' 
        clearSpectrumButton.BackColor = Color.White
        clearSpectrumButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(210), CByte(218), CByte(226))
        clearSpectrumButton.FlatStyle = FlatStyle.Flat
        clearSpectrumButton.ForeColor = Color.FromArgb(CByte(45), CByte(60), CByte(75))
        clearSpectrumButton.Location = New Point(12, 180)
        clearSpectrumButton.Name = "clearSpectrumButton"
        clearSpectrumButton.Size = New Size(97, 36)
        clearSpectrumButton.TabIndex = 6
        clearSpectrumButton.Text = "CLEAR SPECTRUM"
        clearSpectrumButton.UseVisualStyleBackColor = False
        ' 
        ' resetAcquisitionButton
        ' 
        resetAcquisitionButton.BackColor = Color.White
        resetAcquisitionButton.FlatAppearance.BorderColor = Color.FromArgb(CByte(210), CByte(218), CByte(226))
        resetAcquisitionButton.FlatStyle = FlatStyle.Flat
        resetAcquisitionButton.ForeColor = Color.FromArgb(CByte(45), CByte(60), CByte(75))
        resetAcquisitionButton.Location = New Point(121, 180)
        resetAcquisitionButton.Name = "resetAcquisitionButton"
        resetAcquisitionButton.Size = New Size(97, 36)
        resetAcquisitionButton.TabIndex = 7
        resetAcquisitionButton.Text = "RESET"
        resetAcquisitionButton.UseVisualStyleBackColor = False
        ' 
        ' spectrumStatusLabel
        ' 
        spectrumStatusLabel.AutoSize = True
        spectrumStatusLabel.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        spectrumStatusLabel.Location = New Point(10, 257)
        spectrumStatusLabel.Name = "spectrumStatusLabel"
        spectrumStatusLabel.Size = New Size(173, 23)
        spectrumStatusLabel.TabIndex = 8
        spectrumStatusLabel.Text = "SPECTRUM STOPPED"
        ' 
        ' liveSpectrogram
        ' 
        liveSpectrogram.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        liveSpectrogram.BackColor = Color.Black
        liveSpectrogram.Location = New Point(224, 28)
        liveSpectrogram.MinimumSize = New Size(420, 80)
        liveSpectrogram.Name = "liveSpectrogram"
        liveSpectrogram.Size = New Size(1454, 197)
        liveSpectrogram.TabIndex = 9
        ' 
        ' dashboardPanel
        ' 
        dashboardPanel.BackColor = Color.FromArgb(CByte(242), CByte(245), CByte(249))
        dashboardPanel.Controls.Add(contentLayout)
        dashboardPanel.Dock = DockStyle.Fill
        dashboardPanel.Location = New Point(3, 438)
        dashboardPanel.Name = "dashboardPanel"
        dashboardPanel.Padding = New Padding(14, 10, 14, 10)
        dashboardPanel.Size = New Size(1715, 339)
        dashboardPanel.TabIndex = 2
        ' 
        ' contentLayout
        ' 
        contentLayout.BackColor = Color.FromArgb(CByte(242), CByte(245), CByte(249))
        contentLayout.ColumnCount = 2
        contentLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.547718F))
        contentLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 51.452282F))
        contentLayout.Controls.Add(trendGroup, 0, 0)
        contentLayout.Controls.Add(GroupBox1, 0, 1)
        contentLayout.Controls.Add(rightLayout, 1, 1)
        contentLayout.Dock = DockStyle.Fill
        contentLayout.Location = New Point(14, 10)
        contentLayout.Margin = New Padding(0)
        contentLayout.Name = "contentLayout"
        contentLayout.RowCount = 2
        contentLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 45F))
        contentLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 55F))
        contentLayout.Size = New Size(1687, 319)
        contentLayout.TabIndex = 0
        ' 
        ' trendGroup
        ' 
        trendGroup.BackColor = Color.White
        contentLayout.SetColumnSpan(trendGroup, 2)
        trendGroup.Controls.Add(graphsLayout)
        trendGroup.Dock = DockStyle.Fill
        trendGroup.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        trendGroup.ForeColor = Color.FromArgb(CByte(33), CByte(49), CByte(64))
        trendGroup.Location = New Point(0, 0)
        trendGroup.Margin = New Padding(0, 0, 0, 8)
        trendGroup.Name = "trendGroup"
        trendGroup.Padding = New Padding(8, 24, 8, 8)
        trendGroup.Size = New Size(1687, 135)
        trendGroup.TabIndex = 0
        trendGroup.TabStop = False
        trendGroup.Text = "  10 MIN GRAPHS  "
        ' 
        ' graphsLayout
        ' 
        graphsLayout.ColumnCount = 3
        graphsLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34F))
        graphsLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33F))
        graphsLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33F))
        graphsLayout.Controls.Add(telemetryTrend, 0, 0)
        graphsLayout.Controls.Add(motionTrend, 1, 0)
        graphsLayout.Controls.Add(audioTrend, 2, 0)
        graphsLayout.Dock = DockStyle.Fill
        graphsLayout.Location = New Point(8, 47)
        graphsLayout.Margin = New Padding(0)
        graphsLayout.Name = "graphsLayout"
        graphsLayout.RowCount = 1
        graphsLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        graphsLayout.Size = New Size(1671, 80)
        graphsLayout.TabIndex = 0
        ' 
        ' telemetryTrend
        ' 
        telemetryTrend.BackColor = Color.White
        telemetryTrend.ChartTitle = "Environment 10 min"
        telemetryTrend.DisplayMode = TelemetryTrendControl.TrendDisplayMode.Environment
        telemetryTrend.Dock = DockStyle.Fill
        telemetryTrend.Location = New Point(0, 0)
        telemetryTrend.Margin = New Padding(0, 0, 6, 0)
        telemetryTrend.MinimumSize = New Size(220, 110)
        telemetryTrend.Name = "telemetryTrend"
        telemetryTrend.Size = New Size(562, 110)
        telemetryTrend.TabIndex = 0
        ' 
        ' motionTrend
        ' 
        motionTrend.BackColor = Color.White
        motionTrend.ChartTitle = "Motion 10 min"
        motionTrend.DisplayMode = TelemetryTrendControl.TrendDisplayMode.Motion
        motionTrend.Dock = DockStyle.Fill
        motionTrend.Location = New Point(574, 0)
        motionTrend.Margin = New Padding(6, 0, 6, 0)
        motionTrend.MinimumSize = New Size(220, 110)
        motionTrend.Name = "motionTrend"
        motionTrend.Size = New Size(539, 110)
        motionTrend.TabIndex = 0
        ' 
        ' audioTrend
        ' 
        audioTrend.BackColor = Color.White
        audioTrend.ChartTitle = "Audio 10 min"
        audioTrend.DisplayMode = TelemetryTrendControl.TrendDisplayMode.Audio
        audioTrend.Dock = DockStyle.Fill
        audioTrend.Location = New Point(1125, 0)
        audioTrend.Margin = New Padding(6, 0, 0, 0)
        audioTrend.MinimumSize = New Size(220, 110)
        audioTrend.Name = "audioTrend"
        audioTrend.Size = New Size(546, 110)
        audioTrend.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(TempName)
        GroupBox1.Controls.Add(tempHeader1)
        GroupBox1.Controls.Add(tempHeader2)
        GroupBox1.Controls.Add(tempHeader3)
        GroupBox1.Controls.Add(Temp1)
        GroupBox1.Controls.Add(Temp2)
        GroupBox1.Controls.Add(Temp3)
        GroupBox1.Controls.Add(PressName)
        GroupBox1.Controls.Add(pressureUnit)
        GroupBox1.Controls.Add(altitudeUnit)
        GroupBox1.Controls.Add(Press1)
        GroupBox1.Controls.Add(Press2)
        GroupBox1.Controls.Add(PartName)
        GroupBox1.Controls.Add(pmHeader1)
        GroupBox1.Controls.Add(pmHeader25)
        GroupBox1.Controls.Add(pmHeader4)
        GroupBox1.Controls.Add(pmHeader10)
        GroupBox1.Controls.Add(Pm1)
        GroupBox1.Controls.Add(Pm25)
        GroupBox1.Controls.Add(Pm5)
        GroupBox1.Controls.Add(Pm10)
        GroupBox1.Controls.Add(CO2Name)
        GroupBox1.Controls.Add(VOCName)
        GroupBox1.Controls.Add(RHName)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(VOC)
        GroupBox1.Controls.Add(RH)
        GroupBox1.Dock = DockStyle.Fill
        GroupBox1.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        GroupBox1.ForeColor = Color.FromArgb(CByte(33), CByte(49), CByte(64))
        GroupBox1.Location = New Point(0, 143)
        GroupBox1.Margin = New Padding(0, 0, 8, 0)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(811, 176)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "  LIVE TELEMETRY  "
        ' 
        ' TempName
        ' 
        TempName.AutoSize = True
        TempName.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        TempName.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        TempName.Location = New Point(18, 48)
        TempName.Name = "TempName"
        TempName.Size = New Size(103, 19)
        TempName.TabIndex = 0
        TempName.Text = "TEMPERATURE"
        ' 
        ' tempHeader1
        ' 
        tempHeader1.AutoSize = True
        tempHeader1.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        tempHeader1.Location = New Point(210, 34)
        tempHeader1.Name = "tempHeader1"
        tempHeader1.Size = New Size(59, 23)
        tempHeader1.TabIndex = 1
        tempHeader1.Text = "SEN66"
        ' 
        ' tempHeader2
        ' 
        tempHeader2.AutoSize = True
        tempHeader2.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        tempHeader2.Location = New Point(410, 34)
        tempHeader2.Name = "tempHeader2"
        tempHeader2.Size = New Size(73, 23)
        tempHeader2.TabIndex = 2
        tempHeader2.Text = "BMP280"
        ' 
        ' tempHeader3
        ' 
        tempHeader3.AutoSize = True
        tempHeader3.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        tempHeader3.Location = New Point(610, 34)
        tempHeader3.Name = "tempHeader3"
        tempHeader3.Size = New Size(57, 23)
        tempHeader3.TabIndex = 3
        tempHeader3.Text = "SHT21"
        ' 
        ' Temp1
        ' 
        Temp1.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Temp1.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Temp1.Location = New Point(210, 52)
        Temp1.Name = "Temp1"
        Temp1.Size = New Size(160, 24)
        Temp1.TabIndex = 4
        Temp1.Text = "--.- °C"
        ' 
        ' Temp2
        ' 
        Temp2.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Temp2.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Temp2.Location = New Point(410, 52)
        Temp2.Name = "Temp2"
        Temp2.Size = New Size(160, 24)
        Temp2.TabIndex = 5
        Temp2.Text = "--.- °C"
        ' 
        ' Temp3
        ' 
        Temp3.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Temp3.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Temp3.Location = New Point(610, 52)
        Temp3.Name = "Temp3"
        Temp3.Size = New Size(160, 24)
        Temp3.TabIndex = 6
        Temp3.Text = "--.- °C"
        ' 
        ' PressName
        ' 
        PressName.AutoSize = True
        PressName.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        PressName.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        PressName.Location = New Point(18, 98)
        PressName.Name = "PressName"
        PressName.Size = New Size(151, 19)
        PressName.TabIndex = 7
        PressName.Text = "PRESSURE / ALTITUDE"
        ' 
        ' pressureUnit
        ' 
        pressureUnit.AutoSize = True
        pressureUnit.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        pressureUnit.Location = New Point(210, 88)
        pressureUnit.Name = "pressureUnit"
        pressureUnit.Size = New Size(109, 23)
        pressureUnit.TabIndex = 8
        pressureUnit.Text = "BAROMETER"
        ' 
        ' altitudeUnit
        ' 
        altitudeUnit.AutoSize = True
        altitudeUnit.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        altitudeUnit.Location = New Point(480, 88)
        altitudeUnit.Name = "altitudeUnit"
        altitudeUnit.Size = New Size(84, 23)
        altitudeUnit.TabIndex = 9
        altitudeUnit.Text = "ALTITUDE"
        ' 
        ' Press1
        ' 
        Press1.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Press1.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Press1.Location = New Point(210, 106)
        Press1.Name = "Press1"
        Press1.Size = New Size(180, 24)
        Press1.TabIndex = 10
        Press1.Text = "----.-- hPa"
        ' 
        ' Press2
        ' 
        Press2.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Press2.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Press2.Location = New Point(480, 106)
        Press2.Name = "Press2"
        Press2.Size = New Size(130, 24)
        Press2.TabIndex = 11
        Press2.Text = "---- m"
        ' 
        ' PartName
        ' 
        PartName.AutoSize = True
        PartName.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        PartName.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        PartName.Location = New Point(18, 148)
        PartName.Name = "PartName"
        PartName.Size = New Size(152, 19)
        PartName.TabIndex = 12
        PartName.Text = "PARTICULATE MATTER"
        ' 
        ' pmHeader1
        ' 
        pmHeader1.AutoSize = True
        pmHeader1.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        pmHeader1.Location = New Point(210, 138)
        pmHeader1.Name = "pmHeader1"
        pmHeader1.Size = New Size(56, 23)
        pmHeader1.TabIndex = 13
        pmHeader1.Text = "PM1.0"
        ' 
        ' pmHeader25
        ' 
        pmHeader25.AutoSize = True
        pmHeader25.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        pmHeader25.Location = New Point(350, 138)
        pmHeader25.Name = "pmHeader25"
        pmHeader25.Size = New Size(58, 23)
        pmHeader25.TabIndex = 14
        pmHeader25.Text = "PM2.5"
        ' 
        ' pmHeader4
        ' 
        pmHeader4.AutoSize = True
        pmHeader4.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        pmHeader4.Location = New Point(490, 138)
        pmHeader4.Name = "pmHeader4"
        pmHeader4.Size = New Size(59, 23)
        pmHeader4.TabIndex = 15
        pmHeader4.Text = "PM4.0"
        ' 
        ' pmHeader10
        ' 
        pmHeader10.AutoSize = True
        pmHeader10.ForeColor = Color.FromArgb(CByte(130), CByte(143), CByte(156))
        pmHeader10.Location = New Point(630, 138)
        pmHeader10.Name = "pmHeader10"
        pmHeader10.Size = New Size(52, 23)
        pmHeader10.TabIndex = 16
        pmHeader10.Text = "PM10"
        ' 
        ' Pm1
        ' 
        Pm1.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Pm1.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Pm1.Location = New Point(210, 156)
        Pm1.Name = "Pm1"
        Pm1.Size = New Size(135, 24)
        Pm1.TabIndex = 17
        Pm1.Text = "--.- µg/m³"
        ' 
        ' Pm25
        ' 
        Pm25.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Pm25.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Pm25.Location = New Point(350, 156)
        Pm25.Name = "Pm25"
        Pm25.Size = New Size(135, 24)
        Pm25.TabIndex = 18
        Pm25.Text = "--.- µg/m³"
        ' 
        ' Pm5
        ' 
        Pm5.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Pm5.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Pm5.Location = New Point(490, 156)
        Pm5.Name = "Pm5"
        Pm5.Size = New Size(135, 24)
        Pm5.TabIndex = 19
        Pm5.Text = "--.- µg/m³"
        ' 
        ' Pm10
        ' 
        Pm10.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Pm10.ForeColor = Color.FromArgb(CByte(25), CByte(42), CByte(58))
        Pm10.Location = New Point(630, 156)
        Pm10.Name = "Pm10"
        Pm10.Size = New Size(135, 24)
        Pm10.TabIndex = 20
        Pm10.Text = "--.- µg/m³"
        ' 
        ' CO2Name
        ' 
        CO2Name.AutoSize = True
        CO2Name.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        CO2Name.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        CO2Name.Location = New Point(18, 188)
        CO2Name.Name = "CO2Name"
        CO2Name.Size = New Size(34, 19)
        CO2Name.TabIndex = 21
        CO2Name.Text = "CO₂"
        ' 
        ' VOCName
        ' 
        VOCName.AutoSize = True
        VOCName.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        VOCName.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        VOCName.Location = New Point(250, 188)
        VOCName.Name = "VOCName"
        VOCName.Size = New Size(83, 19)
        VOCName.TabIndex = 22
        VOCName.Text = "VOC INDEX"
        ' 
        ' RHName
        ' 
        RHName.AutoSize = True
        RHName.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        RHName.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        RHName.Location = New Point(470, 188)
        RHName.Name = "RHName"
        RHName.Size = New Size(106, 19)
        RHName.TabIndex = 23
        RHName.Text = "REL. HUMIDITY"
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(102), CByte(179))
        Label2.Location = New Point(18, 206)
        Label2.Name = "Label2"
        Label2.Size = New Size(150, 24)
        Label2.TabIndex = 24
        Label2.Text = "---- ppm"
        ' 
        ' VOC
        ' 
        VOC.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        VOC.ForeColor = Color.FromArgb(CByte(0), CByte(102), CByte(179))
        VOC.Location = New Point(250, 206)
        VOC.Name = "VOC"
        VOC.Size = New Size(150, 24)
        VOC.TabIndex = 25
        VOC.Text = "---.-"
        ' 
        ' RH
        ' 
        RH.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        RH.ForeColor = Color.FromArgb(CByte(0), CByte(102), CByte(179))
        RH.Location = New Point(470, 206)
        RH.Name = "RH"
        RH.Size = New Size(170, 24)
        RH.TabIndex = 26
        RH.Text = "--.- %RH"
        ' 
        ' rightLayout
        ' 
        rightLayout.ColumnCount = 1
        rightLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        rightLayout.Controls.Add(rightStatusTabs, 0, 0)
        rightLayout.Dock = DockStyle.Fill
        rightLayout.Location = New Point(827, 143)
        rightLayout.Margin = New Padding(8, 0, 0, 0)
        rightLayout.Name = "rightLayout"
        rightLayout.RowCount = 1
        rightLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        rightLayout.Size = New Size(860, 176)
        rightLayout.TabIndex = 1
        ' 
        ' rightStatusTabs
        ' 
        rightStatusTabs.Controls.Add(gpsTab)
        rightStatusTabs.Controls.Add(statusTab)
        rightStatusTabs.Controls.Add(bufferTab)
        rightStatusTabs.Dock = DockStyle.Fill
        rightStatusTabs.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        rightStatusTabs.Location = New Point(0, 0)
        rightStatusTabs.Margin = New Padding(0)
        rightStatusTabs.Name = "rightStatusTabs"
        rightStatusTabs.SelectedIndex = 0
        rightStatusTabs.Size = New Size(860, 176)
        rightStatusTabs.TabIndex = 0
        ' 
        ' gpsTab
        ' 
        gpsTab.BackColor = Color.White
        gpsTab.Controls.Add(GPSBox)
        gpsTab.Location = New Point(4, 28)
        gpsTab.Name = "gpsTab"
        gpsTab.Padding = New Padding(6)
        gpsTab.Size = New Size(852, 144)
        gpsTab.TabIndex = 0
        gpsTab.Text = "GPS"
        ' 
        ' GPSBox
        ' 
        GPSBox.BackColor = Color.White
        GPSBox.Controls.Add(XName)
        GPSBox.Controls.Add(X)
        GPSBox.Controls.Add(YName)
        GPSBox.Controls.Add(Y)
        GPSBox.Controls.Add(ZName)
        GPSBox.Controls.Add(Z)
        GPSBox.Dock = DockStyle.Fill
        GPSBox.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        GPSBox.ForeColor = Color.FromArgb(CByte(33), CByte(49), CByte(64))
        GPSBox.Location = New Point(6, 6)
        GPSBox.Margin = New Padding(0)
        GPSBox.Name = "GPSBox"
        GPSBox.Size = New Size(840, 132)
        GPSBox.TabIndex = 0
        GPSBox.TabStop = False
        GPSBox.Text = "  GPS / POSITION  "
        ' 
        ' XName
        ' 
        XName.AutoSize = True
        XName.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        XName.Location = New Point(24, 42)
        XName.Name = "XName"
        XName.Size = New Size(84, 23)
        XName.TabIndex = 0
        XName.Text = "LATITUDE"
        ' 
        ' X
        ' 
        X.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        X.ForeColor = Color.FromArgb(CByte(185), CByte(62), CByte(62))
        X.Location = New Point(24, 66)
        X.Name = "X"
        X.Size = New Size(210, 40)
        X.TabIndex = 1
        X.Text = "NO FIX"
        ' 
        ' YName
        ' 
        YName.AutoSize = True
        YName.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        YName.Location = New Point(255, 42)
        YName.Name = "YName"
        YName.Size = New Size(102, 23)
        YName.TabIndex = 2
        YName.Text = "LONGITUDE"
        ' 
        ' Y
        ' 
        Y.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Y.ForeColor = Color.FromArgb(CByte(185), CByte(62), CByte(62))
        Y.Location = New Point(255, 66)
        Y.Name = "Y"
        Y.Size = New Size(220, 40)
        Y.TabIndex = 3
        Y.Text = "NO FIX"
        ' 
        ' ZName
        ' 
        ZName.AutoSize = True
        ZName.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        ZName.Location = New Point(24, 122)
        ZName.Name = "ZName"
        ZName.Size = New Size(186, 23)
        ZName.TabIndex = 4
        ZName.Text = "ALTITUDE / SATELLITES"
        ' 
        ' Z
        ' 
        Z.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Z.ForeColor = Color.FromArgb(CByte(105), CByte(119), CByte(133))
        Z.Location = New Point(24, 146)
        Z.Name = "Z"
        Z.Size = New Size(450, 36)
        Z.TabIndex = 5
        Z.Text = "NO DATA"
        ' 
        ' statusTab
        ' 
        statusTab.BackColor = Color.White
        statusTab.Controls.Add(statusGroup)
        statusTab.Location = New Point(4, 28)
        statusTab.Name = "statusTab"
        statusTab.Padding = New Padding(6)
        statusTab.Size = New Size(852, 144)
        statusTab.TabIndex = 1
        statusTab.Text = "Status"
        ' 
        ' statusGroup
        ' 
        statusGroup.BackColor = Color.White
        statusGroup.Controls.Add(_statusTool)
        statusGroup.Dock = DockStyle.Fill
        statusGroup.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        statusGroup.ForeColor = Color.FromArgb(CByte(33), CByte(49), CByte(64))
        statusGroup.Location = New Point(6, 6)
        statusGroup.Margin = New Padding(0)
        statusGroup.Name = "statusGroup"
        statusGroup.Padding = New Padding(8, 22, 8, 8)
        statusGroup.Size = New Size(840, 132)
        statusGroup.TabIndex = 1
        statusGroup.TabStop = False
        statusGroup.Text = "  ON-BOARD STATUS  "
        ' 
        ' _statusTool
        ' 
        _statusTool.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        _statusTool.Dock = DockStyle.Fill
        _statusTool.Location = New Point(8, 45)
        _statusTool.Margin = New Padding(0)
        _statusTool.MinimumSize = New Size(320, 300)
        _statusTool.Name = "_statusTool"
        _statusTool.Size = New Size(824, 300)
        _statusTool.TabIndex = 0
        ' 
        ' bufferTab
        ' 
        bufferTab.BackColor = Color.White
        bufferTab.Controls.Add(bufferGroup)
        bufferTab.Location = New Point(4, 28)
        bufferTab.Name = "bufferTab"
        bufferTab.Padding = New Padding(6)
        bufferTab.Size = New Size(852, 144)
        bufferTab.TabIndex = 2
        bufferTab.Text = "Buffer"
        ' 
        ' bufferGroup
        ' 
        bufferGroup.BackColor = Color.White
        bufferGroup.Controls.Add(bufferSourceLabel)
        bufferGroup.Controls.Add(bufferLoraLabel)
        bufferGroup.Controls.Add(bufferMqttLabel)
        bufferGroup.Controls.Add(bufferRecordLabel)
        bufferGroup.Controls.Add(bufferProgress)
        bufferGroup.Dock = DockStyle.Fill
        bufferGroup.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        bufferGroup.ForeColor = Color.FromArgb(CByte(33), CByte(49), CByte(64))
        bufferGroup.Location = New Point(6, 6)
        bufferGroup.Margin = New Padding(0)
        bufferGroup.Name = "bufferGroup"
        bufferGroup.Padding = New Padding(8, 22, 8, 8)
        bufferGroup.Size = New Size(840, 132)
        bufferGroup.TabIndex = 0
        bufferGroup.TabStop = False
        bufferGroup.Text = "  BUFFER FLOW  "
        ' 
        ' bufferSourceLabel
        ' 
        bufferSourceLabel.Font = New Font("Segoe UI", 9F)
        bufferSourceLabel.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        bufferSourceLabel.Location = New Point(18, 36)
        bufferSourceLabel.Name = "bufferSourceLabel"
        bufferSourceLabel.Size = New Size(360, 22)
        bufferSourceLabel.TabIndex = 0
        bufferSourceLabel.Text = "Source: HYBRID"
        ' 
        ' bufferLoraLabel
        ' 
        bufferLoraLabel.Font = New Font("Segoe UI", 9F)
        bufferLoraLabel.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        bufferLoraLabel.Location = New Point(18, 62)
        bufferLoraLabel.Name = "bufferLoraLabel"
        bufferLoraLabel.Size = New Size(360, 22)
        bufferLoraLabel.TabIndex = 1
        bufferLoraLabel.Text = "LoRa FIFO: --"
        ' 
        ' bufferMqttLabel
        ' 
        bufferMqttLabel.Font = New Font("Segoe UI", 9F)
        bufferMqttLabel.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        bufferMqttLabel.Location = New Point(18, 88)
        bufferMqttLabel.Name = "bufferMqttLabel"
        bufferMqttLabel.Size = New Size(360, 22)
        bufferMqttLabel.TabIndex = 2
        bufferMqttLabel.Text = "MQTT/API seq: --"
        ' 
        ' bufferRecordLabel
        ' 
        bufferRecordLabel.Font = New Font("Segoe UI", 9F)
        bufferRecordLabel.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        bufferRecordLabel.Location = New Point(18, 114)
        bufferRecordLabel.Name = "bufferRecordLabel"
        bufferRecordLabel.Size = New Size(560, 22)
        bufferRecordLabel.TabIndex = 3
        bufferRecordLabel.Text = "Recording: LoRa + MQTT/API buffered samples"
        ' 
        ' bufferProgress
        ' 
        bufferProgress.Location = New Point(400, 42)
        bufferProgress.Name = "bufferProgress"
        bufferProgress.Size = New Size(390, 18)
        bufferProgress.Style = ProgressBarStyle.Continuous
        bufferProgress.TabIndex = 4
        ' 
        ' consolePanel
        ' 
        consolePanel.BackColor = Color.FromArgb(CByte(242), CByte(245), CByte(249))
        consolePanel.Controls.Add(bottomTabs)
        consolePanel.Dock = DockStyle.Fill
        consolePanel.Location = New Point(3, 783)
        consolePanel.Name = "consolePanel"
        consolePanel.Padding = New Padding(8)
        consolePanel.Size = New Size(1715, 114)
        consolePanel.TabIndex = 3
        ' 
        ' bottomTabs
        ' 
        bottomTabs.Controls.Add(logTab)
        bottomTabs.Controls.Add(settingsTab)
        bottomTabs.Controls.Add(commandsTab)
        bottomTabs.Dock = DockStyle.Fill
        bottomTabs.Font = New Font("Segoe UI", 8.5F)
        bottomTabs.Location = New Point(8, 8)
        bottomTabs.Name = "bottomTabs"
        bottomTabs.SelectedIndex = 0
        bottomTabs.Size = New Size(1699, 98)
        bottomTabs.TabIndex = 0
        ' 
        ' logTab
        ' 
        logTab.BackColor = Color.FromArgb(CByte(14), CByte(20), CByte(27))
        logTab.Controls.Add(outputConsole)
        logTab.Location = New Point(4, 28)
        logTab.Name = "logTab"
        logTab.Padding = New Padding(3)
        logTab.Size = New Size(1691, 66)
        logTab.TabIndex = 0
        logTab.Text = "Console"
        ' 
        ' outputConsole
        ' 
        outputConsole.BackColor = Color.FromArgb(CByte(14), CByte(20), CByte(27))
        outputConsole.BorderStyle = BorderStyle.None
        outputConsole.DetectUrls = False
        outputConsole.Dock = DockStyle.Fill
        outputConsole.Font = New Font("Cascadia Mono", 8.5F)
        outputConsole.ForeColor = Color.FromArgb(CByte(111), CByte(230), CByte(149))
        outputConsole.Location = New Point(3, 3)
        outputConsole.Name = "outputConsole"
        outputConsole.ReadOnly = True
        outputConsole.Size = New Size(1685, 60)
        outputConsole.TabIndex = 1
        outputConsole.Text = ""
        outputConsole.WordWrap = False
        ' 
        ' settingsTab
        ' 
        settingsTab.BackColor = Color.White
        settingsTab.Controls.Add(hybridBufferRadio)
        settingsTab.Controls.Add(loraBufferRadio)
        settingsTab.Controls.Add(apiBufferRadio)
        settingsTab.Location = New Point(4, 28)
        settingsTab.Name = "settingsTab"
        settingsTab.Padding = New Padding(8)
        settingsTab.Size = New Size(1691, 66)
        settingsTab.TabIndex = 0
        settingsTab.Text = "Settings"
        ' 
        ' hybridBufferRadio
        ' 
        hybridBufferRadio.AutoSize = True
        hybridBufferRadio.Checked = True
        hybridBufferRadio.Location = New Point(22, 20)
        hybridBufferRadio.Name = "hybridBufferRadio"
        hybridBufferRadio.Size = New Size(119, 24)
        hybridBufferRadio.TabIndex = 0
        hybridBufferRadio.TabStop = True
        hybridBufferRadio.Text = "Hybrid buffer"
        hybridBufferRadio.UseVisualStyleBackColor = True
        ' 
        ' loraBufferRadio
        ' 
        loraBufferRadio.AutoSize = True
        loraBufferRadio.Location = New Point(168, 20)
        loraBufferRadio.Name = "loraBufferRadio"
        loraBufferRadio.Size = New Size(139, 24)
        loraBufferRadio.TabIndex = 0
        loraBufferRadio.Text = "LoRa buffer only"
        loraBufferRadio.UseVisualStyleBackColor = True
        ' 
        ' apiBufferRadio
        ' 
        apiBufferRadio.AutoSize = True
        apiBufferRadio.Location = New Point(338, 20)
        apiBufferRadio.Name = "apiBufferRadio"
        apiBufferRadio.Size = New Size(173, 24)
        apiBufferRadio.TabIndex = 0
        apiBufferRadio.Text = "MQTT/API buffer only"
        apiBufferRadio.UseVisualStyleBackColor = True
        ' 
        ' commandsTab
        ' 
        commandsTab.BackColor = Color.White
        commandsTab.Controls.Add(commandHintLabel)
        commandsTab.Location = New Point(4, 28)
        commandsTab.Name = "commandsTab"
        commandsTab.Padding = New Padding(8)
        commandsTab.Size = New Size(1691, 66)
        commandsTab.TabIndex = 0
        commandsTab.Text = "Commands"
        ' 
        ' commandHintLabel
        ' 
        commandHintLabel.AutoSize = True
        commandHintLabel.Font = New Font("Segoe UI", 9F)
        commandHintLabel.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        commandHintLabel.Location = New Point(22, 22)
        commandHintLabel.Name = "commandHintLabel"
        commandHintLabel.Size = New Size(518, 20)
        commandHintLabel.TabIndex = 0
        commandHintLabel.Text = "Mission buttons use MQTT first, with LoRa fallback when MQTT is unavailable."
        ' 
        ' consoleTitle
        ' 
        consoleTitle.AutoSize = True
        consoleTitle.Dock = DockStyle.Top
        consoleTitle.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        consoleTitle.ForeColor = Color.FromArgb(CByte(150), CByte(165), CByte(180))
        consoleTitle.Location = New Point(18, 8)
        consoleTitle.Name = "consoleTitle"
        consoleTitle.Size = New Size(238, 20)
        consoleTitle.TabIndex = 0
        consoleTitle.Text = "COMMUNICATION / SYSTEM LOG"
        ' 
        ' observationLayout
        ' 
        observationLayout.Location = New Point(0, 0)
        observationLayout.Name = "observationLayout"
        observationLayout.Size = New Size(200, 100)
        observationLayout.TabIndex = 0
        ' 
        ' centerLayout
        ' 
        centerLayout.Location = New Point(0, 0)
        centerLayout.Name = "centerLayout"
        centerLayout.Size = New Size(200, 100)
        centerLayout.TabIndex = 0
        ' 
        ' spectrumGroup
        ' 
        spectrumGroup.Location = New Point(0, 0)
        spectrumGroup.Name = "spectrumGroup"
        spectrumGroup.Size = New Size(200, 100)
        spectrumGroup.TabIndex = 0
        spectrumGroup.TabStop = False
        ' 
        ' loraModeLabel
        ' 
        loraModeLabel.Location = New Point(0, 0)
        loraModeLabel.Name = "loraModeLabel"
        loraModeLabel.Size = New Size(100, 23)
        loraModeLabel.TabIndex = 0
        ' 
        ' mqttModeLabel
        ' 
        mqttModeLabel.Location = New Point(0, 0)
        mqttModeLabel.Name = "mqttModeLabel"
        mqttModeLabel.Size = New Size(100, 23)
        mqttModeLabel.TabIndex = 0
        ' 
        ' accelStatusLabel
        ' 
        accelStatusLabel.Location = New Point(0, 0)
        accelStatusLabel.Name = "accelStatusLabel"
        accelStatusLabel.Size = New Size(100, 23)
        accelStatusLabel.TabIndex = 0
        ' 
        ' audioModeLabel
        ' 
        audioModeLabel.Location = New Point(0, 0)
        audioModeLabel.Name = "audioModeLabel"
        audioModeLabel.Size = New Size(100, 23)
        audioModeLabel.TabIndex = 0
        ' 
        ' audioPublicButton
        ' 
        audioPublicButton.Location = New Point(0, 0)
        audioPublicButton.Name = "audioPublicButton"
        audioPublicButton.Size = New Size(75, 23)
        audioPublicButton.TabIndex = 0
        ' 
        ' audioPrivateButton
        ' 
        audioPrivateButton.Location = New Point(0, 0)
        audioPrivateButton.Name = "audioPrivateButton"
        audioPrivateButton.Size = New Size(75, 23)
        audioPrivateButton.TabIndex = 0
        ' 
        ' liveCardsPanel
        ' 
        liveCardsPanel.Location = New Point(0, 0)
        liveCardsPanel.Name = "liveCardsPanel"
        liveCardsPanel.Size = New Size(200, 100)
        liveCardsPanel.TabIndex = 0
        ' 
        ' senTempValue
        ' 
        senTempValue.Location = New Point(0, 0)
        senTempValue.Name = "senTempValue"
        senTempValue.Size = New Size(100, 23)
        senTempValue.TabIndex = 0
        ' 
        ' bmpTempValue
        ' 
        bmpTempValue.Location = New Point(0, 0)
        bmpTempValue.Name = "bmpTempValue"
        bmpTempValue.Size = New Size(100, 23)
        bmpTempValue.TabIndex = 0
        ' 
        ' shtTempValue
        ' 
        shtTempValue.Location = New Point(0, 0)
        shtTempValue.Name = "shtTempValue"
        shtTempValue.Size = New Size(100, 23)
        shtTempValue.TabIndex = 0
        ' 
        ' humidityValue
        ' 
        humidityValue.Location = New Point(0, 0)
        humidityValue.Name = "humidityValue"
        humidityValue.Size = New Size(100, 23)
        humidityValue.TabIndex = 0
        ' 
        ' pressureValue
        ' 
        pressureValue.Location = New Point(0, 0)
        pressureValue.Name = "pressureValue"
        pressureValue.Size = New Size(100, 23)
        pressureValue.TabIndex = 0
        ' 
        ' altitudeValue
        ' 
        altitudeValue.Location = New Point(0, 0)
        altitudeValue.Name = "altitudeValue"
        altitudeValue.Size = New Size(100, 23)
        altitudeValue.TabIndex = 0
        ' 
        ' co2Value
        ' 
        co2Value.Location = New Point(0, 0)
        co2Value.Name = "co2Value"
        co2Value.Size = New Size(100, 23)
        co2Value.TabIndex = 0
        ' 
        ' vocValue
        ' 
        vocValue.Location = New Point(0, 0)
        vocValue.Name = "vocValue"
        vocValue.Size = New Size(100, 23)
        vocValue.TabIndex = 0
        ' 
        ' pmValue
        ' 
        pmValue.Location = New Point(0, 0)
        pmValue.Name = "pmValue"
        pmValue.Size = New Size(100, 23)
        pmValue.TabIndex = 0
        ' 
        ' accelValue
        ' 
        accelValue.Location = New Point(0, 0)
        accelValue.Name = "accelValue"
        accelValue.Size = New Size(100, 23)
        accelValue.TabIndex = 0
        ' 
        ' audioValue
        ' 
        audioValue.Location = New Point(0, 0)
        audioValue.Name = "audioValue"
        audioValue.Size = New Size(100, 23)
        audioValue.TabIndex = 0
        ' 
        ' gpsValue
        ' 
        gpsValue.Location = New Point(0, 0)
        gpsValue.Name = "gpsValue"
        gpsValue.Size = New Size(100, 23)
        gpsValue.TabIndex = 0
        ' 
        ' Press3
        ' 
        Press3.Location = New Point(0, 0)
        Press3.Name = "Press3"
        Press3.Size = New Size(100, 23)
        Press3.TabIndex = 0
        Press3.Visible = False
        ' 
        ' Label1
        ' 
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(100, 23)
        Label1.TabIndex = 0
        Label1.Visible = False
        ' 
        ' ErmisMonitorForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(242), CByte(245), CByte(249))
        ClientSize = New Size(1721, 900)
        Controls.Add(mainLayout)
        Font = New Font("Segoe UI", 9F)
        MinimumSize = New Size(1180, 760)
        Name = "ErmisMonitorForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ERMIS II | Telemetry Control Center"
        mainLayout.ResumeLayout(False)
        topArea.ResumeLayout(False)
        connectionPanel.ResumeLayout(False)
        connectionPanel.PerformLayout()
        CType(baudBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(slaveBox, System.ComponentModel.ISupportInitialize).EndInit()
        headerPanel.ResumeLayout(False)
        headerPanel.PerformLayout()
        missionGroup.ResumeLayout(False)
        missionGroup.PerformLayout()
        dashboardPanel.ResumeLayout(False)
        contentLayout.ResumeLayout(False)
        trendGroup.ResumeLayout(False)
        graphsLayout.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        rightLayout.ResumeLayout(False)
        rightStatusTabs.ResumeLayout(False)
        gpsTab.ResumeLayout(False)
        GPSBox.ResumeLayout(False)
        GPSBox.PerformLayout()
        statusTab.ResumeLayout(False)
        statusGroup.ResumeLayout(False)
        bufferTab.ResumeLayout(False)
        bufferGroup.ResumeLayout(False)
        consolePanel.ResumeLayout(False)
        bottomTabs.ResumeLayout(False)
        logTab.ResumeLayout(False)
        settingsTab.ResumeLayout(False)
        settingsTab.PerformLayout()
        commandsTab.ResumeLayout(False)
        commandsTab.PerformLayout()
        ResumeLayout(False)

    End Sub

End Class



