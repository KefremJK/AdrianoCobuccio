Imports Microsoft.Office.Interop
Public Class frmCadTransacoes
    Dim sCaminhoArq_LOG As String = Application.StartupPath & "\" & Fu_Zeros(Now.Year, 4) & Fu_Zeros(Now.Month, 4) & Fu_Zeros(Now.Day, 4) & ".log"
    Dim XcelApp As Excel._Application = CType(CreateObject("Excel.Application"), Excel._Application)
    Private Sub frmCadTransacoes_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        dtpDtTransacao.Format = DateTimePickerFormat.Custom
        dtpDtTransacao.CustomFormat = "dd-MM-yyyy HH:mm:ss"
        conecta_bancoSQL()

        TABLE_TRANSAC()
        AtuDGV()
        cmbPesquisa.SelectedIndex = 2
        txtIdTransacao.Enabled = False
    End Sub
    Private Sub AtuDGV()
        If cmbPesquisa.SelectedIndex < 0 Then
            cmbPesquisa.SelectedIndex = 2
            dtpDataIni.Value = Now.Date
            dtpDataFim.Value = Now.Date
        End If
        Dim sStatus As String = ""
        Dim SQL As String = "Select * from TRANSAC where "
        Dim sWhere As String = ""

        If cmbPesquisa.SelectedIndex = 2 Then
            sWhere = "DATA_TRANSACAO >= '" & DATASQLINI(dtpDataIni.Value.ToString) & "' And DATA_TRANSACAO <= '" & DATASQLFIM(dtpDataFim.Value.ToString) & "'"
        Else
            sWhere = cmbPesquisa.SelectedItem & " = " & Trim(txtPesquisa.Text)
        End If

        If rdTodas.Checked = True Then
            sStatus = ""
        ElseIf rdAprovadas.Checked = True Then
            sStatus = "Aprovada"
        ElseIf rdPendentes.Checked = True Then
            sStatus = "Pendente"
        ElseIf rdCanceladas.Checked = True Then
            sStatus = "Cancelada"
        End If
        If Trim(sStatus) <> "" Then
            sWhere = sWhere & " And Status_Transacao='" & sStatus & "'"
        End If

        If AbrirConexao(SQL & sWhere) = True Then
            ObjCMD.CommandType = CommandType.Text
        Else
            Exit Sub
        End If
        Dim myDataSet = New DataSet()
        ObjMyDA.Fill(myDataSet, "TRANSAC")
        dgvTransacoes.DataSource = myDataSet.Tables("TRANSAC").DefaultView
        ObjConexao.Close()
        dgvTransacoes.Refresh()
        dgvTransacoes.ClearSelection()
        Limpa()
    End Sub
    Private Sub btnConfirmar_Click(sender As System.Object, e As System.EventArgs) Handles btnConfirmar.Click
        Dim sMensagem As String = ""
        If cmbStatus.SelectedIndex < 0 Then
            MessageBox.Show("Selecione o Status da Transação")
            Exit Sub
        End If

        If Trim(txtIdTransacao.Text) = "" Then
            sMensagem = "Confirma lançamento da Transação?" & vbCrLf & vbCrLf & "Valor " & FormatCurrency(txtValor.Text)
        Else
            sMensagem = "Deseja alterar as informações da Transação? "
        End If

        If MessageBox.Show(sMensagem, "Gravar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            ConfirmarTransac()
        Else
            Exit Sub
        End If
        AtuDGV()
        Limpa()
    End Sub
    Private Sub Limpa()
        Dim Controles As Control
        For Each Controles In Me.grpTransac.Controls
            If TypeOf Controles Is TextBox Then
                Controles.Text = ""
            End If
        Next
        txtDescricao.Text = ""
        dtpDtTransacao.Value = Now
        cmbStatus.SelectedIndex = 1
        permissoes()
        txtNumCartao.Focus()
    End Sub
    Private Sub ConfirmarTransac()
        Dim SQL As String = ""

        If txtIdTransacao.Text = "" Then ''Inclusão de registro
            SQL = "Insert into TRANSAC (Numero_Cartao,Valor_Transacao,Data_Transacao,Descricao,Status_Transacao) " &
                "   Values(" & Trim(txtNumCartao.Text) & ",'" & Fu_ValorSQL(FormatNumber(txtValor.Text, 2)) & "','" & DATAHORASQL(dtpDtTransacao.Value.ToString) & "','" & Fu_ValorSQL(txtDescricao.Text) & "','" & cmbStatus.SelectedItem & "')"
        Else
            SQL = "Update TRANSAC set " &
                "Numero_Cartao=" & Trim(txtNumCartao.Text) & "," &
                "Valor_Transacao=" & "'" & Fu_ValorSQL(FormatNumber(txtValor.Text, 2)) & "'," &
                "Data_Transacao='" & DATAHORASQL(dtpDtTransacao.Value.ToString) & "'," &
                "Descricao='" & Trim(txtDescricao.Text) & "'," &
                "Status_Transacao='" & cmbStatus.SelectedItem & "'" &
                "Where Id_Transacao=" & Trim(txtIdTransacao.Text)
        End If

        Try
            If AbrirConexao(SQL) = True Then
                ObjCMD.CommandType = CommandType.Text
            Else
                Exit Sub
            End If
            Dim reader = ObjCMD.Executenonquery()
            ObjConexao.close()
            ObjConexao.dispose()
        Catch ex As Exception
            Gravar_Log(sCaminhoArq_LOG, txtIdTransacao.Text, Now.ToString, txtNumCartao.Text, FormatNumber(txtValor.Text, 2), ex.Message)
            MessageBox.Show(ex.Message, "Não foi possível ADICIONAR a trasação." & vbCrLf & "Verifique o LOG das transações: " & vbCrLf & sCaminhoArq_LOG, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub cmbPesquisa_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cmbPesquisa.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub cmbPesquisa_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbPesquisa.SelectedIndexChanged
        If cmbPesquisa.SelectedIndex = 0 Then
            txtPesquisa.Visible = True
            txtPesquisa.Enabled = True
            dtpDataFim.Visible = False
            dtpDataFim.Enabled = False
            dtpDataIni.Visible = False
            dtpDataIni.Enabled = False
            lblPeriodo.Enabled = False
            lblPeriodo.Visible = False
        ElseIf cmbPesquisa.SelectedIndex = 1 Then
            txtPesquisa.Visible = True
            txtPesquisa.Enabled = True
            dtpDataFim.Visible = False
            dtpDataFim.Enabled = False
            dtpDataIni.Visible = False
            dtpDataIni.Enabled = False
            lblPeriodo.Enabled = False
            lblPeriodo.Visible = False
            txtNumCartao.MaxLength = 16
        ElseIf cmbPesquisa.SelectedIndex = 2 Then
            txtPesquisa.Visible = False
            txtPesquisa.Enabled = False
            dtpDataFim.Visible = True
            dtpDataFim.Enabled = True
            dtpDataIni.Visible = True
            dtpDataIni.Enabled = True
            lblPeriodo.Enabled = True
            lblPeriodo.Visible = True
        End If
        txtPesquisa.Text = ""
    End Sub
    Private Sub txtValor_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtValor.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub txtValor_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtValor.Validating
        Dim currency As Decimal
        If txtValor.Text = "" Then Exit Sub
        If Not Decimal.TryParse(Me.txtValor.Text, Globalization.NumberStyles.Currency, Nothing, currency) Then
            With Me.txtValor
                .HideSelection = False
                .SelectAll()
                MessageBox.Show("Informe um valor válido", "Valor Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error)
                .HideSelection = True
            End With
            e.Cancel = True
        End If
    End Sub
    Private Sub txtNumCartao_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtNumCartao.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub txtNumCartao_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtNumCartao.Validating
        Dim Numerico As Long
        If txtNumCartao.Text = "" Then Exit Sub
        If Not Long.TryParse(Me.txtNumCartao.Text, Globalization.NumberStyles.Integer, Nothing, Numerico) Then
            With Me.txtNumCartao
                .HideSelection = False
                .SelectAll()
                MessageBox.Show("Informe um valor válido", "Valor Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error)
                .HideSelection = True
            End With
            e.Cancel = True
        End If
    End Sub
    Private Sub ExcluirTransacao(sIdTransac As String, sCartao As String, sValor As String)
        If MessageBox.Show("Deseja excluir a Transacao?  " & vbCrLf & "Num. Transação: " & sIdTransac & vbCrLf & "Num. Cartão:" & sCartao & vbCrLf & "Valor:" & FormatCurrency(sValor, 2), "Exclusão de Produto", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            Try
                Dim SQL As String = "delete from TRANSAC where Id_Transacao = " & Trim(sIdTransac)
                If AbrirConexao(SQL) = True Then
                    ObjCMD.CommandType = CommandType.Text
                Else
                    Exit Sub
                End If
                Dim reader = ObjCMD.ExecuteNonQuery()
                ObjConexao.Close()
            Catch ex As Exception
                Gravar_Log(sCaminhoArq_LOG, txtIdTransacao.Text, Now.ToString, txtNumCartao.Text, FormatNumber(txtValor.Text, 2), ex.Message)
                MessageBox.Show(ex.Message, "Não foi possível EXCLUIR a trasação." & vbCrLf & "Verifique o LOG das transações: " & vbCrLf & sCaminhoArq_LOG, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    Private Sub dtpDtTransacao_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDtTransacao.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub cmbStatus_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cmbStatus.KeyPress
        txtDescricao.Focus()
    End Sub
    Private Sub dtpDataIni_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDataIni.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub dtpDataFim_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles dtpDataFim.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub txtValor_LostFocus(sender As Object, e As System.EventArgs) Handles txtValor.LostFocus
        txtValor.Text = FormatNumber(txtValor.Text, 2)
    End Sub
    Private Sub btnConsulta_Click(sender As System.Object, e As System.EventArgs) Handles btnConsulta.Click
        AtuDGV()
    End Sub
    Private Sub btnExcluir_Click(sender As System.Object, e As System.EventArgs) Handles btnExcluir.Click
        ExcluirTransacao(txtIdTransacao.Text, txtNumCartao.Text, txtValor.Text)
        AtuDGV()
        Limpa()
    End Sub
    Private Sub ExportExcelTransacoes()
        Dim sTitulo As String = "Relatório de Transações "
        If cmbPesquisa.SelectedIndex = 2 Then
            sTitulo = sTitulo & "Período:" & vbCr & dtpDataIni.Value & " A " & dtpDataFim.Value
        Else
            sTitulo = sTitulo & cmbPesquisa.SelectedItem & txtPesquisa.Text
        End If
        If dgvTransacoes.Rows.Count > 0 Then
            Try
                XcelApp.Application.Workbooks.Add(Type.Missing)
                XcelApp.Cells(1, 5) = sTitulo
                XcelApp.Cells(1, 5).EntireRow.Font.Bold = True
                For i As Integer = 1 To dgvTransacoes.Columns.Count
                    XcelApp.Cells(3, i) = dgvTransacoes.Columns(i - 1).HeaderText
                Next
                '
                For i As Integer = 0 To dgvTransacoes.Rows.Count - 1
                    For j As Integer = 0 To dgvTransacoes.Columns.Count - 1
                        If j = 1 Then
                            Dim sNumCartao As String = Fu_Brancos(dgvTransacoes.Rows(i).Cells(j).Value.ToString, 16)
                            XcelApp.Cells(i + 4, j + 1).ColumnWidth = 16
                            XcelApp.Cells(i + 4, j + 1).NumberFormat = "@"
                            XcelApp.Cells(i + 4, j + 1) = Fu_Brancos(sNumCartao, 16)
                        Else
                            XcelApp.Cells(i + 4, j + 1) = Fu_Brancos(dgvTransacoes.Rows(i).Cells(j).Value(), dgvTransacoes.Rows(i).Cells(j).Value.ToString.Length)
                        End If
                        XcelApp.Cells(i + 4, j + 1).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter
                        XcelApp.Cells(i + 4, j + 1).VerticalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter
                    Next
                Next
                '
                XcelApp.Columns.AutoFit()
                '
                XcelApp.Visible = True
            Catch ex As Exception
                MessageBox.Show("Erro : " + ex.Message)
                XcelApp.Quit()
            End Try
        End If
    End Sub
    Private Sub dgvTransacoes_CellFormatting(sender As Object, e As System.Windows.Forms.DataGridViewCellFormattingEventArgs) Handles dgvTransacoes.CellFormatting
        If e.ColumnIndex = 0 AndAlso e.RowIndex <> -1 AndAlso e.Value IsNot Nothing Then
            If TypeOf e.Value Is Decimal Then
                Dim decimalValue As Decimal = CType(e.Value, Decimal)
                e.Value = decimalValue.ToString("F2")
                e.FormattingApplied = True
            End If
        End If
    End Sub
    Private Sub dgvTransacoes_SelectionChanged(sender As Object, e As System.EventArgs) Handles dgvTransacoes.SelectionChanged
        Dim i As Integer
        i = dgvTransacoes.CurrentRow.Index
        txtIdTransacao.Text = dgvTransacoes.Item("id_transacao", i).Value
        txtNumCartao.Text = dgvTransacoes.Item("Numero_Cartao", i).Value
        txtValor.Text = FormatNumber(dgvTransacoes.Item("Valor_Transacao", i).Value, 2)
        dtpDtTransacao.Value = dgvTransacoes.Item("Data_Transacao", i).Value
        txtDescricao.Text = dgvTransacoes.Item("Descricao", i).Value
        cmbStatus.SelectedItem = dgvTransacoes.Item("Status_transacao", i).Value
        permissoes()
        txtIdTransacao.Enabled = False
    End Sub
    Private Sub btnExcelProdutos_Click(sender As System.Object, e As System.EventArgs) Handles btnExcelProdutos.Click
        ExportExcelTransacoes()
    End Sub
    Private Sub btnNovo_Click(sender As System.Object, e As System.EventArgs) Handles btnNovo.Click
        Limpa()
    End Sub
    Private Sub permissoes()
        If cmbStatus.SelectedIndex = 0 Then
            grpTransac.Enabled = False
            grpDescricao.Enabled = False
            btnConfirmar.Enabled = False
        Else
            grpTransac.Enabled = True
            grpDescricao.Enabled = True
            btnConfirmar.Enabled = True
        End If
    End Sub
    Private Sub txtPesquisa_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtPesquisa.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            btnConsulta.PerformClick()
        End If
    End Sub
End Class
