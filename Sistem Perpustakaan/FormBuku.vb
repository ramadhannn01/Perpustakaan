Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FormBuku
    Private Sub FormBuku_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()

    End Sub

    Private Sub TampilData()

        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()

            Dim query As String =
                "SELECT * FROM buku ORDER BY id_buku DESC"

            Dim adapter As New MySqlDataAdapter(query, conn)

            Dim dt As New DataTable()

            adapter.Fill(dt)

            DgvBuku.DataSource = dt

        Catch ex As Exception

            MessageBox.Show("Gagal menampilkan data: " &
                            ex.Message)

        End Try

    End Sub

    Private Sub BersihkanForm()

        TxtId.Clear()
        TxtJudulBuku.Clear()
        TxtPenulis.Clear()
        TxtPenerbit.Clear()
        TxtTahun.Clear()
        TxtStok.Clear()

        CmbKategori.SelectedIndex = -1

        TxtId.Focus()

    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click

        If TxtId.Text = "" OrElse
        TxtJudulBuku.Text = "" OrElse
       TxtPenulis.Text = "" OrElse
       TxtPenerbit.Text = "" OrElse
       TxtTahun.Text = "" OrElse
       CmbKategori.SelectedIndex = -1 OrElse
       TxtStok.Text = "" Then

            MessageBox.Show("Semua data harus diisi!")
            Return

        End If

        Dim tahun As Integer
        Dim stok As Integer

        If Not Integer.TryParse(TxtTahun.Text, tahun) OrElse
           tahun < 1000 OrElse tahun > Date.Now.Year Then

            MessageBox.Show("Tahun terbit tidak valid!")
            Return

        End If

        If Not Integer.TryParse(TxtStok.Text, stok) OrElse stok < 0 Then

            MessageBox.Show("Stok harus berupa angka minimal 0!")
            Return

        End If

        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()

            Dim query As String =
                "INSERT INTO buku " &
                "(id_buku, judul_buku, penulis, penerbit, " &
                "tahun_terbit, kategori, stok) " &
                "VALUES (@id, @judul, @penulis, @penerbit, " &
                "@tahun, @kategori, @stok)"

            Using cmd As New MySqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@id", TxtId.Text.Trim())
                cmd.Parameters.AddWithValue("@judul", TxtJudulBuku.Text.Trim())
                cmd.Parameters.AddWithValue("@penulis", TxtPenulis.Text.Trim())
                cmd.Parameters.AddWithValue("@penerbit", TxtPenerbit.Text.Trim())
                cmd.Parameters.AddWithValue("@tahun", tahun)
                cmd.Parameters.AddWithValue("@kategori", CmbKategori.Text)
                cmd.Parameters.AddWithValue("@stok", stok)

                cmd.ExecuteNonQuery()

            End Using

            MessageBox.Show("Data buku berhasil disimpan!")

            TampilData()
            BersihkanForm()

        Catch ex As Exception

            MessageBox.Show("Gagal menyimpan data: " & ex.Message)

        End Try
    End Sub



    Private Sub BtnBersihkan_Click(sender As Object, e As EventArgs) Handles BtnBersihkan.Click
        BersihkanForm()
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If DgvBuku.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih buku yang ingin dihapus!")
            Return
        End If

        ' Mengambil ID buku
        Dim idBuku As Integer = Convert.ToInt32(
            DgvBuku.CurrentRow.Cells("id_buku").Value
        )

        ' Konfirmasi penghapusan
        Dim hasil As DialogResult = MessageBox.Show(
            "Yakin ingin menghapus data buku ini?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If hasil = DialogResult.Yes Then

            Try

                Dim conn As MySqlConnection = Koneksi.GetConnection()

                Dim query As String = "DELETE FROM buku WHERE id_buku = @id"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", idBuku)


                    cmd.ExecuteNonQuery()

                End Using



                MessageBox.Show("Data buku berhasil dihapus!")

                TampilData()

            Catch ex As Exception
                MessageBox.Show("Gagal menghapus data: " & ex.Message)
            End Try

        End If

    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs) Handles BtnEdit.Click


        Try
            ' Validasi ID buku
            If TxtId.Text = "" Then
                MessageBox.Show("Pilih data buku terlebih dahulu!")
                Exit Sub
            End If

            ' Membuat koneksi
            Dim conn As MySqlConnection = Koneksi.GetConnection()
            ' Query UPDATE
            Dim query As String = "UPDATE buku SET 
                                   judul_buku = @judul,
                                   penulis = @penulis,
                                   penerbit = @penerbit,
                                   tahun_terbit = @tahun
                                   WHERE id_buku = @id"

            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@judul", TxtJudulBuku.Text)
            cmd.Parameters.AddWithValue("@penulis", TxtPenulis.Text)
            cmd.Parameters.AddWithValue("@penerbit", TxtPenerbit.Text)
            cmd.Parameters.AddWithValue("@tahun", TxtTahun.Text)
            cmd.Parameters.AddWithValue("@id", TxtId.Text)

            cmd.ExecuteNonQuery()



            MessageBox.Show("Data buku berhasil diperbarui!")

            ' Memuat ulang data
            TampilData()

        Catch ex As Exception
            MessageBox.Show("Gagal mengedit data: " & ex.Message)
        End Try

    End Sub


End Class