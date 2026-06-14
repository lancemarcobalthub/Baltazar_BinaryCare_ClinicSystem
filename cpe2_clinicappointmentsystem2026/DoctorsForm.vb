Imports MySql.Data.MySqlClient

Public Class DoctorsForm

    Private Sub DoctorsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvUpcoming.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUpcoming.MultiSelect = False
        dgvUpcoming.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        LoadUpcomingAppointments()
    End Sub


    Private Sub LoadUpcomingAppointments()
        Try
            Connect()

            Dim query As String

            If Session.CurrentRole = "admin" Then

                query =
                "SELECT 
                a.appointment_id,
                CONCAT(p.first_name,' ',p.last_name) AS PatientName,
                p.contact_number,
                CONCAT(d.first_name,' ',d.last_name) AS DoctorName,
                a.appointment_date,
                a.appointment_time,
                a.reason,
                a.status
                FROM appointments a
                JOIN patients p ON a.patient_id = p.patient_id
                JOIN doctors d ON a.doctor_id = d.doctor_id
                WHERE a.status='scheduled'
                AND a.appointment_date >= CURDATE()
                ORDER BY a.appointment_date, a.appointment_time"

            Else

                query =
                "SELECT 
                a.appointment_id,
                CONCAT(p.first_name,' ',p.last_name) AS PatientName,
                p.contact_number,
                CONCAT(d.first_name,' ',d.last_name) AS DoctorName,
                a.appointment_date,
                a.appointment_time,
                a.reason,
                a.status
                FROM appointments a
                JOIN patients p ON a.patient_id = p.patient_id
                JOIN doctors d ON a.doctor_id = d.doctor_id
                WHERE a.doctor_id=@doctor
                AND a.status='scheduled'
                AND a.appointment_date >= CURDATE()
                ORDER BY a.appointment_date, a.appointment_time"

            End If


            Dim da As New MySqlDataAdapter(query, conn)

            If Session.CurrentRole <> "admin" Then
                da.SelectCommand.Parameters.AddWithValue("@doctor", Session.CurrentDoctorID)
            End If

            Dim dt As New DataTable
            da.Fill(dt)

            dgvUpcoming.DataSource = dt


            If dgvUpcoming.Columns.Contains("appointment_id") Then
                dgvUpcoming.Columns("appointment_id").Visible = False
            End If


            dgvUpcoming.Columns("PatientName").HeaderText = "Patient"
            dgvUpcoming.Columns("contact_number").HeaderText = "Contact"
            dgvUpcoming.Columns("DoctorName").HeaderText = "Doctor"
            dgvUpcoming.Columns("appointment_date").HeaderText = "Date"
            dgvUpcoming.Columns("appointment_time").HeaderText = "Time"
            dgvUpcoming.Columns("reason").HeaderText = "Reason"
            dgvUpcoming.Columns("status").HeaderText = "Status"


            For Each col As DataGridViewColumn In dgvUpcoming.Columns
                col.MinimumWidth = 120
            Next

            dgvUpcoming.AutoResizeColumns()

            dgvUpcoming.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub btnMarkCompleted_Click(sender As Object, e As EventArgs) Handles btnMarkCompleted.Click
        Try
            If dgvUpcoming.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select an appointment first.")
                Exit Sub
            End If

            Dim appointmentID As Integer =
                dgvUpcoming.SelectedRows(0).Cells("appointment_id").Value

            Dim confirm As DialogResult =
                MessageBox.Show("Mark this appointment as completed?",
                                "Confirm",
                                MessageBoxButtons.YesNo)
            If confirm = DialogResult.No Then Exit Sub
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


    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Session.CurrentUserID = 0
        Session.CurrentPatientID = 0
        Session.CurrentDoctorID = 0
        Session.CurrentRole = ""
        Session.CurrentName = ""

        LoginMenu.Show()
        Me.Close()
    End Sub


    Private Sub DoctorsForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Session.CurrentUserID <> 0 Then
            LoginMenu.Show()
        End If
    End Sub


    Private Sub btnRecords_Click(sender As Object, e As EventArgs) Handles btnRecords.Click
        Dim p As New MedicalRecordsForm
        p.Show()
    End Sub

End Class