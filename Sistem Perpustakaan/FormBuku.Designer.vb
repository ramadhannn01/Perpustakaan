<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBuku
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
        DgvBuku = New DataGridView()
        LblId = New Label()
        LblJudulBuku = New Label()
        LblPenulis = New Label()
        LblKategori = New Label()
        LblTahun = New Label()
        LblStok = New Label()
        LblPenerbit = New Label()
        TxtId = New TextBox()
        TxtTahun = New TextBox()
        TxtJudulBuku = New TextBox()
        TxtPenerbit = New TextBox()
        TxtPenulis = New TextBox()
        TxtStok = New TextBox()
        CmbKategori = New ComboBox()
        Button1 = New Button()
        BtnSimpan = New Button()
        BtnEdit = New Button()
        BtnHapus = New Button()
        BtnBersihkan = New Button()
        CType(DgvBuku, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DgvBuku
        ' 
        DgvBuku.AllowUserToAddRows = False
        DgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvBuku.Location = New Point(847, 32)
        DgvBuku.MultiSelect = False
        DgvBuku.Name = "DgvBuku"
        DgvBuku.ReadOnly = True
        DgvBuku.RowHeadersVisible = False
        DgvBuku.RowHeadersWidth = 82
        DgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvBuku.Size = New Size(1050, 772)
        DgvBuku.TabIndex = 0
        ' 
        ' LblId
        ' 
        LblId.AutoSize = True
        LblId.Location = New Point(27, 21)
        LblId.Name = "LblId"
        LblId.Size = New Size(98, 32)
        LblId.TabIndex = 1
        LblId.Text = "ID Buku"
        ' 
        ' LblJudulBuku
        ' 
        LblJudulBuku.AutoSize = True
        LblJudulBuku.Location = New Point(27, 112)
        LblJudulBuku.Name = "LblJudulBuku"
        LblJudulBuku.Size = New Size(132, 32)
        LblJudulBuku.TabIndex = 2
        LblJudulBuku.Text = "Judul Buku"
        ' 
        ' LblPenulis
        ' 
        LblPenulis.AutoSize = True
        LblPenulis.Location = New Point(27, 217)
        LblPenulis.Name = "LblPenulis"
        LblPenulis.Size = New Size(89, 32)
        LblPenulis.TabIndex = 3
        LblPenulis.Text = "Penulis"
        ' 
        ' LblKategori
        ' 
        LblKategori.AutoSize = True
        LblKategori.Location = New Point(391, 217)
        LblKategori.Name = "LblKategori"
        LblKategori.Size = New Size(103, 32)
        LblKategori.TabIndex = 4
        LblKategori.Text = "Kategori"
        ' 
        ' LblTahun
        ' 
        LblTahun.AutoSize = True
        LblTahun.Location = New Point(391, 21)
        LblTahun.Name = "LblTahun"
        LblTahun.Size = New Size(78, 32)
        LblTahun.TabIndex = 5
        LblTahun.Text = "Tahun"
        ' 
        ' LblStok
        ' 
        LblStok.AutoSize = True
        LblStok.Location = New Point(391, 112)
        LblStok.Name = "LblStok"
        LblStok.Size = New Size(121, 32)
        LblStok.TabIndex = 6
        LblStok.Text = "Stok Buku"
        ' 
        ' LblPenerbit
        ' 
        LblPenerbit.AutoSize = True
        LblPenerbit.Location = New Point(27, 317)
        LblPenerbit.Name = "LblPenerbit"
        LblPenerbit.Size = New Size(102, 32)
        LblPenerbit.TabIndex = 7
        LblPenerbit.Text = "Penerbit"
        ' 
        ' TxtId
        ' 
        TxtId.Location = New Point(152, 21)
        TxtId.Name = "TxtId"
        TxtId.Size = New Size(200, 39)
        TxtId.TabIndex = 8
        ' 
        ' TxtTahun
        ' 
        TxtTahun.Location = New Point(516, 18)
        TxtTahun.Name = "TxtTahun"
        TxtTahun.Size = New Size(200, 39)
        TxtTahun.TabIndex = 9
        ' 
        ' TxtJudulBuku
        ' 
        TxtJudulBuku.Location = New Point(152, 109)
        TxtJudulBuku.Name = "TxtJudulBuku"
        TxtJudulBuku.Size = New Size(200, 39)
        TxtJudulBuku.TabIndex = 10
        ' 
        ' TxtPenerbit
        ' 
        TxtPenerbit.Location = New Point(152, 310)
        TxtPenerbit.Name = "TxtPenerbit"
        TxtPenerbit.Size = New Size(200, 39)
        TxtPenerbit.TabIndex = 11
        ' 
        ' TxtPenulis
        ' 
        TxtPenulis.Location = New Point(152, 210)
        TxtPenulis.Name = "TxtPenulis"
        TxtPenulis.Size = New Size(200, 39)
        TxtPenulis.TabIndex = 12
        ' 
        ' TxtStok
        ' 
        TxtStok.Location = New Point(516, 105)
        TxtStok.Name = "TxtStok"
        TxtStok.Size = New Size(200, 39)
        TxtStok.TabIndex = 13
        ' 
        ' CmbKategori
        ' 
        CmbKategori.DropDownStyle = ComboBoxStyle.DropDownList
        CmbKategori.FormattingEnabled = True
        CmbKategori.Items.AddRange(New Object() {"Teknologi", "Pendidikan", "Agama", "Novel", "Sejarah", "Umum"})
        CmbKategori.Location = New Point(516, 214)
        CmbKategori.Name = "CmbKategori"
        CmbKategori.Size = New Size(242, 40)
        CmbKategori.TabIndex = 14
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(27, 851)
        Button1.Name = "Button1"
        Button1.Size = New Size(150, 46)
        Button1.TabIndex = 15
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' BtnSimpan
        ' 
        BtnSimpan.Location = New Point(516, 328)
        BtnSimpan.Name = "BtnSimpan"
        BtnSimpan.Size = New Size(150, 46)
        BtnSimpan.TabIndex = 16
        BtnSimpan.Text = "SIMPAN"
        BtnSimpan.UseVisualStyleBackColor = True
        ' 
        ' BtnEdit
        ' 
        BtnEdit.Location = New Point(41, 518)
        BtnEdit.Name = "BtnEdit"
        BtnEdit.Size = New Size(150, 46)
        BtnEdit.TabIndex = 17
        BtnEdit.Text = "EDIT"
        BtnEdit.UseVisualStyleBackColor = True
        ' 
        ' BtnHapus
        ' 
        BtnHapus.Location = New Point(324, 518)
        BtnHapus.Name = "BtnHapus"
        BtnHapus.Size = New Size(150, 46)
        BtnHapus.TabIndex = 18
        BtnHapus.Text = "HAPUS"
        BtnHapus.UseVisualStyleBackColor = True
        ' 
        ' BtnBersihkan
        ' 
        BtnBersihkan.Location = New Point(618, 518)
        BtnBersihkan.Name = "BtnBersihkan"
        BtnBersihkan.Size = New Size(150, 46)
        BtnBersihkan.TabIndex = 19
        BtnBersihkan.Text = "CLEAR"
        BtnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' FormBuku
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1926, 923)
        Controls.Add(BtnBersihkan)
        Controls.Add(BtnHapus)
        Controls.Add(BtnEdit)
        Controls.Add(BtnSimpan)
        Controls.Add(Button1)
        Controls.Add(CmbKategori)
        Controls.Add(TxtStok)
        Controls.Add(TxtPenulis)
        Controls.Add(TxtPenerbit)
        Controls.Add(TxtJudulBuku)
        Controls.Add(TxtTahun)
        Controls.Add(TxtId)
        Controls.Add(LblPenerbit)
        Controls.Add(LblStok)
        Controls.Add(LblTahun)
        Controls.Add(LblKategori)
        Controls.Add(LblPenulis)
        Controls.Add(LblJudulBuku)
        Controls.Add(LblId)
        Controls.Add(DgvBuku)
        Name = "FormBuku"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data Buku"
        CType(DgvBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DgvBuku As DataGridView
    Friend WithEvents LblId As Label
    Friend WithEvents LblJudulBuku As Label
    Friend WithEvents LblPenulis As Label
    Friend WithEvents LblKategori As Label
    Friend WithEvents LblTahun As Label
    Friend WithEvents LblStok As Label
    Friend WithEvents LblPenerbit As Label
    Friend WithEvents TxtId As TextBox
    Friend WithEvents TxtTahun As TextBox
    Friend WithEvents TxtJudulBuku As TextBox
    Friend WithEvents TxtPenerbit As TextBox
    Friend WithEvents TxtPenulis As TextBox
    Friend WithEvents TxtStok As TextBox
    Friend WithEvents CmbKategori As ComboBox
    Friend WithEvents Button1 As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents BtnEdit As Button
    Friend WithEvents BtnHapus As Button
    Friend WithEvents BtnBersihkan As Button
End Class
