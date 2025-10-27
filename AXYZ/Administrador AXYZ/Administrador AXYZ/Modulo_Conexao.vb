Imports System.Data
Imports System.IO
Imports System.Text
Imports System.Data.SqlClient
''Imports System.Net.Sockets
''Imports System.Text.RegularExpressions
''Imports System.Configuration
Module Modulo_Conexao
    Public ObjConexao 'As OleDb.OleDbConnection
    Public ObjCMD
    Public ObjMyDA
    Public ObjMyBuilder
    Public P_USER As String = "sa"
    Public P_PASSWORD As String = "teamsistemas"
    Public P_DATABASE As String = "DBAXYZ"
    Public P_INSTANCIA As String = ""
    Public P_Server As String = "localhost"
    Public P_STRINGCONEXAO As String
    Dim iConexao As Boolean = False
    Public Function AbrirConexao(SQL As String) As Boolean
        AbrirConexao = False
        Try
            ObjConexao = New SqlClient.SqlConnection(P_STRINGCONEXAO)
            If ObjConexao.State = ConnectionState.Open Then
                ObjConexao.Close()
            End If
            Call ObjConexao.Open()
            ObjCMD = New SqlCommand(SQL, ObjConexao)
            ObjMyDA = New SqlDataAdapter(ObjCMD)
            ObjMyBuilder = New SqlCommandBuilder(ObjMyDA)
            AbrirConexao = True
        Catch ex As Exception
            MessageBox.Show("Erro ao conectar-se ao banco " & P_DATABASE & vbCrLf & P_Server & vbCrLf & ex.Message, "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub conecta_bancoSQL()
        'Dim stringconexao = "Data Source=" & Trim(frmParamPrincipal.txtServidor.Text)
        'If frmParamPrincipal.txtInstancia.Text <> "" Then
        '    stringconexao = stringconexao & "\" & Trim(frmParamPrincipal.txtInstancia.Text)
        'End If
        'stringconexao = stringconexao & ";Initial Catalog=" & Trim(frmParamPrincipal.txtDataSource.Text) & _
        '";User ID=" & Trim(frmParamPrincipal.txtUserID.Text) & _
        '";Password=" & Trim(frmParamPrincipal.txtPassword.Text)

        P_STRINGCONEXAO = "Data Source=" & Trim(P_Server)
        If P_INSTANCIA <> "" Then
            P_STRINGCONEXAO = P_STRINGCONEXAO & "\" & Trim(P_INSTANCIA)
        End If
        P_STRINGCONEXAO = P_STRINGCONEXAO & ";Initial Catalog=" & Trim(P_DATABASE) & _
        ";User ID=" & Trim(P_USER) & _
        ";Password=" & Trim(P_PASSWORD)

        Dim conn As New SqlClient.SqlConnection(P_STRINGCONEXAO)

        Try
            If conn.State = ConnectionState.Open Then
                conn.Close()
            Else
                conn.Open()
                iConexao = True
            End If
        Catch ex As Exception ' catches any error
            ''"Data Source=localhost;Initial Catalog=dupeducarmo;User ID=sa;Password=teamsistemas"
            iConexao = False
            MessageBox.Show(ex.Message.ToString() & vbCrLf & vbCrLf & "Verifique as configurações e tente novamente!", "Erro de Conexão com SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End

        End Try
        ''Verificar o idioma do SQLServer e alterar o formato da DATA
        FU_LANGUAGE()
    End Sub
    Public Sub Gravar_Log(sNomeArquivoLOG As String, sTransac As String, sDataHoraTransac As String, sNumCartao As String, dValor As Double, sErro As String)

        Dim objWriter As New System.IO.StreamWriter(sNomeArquivoLOG, True)
        Try
            objWriter.WriteLine(Now.ToString & ";" & Fu_Zeros(sTransac, 16) & ";" & sDataHoraTransac & ";" & Fu_Brancos(sNumCartao, 16) & ";" & Fu_Brancos(Fu_ValorSQL(dValor.ToString), 16) & ";" & sErro)
        Catch ex As Exception

        End Try
        objWriter.Close()
    End Sub
End Module
