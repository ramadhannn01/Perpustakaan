<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PanelSidebar = New Panel()
        BtnDashboard = New Button()
        BtnLogout = New Button()
        BtnLaporan = New Button()
        BtnPengembalian = New Button()
        BtnPeminjaman = New Button()
        BtnPeminjam = New Button()
        BtnBuku = New Button()
        LblSubLogo = New Label()
        LblLogo = New Label()
        PanelHeader = New Panel()
        LblNamaAdmin = New Label()
        LblJudulHalaman = New Label()
        PanelContent = New Panel()
        DgvTransaksi = New DataGridView()
        CardTerlambat = New Panel()
        LblTerlambat = New Label()
        LblJudulTerlambat = New Label()
        CardDipinjam = New Panel()
        LblDipinjam = New Label()
        LblJudulDipinjam = New Label()
        CardTotalPeminjam = New Panel()
        LblTotalPeminjam = New Label()
        LblJudulTotalPeminjam = New Label()
        CardTotalBuku = New Panel()
        LblTotalBuku = New Label()
        LblJudulTotalBuku = New Label()
        LblSelamatDatang = New Label()
        PanelSidebar.SuspendLayout()
        PanelHeader.SuspendLayout()
        PanelContent.SuspendLayout()
        CType(DgvTransaksi, ComponentModel.ISupportInitialize).BeginInit()
        CardTerlambat.SuspendLayout()
        CardDipinjam.SuspendLayout()
        CardTotalPeminjam.SuspendLayout()
        CardTotalBuku.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelSidebar
        ' 
        PanelSidebar.BackColor = Color.FromArgb(CByte(24), CByte(38), CByte(58))
        PanelSidebar.Controls.Add(BtnDashboard)
        PanelSidebar.Controls.Add(BtnLogout)
        PanelSidebar.Controls.Add(BtnLaporan)
        PanelSidebar.Controls.Add(BtnPengembalian)
        PanelSidebar.Controls.Add(BtnPeminjaman)
        PanelSidebar.Controls.Add(BtnPeminjam)
        PanelSidebar.Controls.Add(BtnBuku)
        PanelSidebar.Controls.Add(LblSubLogo)
        PanelSidebar.Controls.Add(LblLogo)
        PanelSidebar.Dock = DockStyle.Left
        PanelSidebar.Location = New Point(0, 0)
        PanelSidebar.Name = "PanelSidebar"
        PanelSidebar.Size = New Size(243, 956)
        PanelSidebar.TabIndex = 0
        ' 
        ' BtnDashboard
        ' 
        BtnDashboard.AllowDrop = True
        BtnDashboard.BackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnDashboard.Cursor = Cursors.Hand
        BtnDashboard.FlatAppearance.BorderSize = 0
        BtnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnDashboard.FlatStyle = FlatStyle.Flat
        BtnDashboard.Font = New Font("Segoe UI", 10F)
        BtnDashboard.ForeColor = Color.White
        BtnDashboard.Location = New Point(10, 130)
        BtnDashboard.Name = "BtnDashboard"
        BtnDashboard.Size = New Size(210, 49)
        BtnDashboard.TabIndex = 8
        BtnDashboard.Text = "Dashboard"
        BtnDashboard.TextAlign = ContentAlignment.MiddleLeft
        BtnDashboard.UseVisualStyleBackColor = False
        ' 
        ' BtnLogout
        ' 
        BtnLogout.BackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnLogout.Cursor = Cursors.Hand
        BtnLogout.FlatAppearance.BorderSize = 0
        BtnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnLogout.FlatStyle = FlatStyle.Flat
        BtnLogout.Font = New Font("Segoe UI", 10F)
        BtnLogout.ForeColor = Color.White
        BtnLogout.Location = New Point(10, 500)
        BtnLogout.Name = "BtnLogout"
        BtnLogout.Size = New Size(210, 45)
        BtnLogout.TabIndex = 7
        BtnLogout.Text = "Logout"
        BtnLogout.TextAlign = ContentAlignment.MiddleLeft
        BtnLogout.UseVisualStyleBackColor = False
        ' 
        ' BtnLaporan
        ' 
        BtnLaporan.BackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnLaporan.Cursor = Cursors.Hand
        BtnLaporan.FlatAppearance.BorderSize = 0
        BtnLaporan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnLaporan.FlatStyle = FlatStyle.Flat
        BtnLaporan.Font = New Font("Segoe UI", 10F)
        BtnLaporan.ForeColor = Color.White
        BtnLaporan.Location = New Point(10, 390)
        BtnLaporan.Name = "BtnLaporan"
        BtnLaporan.Size = New Size(210, 45)
        BtnLaporan.TabIndex = 6
        BtnLaporan.Text = "Laporan"
        BtnLaporan.TextAlign = ContentAlignment.MiddleLeft
        BtnLaporan.UseVisualStyleBackColor = False
        ' 
        ' BtnPengembalian
        ' 
        BtnPengembalian.BackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnPengembalian.Cursor = Cursors.Hand
        BtnPengembalian.FlatAppearance.BorderSize = 0
        BtnPengembalian.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnPengembalian.FlatStyle = FlatStyle.Flat
        BtnPengembalian.Font = New Font("Segoe UI", 10F)
        BtnPengembalian.ForeColor = Color.White
        BtnPengembalian.Location = New Point(10, 340)
        BtnPengembalian.Name = "BtnPengembalian"
        BtnPengembalian.Size = New Size(210, 45)
        BtnPengembalian.TabIndex = 5
        BtnPengembalian.Text = "Pengembalian"
        BtnPengembalian.TextAlign = ContentAlignment.MiddleLeft
        BtnPengembalian.UseVisualStyleBackColor = False
        ' 
        ' BtnPeminjaman
        ' 
        BtnPeminjaman.BackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnPeminjaman.Cursor = Cursors.Hand
        BtnPeminjaman.FlatAppearance.BorderSize = 0
        BtnPeminjaman.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnPeminjaman.FlatStyle = FlatStyle.Flat
        BtnPeminjaman.Font = New Font("Segoe UI", 10F)
        BtnPeminjaman.ForeColor = Color.White
        BtnPeminjaman.Location = New Point(10, 290)
        BtnPeminjaman.Name = "BtnPeminjaman"
        BtnPeminjaman.Size = New Size(210, 45)
        BtnPeminjaman.TabIndex = 4
        BtnPeminjaman.Text = "Peminjaman"
        BtnPeminjaman.TextAlign = ContentAlignment.MiddleLeft
        BtnPeminjaman.UseVisualStyleBackColor = False
        ' 
        ' BtnPeminjam
        ' 
        BtnPeminjam.BackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnPeminjam.Cursor = Cursors.Hand
        BtnPeminjam.FlatAppearance.BorderSize = 0
        BtnPeminjam.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnPeminjam.FlatStyle = FlatStyle.Flat
        BtnPeminjam.Font = New Font("Segoe UI", 10F)
        BtnPeminjam.ForeColor = Color.White
        BtnPeminjam.Location = New Point(10, 240)
        BtnPeminjam.Name = "BtnPeminjam"
        BtnPeminjam.Size = New Size(210, 45)
        BtnPeminjam.TabIndex = 3
        BtnPeminjam.Text = "Data Peminjam"
        BtnPeminjam.TextAlign = ContentAlignment.MiddleLeft
        BtnPeminjam.UseVisualStyleBackColor = False
        ' 
        ' BtnBuku
        ' 
        BtnBuku.BackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnBuku.Cursor = Cursors.Hand
        BtnBuku.FlatAppearance.BorderSize = 0
        BtnBuku.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(45), CByte(65), CByte(90))
        BtnBuku.FlatStyle = FlatStyle.Flat
        BtnBuku.Font = New Font("Segoe UI", 10F)
        BtnBuku.ForeColor = Color.White
        BtnBuku.Location = New Point(10, 190)
        BtnBuku.Name = "BtnBuku"
        BtnBuku.Size = New Size(210, 49)
        BtnBuku.TabIndex = 2
        BtnBuku.Text = "Data Buku"
        BtnBuku.TextAlign = ContentAlignment.MiddleLeft
        BtnBuku.UseVisualStyleBackColor = False
        ' 
        ' LblSubLogo
        ' 
        LblSubLogo.AutoSize = True
        LblSubLogo.Dock = DockStyle.Top
        LblSubLogo.Font = New Font("Segoe UI", 8F)
        LblSubLogo.ForeColor = Color.Gainsboro
        LblSubLogo.Location = New Point(0, 100)
        LblSubLogo.Name = "LblSubLogo"
        LblSubLogo.Size = New Size(247, 30)
        LblSubLogo.TabIndex = 1
        LblSubLogo.Text = "MANAGEMENT SYSTEM"
        LblSubLogo.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LblLogo
        ' 
        LblLogo.Dock = DockStyle.Top
        LblLogo.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblLogo.ForeColor = Color.White
        LblLogo.Location = New Point(0, 0)
        LblLogo.Name = "LblLogo"
        LblLogo.Size = New Size(243, 100)
        LblLogo.TabIndex = 0
        LblLogo.Text = "LIBRARY SYSTEM"
        LblLogo.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelHeader
        ' 
        PanelHeader.Controls.Add(LblNamaAdmin)
        PanelHeader.Controls.Add(LblJudulHalaman)
        PanelHeader.Dock = DockStyle.Top
        PanelHeader.Location = New Point(243, 0)
        PanelHeader.Name = "PanelHeader"
        PanelHeader.Size = New Size(1650, 65)
        PanelHeader.TabIndex = 1
        ' 
        ' LblNamaAdmin
        ' 
        LblNamaAdmin.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        LblNamaAdmin.AutoSize = True
        LblNamaAdmin.Font = New Font("Segoe UI", 10F)
        LblNamaAdmin.ForeColor = Color.Gray
        LblNamaAdmin.Location = New Point(1378, 15)
        LblNamaAdmin.Name = "LblNamaAdmin"
        LblNamaAdmin.Size = New Size(260, 37)
        LblNamaAdmin.TabIndex = 1
        LblNamaAdmin.Text = "Admin Perpustakaan"
        ' 
        ' LblJudulHalaman
        ' 
        LblJudulHalaman.AutoSize = True
        LblJudulHalaman.Font = New Font("Segoe UI Semibold", 16.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblJudulHalaman.ForeColor = Color.FromArgb(CByte(35), CByte(45), CByte(60))
        LblJudulHalaman.Location = New Point(25, 15)
        LblJudulHalaman.Name = "LblJudulHalaman"
        LblJudulHalaman.Size = New Size(237, 59)
        LblJudulHalaman.TabIndex = 0
        LblJudulHalaman.Text = "Dashboard"
        ' 
        ' PanelContent
        ' 
        PanelContent.AutoScroll = True
        PanelContent.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        PanelContent.Controls.Add(DgvTransaksi)
        PanelContent.Controls.Add(CardTerlambat)
        PanelContent.Controls.Add(CardDipinjam)
        PanelContent.Controls.Add(CardTotalPeminjam)
        PanelContent.Controls.Add(CardTotalBuku)
        PanelContent.Controls.Add(LblSelamatDatang)
        PanelContent.Dock = DockStyle.Fill
        PanelContent.Location = New Point(243, 65)
        PanelContent.Name = "PanelContent"
        PanelContent.Size = New Size(1650, 891)
        PanelContent.TabIndex = 2
        ' 
        ' DgvTransaksi
        ' 
        DgvTransaksi.AllowUserToAddRows = False
        DgvTransaksi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvTransaksi.BackgroundColor = Color.White
        DgvTransaksi.BorderStyle = BorderStyle.None
        DgvTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvTransaksi.Location = New Point(25, 316)
        DgvTransaksi.MultiSelect = False
        DgvTransaksi.Name = "DgvTransaksi"
        DgvTransaksi.ReadOnly = True
        DgvTransaksi.RowHeadersVisible = False
        DgvTransaksi.RowHeadersWidth = 82
        DgvTransaksi.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvTransaksi.Size = New Size(1563, 563)
        DgvTransaksi.TabIndex = 5
        ' 
        ' CardTerlambat
        ' 
        CardTerlambat.BackColor = Color.White
        CardTerlambat.BorderStyle = BorderStyle.FixedSingle
        CardTerlambat.Controls.Add(LblTerlambat)
        CardTerlambat.Controls.Add(LblJudulTerlambat)
        CardTerlambat.Location = New Point(1288, 75)
        CardTerlambat.Name = "CardTerlambat"
        CardTerlambat.Size = New Size(300, 180)
        CardTerlambat.TabIndex = 4
        ' 
        ' LblTerlambat
        ' 
        LblTerlambat.AutoSize = True
        LblTerlambat.Font = New Font("Segoe UI", 24F)
        LblTerlambat.ForeColor = Color.Red
        LblTerlambat.Location = New Point(20, 76)
        LblTerlambat.Name = "LblTerlambat"
        LblTerlambat.Size = New Size(72, 86)
        LblTerlambat.TabIndex = 3
        LblTerlambat.Text = "0"
        ' 
        ' LblJudulTerlambat
        ' 
        LblJudulTerlambat.AutoSize = True
        LblJudulTerlambat.Font = New Font("Segoe UI", 10F)
        LblJudulTerlambat.ForeColor = Color.Gray
        LblJudulTerlambat.Location = New Point(20, 20)
        LblJudulTerlambat.Name = "LblJudulTerlambat"
        LblJudulTerlambat.Size = New Size(160, 37)
        LblJudulTerlambat.TabIndex = 2
        LblJudulTerlambat.Text = "TERLAMBAT"
        ' 
        ' CardDipinjam
        ' 
        CardDipinjam.BackColor = Color.White
        CardDipinjam.BorderStyle = BorderStyle.FixedSingle
        CardDipinjam.Controls.Add(LblDipinjam)
        CardDipinjam.Controls.Add(LblJudulDipinjam)
        CardDipinjam.Location = New Point(868, 75)
        CardDipinjam.Name = "CardDipinjam"
        CardDipinjam.Size = New Size(300, 180)
        CardDipinjam.TabIndex = 3
        ' 
        ' LblDipinjam
        ' 
        LblDipinjam.AutoSize = True
        LblDipinjam.Font = New Font("Segoe UI", 24F)
        LblDipinjam.ForeColor = Color.Orange
        LblDipinjam.Location = New Point(21, 76)
        LblDipinjam.Name = "LblDipinjam"
        LblDipinjam.Size = New Size(72, 86)
        LblDipinjam.TabIndex = 3
        LblDipinjam.Text = "0"
        ' 
        ' LblJudulDipinjam
        ' 
        LblJudulDipinjam.AutoSize = True
        LblJudulDipinjam.Font = New Font("Segoe UI", 10F)
        LblJudulDipinjam.ForeColor = Color.Gray
        LblJudulDipinjam.Location = New Point(21, 2)
        LblJudulDipinjam.Name = "LblJudulDipinjam"
        LblJudulDipinjam.Size = New Size(135, 74)
        LblJudulDipinjam.TabIndex = 2
        LblJudulDipinjam.Text = "SEDANG " & vbCrLf & "DIPINJAM"
        ' 
        ' CardTotalPeminjam
        ' 
        CardTotalPeminjam.BackColor = Color.White
        CardTotalPeminjam.BorderStyle = BorderStyle.FixedSingle
        CardTotalPeminjam.Controls.Add(LblTotalPeminjam)
        CardTotalPeminjam.Controls.Add(LblJudulTotalPeminjam)
        CardTotalPeminjam.Location = New Point(429, 77)
        CardTotalPeminjam.Name = "CardTotalPeminjam"
        CardTotalPeminjam.Size = New Size(300, 180)
        CardTotalPeminjam.TabIndex = 2
        ' 
        ' LblTotalPeminjam
        ' 
        LblTotalPeminjam.AutoSize = True
        LblTotalPeminjam.Font = New Font("Segoe UI", 24F)
        LblTotalPeminjam.ForeColor = Color.Green
        LblTotalPeminjam.Location = New Point(27, 74)
        LblTotalPeminjam.Name = "LblTotalPeminjam"
        LblTotalPeminjam.Size = New Size(72, 86)
        LblTotalPeminjam.TabIndex = 2
        LblTotalPeminjam.Text = "0"
        ' 
        ' LblJudulTotalPeminjam
        ' 
        LblJudulTotalPeminjam.AutoSize = True
        LblJudulTotalPeminjam.Font = New Font("Segoe UI", 10F)
        LblJudulTotalPeminjam.ForeColor = Color.Gray
        LblJudulTotalPeminjam.Location = New Point(27, 18)
        LblJudulTotalPeminjam.Name = "LblJudulTotalPeminjam"
        LblJudulTotalPeminjam.Size = New Size(228, 37)
        LblJudulTotalPeminjam.TabIndex = 1
        LblJudulTotalPeminjam.Text = "TOTAL PEMINJAM"
        ' 
        ' CardTotalBuku
        ' 
        CardTotalBuku.BackColor = Color.White
        CardTotalBuku.BorderStyle = BorderStyle.FixedSingle
        CardTotalBuku.Controls.Add(LblTotalBuku)
        CardTotalBuku.Controls.Add(LblJudulTotalBuku)
        CardTotalBuku.Location = New Point(25, 75)
        CardTotalBuku.Name = "CardTotalBuku"
        CardTotalBuku.Size = New Size(300, 180)
        CardTotalBuku.TabIndex = 1
        ' 
        ' LblTotalBuku
        ' 
        LblTotalBuku.AutoSize = True
        LblTotalBuku.Font = New Font("Segoe UI", 24F)
        LblTotalBuku.ForeColor = Color.FromArgb(CByte(45), CByte(110), CByte(190))
        LblTotalBuku.Location = New Point(15, 76)
        LblTotalBuku.Name = "LblTotalBuku"
        LblTotalBuku.Size = New Size(72, 86)
        LblTotalBuku.TabIndex = 1
        LblTotalBuku.Text = "0"
        ' 
        ' LblJudulTotalBuku
        ' 
        LblJudulTotalBuku.AutoSize = True
        LblJudulTotalBuku.Font = New Font("Segoe UI", 10F)
        LblJudulTotalBuku.ForeColor = Color.Gray
        LblJudulTotalBuku.Location = New Point(15, 20)
        LblJudulTotalBuku.Name = "LblJudulTotalBuku"
        LblJudulTotalBuku.Size = New Size(167, 37)
        LblJudulTotalBuku.TabIndex = 0
        LblJudulTotalBuku.Text = "TOTAL BUKU"
        ' 
        ' LblSelamatDatang
        ' 
        LblSelamatDatang.AutoSize = True
        LblSelamatDatang.Font = New Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblSelamatDatang.ForeColor = Color.FromArgb(CByte(35), CByte(35), CByte(60))
        LblSelamatDatang.Location = New Point(25, 20)
        LblSelamatDatang.Name = "LblSelamatDatang"
        LblSelamatDatang.Size = New Size(921, 54)
        LblSelamatDatang.TabIndex = 0
        LblSelamatDatang.Text = "Selamat Datang di Sistem Informasi Perpustakaan"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1893, 956)
        Controls.Add(PanelContent)
        Controls.Add(PanelHeader)
        Controls.Add(PanelSidebar)
        MinimumSize = New Size(1000, 650)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard Perpustakaan"
        WindowState = FormWindowState.Maximized
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        PanelHeader.ResumeLayout(False)
        PanelHeader.PerformLayout()
        PanelContent.ResumeLayout(False)
        PanelContent.PerformLayout()
        CType(DgvTransaksi, ComponentModel.ISupportInitialize).EndInit()
        CardTerlambat.ResumeLayout(False)
        CardTerlambat.PerformLayout()
        CardDipinjam.ResumeLayout(False)
        CardDipinjam.PerformLayout()
        CardTotalPeminjam.ResumeLayout(False)
        CardTotalPeminjam.PerformLayout()
        CardTotalBuku.ResumeLayout(False)
        CardTotalBuku.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents LblLogo As Label
    Friend WithEvents LblSubLogo As Label
    Friend WithEvents BtnBuku As Button
    Friend WithEvents BtnDashboard As Button
    Friend WithEvents BtnLogout As Button
    Friend WithEvents BtnLaporan As Button
    Friend WithEvents BtnPengembalian As Button
    Friend WithEvents BtnPeminjaman As Button
    Friend WithEvents BtnPeminjam As Button
    Friend WithEvents PanelHeader As Panel
    Friend WithEvents LblJudulHalaman As Label
    Friend WithEvents LblNamaAdmin As Label
    Friend WithEvents PanelContent As Panel
    Friend WithEvents LblSelamatDatang As Label
    Friend WithEvents CardTerlambat As Panel
    Friend WithEvents CardDipinjam As Panel
    Friend WithEvents CardTotalPeminjam As Panel
    Friend WithEvents CardTotalBuku As Panel
    Friend WithEvents LblTotalBuku As Label
    Friend WithEvents LblJudulTotalBuku As Label
    Friend WithEvents LblTerlambat As Label
    Friend WithEvents LblJudulTerlambat As Label
    Friend WithEvents LblDipinjam As Label
    Friend WithEvents LblJudulDipinjam As Label
    Friend WithEvents LblTotalPeminjam As Label
    Friend WithEvents LblJudulTotalPeminjam As Label
    Friend WithEvents DgvTransaksi As DataGridView

End Class
