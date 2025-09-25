Public Class Form1
    Dim danhSachHocSinh As New List(Of HocSinh)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim maHS As String = TxtMaHS.Text.Trim()
        Dim tenHS As String = txtTenHS.Text.Trim()
        Dim lop As String = txtLop.Text.Trim()


        If maHS = "" Or tenHS = "" Or lop = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin học sinh.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        Dim hs As New HocSinh()
        hs.MaHS = maHS
        hs.TenHS = tenHS
        hs.Lop = lop


        danhSachHocSinh.Add(hs)


        dgvHocSinh.DataSource = Nothing
        dgvHocSinh.DataSource = danhSachHocSinh

        TxtMaHS.Clear()
        txtTenHS.Clear()
        txtLop.Clear()
        TxtMaHS.Focus()
    End Sub

    Private Sub dgvHocSinh_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHocSinh.CellContentClick
        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvHocSinh.Rows.Count Then
            ' Lấy dòng được chọn
            Dim row As DataGridViewRow = dgvHocSinh.Rows(e.RowIndex)

            ' Gán dữ liệu từ dòng vào các TextBox
            TxtMaHS.Text = row.Cells("MaHS").Value.ToString()
            txtTenHS.Text = row.Cells("TenHS").Value.ToString()
            txtLop.Text = row.Cells("Lop").Value.ToString()
        End If
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click

        If dgvHocSinh.CurrentRow IsNot Nothing Then
            Dim index As Integer = dgvHocSinh.CurrentRow.Index

            If index >= 0 AndAlso index < danhSachHocSinh.Count Then
                ' Cập nhật thông tin
                danhSachHocSinh(index).MaHS = TxtMaHS.Text.Trim()
                danhSachHocSinh(index).TenHS = txtTenHS.Text.Trim()
                danhSachHocSinh(index).Lop = txtLop.Text.Trim()

                dgvHocSinh.DataSource = Nothing
                dgvHocSinh.DataSource = danhSachHocSinh
            End If
        Else
            MessageBox.Show("Vui lòng chọn học sinh để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles txtTimKiem.Click
        Dim tuKhoa As String = txtTimKiem.Text.Trim().ToLower()

        Dim ketQua = danhSachHocSinh.Where(Function(hs) hs.MaHS.ToLower().Contains(tuKhoa) OrElse
                                                     hs.TenHS.ToLower().Contains(tuKhoa) OrElse
                                                     hs.Lop.ToLower().Contains(tuKhoa)).ToList()

        dgvHocSinh.DataSource = Nothing
        dgvHocSinh.DataSource = ketQua
    End Sub

    Private Sub bnHienThiTatCa_Click(sender As Object, e As EventArgs) Handles bnHienThiTatCa.Click
        dgvHocSinh.DataSource = Nothing
        dgvHocSinh.DataSource = danhSachHocSinh
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dgvHocSinh.CurrentRow IsNot Nothing Then
            Dim index As Integer = dgvHocSinh.CurrentRow.Index

            If index >= 0 AndAlso index < danhSachHocSinh.Count Then
                ' Xác nhận
                Dim result = MessageBox.Show("Bạn có chắc muốn xóa học sinh này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    danhSachHocSinh.RemoveAt(index)
                    dgvHocSinh.DataSource = Nothing
                    dgvHocSinh.DataSource = danhSachHocSinh
                End If
            End If
        Else
            MessageBox.Show("Vui lòng chọn học sinh để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim result As DialogResult = MessageBox.Show("Bạn có chắc muốn xoá toàn bộ học sinh?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then

            danhSachHocSinh.Clear()


            dgvHocSinh.DataSource = Nothing
            dgvHocSinh.DataSource = danhSachHocSinh

            TxtMaHS.Clear()
            txtTenHS.Clear()
            txtLop.Clear()
        End If
    End Sub
End Class
