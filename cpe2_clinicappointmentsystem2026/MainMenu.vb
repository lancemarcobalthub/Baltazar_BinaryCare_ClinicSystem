Imports MySql.Data.MySqlClient

Public Class MainMenu 'ADMINMENUU

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvUpcomingAdmin.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUpcomingAdmin.MultiSelect = False
        dgvUpcomingAdmin.ReadOnly = True
        dgvUpcomingAdmin.AllowUserToAddRows = False
        dgvUpcomingAdmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        LoadUpcomingAppointments()
    End Sub

    Private Sub LoadUpcomingAppointments()
        Try
            Connect()

            Dim query As String =
            "SELECT
                a.appointment_id,
                CONCAT(p.first_name,' ',p.last_name) AS PatientName,
                CONCAT(d.first_name,' ',d.last_name) AS DoctorName,
                a.appointment_date,
                a.appointment_time,
                a.reason,
                a.status
            FROM appointments a
            JOIN patients p ON a.patient_id = p.patient_id
            JOIN doctors d ON a.doctor_id = d.doctor_id
            WHERE a.status='scheduled'
            ORDER BY a.appointment_date, a.appointment_time"

            Dim da As New MySqlDataAdapter(query, conn)

            Dim dt As New DataTable
            da.Fill(dt)

            dgvUpcomingAdmin.DataSource = dt


            If dgvUpcomingAdmin.Columns.Contains("appointment_id") Then
                dgvUpcomingAdmin.Columns("appointment_id").Visible = False
            End If


            dgvUpcomingAdmin.Columns("PatientName").HeaderText = "Patient"
            dgvUpcomingAdmin.Columns("DoctorName").HeaderText = "Doctor"
            dgvUpcomingAdmin.Columns("appointment_date").HeaderText = "Date"
            dgvUpcomingAdmin.Columns("appointment_time").HeaderText = "Time"
            dgvUpcomingAdmin.Columns("reason").HeaderText = "Reason"
            dgvUpcomingAdmin.Columns("status").HeaderText = "Status"


            For Each col As DataGridViewColumn In dgvUpcomingAdmin.Columns
                col.MinimumWidth = 120
            Next

            dgvUpcomingAdmin.AutoResizeColumns()

            dgvUpcomingAdmin.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


    Private Sub btnMarkCompleted_Click(sender As Object, e As EventArgs) Handles btnMarkCompleted.Click
        Try
            If dgvUpcomingAdmin.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select an appointment.")
                Exit Sub
            End If

            Dim appointmentID As Integer =
                dgvUpcomingAdmin.SelectedRows(0).Cells("appointment_id").Value

            Connect()

            Dim cmd As New MySqlCommand(
            "UPDATE appointments
             SET status='completed'
             WHERE appointment_id=@id", conn)

            cmd.Parameters.AddWithValue("@id", appointmentID)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Appointment marked as completed.")

            LoadUpcomingAppointments()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


    Private Sub btnMarkCancelled_Click(sender As Object, e As EventArgs) Handles btnMarkCancelled.Click
        Try
            If dgvUpcomingAdmin.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select an appointment.")
                Exit Sub
            End If

            Dim appointmentID As Integer =
                dgvUpcomingAdmin.SelectedRows(0).Cells("appointment_id").Value

            Dim confirm As DialogResult =
                MessageBox.Show("Cancel this appointment?",
                                "Confirm",
                                MessageBoxButtons.YesNo)

            If confirm = DialogResult.No Then Exit Sub

            Connect()

            Dim cmd As New MySqlCommand(
            "UPDATE appointments
             SET status='cancelled'
             WHERE appointment_id=@id", conn)

            cmd.Parameters.AddWithValue("@id", appointmentID)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Appointment cancelled.")

            LoadUpcomingAppointments()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnRefreshAppointments_Click(sender As Object, e As EventArgs) Handles btnRefreshAppointments.Click
        LoadUpcomingAppointments()
    End Sub

    Private Sub btnPatients_Click(sender As Object, e As EventArgs) Handles btnPatients.Click
        Dim p As New PatientsForm
        p.Show()
    End Sub

    Private Sub btnDoctors_Click(sender As Object, e As EventArgs) Handles btnDoctors.Click
        Dim p As New DoctorsForm
        p.Show()
    End Sub

    Private Sub btnAppointments_Click(sender As Object, e As EventArgs) Handles btnAppointments.Click
        Dim p As New AppointmentsForm
        p.Show()
    End Sub

    Private Sub btnRecords_Click(sender As Object, e As EventArgs) Handles btnRecords.Click
        Dim p As New MedicalRecordsForm
        p.Show()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LoginMenu.Show()
        Me.Close()
    End Sub

    Private Sub PatientsForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Session.CurrentUserID <> 0 Then
            LoginMenu.Show()
        End If
    End Sub

End Class