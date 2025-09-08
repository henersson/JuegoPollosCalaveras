Public Class Juego
    ' Propiedades constantes del tablero
    Public ReadOnly Property N As Integer = 5
    Public ReadOnly Property MinCalaveras As Integer = 13
    Public ReadOnly Property MaxCalaveras As Integer = 24
    
    ' Estado actual del juego
    Public Property Minas As Integer(,)          ' 0 = pollo, 1 = calavera
    Public Property Usada As Boolean(,)          ' True si celda ya seleccionada
    Public Property K As Integer                 ' cantidad de calaveras
    Public Property Seguros As Integer           ' celdas seguras (sin calaveras)
    Public Property MultiplicadorPaso As Double  ' ganancia por acierto
    
    Private rnd As New Random()
    
    ' Inicializa una nueva ronda con K calaveras
    Public Sub Iniciar(kCalaveras As Integer)
        ' Validar rango de calaveras
        If kCalaveras < MinCalaveras Then kCalaveras = MinCalaveras
        If kCalaveras > MaxCalaveras Then kCalaveras = MaxCalaveras
        Me.K = kCalaveras
        
        ' Reiniciar matrices del tablero
        ReDim Minas(N - 1, N - 1)
        ReDim Usada(N - 1, N - 1)
        
        ' Distribuir calaveras aleatoriamente
        Dim total = N * N
        Dim puestas = 0
        While puestas < K
            Dim f = rnd.Next(0, N)
            Dim c = rnd.Next(0, N)
            If Minas(f, c) = 0 Then  ' Si posicion vacia
                Minas(f, c) = 1      ' Colocar calavera
                puestas += 1
            End If
        End While
        
        ' Calcular multiplicador basado en probabilidad
        Seguros = total - K
        If Seguros < 1 Then Seguros = 1
        Dim paso As Double = total / CDbl(Seguros)
        MultiplicadorPaso = Math.Round(paso, 2)
    End Sub
    
    ' Obtener contenido de una celda (0=pollo, 1=calavera)
    Public Function Valor(f As Integer, c As Integer) As Integer
        Return Minas(f, c)
    End Function
    
    ' Verificar si una celda ya fue seleccionada
    Public Function EstaUsada(f As Integer, c As Integer) As Boolean
        Return Usada(f, c)
    End Function
    
    ' Marcar celda como seleccionada
    Public Sub MarcarUsada(f As Integer, c As Integer)
        Usada(f, c) = True
    End Sub
    
    ' Verificar si una celda contiene calavera
    Public Function EsMina(f As Integer, c As Integer) As Boolean
        Return Minas(f, c) = 1
    End Function
End Class
