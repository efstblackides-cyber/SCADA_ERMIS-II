Option Explicit On
Option Strict On
Option Infer On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.ComponentModel

Friend Class TelemetryTrendControl
    Inherits Control

    Public Enum TrendDisplayMode
        AllSignals
        Environment
        Motion
        Audio
    End Enum

    Private NotInheritable Class TrendPoint
        Public Property TimestampUtc As DateTime
        Public Property Co2Ppm As Double?
        Public Property SenTemperatureC As Double?
        Public Property Pm25 As Double?
        Public Property AccelTotalG As Double?
        Public Property AudioDbfs As Double?
    End Class

    Private ReadOnly _points As New List(Of TrendPoint)()
    Private ReadOnly _window As TimeSpan = TimeSpan.FromMinutes(10)
    Private _title As String = "10 min live trends"
    Private _displayMode As TrendDisplayMode = TrendDisplayMode.AllSignals

    <Browsable(True)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    <DefaultValue("10 min live trends")>
    Public Property ChartTitle As String
        Get
            Return _title
        End Get
        Set(value As String)
            _title = If(String.IsNullOrWhiteSpace(value), "10 min live trends", value)
            Invalidate()
        End Set
    End Property

    <Browsable(True)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
    <DefaultValue(GetType(TrendDisplayMode), "AllSignals")>
    Public Property DisplayMode As TrendDisplayMode
        Get
            Return _displayMode
        End Get
        Set(value As TrendDisplayMode)
            _displayMode = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        DoubleBuffered = True
        ResizeRedraw = True
        BackColor = Color.White
        MinimumSize = New Size(220, 110)
    End Sub

    Public Sub AddTelemetry(record As TelemetryRecord)

        If record Is Nothing Then
            Return
        End If

        Dim point As New TrendPoint With {
            .TimestampUtc = DateTime.UtcNow
        }

        If (record.ValidFlags And ValidFlags.Sen66) = ValidFlags.Sen66 Then
            point.Co2Ppm = record.SenCo2
            point.SenTemperatureC = record.SenTemperature
            point.Pm25 = record.SenPm25
        End If

        If record.HasAccel Then
            point.AccelTotalG = record.AccelTotalG
        End If

        If record.HasAcoustic Then
            point.AudioDbfs = record.AcousticLevelDbfs
        End If

        _points.Add(point)
        TrimOldPoints()
        Invalidate()

    End Sub

    Private Sub TrimOldPoints()

        Dim cutoff As DateTime =
            DateTime.UtcNow - _window

        _points.RemoveAll(
            Function(point) point.TimestampUtc < cutoff)

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(Color.White)

        Dim plot As New Rectangle(
            52,
            28,
            Math.Max(1, ClientSize.Width - 68),
            Math.Max(1, ClientSize.Height - 58))

        Using gridPen As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
            For i As Integer = 0 To 4
                Dim y As Single =
                    CSng(plot.Top + i * plot.Height / 4.0)
                e.Graphics.DrawLine(
                    gridPen,
                    plot.Left,
                    y,
                    plot.Right,
                    y)
            Next
        End Using

        Using axisPen As New Pen(Color.FromArgb(148, 163, 184), 1.0F)
            e.Graphics.DrawRectangle(axisPen, plot)
        End Using

        Using titleFont As New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
            Using textBrush As New SolidBrush(Color.FromArgb(31, 41, 55))
                e.Graphics.DrawString(
                    _title,
                    titleFont,
                    textBrush,
                    New PointF(12.0F, 5.0F))
            End Using
        End Using

        Dim legendIndex As Integer = 0

        If _displayMode = TrendDisplayMode.AllSignals OrElse
           _displayMode = TrendDisplayMode.Environment Then

            DrawSeries(
                e.Graphics,
                plot,
                Function(point) point.Co2Ppm,
                350.0,
                1200.0,
                Color.FromArgb(0, 102, 179),
                "CO2",
                legendIndex)
            legendIndex += 1

            DrawSeries(
                e.Graphics,
                plot,
                Function(point) point.SenTemperatureC,
                0.0,
                60.0,
                Color.FromArgb(234, 88, 12),
                "Temp",
                legendIndex)
            legendIndex += 1

            DrawSeries(
                e.Graphics,
                plot,
                Function(point) point.Pm25,
                0.0,
                100.0,
                Color.FromArgb(22, 163, 74),
                "PM2.5",
                legendIndex)
            legendIndex += 1

        End If

        If _displayMode = TrendDisplayMode.AllSignals OrElse
           _displayMode = TrendDisplayMode.Motion Then

            DrawSeries(
                e.Graphics,
                plot,
                Function(point) point.AccelTotalG,
                0.0,
                6.0,
                Color.FromArgb(147, 51, 234),
                "Accel",
                legendIndex)
            legendIndex += 1

        End If

        If _displayMode = TrendDisplayMode.AllSignals OrElse
           _displayMode = TrendDisplayMode.Audio Then

            DrawSeries(
                e.Graphics,
                plot,
                Function(point) point.AudioDbfs,
                -120.0,
                0.0,
                Color.FromArgb(220, 38, 38),
                "Audio",
                legendIndex)

        End If

        Using labelFont As New Font("Segoe UI", 7.5F)
            Using textBrush As New SolidBrush(Color.FromArgb(100, 116, 139))
                e.Graphics.DrawString("-10 min", labelFont, textBrush, plot.Left - 4, plot.Bottom + 6)
                e.Graphics.DrawString("now", labelFont, textBrush, plot.Right - 26, plot.Bottom + 6)
            End Using
        End Using

        If _points.Count = 0 Then
            Using textBrush As New SolidBrush(Color.FromArgb(100, 116, 139))
                e.Graphics.DrawString(
                    "Waiting for telemetry...",
                    Font,
                    textBrush,
                    New PointF(plot.Left + 10, plot.Top + 12))
            End Using
        End If

    End Sub

    Private Sub DrawSeries(
        graphics As Graphics,
        plot As Rectangle,
        selector As Func(Of TrendPoint, Double?),
        minValue As Double,
        maxValue As Double,
        color As Color,
        label As String,
        legendIndex As Integer)

        Dim nowUtc As DateTime = DateTime.UtcNow
        Dim points As New List(Of PointF)()

        For Each item As TrendPoint In _points
            Dim value As Double? = selector(item)

            If Not value.HasValue Then
                Continue For
            End If

            Dim ageSeconds As Double =
                (nowUtc - item.TimestampUtc).TotalSeconds

            Dim x As Single =
                CSng(plot.Right - (ageSeconds / _window.TotalSeconds) * plot.Width)

            Dim normalized As Double =
                (value.Value - minValue) / (maxValue - minValue)

            normalized =
                Math.Max(0.0, Math.Min(1.0, normalized))

            Dim y As Single =
                CSng(plot.Bottom - normalized * plot.Height)

            points.Add(New PointF(x, y))
        Next

        If points.Count >= 2 Then
            Using linePen As New Pen(color, 2.0F)
                graphics.DrawLines(linePen, points.ToArray())
            End Using
        End If

        Using labelFont As New Font("Segoe UI", 7.5F, FontStyle.Bold)
            Using textBrush As New SolidBrush(color)
                graphics.DrawString(
                    label,
                    labelFont,
                    textBrush,
                    New PointF(
                        plot.Left + 6 + legendIndex * 54,
                        plot.Top + 6))
            End Using
        End Using

    End Sub

End Class
