Module ModuloTabelas
    Dim SQL As String = ""
    Public Sub TABLE_TRANSAC()
        SQL = "IF NOT EXISTS (SELECT * FROM sys.tables " &
        " WHERE name = N'TRANSAC' AND type = 'U')" &
        " CREATE TABLE [dbo].[TRANSAC](" &
        "[Id_Transacao] [Int] IDENTITY(1,1) PRIMARY KEY ," &
        "[Numero_Cartao] [numeric] (16,0) ," &
        "[Valor_Transacao] [numeric](18, 2) ," &
        "[Data_Transacao] [datetime] ," &
        "[Descricao] [varchar](255) ," &
        "[Status_Transacao] [varchar](10) " &
        ")"

        If AbrirConexao(SQL) = True Then
            ObjCMD.CommandType = CommandType.Text
        Else
            Exit Sub
        End If
        Dim Reader = ObjCMD.executeNonQuery()
        ObjConexao.Close()
    End Sub
End Module
