Imports System
Imports System.Windows.Forms

Public Class Form1
    ' Instancia de la logica del juego
    Private juego As New Juego()
    
    ' Controles de la barra superior
    Private header As FlowLayoutPanel
    Private lblTitulo As Label
    Private lblApuesta As Label
    Private nudApuesta As NumericUpDown
    Private lblCalaveras As Label
    Private cboCalaveras As ComboBox
    Private lblPaso As Label
    Private lblAcumulado As Label
    Private btnIniciar As Button
    Private btnRetirar As Button
    Private btnNueva As Button
    
    ' Tablero del juego
    Private tl As TableLayoutPanel
    
    ' Estado de la interfaz
    Private acumulado As Decimal = 0D
    Private rondaActiva As Boolean = False
    Private huboAcierto As Boolean = False  ' Habilita boton Retirar
    
    ' Constructor del formulario
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarVentana()
        ConstruirHeader()
        ConstruirTablero()
        PrepararUIInicial()
    End Sub
    
    ' Configuracion inicial de la ventana
    Private Sub ConfigurarVentana()
        Me.Text = "Busca el Pollo - Multiplica tu dinero"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MinimumSize = New Drawing.Size(720, 700)
        Me.Width = 900
        Me.Height = 720
    End Sub
    
    ' Construir barra superior con controles
    Private Sub ConstruirHeader()
        header = New FlowLayoutPanel() With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .WrapContents = True,
            .Padding = New Padding(10),
            .FlowDirection = FlowDirection.LeftToRight
        }
        
        ' Titulo del juego
        lblTitulo = New Label() With {
            .AutoSize = True,
            .Text = "Busca el Pollo - Multiplica tu dinero",
            .Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold),
            .Margin = New Padding(0, 0, 20, 6)
        }
        
        ' Campo de apuesta
        lblApuesta = New Label() With {.AutoSize = True, .Text = "Apuesta (COP):", .Margin = New Padding(0, 6, 6, 6)}
        nudApuesta = New NumericUpDown() With {
            .Minimum = 1000, .Maximum = 100000000, .Increment = 1000,
            .Value = 15000, .Width = 120, .ThousandsSeparator = True,
            .Margin = New Padding(0, 2, 20, 2)
        }
        
        ' Selector de calaveras
        lblCalaveras = New Label() With {.AutoSize = True, .Text = "Calaveras:", .Margin = New Padding(0, 6, 6, 6)}
        cboCalaveras = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Width = 90,
            .Margin = New Padding(0, 2, 20, 2)
        }
        
        ' Etiquetas informativas
        lblPaso = New Label() With {.AutoSize = True, .Text = "Paso: x0,00", .Margin = New Padding(0, 6, 20, 6)}
        lblAcumulado = New Label() With {.AutoSize = True, .Text = "Acumulado: $0", .Margin = New Padding(0, 6, 20, 6)}
        
        ' Botones de accion
        btnIniciar = New Button() With {.Text = "Iniciar", .AutoSize = True, .MinimumSize = New Drawing.Size(100, 0), .Margin = New Padding(0, 2, 8, 2)}
        AddHandler btnIniciar.Click, AddressOf IniciarRonda
        
        btnRetirar = New Button() With {.Text = "Retirar", .AutoSize = True, .MinimumSize = New Drawing.Size(100, 0), .Enabled = False, .Margin = New Padding(0, 2, 8, 2)}
        AddHandler btnRetirar.Click, AddressOf Retirar
        
        btnNueva = New Button() With {.Text = "Nueva ronda", .AutoSize = True, .MinimumSize = New Drawing.Size(120, 0), .Enabled = False, .Margin = New Padding(0, 2, 8, 2)}
        AddHandler btnNueva.Click, AddressOf NuevaRonda
        
        ' Agregar todos los controles al header
        header.Controls.AddRange({lblTitulo, lblApuesta, nudApuesta, lblCalaveras, cboCalaveras, lblPaso, lblAcumulado, btnIniciar, btnRetirar, btnNueva})
        Controls.Add(header)
    End Sub
    
    ' Construir tablero de juego 5x5
    Private Sub ConstruirTablero()
        If tl IsNot Nothing Then
            Controls.Remove(tl)
            tl.Dispose()
        End If
        
        tl = New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(10),
            .Margin = New Padding(10),
            .ColumnCount = juego.N,
            .RowCount = juego.N,
            .GrowStyle = TableLayoutPanelGrowStyle.FixedSize
        }
        
        ' Configurar columnas y filas proporcionales
        tl.ColumnStyles.Clear()
        tl.RowStyles.Clear()
        For i = 0 To juego.N - 1
            tl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F / juego.N))
            tl.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F / juego.N))
        Next
        
        ' Crear botones para cada celda
        For i = 0 To juego.N - 1
            For j = 0 To juego.N - 1
                Dim btn As New Button() With {
                    .Dock = DockStyle.Fill,
                    .Text = "",
                    .Tag = (i << 8) Or j,  ' Codificar posicion en Tag
                    .Font = New Drawing.Font("Segoe UI Emoji", 18, Drawing.FontStyle.Bold),
                    .Enabled = False
                }
                AddHandler btn.Click, AddressOf OnCellClick
                tl.Controls.Add(btn, j, i)
            Next
        Next
        
        Controls.Add(tl)
        tl.BringToFront()
    End Sub
    
    ' Preparar interfaz para nueva partida
    Private Sub PrepararUIInicial()
        ' Llenar combo con opciones de calaveras
        cboCalaveras.Items.Clear()
        For k = juego.MinCalaveras To juego.MaxCalaveras
            cboCalaveras.Items.Add(k.ToString())
        Next
        cboCalaveras.SelectedIndex = 0
        
        ' Resetear estado visual
        ActualizarEtiquetas(0.0, 0D)
        nudApuesta.Enabled = True
        cboCalaveras.Enabled = True
    End Sub
    
    ' Evento: Iniciar nueva ronda
    Private Sub IniciarRonda(sender As Object, e As EventArgs)
        Dim k As Integer = Integer.Parse(CStr(cboCalaveras.SelectedItem))
        
        ' Inicializar juego con logica
        juego.Iniciar(k)
        acumulado = nudApuesta.Value
        huboAcierto = False
        
        ' Limpiar y habilitar tablero
        For Each ctl As Control In tl.Controls
            Dim b = TryCast(ctl, Button)
            If b IsNot Nothing Then
                b.Text = ""
                b.Enabled = True
            End If
        Next
        
        ' Bloquear controles de configuracion
        nudApuesta.Enabled = False
        cboCalaveras.Enabled = False
        
        ' Actualizar estado de botones
        ActualizarEtiquetas(juego.MultiplicadorPaso, acumulado)
        btnIniciar.Enabled = False
        btnRetirar.Enabled = False  ' Solo se habilita tras primer acierto
        btnNueva.Enabled = False
        rondaActiva = True
    End Sub
    
    ' Evento: Click en celda del tablero
    Private Sub OnCellClick(sender As Object, e As EventArgs)
        Dim btn = DirectCast(sender, Button)
        
        If Not rondaActiva Then
            MessageBox.Show("Primero presione Iniciar.")
            Return
        End If
        
        ' Decodificar posicion del Tag
        Dim tag As Integer = CInt(btn.Tag)
        Dim f = tag >> 8
        Dim c = tag And &HFF
        
        ' Validar que celda no este usada
        If juego.EstaUsada(f, c) Then
            MessageBox.Show("Esa posicion ya fue usada.")
            Return
        End If
        
        ' Procesar seleccion usando logica del juego
        Dim esMina As Boolean = juego.EsMina(f, c)
        juego.MarcarUsada(f, c)
        
        If esMina Then
            ' Calavera encontrada - fin del juego
            btn.Text = "💀"
            acumulado = 0D
            RevelarTodo()
            Finalizar(perdio:=True)
        Else
            ' Pollo encontrado - multiplicar acumulado
            btn.Text = "🐔"
            acumulado = Decimal.Multiply(acumulado, CDec(juego.MultiplicadorPaso))
            ActualizarEtiquetas(juego.MultiplicadorPaso, acumulado)
            
            ' Habilitar boton Retirar tras primer acierto
            If Not huboAcierto Then
                huboAcierto = True
                btnRetirar.Enabled = True
            End If
        End If
        
        btn.Enabled = False
    End Sub
    
    ' Evento: Retirar ganancias
    Private Sub Retirar(sender As Object, e As EventArgs)
        If Not rondaActiva Then
            MessageBox.Show("Primero presione Iniciar.")
            Return
        End If
        If Not huboAcierto Then
            MessageBox.Show("Primero debe acertar al menos un pollo.")
            Return
        End If
        
        RevelarTodo()
        Finalizar(perdio:=False)
        MessageBox.Show("Retiro exitoso. Total: $" & acumulado.ToString("N0"))
    End Sub
    
    ' Finalizar ronda actual
    Private Sub Finalizar(perdio As Boolean)
        rondaActiva = False
        
        ' Deshabilitar tablero
        For Each ctl As Control In tl.Controls
            Dim b = TryCast(ctl, Button)
            If b IsNot Nothing Then b.Enabled = False
        Next
        
        ' Actualizar estado de botones
        btnRetirar.Enabled = False
        btnIniciar.Enabled = True
        btnNueva.Enabled = True
        
        ' Habilitar controles de configuracion
        nudApuesta.Enabled = True
        cboCalaveras.Enabled = True
        
        If perdio Then lblAcumulado.Text = "Acumulado: $0"
    End Sub
    
    ' Mostrar todo el contenido del tablero
    Private Sub RevelarTodo()
        For Each ctl As Control In tl.Controls
            Dim b = TryCast(ctl, Button)
            If b IsNot Nothing Then
                Dim tag As Integer = CInt(b.Tag)
                Dim i = tag >> 8
                Dim j = tag And &HFF
                Dim v = juego.Valor(i, j)
                If b.Text = "" Then
                    b.Text = If(v = 1, "💀", "🐔")
                End If
                b.Enabled = False
            End If
        Next
    End Sub
    
    ' Actualizar etiquetas informativas
    Private Sub ActualizarEtiquetas(paso As Double, acum As Decimal)
        lblPaso.Text = "Paso: x" & paso.ToString("0.00")
        lblAcumulado.Text = "Acumulado: $" & acum.ToString("N0")
    End Sub
    
    ' Evento: Preparar nueva ronda
    Private Sub NuevaRonda(sender As Object, e As EventArgs)
        ' Limpiar tablero
        For Each ctl As Control In tl.Controls
            Dim b = TryCast(ctl, Button)
            If b IsNot Nothing Then
                b.Text = ""
                b.Enabled = False
            End If
        Next
        
        ' Resetear estado
        acumulado = 0D
        huboAcierto = False
        ActualizarEtiquetas(0.0, 0D)
        
        ' Habilitar controles iniciales
        nudApuesta.Enabled = True
        cboCalaveras.Enabled = True
        btnNueva.Enabled = False
        btnRetirar.Enabled = False
        btnIniciar.Enabled = True
        rondaActiva = False
    End Sub
End Class