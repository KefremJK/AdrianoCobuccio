Imports System.Data.SqlClient
Module Modulo_Validar
    Public PV_SQL_LANGUAGE As String
    Public Function DATASQL(Campo As String) As String
        Dim dData As String
        dData = Replace(Campo, "/", "", 1, -1)
        If PV_SQL_LANGUAGE = "us_english" Then
            dData = Mid(dData, 5, 4) + "-" + Mid(dData, 3, 2) + "-" + Mid(dData, 1, 2)
        Else
            dData = Mid(dData, 1, 2) + "-" + Mid(dData, 3, 2) + "-" + Mid(dData, 5, 4)
        End If

        If Campo = "" Then
            DATASQL = ""
        Else
            DATASQL = dData
        End If

    End Function
    Public Function DATASQLINI(Campo As String) As String
        Dim dData As String
        dData = Replace(Campo, "/", "", 1, -1)
        If PV_SQL_LANGUAGE = "us_english" Then
            dData = Mid(dData, 5, 4) + "-" + Mid(dData, 3, 2) + "-" + Mid(dData, 1, 2)
        Else
            dData = Mid(dData, 1, 2) + "-" + Mid(dData, 3, 2) + "-" + Mid(dData, 5, 4)
        End If
        DATASQLINI = dData + " 00:00"
    End Function
    Public Function DATASQLFIM(Campo As String) As String
        Dim dData As String
        dData = Replace(Campo, "/", "", 1, -1)
        If PV_SQL_LANGUAGE = "us_english" Then
            dData = Mid(dData, 5, 4) + "-" + Mid(dData, 3, 2) + "-" + Mid(dData, 1, 2)
        Else
            dData = Mid(dData, 1, 2) + "-" + Mid(dData, 3, 2) + "-" + Mid(dData, 5, 4)
        End If
        DATASQLFIM = dData + " 23:59:59"
    End Function
    Public Sub FU_LANGUAGE()
        Dim conn
        Dim cmd
        Dim SQL As String

        conn = New SqlClient.SqlConnection(P_STRINGCONEXAO)
        conn.Open()
        SQL = "SELECT @@language,  @@langid "
        cmd = New SqlCommand
        cmd.Connection = conn
        cmd.CommandText = SQL
        cmd.CommandType = CommandType.Text

        Dim reader As SqlDataReader = cmd.ExecuteReader()
        While reader.Read()
            PV_SQL_LANGUAGE = reader(0).ToString
        End While
        reader.Close()
        conn.Close()
    End Sub
    Public Function Fu_ValorSQL(Campo As String) As String
        If Campo = "" Then Campo = "0.00"
        Campo = Replace(Campo, "%", "", 1, -1)
        Campo = Replace(Campo, "R$", "", 1, -1)
        Campo = Replace(Campo, ".", "", 1, -1)
        Campo = Replace(Campo, ",", ".", 1, -1)
        Fu_ValorSQL = Campo
    End Function
    Public Function DATAHORASQL(Campo As String) As String
        Dim dData As String
        dData = Replace(Campo, "/", "", 1, -1)
        If PV_SQL_LANGUAGE = "us_english" Then
            dData = Mid(dData, 5, 4) + "-" + Mid(dData, 3, 2) + "-" + Mid(dData, 1, 2)
        Else
            dData = Mid(dData, 1, 2) + "-" + Mid(dData, 3, 2) + "-" + Mid(dData, 5, 4)
        End If
        DATAHORASQL = dData + " " + Fu_Zeros(Date.Now.Hour.ToString, 2) + ":" + Fu_Zeros(Date.Now.Minute.ToString, 2) + ":" + Fu_Zeros(Date.Now.Second.ToString, 2)
    End Function
    Public Function Fu_Zeros(Campo As String, Tamanho As Integer) As String
        If (Len(Campo)) < Tamanho Then
            Dim tam As Integer = Tamanho - (Len(Campo))
            For i As Integer = 1 To tam
                Campo = "0" + Campo
            Next
        End If
        Fu_Zeros = Campo
    End Function
    Public Function Fu_Brancos(Campo As String, Tamanho As Integer) As String
        If (Len(Campo)) < Tamanho Then
            Dim tam As Integer = Tamanho - (Len(Campo))

            For i As Integer = 1 To tam
                Campo &= " "
            Next
        Else
            Campo = Left(Campo, Tamanho)
        End If
        Fu_Brancos = Campo
    End Function
End Module
