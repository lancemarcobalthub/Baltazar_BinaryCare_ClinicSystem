Imports MySql.Data.MySqlClient

Public Class PatientsForm

    Private Sub PatientsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'configure time picker
        dtAppointmentTime.Format = DateTimePickerFormat.Custom
        dtAppointmentTime.CustomFormat = "hh:mm tt"
        dtAppointmentTime.ShowUpDown = True

        'force full row selection
        dgvUpcoming.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUpcoming.MultiSelect = False
        dgvUpcoming.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistory.MultiSelect = False
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        LoadDoctors()
        LoadUpcomingAppointments()
        LoadPastAppointments()
    End Sub


    Private Sub LoadDoctors() 'doctors
        Try
            Connect()

            Dim da As New MySqlDataAdapter(
            "SELECT doctor_id,
            CONCAT(first_name,' ',last_name,' - ',specialization) AS DoctorName
            FROM doctors", conn)

            Dim dt As New DataTable
            da.Fill(dt)

            cmbDoctor.DataSource = dt
            cmbDoctor.DisplayMember = "DoctorName"
            cmbDoctor.ValueMember = "doctor_id"

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub LoadUpcomingAppointments() 'upcomingpatient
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
            JOIN doctors d ON a.doctor_id = d.doctor_id
            JOIN patients p ON a.patient_id = p.patient_id
            WHERE a.patient_id=@pid
            AND a.appointment_date >= CURDATE()
            AND a.status='scheduled'
            ORDER BY a.appointment_date"

            Dim da As New MySqlDataAdapter(query, conn)
            da.SelectCommand.Parameters.AddWithValue("@pid", Session.CurrentPatientID)

            Dim dt As New DataTable
            da.Fill(dt)

            dgvUpcoming.DataSource = dt

            dgvUpcoming.Columns("appointment_id").Visible = False

            dgvUpcoming.Columns("PatientName").HeaderText = "Patient"
            dgvUpcoming.Columns("DoctorName").HeaderText = "Doctor"
            dgvUpcoming.Columns("appointment_date").HeaderText = "Date"
            dgvUpcoming.Columns("appointment_time").HeaderText = "Time"
            dgvUpcoming.Columns("reason").HeaderText = "Reason"
            dgvUpcoming.Columns("status").HeaderText = "Status"

            For Each col As DataGridViewColumn In dgvUpcoming.Columns
                col.MinimumWidth = 120
            Next

            dgvUpcoming.AutoResizeColumns()
            dgvUpcoming.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


    Private Sub LoadPastAppointments() 'pastpatient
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
            JOIN doctors d ON a.doctor_id = d.doctor_id
            JOIN patients p ON a.patient_id = p.patient_id
            WHERE a.patient_id=@pid
            AND (a.appointment_date < CURDATE() OR a.status='cancelled' OR a.status='completed')
            ORDER BY a.appointment_date DESC"

            Dim da As New MySqlDataAdapter(query, conn)
            da.SelectCommand.Parameters.AddWithValue("@pid", Session.CurrentPatientID)

            Dim dt As New DataTable
            da.Fill(dt)

            dgvHistory.DataSource = dt

            dgvHistory.Columns("appointment_id").Visible = False

            dgvHistory.Columns("PatientName").HeaderText = "Patient"
            dgvHistory.Columns("DoctorName").HeaderText = "Doctor"
            dgvHistory.Columns("appointment_date").HeaderText = "Date"
            dgvHistory.Columns("appointment_time").HeaderText = "Time"
            dgvHistory.Columns("reason").HeaderText = "Reason"
            dgvHistory.Columns("status").HeaderText = "Status"

            For Each col As DataGridViewColumn In dgvHistory.Columns
                col.MinimumWidth = 120
            Next

            dgvHistory.AutoResizeColumns()
            dgvHistory.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub dtAppointmentTime_ValueChanged(sender As Object, e As EventArgs) Handles dtAppointmentTime.ValueChanged
        Dim t As DateTime = dtAppointmentTime.Value
        Dim minute As Integer = t.Minute
        Dim snappedMinute As Integer =
            If(minute < 15, 0,
            If(minute < 30, 15,
            If(minute < 45, 30, 45)))
        dtAppointmentTime.Value = New DateTime(t.Year, t.Month, t.Day, t.Hour, snappedMinute, 0)
    End Sub


    Private Sub btnCreateAppointment_Click(sender As Object, e As EventArgs) Handles btnCreateAppointment.Click
        Try
            Dim selectedDate As Date = dtAppointmentDate.Value.Date
            Dim selectedTime As String = dtAppointmentTime.Value.ToString("HH:mm") & ":00"

            If selectedDate < Date.Today Then
                MessageBox.Show("Appointment date cannot be in the past.")
                Exit Sub
            End If

            Dim clinicOpen As TimeSpan = TimeSpan.Parse("08:00:00")
            Dim clinicClose As TimeSpan = TimeSpan.Parse("17:00:00")

            Dim selectedTimeSpan As TimeSpan = dtAppointmentTime.Value.TimeOfDay

            If selectedTimeSpan < clinicOpen Or selectedTimeSpan > clinicClose Then
                MessageBox.Show("Clinic hours are 8:00 AM to 5:00 PM.")
                Exit Sub
            End If

            Connect()

            Dim checkCmd As New MySqlCommand(
            "SELECT COUNT(*) FROM appointments
             WHERE doctor_id=@doc
             AND appointment_date=@date
             AND appointment_time=@time", conn)

            checkCmd.Parameters.AddWithValue("@doc", cmbDoctor.SelectedValue)
            checkCmd.Parameters.AddWithValue("@date", selectedDate)
            checkCmd.Parameters.AddWithValue("@time", selectedTime)

            Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

            If count > 0 Then
                MessageBox.Show("This time slot is already taken.")
                Exit Sub
            End If

            Dim cmd As New MySqlCommand(
            "INSERT INTO appointments
            (patient_id,doctor_id,appointment_date,appointment_time,status,reason)
            VALUES(@p,@d,@date,@time,'scheduled',@reason)", conn)

            cmd.Parameters.AddWithValue("@p", Session.CurrentPatientID)
            cmd.Parameters.AddWithValue("@d", cmbDoctor.SelectedValue)
            cmd.Parameters.AddWithValue("@date", selectedDate)
            cmd.Parameters.AddWithValue("@time", selectedTime)
            cmd.Parameters.AddWithValue("@reason", txtReason.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Appointment successfully created.")

            LoadUpcomingAppointments()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadUpcomingAppointments()
        LoadPastAppointments()

        MessageBox.Show("Appointments refreshed.")
    End Sub

    Private Sub btnCancelAppointment_Click(sender As Object, e As EventArgs) Handles btnCancelAppointment.Click
        Try

            If dgvUpcoming.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select an appointment to cancel.")
                Exit Sub
            End If

            Dim appointmentID As Integer =
                dgvUpcoming.SelectedRows(0).Cells("appointment_id").Value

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
            LoadPastAppointments()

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

    Private Sub PatientsForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Session.CurrentUserID <> 0 Then
            LoginMenu.Show()
        End If
    End Sub

End Class