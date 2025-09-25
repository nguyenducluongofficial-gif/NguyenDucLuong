<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lblMaHS = New System.Windows.Forms.Label()
        Me.TxtMaHS = New System.Windows.Forms.TextBox()
        Me.lblTenHS = New System.Windows.Forms.Label()
        Me.txtTenHS = New System.Windows.Forms.TextBox()
        Me.lblLop = New System.Windows.Forms.Label()
        Me.txtLop = New System.Windows.Forms.TextBox()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.dgvHocSinh = New System.Windows.Forms.DataGridView()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.txtTimKiem = New System.Windows.Forms.Button()
        Me.bnHienThiTatCa = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        CType(Me.dgvHocSinh, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblMaHS
        '
        Me.lblMaHS.AutoSize = True
        Me.lblMaHS.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaHS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblMaHS.Location = New System.Drawing.Point(89, 44)
        Me.lblMaHS.Name = "lblMaHS"
        Me.lblMaHS.Size = New System.Drawing.Size(129, 22)
        Me.lblMaHS.TabIndex = 0
        Me.lblMaHS.Text = "Mã Học Sinh "
        '
        'TxtMaHS
        '
        Me.TxtMaHS.Location = New System.Drawing.Point(277, 25)
        Me.TxtMaHS.Multiline = True
        Me.TxtMaHS.Name = "TxtMaHS"
        Me.TxtMaHS.Size = New System.Drawing.Size(159, 41)
        Me.TxtMaHS.TabIndex = 1
        '
        'lblTenHS
        '
        Me.lblTenHS.AutoSize = True
        Me.lblTenHS.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTenHS.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblTenHS.Location = New System.Drawing.Point(89, 145)
        Me.lblTenHS.Name = "lblTenHS"
        Me.lblTenHS.Size = New System.Drawing.Size(132, 22)
        Me.lblTenHS.TabIndex = 2
        Me.lblTenHS.Text = "Tên Học Sinh"
        '
        'txtTenHS
        '
        Me.txtTenHS.Location = New System.Drawing.Point(277, 126)
        Me.txtTenHS.Multiline = True
        Me.txtTenHS.Name = "txtTenHS"
        Me.txtTenHS.Size = New System.Drawing.Size(159, 41)
        Me.txtTenHS.TabIndex = 3
        '
        'lblLop
        '
        Me.lblLop.AutoSize = True
        Me.lblLop.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLop.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblLop.Location = New System.Drawing.Point(89, 248)
        Me.lblLop.Name = "lblLop"
        Me.lblLop.Size = New System.Drawing.Size(43, 22)
        Me.lblLop.TabIndex = 4
        Me.lblLop.Text = "Lớp"
        '
        'txtLop
        '
        Me.txtLop.Location = New System.Drawing.Point(277, 235)
        Me.txtLop.Multiline = True
        Me.txtLop.Name = "txtLop"
        Me.txtLop.Size = New System.Drawing.Size(159, 41)
        Me.txtLop.TabIndex = 5
        '
        'btnThem
        '
        Me.btnThem.BackColor = System.Drawing.Color.LightCoral
        Me.btnThem.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(737, 543)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(119, 44)
        Me.btnThem.TabIndex = 6
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = False
        '
        'dgvHocSinh
        '
        Me.dgvHocSinh.BackgroundColor = System.Drawing.SystemColors.Control
        Me.dgvHocSinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHocSinh.Location = New System.Drawing.Point(725, 235)
        Me.dgvHocSinh.Name = "dgvHocSinh"
        Me.dgvHocSinh.RowHeadersWidth = 51
        Me.dgvHocSinh.RowTemplate.Height = 24
        Me.dgvHocSinh.Size = New System.Drawing.Size(579, 255)
        Me.dgvHocSinh.TabIndex = 7
        '
        'btnSua
        '
        Me.btnSua.BackColor = System.Drawing.Color.LightCoral
        Me.btnSua.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(947, 543)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(119, 44)
        Me.btnSua.TabIndex = 8
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = False
        '
        'txtTimKiem
        '
        Me.txtTimKiem.BackColor = System.Drawing.Color.LightCoral
        Me.txtTimKiem.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTimKiem.Location = New System.Drawing.Point(1142, 543)
        Me.txtTimKiem.Name = "txtTimKiem"
        Me.txtTimKiem.Size = New System.Drawing.Size(119, 44)
        Me.txtTimKiem.TabIndex = 9
        Me.txtTimKiem.Text = "Tìm Kiếm "
        Me.txtTimKiem.UseVisualStyleBackColor = False
        '
        'bnHienThiTatCa
        '
        Me.bnHienThiTatCa.BackColor = System.Drawing.Color.FloralWhite
        Me.bnHienThiTatCa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bnHienThiTatCa.Location = New System.Drawing.Point(229, 342)
        Me.bnHienThiTatCa.Name = "bnHienThiTatCa"
        Me.bnHienThiTatCa.Size = New System.Drawing.Size(207, 44)
        Me.bnHienThiTatCa.TabIndex = 10
        Me.bnHienThiTatCa.Text = "Hiển Lại Tất Cả"
        Me.bnHienThiTatCa.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.MistyRose
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(229, 506)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(207, 45)
        Me.Button1.TabIndex = 11
        Me.Button1.Text = "Xóa Toàn Bộ "
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btnXoa
        '
        Me.btnXoa.BackColor = System.Drawing.Color.BurlyWood
        Me.btnXoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(229, 428)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(207, 44)
        Me.btnXoa.TabIndex = 12
        Me.btnXoa.Text = "Xóa Dòng"
        Me.btnXoa.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.BackgroundImage = Global.QuanLyTruonghoc.My.Resources.Resources.background_mau_xanh_khai_giang_truong_hoc_024037383
        Me.ClientSize = New System.Drawing.Size(1316, 623)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.bnHienThiTatCa)
        Me.Controls.Add(Me.txtTimKiem)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.dgvHocSinh)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.txtLop)
        Me.Controls.Add(Me.lblLop)
        Me.Controls.Add(Me.txtTenHS)
        Me.Controls.Add(Me.lblTenHS)
        Me.Controls.Add(Me.TxtMaHS)
        Me.Controls.Add(Me.lblMaHS)
        Me.Name = "Form1"
        Me.Text = "Quản Lý Trường Học "
        CType(Me.dgvHocSinh, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblMaHS As Label
    Friend WithEvents TxtMaHS As TextBox
    Friend WithEvents lblTenHS As Label
    Friend WithEvents txtTenHS As TextBox
    Friend WithEvents lblLop As Label
    Friend WithEvents txtLop As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents dgvHocSinh As DataGridView
    Friend WithEvents btnSua As Button
    Friend WithEvents txtTimKiem As Button
    Friend WithEvents bnHienThiTatCa As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btnXoa As Button
End Class
