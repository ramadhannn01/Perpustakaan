Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilkanStatistik()
        TampilkanTransaksi()


    End Sub

    Private Sub TampilkanStatistik()

        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()

            ' Total buku
            Dim cmdBuku As New MySqlCommand(
                "SELECT COUNT(*) FROM buku", conn)

            lblTotalBuku.Text =
                cmdBuku.ExecuteScalar().ToString()


            ' Total peminjam
            Dim cmdPeminjam As New MySqlCommand(
                "SELECT COUNT(*) FROM peminjam", conn)

            LblTotalPeminjam.Text =
                cmdPeminjam.ExecuteScalar().ToString()


            ' Sedang dipinjam
            Dim cmdDipinjam As New MySqlCommand(
                "SELECT COUNT(*) FROM transaksi WHERE status='Dipinjam'", conn)

            LblDipinjam.Text =
                cmdDipinjam.ExecuteScalar().ToString()


            ' Terlambat
            Dim cmdTerlambat As New MySqlCommand(
                "SELECT COUNT(*) FROM transaksi " &
                "WHERE status='Dipinjam' " &
                "AND tanggal_jatuh_tempo < CURDATE()", conn)

            LblTerlambat.Text =
                cmdTerlambat.ExecuteScalar().ToString()

        Catch ex As Exception

            MessageBox.Show("Gagal mengambil statistik: " &
                            ex.Message)

        End Try

    End Sub

    Private Sub TampilkanTransaksi()

        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()

            Dim query As String =
                "SELECT t.id_transaksi, " &
                "p.nama, " &
                "b.judul_buku, " &
                "t.tanggal_pinjam, " &
                "t.status " &
                "FROM transaksi t " &
                "JOIN peminjam p ON t.id_peminjam = p.id_peminjam " &
                "JOIN detail_transaksi d ON t.id_transaksi = d.id_transaksi " &
                "JOIN buku b ON d.id_buku = b.id_buku " &
                "ORDER BY t.id_transaksi DESC"

            Dim adapter As New MySqlDataAdapter(query, conn)

            Dim dt As New DataTable()

            adapter.Fill(dt)

            DgvTransaksi.DataSource = dt

            DgvTransaksi.Columns("id_transaksi").HeaderText =
                "ID Transaksi"

            DgvTransaksi.Columns("nama").HeaderText =
                "Nama Peminjam"

            DgvTransaksi.Columns("judul_buku").HeaderText =
                "Judul Buku"

            DgvTransaksi.Columns("tanggal_pinjam").HeaderText =
                "Tanggal Pinjam"

            DgvTransaksi.Columns("status").HeaderText =
                "Status"

        Catch ex As Exception

            MessageBox.Show("Gagal menampilkan transaksi: " &
                            ex.Message)

        End Try

    End Sub

    Private Sub BtnBuku_Click(sender As Object, e As EventArgs) Handles BtnBuku.Click
        Dim form As New FormBuku()

        form.ShowDialog()

        TampilkanStatistik()
        TampilkanTransaksi()
    End Sub
End Class


