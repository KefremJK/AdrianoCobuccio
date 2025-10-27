<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCadTransacoes
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.txtValor = New System.Windows.Forms.TextBox()
        Me.txtNumCartao = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtIdTransacao = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.grpConsulta = New System.Windows.Forms.GroupBox()
        Me.btnConsulta = New System.Windows.Forms.Button()
        Me.cmbPesquisa = New System.Windows.Forms.ComboBox()
        Me.rdCanceladas = New System.Windows.Forms.RadioButton()
        Me.rdPendentes = New System.Windows.Forms.RadioButton()
        Me.rdAprovadas = New System.Windows.Forms.RadioButton()
        Me.rdTodas = New System.Windows.Forms.RadioButton()
        Me.lblPeriodo = New System.Windows.Forms.Label()
        Me.dgvTransacoes = New System.Windows.Forms.DataGridView()
        Me.dtpDataFim = New System.Windows.Forms.DateTimePicker()
        Me.dtpDataIni = New System.Windows.Forms.DateTimePicker()
        Me.txtPesquisa = New System.Windows.Forms.TextBox()
        Me.txtDescricao = New System.Windows.Forms.TextBox()
        Me.dtpDtTransacao = New System.Windows.Forms.DateTimePicker()
        Me.grpDescricao = New System.Windows.Forms.GroupBox()
        Me.grpTransac = New System.Windows.Forms.GroupBox()
        Me.btnNovo = New System.Windows.Forms.Button()
        Me.btnExcelProdutos = New System.Windows.Forms.Button()
        Me.btnExcluir = New System.Windows.Forms.Button()
        Me.btnConfirmar = New System.Windows.Forms.Button()
        Me.grpConsulta.SuspendLayout()
        CType(Me.dgvTransacoes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpDescricao.SuspendLayout()
        Me.grpTransac.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtValor
        '
        Me.txtValor.Location = New System.Drawing.Point(114, 65)
        Me.txtValor.Name = "txtValor"
        Me.txtValor.Size = New System.Drawing.Size(110, 20)
        Me.txtValor.TabIndex = 3
        '
        'txtNumCartao
        '
        Me.txtNumCartao.Location = New System.Drawing.Point(114, 39)
        Me.txtNumCartao.MaxLength = 16
        Me.txtNumCartao.Name = "txtNumCartao"
        Me.txtNumCartao.Size = New System.Drawing.Size(110, 20)
        Me.txtNumCartao.TabIndex = 2
        Me.txtNumCartao.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(42, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 13)
        Me.Label1.TabIndex = 120
        Me.Label1.Text = "Num. Cartão:"
        '
        'txtIdTransacao
        '
        Me.txtIdTransacao.Location = New System.Drawing.Point(114, 13)
        Me.txtIdTransacao.MaxLength = 8
        Me.txtIdTransacao.Name = "txtIdTransacao"
        Me.txtIdTransacao.ReadOnly = True
        Me.txtIdTransacao.Size = New System.Drawing.Size(110, 20)
        Me.txtIdTransacao.TabIndex = 200
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(36, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 122
        Me.Label2.Text = "ID Transação:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(5, 68)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(103, 13)
        Me.Label3.TabIndex = 123
        Me.Label3.Text = "Valor da Transação:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(261, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(33, 13)
        Me.Label4.TabIndex = 124
        Me.Label4.Text = "Data:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(254, 46)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(40, 13)
        Me.Label5.TabIndex = 125
        Me.Label5.Text = "Status:"
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Aprovada", "Pendente", "Cancelada"})
        Me.cmbStatus.Location = New System.Drawing.Point(304, 42)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(137, 21)
        Me.cmbStatus.TabIndex = 5
        '
        'grpConsulta
        '
        Me.grpConsulta.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpConsulta.Controls.Add(Me.btnConsulta)
        Me.grpConsulta.Controls.Add(Me.cmbPesquisa)
        Me.grpConsulta.Controls.Add(Me.rdCanceladas)
        Me.grpConsulta.Controls.Add(Me.rdPendentes)
        Me.grpConsulta.Controls.Add(Me.rdAprovadas)
        Me.grpConsulta.Controls.Add(Me.rdTodas)
        Me.grpConsulta.Controls.Add(Me.lblPeriodo)
        Me.grpConsulta.Controls.Add(Me.dgvTransacoes)
        Me.grpConsulta.Controls.Add(Me.dtpDataFim)
        Me.grpConsulta.Controls.Add(Me.dtpDataIni)
        Me.grpConsulta.Controls.Add(Me.txtPesquisa)
        Me.grpConsulta.Location = New System.Drawing.Point(12, 259)
        Me.grpConsulta.Name = "grpConsulta"
        Me.grpConsulta.Size = New System.Drawing.Size(450, 357)
        Me.grpConsulta.TabIndex = 11
        Me.grpConsulta.TabStop = False
        Me.grpConsulta.Text = "Consulta Transações"
        '
        'btnConsulta
        '
        Me.btnConsulta.Image = Global.Administrador_AXYZ.My.Resources.Resources._7715_32x32
        Me.btnConsulta.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnConsulta.Location = New System.Drawing.Point(329, 14)
        Me.btnConsulta.Name = "btnConsulta"
        Me.btnConsulta.Size = New System.Drawing.Size(112, 50)
        Me.btnConsulta.TabIndex = 19
        Me.btnConsulta.Text = "Pesquisar"
        Me.btnConsulta.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnConsulta.UseVisualStyleBackColor = True
        '
        'cmbPesquisa
        '
        Me.cmbPesquisa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPesquisa.FormattingEnabled = True
        Me.cmbPesquisa.Items.AddRange(New Object() {"ID_Transacao", "Numero_Cartao", "Data_Transacao"})
        Me.cmbPesquisa.Location = New System.Drawing.Point(6, 19)
        Me.cmbPesquisa.Name = "cmbPesquisa"
        Me.cmbPesquisa.Size = New System.Drawing.Size(116, 21)
        Me.cmbPesquisa.TabIndex = 12
        '
        'rdCanceladas
        '
        Me.rdCanceladas.AutoSize = True
        Me.rdCanceladas.ForeColor = System.Drawing.Color.Black
        Me.rdCanceladas.Location = New System.Drawing.Point(239, 45)
        Me.rdCanceladas.Name = "rdCanceladas"
        Me.rdCanceladas.Size = New System.Drawing.Size(81, 17)
        Me.rdCanceladas.TabIndex = 18
        Me.rdCanceladas.Text = "Canceladas"
        Me.rdCanceladas.UseVisualStyleBackColor = True
        '
        'rdPendentes
        '
        Me.rdPendentes.AutoSize = True
        Me.rdPendentes.ForeColor = System.Drawing.Color.Black
        Me.rdPendentes.Location = New System.Drawing.Point(145, 45)
        Me.rdPendentes.Name = "rdPendentes"
        Me.rdPendentes.Size = New System.Drawing.Size(76, 17)
        Me.rdPendentes.TabIndex = 17
        Me.rdPendentes.Text = "Pendentes"
        Me.rdPendentes.UseVisualStyleBackColor = True
        '
        'rdAprovadas
        '
        Me.rdAprovadas.AutoSize = True
        Me.rdAprovadas.ForeColor = System.Drawing.SystemColors.WindowText
        Me.rdAprovadas.Location = New System.Drawing.Point(63, 45)
        Me.rdAprovadas.Name = "rdAprovadas"
        Me.rdAprovadas.Size = New System.Drawing.Size(76, 17)
        Me.rdAprovadas.TabIndex = 16
        Me.rdAprovadas.Text = "Aprovadas"
        Me.rdAprovadas.UseVisualStyleBackColor = True
        '
        'rdTodas
        '
        Me.rdTodas.AutoSize = True
        Me.rdTodas.Location = New System.Drawing.Point(6, 45)
        Me.rdTodas.Name = "rdTodas"
        Me.rdTodas.Size = New System.Drawing.Size(55, 17)
        Me.rdTodas.TabIndex = 15
        Me.rdTodas.Text = "Todas"
        Me.rdTodas.UseVisualStyleBackColor = True
        '
        'lblPeriodo
        '
        Me.lblPeriodo.AutoSize = True
        Me.lblPeriodo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPeriodo.Location = New System.Drawing.Point(217, 20)
        Me.lblPeriodo.Name = "lblPeriodo"
        Me.lblPeriodo.Size = New System.Drawing.Size(17, 17)
        Me.lblPeriodo.TabIndex = 9
        Me.lblPeriodo.Text = "A"
        '
        'dgvTransacoes
        '
        Me.dgvTransacoes.AllowUserToAddRows = False
        Me.dgvTransacoes.AllowUserToDeleteRows = False
        Me.dgvTransacoes.AllowUserToOrderColumns = True
        Me.dgvTransacoes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvTransacoes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvTransacoes.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvTransacoes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvTransacoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvTransacoes.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvTransacoes.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvTransacoes.Location = New System.Drawing.Point(6, 70)
        Me.dgvTransacoes.Name = "dgvTransacoes"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvTransacoes.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvTransacoes.Size = New System.Drawing.Size(438, 281)
        Me.dgvTransacoes.TabIndex = 28
        '
        'dtpDataFim
        '
        Me.dtpDataFim.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDataFim.Location = New System.Drawing.Point(237, 19)
        Me.dtpDataFim.Name = "dtpDataFim"
        Me.dtpDataFim.Size = New System.Drawing.Size(83, 20)
        Me.dtpDataFim.TabIndex = 14
        '
        'dtpDataIni
        '
        Me.dtpDataIni.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDataIni.Location = New System.Drawing.Point(132, 19)
        Me.dtpDataIni.Name = "dtpDataIni"
        Me.dtpDataIni.Size = New System.Drawing.Size(83, 20)
        Me.dtpDataIni.TabIndex = 13
        '
        'txtPesquisa
        '
        Me.txtPesquisa.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPesquisa.Location = New System.Drawing.Point(131, 19)
        Me.txtPesquisa.Name = "txtPesquisa"
        Me.txtPesquisa.Size = New System.Drawing.Size(189, 20)
        Me.txtPesquisa.TabIndex = 3
        '
        'txtDescricao
        '
        Me.txtDescricao.Location = New System.Drawing.Point(6, 19)
        Me.txtDescricao.MaxLength = 255
        Me.txtDescricao.Multiline = True
        Me.txtDescricao.Name = "txtDescricao"
        Me.txtDescricao.Size = New System.Drawing.Size(432, 75)
        Me.txtDescricao.TabIndex = 7
        '
        'dtpDtTransacao
        '
        Me.dtpDtTransacao.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDtTransacao.Location = New System.Drawing.Point(304, 16)
        Me.dtpDtTransacao.Name = "dtpDtTransacao"
        Me.dtpDtTransacao.Size = New System.Drawing.Size(137, 20)
        Me.dtpDtTransacao.TabIndex = 4
        '
        'grpDescricao
        '
        Me.grpDescricao.Controls.Add(Me.txtDescricao)
        Me.grpDescricao.Location = New System.Drawing.Point(12, 97)
        Me.grpDescricao.Name = "grpDescricao"
        Me.grpDescricao.Size = New System.Drawing.Size(450, 100)
        Me.grpDescricao.TabIndex = 6
        Me.grpDescricao.TabStop = False
        Me.grpDescricao.Text = "Descrição"
        '
        'grpTransac
        '
        Me.grpTransac.Controls.Add(Me.cmbStatus)
        Me.grpTransac.Controls.Add(Me.Label1)
        Me.grpTransac.Controls.Add(Me.txtNumCartao)
        Me.grpTransac.Controls.Add(Me.txtValor)
        Me.grpTransac.Controls.Add(Me.dtpDtTransacao)
        Me.grpTransac.Controls.Add(Me.Label2)
        Me.grpTransac.Controls.Add(Me.txtIdTransacao)
        Me.grpTransac.Controls.Add(Me.Label5)
        Me.grpTransac.Controls.Add(Me.Label3)
        Me.grpTransac.Controls.Add(Me.Label4)
        Me.grpTransac.Location = New System.Drawing.Point(12, 0)
        Me.grpTransac.Name = "grpTransac"
        Me.grpTransac.Size = New System.Drawing.Size(450, 91)
        Me.grpTransac.TabIndex = 201
        Me.grpTransac.TabStop = False
        '
        'btnNovo
        '
        Me.btnNovo.Image = Global.Administrador_AXYZ.My.Resources.Resources._10879_32x32
        Me.btnNovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNovo.Location = New System.Drawing.Point(238, 203)
        Me.btnNovo.Name = "btnNovo"
        Me.btnNovo.Size = New System.Drawing.Size(110, 50)
        Me.btnNovo.TabIndex = 202
        Me.btnNovo.Text = "Limpar"
        Me.btnNovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNovo.UseVisualStyleBackColor = True
        '
        'btnExcelProdutos
        '
        Me.btnExcelProdutos.Image = Global.Administrador_AXYZ.My.Resources.Resources._7331_32x32
        Me.btnExcelProdutos.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnExcelProdutos.Location = New System.Drawing.Point(351, 203)
        Me.btnExcelProdutos.Name = "btnExcelProdutos"
        Me.btnExcelProdutos.Size = New System.Drawing.Size(110, 50)
        Me.btnExcelProdutos.TabIndex = 10
        Me.btnExcelProdutos.Text = "Exportar Excel"
        Me.btnExcelProdutos.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExcelProdutos.UseVisualStyleBackColor = True
        '
        'btnExcluir
        '
        Me.btnExcluir.Image = Global.Administrador_AXYZ.My.Resources.Resources._7711_32x32
        Me.btnExcluir.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnExcluir.Location = New System.Drawing.Point(125, 203)
        Me.btnExcluir.Name = "btnExcluir"
        Me.btnExcluir.Size = New System.Drawing.Size(110, 50)
        Me.btnExcluir.TabIndex = 9
        Me.btnExcluir.Text = "Excluir"
        Me.btnExcluir.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExcluir.UseVisualStyleBackColor = True
        '
        'btnConfirmar
        '
        Me.btnConfirmar.Image = Global.Administrador_AXYZ.My.Resources.Resources._7690_32x32
        Me.btnConfirmar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnConfirmar.Location = New System.Drawing.Point(12, 203)
        Me.btnConfirmar.Name = "btnConfirmar"
        Me.btnConfirmar.Size = New System.Drawing.Size(110, 50)
        Me.btnConfirmar.TabIndex = 8
        Me.btnConfirmar.Text = "Confirmar"
        Me.btnConfirmar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnConfirmar.UseVisualStyleBackColor = True
        '
        'frmCadTransacoes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(474, 618)
        Me.Controls.Add(Me.btnNovo)
        Me.Controls.Add(Me.grpTransac)
        Me.Controls.Add(Me.grpDescricao)
        Me.Controls.Add(Me.btnExcelProdutos)
        Me.Controls.Add(Me.btnExcluir)
        Me.Controls.Add(Me.btnConfirmar)
        Me.Controls.Add(Me.grpConsulta)
        Me.Name = "frmCadTransacoes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lançamento de Transações"
        Me.grpConsulta.ResumeLayout(False)
        Me.grpConsulta.PerformLayout()
        CType(Me.dgvTransacoes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpDescricao.ResumeLayout(False)
        Me.grpDescricao.PerformLayout()
        Me.grpTransac.ResumeLayout(False)
        Me.grpTransac.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtValor As System.Windows.Forms.TextBox
    Friend WithEvents txtNumCartao As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtIdTransacao As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents grpConsulta As System.Windows.Forms.GroupBox
    Friend WithEvents rdPendentes As System.Windows.Forms.RadioButton
    Friend WithEvents rdAprovadas As System.Windows.Forms.RadioButton
    Friend WithEvents rdTodas As System.Windows.Forms.RadioButton
    Friend WithEvents lblPeriodo As System.Windows.Forms.Label
    Friend WithEvents dgvTransacoes As System.Windows.Forms.DataGridView
    Friend WithEvents dtpDataFim As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpDataIni As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtPesquisa As System.Windows.Forms.TextBox
    Friend WithEvents btnConfirmar As System.Windows.Forms.Button
    Friend WithEvents btnExcluir As System.Windows.Forms.Button
    Friend WithEvents btnExcelProdutos As System.Windows.Forms.Button
    Friend WithEvents rdCanceladas As System.Windows.Forms.RadioButton
    Friend WithEvents txtDescricao As System.Windows.Forms.TextBox
    Friend WithEvents dtpDtTransacao As System.Windows.Forms.DateTimePicker
    Friend WithEvents grpDescricao As System.Windows.Forms.GroupBox
    Friend WithEvents cmbPesquisa As System.Windows.Forms.ComboBox
    Friend WithEvents btnConsulta As System.Windows.Forms.Button
    Friend WithEvents grpTransac As System.Windows.Forms.GroupBox
    Friend WithEvents btnNovo As System.Windows.Forms.Button

End Class
