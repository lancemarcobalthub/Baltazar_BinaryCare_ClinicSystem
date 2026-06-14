<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainMenu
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainMenu))
        Me.btnPatients = New System.Windows.Forms.Button()
        Me.btnDoctors = New System.Windows.Forms.Button()
        Me.btnAppointments = New System.Windows.Forms.Button()
        Me.btnRecords = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.dgvUpcomingAdmin = New System.Windows.Forms.DataGridView()
        Me.btnRefreshAppointments = New System.Windows.Forms.Button()
        Me.btnMarkCompleted = New System.Windows.Forms.Button()
        Me.btnMarkCancelled = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.dgvUpcomingAdmin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnPatients
        '
        Me.btnPatients.BackColor = System.Drawing.Color.Gold
        Me.btnPatients.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPatients.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnPatients.Location = New System.Drawing.Point(862, 62)
        Me.btnPatients.Margin = New System.Windows.Forms.Padding(4)
        Me.btnPatients.Name = "btnPatients"
        Me.btnPatients.Size = New System.Drawing.Size(219, 39)
        Me.btnPatients.TabIndex = 9
        Me.btnPatients.Text = "Patients's Form Sample"
        Me.btnPatients.UseVisualStyleBackColor = False
        '
        'btnDoctors
        '
        Me.btnDoctors.BackColor = System.Drawing.Color.Gold
        Me.btnDoctors.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDoctors.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnDoctors.Location = New System.Drawing.Point(862, 109)
        Me.btnDoctors.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDoctors.Name = "btnDoctors"
        Me.btnDoctors.Size = New System.Drawing.Size(219, 38)
        Me.btnDoctors.TabIndex = 10
        Me.btnDoctors.Text = "Doctor's Form Sample"
        Me.btnDoctors.UseVisualStyleBackColor = False
        '
        'btnAppointments
        '
        Me.btnAppointments.BackColor = System.Drawing.Color.Maroon
        Me.btnAppointments.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAppointments.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnAppointments.Location = New System.Drawing.Point(862, 244)
        Me.btnAppointments.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAppointments.Name = "btnAppointments"
        Me.btnAppointments.Size = New System.Drawing.Size(219, 119)
        Me.btnAppointments.TabIndex = 11
        Me.btnAppointments.Text = "All Past Appointments - History [Delete From Database Allowed]"
        Me.btnAppointments.UseVisualStyleBackColor = False
        '
        'btnRecords
        '
        Me.btnRecords.BackColor = System.Drawing.Color.DarkCyan
        Me.btnRecords.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRecords.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnRecords.Location = New System.Drawing.Point(862, 155)
        Me.btnRecords.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRecords.Name = "btnRecords"
        Me.btnRecords.Size = New System.Drawing.Size(219, 81)
        Me.btnRecords.TabIndex = 12
        Me.btnRecords.Text = "Past Medical Records - Doctor's Access Sample Only"
        Me.btnRecords.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.Maroon
        Me.btnLogout.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnLogout.Location = New System.Drawing.Point(862, 371)
        Me.btnLogout.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(219, 38)
        Me.btnLogout.TabIndex = 13
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'dgvUpcomingAdmin
        '
        Me.dgvUpcomingAdmin.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvUpcomingAdmin.BackgroundColor = System.Drawing.Color.PapayaWhip
        Me.dgvUpcomingAdmin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUpcomingAdmin.Location = New System.Drawing.Point(204, 50)
        Me.dgvUpcomingAdmin.MultiSelect = False
        Me.dgvUpcomingAdmin.Name = "dgvUpcomingAdmin"
        Me.dgvUpcomingAdmin.ReadOnly = True
        Me.dgvUpcomingAdmin.RowHeadersWidth = 51
        Me.dgvUpcomingAdmin.RowTemplate.Height = 24
        Me.dgvUpcomingAdmin.Size = New System.Drawing.Size(636, 354)
        Me.dgvUpcomingAdmin.TabIndex = 15
        '
        'btnRefreshAppointments
        '
        Me.btnRefreshAppointments.BackColor = System.Drawing.Color.Gold
        Me.btnRefreshAppointments.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshAppointments.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnRefreshAppointments.Location = New System.Drawing.Point(862, 15)
        Me.btnRefreshAppointments.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRefreshAppointments.Name = "btnRefreshAppointments"
        Me.btnRefreshAppointments.Size = New System.Drawing.Size(219, 39)
        Me.btnRefreshAppointments.TabIndex = 16
        Me.btnRefreshAppointments.Text = "Refresh"
        Me.btnRefreshAppointments.UseVisualStyleBackColor = False
        '
        'btnMarkCompleted
        '
        Me.btnMarkCompleted.BackColor = System.Drawing.Color.DarkCyan
        Me.btnMarkCompleted.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMarkCompleted.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnMarkCompleted.Location = New System.Drawing.Point(655, 411)
        Me.btnMarkCompleted.Margin = New System.Windows.Forms.Padding(4)
        Me.btnMarkCompleted.Name = "btnMarkCompleted"
        Me.btnMarkCompleted.Size = New System.Drawing.Size(185, 38)
        Me.btnMarkCompleted.TabIndex = 17
        Me.btnMarkCompleted.Text = "Mark as Completed"
        Me.btnMarkCompleted.UseVisualStyleBackColor = False
        '
        'btnMarkCancelled
        '
        Me.btnMarkCancelled.BackColor = System.Drawing.Color.Maroon
        Me.btnMarkCancelled.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMarkCancelled.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnMarkCancelled.Location = New System.Drawing.Point(462, 411)
        Me.btnMarkCancelled.Margin = New System.Windows.Forms.Padding(4)
        Me.btnMarkCancelled.Name = "btnMarkCancelled"
        Me.btnMarkCancelled.Size = New System.Drawing.Size(185, 38)
        Me.btnMarkCancelled.TabIndex = 18
        Me.btnMarkCancelled.Text = "Mark as Cancelled"
        Me.btnMarkCancelled.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(198, 9)
        Me.Label1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(375, 35)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "All Upcoming Appointments"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(10, 50)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(145, 117)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 21
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(16, 170)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(141, 69)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "BINARYCARE " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "HEALTH " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "CLINIC" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 16.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Maroon
        Me.Label4.Location = New System.Drawing.Point(28, 15)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(109, 32)
        Me.Label4.TabIndex = 24
        Me.Label4.Text = "ADMIN"
        '
        'MainMenu
        '
        Me.AccessibleRole = System.Windows.Forms.AccessibleRole.None
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightBlue
        Me.ClientSize = New System.Drawing.Size(1096, 467)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnMarkCancelled)
        Me.Controls.Add(Me.btnMarkCompleted)
        Me.Controls.Add(Me.btnRefreshAppointments)
        Me.Controls.Add(Me.dgvUpcomingAdmin)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.btnRecords)
        Me.Controls.Add(Me.btnAppointments)
        Me.Controls.Add(Me.btnDoctors)
        Me.Controls.Add(Me.btnPatients)
        Me.Font = New System.Drawing.Font("Times New Roman", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "MainMenu"
        Me.Text = "Admin's Menu"
        CType(Me.dgvUpcomingAdmin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnPatients As Button
    Friend WithEvents btnDoctors As Button
    Friend WithEvents btnAppointments As Button
    Friend WithEvents btnRecords As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents dgvUpcomingAdmin As DataGridView
    Friend WithEvents btnRefreshAppointments As Button
    Friend WithEvents btnMarkCompleted As Button
    Friend WithEvents btnMarkCancelled As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
End Class
