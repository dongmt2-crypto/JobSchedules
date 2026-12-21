Imports System.Threading
Imports System.IO
Imports System.Xml
Imports System.Data.SqlClient
Imports System.Data
Imports Microsoft.VisualBasic
Imports System.Threading.Thread
Imports System.Runtime.InteropServices

Public Class frmMyJobSchedulesEngine

    Const GWL_EXSTYLE As Integer = -20
    Const WS_EX_TOOLWINDOW As Integer = 128
    Const WS_EX_APPWINDOW As Integer = 262144
    Public dsJobs As New DataSet
    <DllImport("user32.dll")> _
    Public Shared Function SetWindowLong(ByVal window As IntPtr, ByVal index As Integer, ByVal value As Integer) As Integer
    End Function

    <DllImport("user32.dll")> _
    Public Shared Function GetWindowLong(ByVal window As IntPtr, ByVal index As Integer) As Integer
    End Function

    Private Sub frmMyJobSchedulesEngine_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dsJobs.ReadXml(Application.StartupPath + "\database\data.xml")

        'Make it gone from the ALT+TAB
        Dim windowStyle As Integer = GetWindowLong(Handle, GWL_EXSTYLE)
        SetWindowLong(Handle, GWL_EXSTYLE, windowStyle Or WS_EX_TOOLWINDOW)

    End Sub

    Private Sub JobsCheck()
        'kiem tra tat ca
        With dsJobs.Tables(0)
            For i As Integer = 0 To .Rows.Count - 1
                .Rows(i)("Job_Check") = "1"
            Next
            '("Job_Check") = "0" neu khong hop le
            For i As Integer = dsJobs.Tables(0).Rows.Count - 1 To 0 Step -1
                Dim Job_Type0 As String = .Rows(i)("Job_Type")
                Dim Job_From_Date0 As Date = GetDateOrMaxFrom(.Rows(i)("Job_From_Date"))
                Dim Job_To_Date0 As Date = GetDateOrMaxFrom(.Rows(i)("Job_To_Date"))

                ' job khong enabled
                If (.Rows(i)("Job_Enabled") = "0") Then
                    .Rows(i)("Job_Check") = "0"
                End If

                'Job  Now < Job_From_Date 
                If (Date.Now < Job_From_Date0) Then
                    .Rows(i)("Job_Check") = "0"
                End If

                ' Job co Job_Is_EndDate=1, Now > Job_To_Date, not Job_Type="1"
                If (.Rows(i)("Job_Is_EndDate") = "1" And Compare2Date2(Date.Now, Job_To_Date0) = 1 And (Job_Type0 <> "1")) Then
                    .Rows(i)("Job_Check") = "0"
                End If
            Next
        End With

        dsJobs.AcceptChanges()

        Dim Job_Type, Job_One_Time, Execution_Path, Execution_Parameter, DF_IsOnce As String
        Dim DF_Once_Time, DF_Start_Time, DF_End_Time, Weekly_Days As String
        Dim DF_Every_Minutes, Daily_Frequency, Weekly_Frequency, Monthly_Day, Monthly_Frequency As Integer
        Dim Job_From_Date, Job_To_Date, Job_One_Date As Date
        With dsJobs.Tables(0)            ' kiem tra, thoa dk thi thuc thi job   
            For i As Integer = 0 To .Rows.Count - 1
                If (dsJobs.Tables(0).Rows(i)("Job_Check") = "1") Then
                    Job_Type = .Rows(i)("Job_Type")
                    Job_From_Date = GetDateOrMaxFrom(.Rows(i)("Job_From_Date"))
                    Job_To_Date = GetDateOrMaxFrom(.Rows(i)("Job_To_Date"))
                    Job_One_Date = GetDateOrMaxFrom(.Rows(i)("Job_One_Date"))

                    Job_One_Time = IIf(IsDBNull(.Rows(i)("Job_One_Time")) = True, "00:00", .Rows(i)("Job_One_Time"))
                    Execution_Path = .Rows(i)("Execution_Path")
                    Execution_Parameter = .Rows(i)("Execution_Parameter")

                    DF_IsOnce = .Rows(i)("DF_IsOnce")
                    DF_Once_Time = IIf(IsDBNull(.Rows(i)("DF_Once_Time")) = True, "00:00", .Rows(i)("DF_Once_Time"))
                    DF_Every_Minutes = IIf(IsDBNull(.Rows(i)("DF_Every_Minutes")) = True, 0, .Rows(i)("DF_Every_Minutes"))
                    DF_Start_Time = IIf(IsDBNull(.Rows(i)("DF_Start_Time")) = True, "00:00", .Rows(i)("DF_Start_Time"))
                    DF_End_Time = IIf(IsDBNull(.Rows(i)("DF_End_Time")) = True, "00:00", .Rows(i)("DF_End_Time"))

                    Daily_Frequency = IIf(IsDBNull(.Rows(i)("Daily_Frequency")) = True, 0, .Rows(i)("Daily_Frequency"))
                    Weekly_Frequency = IIf(IsDBNull(.Rows(i)("Weekly_Frequency")) = True, 0, .Rows(i)("Weekly_Frequency"))
                    Weekly_Days = IIf(IsDBNull(.Rows(i)("Weekly_Days")) = True, "0000000", .Rows(i)("Weekly_Days"))
                    Monthly_Day = IIf(IsDBNull(.Rows(i)("Monthly_Day")) = True, 0, .Rows(i)("Monthly_Day"))
                    Monthly_Frequency = IIf(IsDBNull(.Rows(i)("Monthly_Frequency")) = True, 0, .Rows(i)("Monthly_Frequency"))

                    Select Case Job_Type
                        Case "1" 'for once time job
                            If (JobOnceCheck(Job_One_Date, Job_One_Time)) = True Then
                                ExecutionJob(Execution_Path, Execution_Parameter)
                            End If

                        Case "2" 'for daily job
                            If (JobDailyCheck(Job_From_Date, Daily_Frequency, DF_IsOnce, DF_Once_Time, DF_Every_Minutes, DF_Start_Time, DF_End_Time) = True) Then
                                ExecutionJob(Execution_Path, Execution_Parameter)
                            End If

                        Case "3" 'for weekly job 
                            If (JobWeeklyCheck(Job_From_Date, Weekly_Frequency, Weekly_Days, DF_IsOnce, DF_Once_Time, DF_Every_Minutes, DF_Start_Time, DF_End_Time) = True) Then
                                ExecutionJob(Execution_Path, Execution_Parameter)
                            End If

                        Case "4" 'for monthly job 
                            If (JobMonthlyCheck(Monthly_Day, Monthly_Frequency, Job_From_Date, DF_IsOnce, DF_Once_Time, DF_Every_Minutes, DF_Start_Time, DF_End_Time) = True) Then
                                ExecutionJob(Execution_Path, Execution_Parameter)
                            End If
                    End Select
                End If
            Next
        End With
        'Thread.CurrentThread.Abort()
    End Sub


    Private Sub ExecutionJob(ByVal Execution_Path As String, ByVal Execution_Parameter As String)

        If Not File.Exists(Execution_Path) And Not Execution_Path.StartsWith("http") Then
            Execution_Path = Application.StartupPath + "\Test_Message.exe"
        End If

        Dim startInfo As ProcessStartInfo
        startInfo = New ProcessStartInfo(Execution_Path)
        If (Execution_Parameter.Trim() <> "") Then
            startInfo.Arguments = Execution_Parameter
        End If
      
        Try
            Process.Start(startInfo)
        Catch ex As Exception
            Dim sw As StreamWriter
            sw = File.AppendText(Application.StartupPath + "\Errors_log.txt")
            sw.WriteLine("..........ERROR at " + Date.Now.ToShortDateString + " " + Date.Now.ToShortTimeString + "................")
            sw.WriteLine("..........File: " + Execution_Path + ", parameter: " + Execution_Parameter + "................")
            sw.WriteLine(ex.Message)
            sw.Close()
        End Try

    End Sub

    Private Sub timerEngine_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles timerEngine.Tick
        Try
            JobsCheck()
        Catch ex As Exception
            MessageBox.Show(ex.ToString(), Me.Text)
        End Try
    End Sub

    'for once time job
    Private Function JobOnceCheck(ByVal Job_One_Date As Date, ByVal Job_One_Time As String) As Boolean
        If (Compare2Date(Job_One_Date, Date.Now) = True And GetMinutes(Job_One_Time) = GetMinutesNow()) Then
            Return True
        Else : Return False
        End If
    End Function

    'job for daily
    Private Function JobDailyCheck(ByVal Job_From_Date As Date, ByVal Daily_Frequency As Integer, ByVal DF_IsOnce As String, ByVal DF_Once_Time As String, ByVal DF_Every_Minutes As Integer, ByVal DF_Start_Time As String, ByVal DF_End_Time As String) As Boolean
        ' xem xem da toi ngay chua (Datenow-ngaydatdau)%Day_frequency=0
        If (Daily_Frequency = 0) Then Return False

        Dim totaldays As Integer = Date.Now.Subtract(Job_From_Date).TotalDays
        If (Not totaldays Mod Daily_Frequency = 0) Then Return False

        ' truong hop chi lam mot lan/Day_frequency
        If (DF_IsOnce = "1") Then
            If (GetMinutes(DF_Once_Time) = GetMinutesNow()) Then
                Return True
            Else : Return False
            End If
        End If

        ' truong hop lam nhieu lan
        If (Not DF_IsOnce = "1") Then
            ' du lieu khong hop le
            If (DF_Every_Minutes = 0) Then Return False

            ' kiem tra xem thoi gian bat dau va ket thuc co thuoc khoang nay???/
            If (GetMinutesNow() < GetMinutes(DF_Start_Time) Or GetMinutesNow() > GetMinutes(DF_End_Time)) Then Return False

            ' kiem tra xem DF_Every_Minutes da den luc chua?
            If ((GetMinutesNow() - GetMinutes(DF_Start_Time)) Mod DF_Every_Minutes = 0) Then
                Return True
            End If
            Return False
        End If

    End Function

    ' job for weekly
    Private Function JobWeeklyCheck(ByVal Job_From_Date As Date, ByVal Weekly_Frequency As Integer, ByVal Weekly_Days As String, ByVal DF_IsOnce As String, ByVal DF_Once_Time As String, ByVal DF_Every_Minutes As Integer, ByVal DF_Start_Time As String, ByVal DF_End_Time As String) As Boolean

        'kiem tra du lieu co hop le
        If (Weekly_Frequency = 0) Then Return False

        ' kiem tra xem hom nay co phai la thu duoc chon
        If (Not TodayIsChose(Weekly_Days)) Then Return False

        ' kiem tra xem day co phai la tuan Weekly_Frequency 
        ' Xem ngay hom nay cach ngay thu Hai dau tien bao nhieu tuan 
        Dim Monday_From_Date As Date = GetMondayDayOf(Job_From_Date)
        Monday_From_Date.AddHours(Date.Now.ToString("HH"))

        Dim weeks As Integer = Date.Now.Subtract(Monday_From_Date).TotalDays / 7
        If (Not weeks Mod Weekly_Frequency = 0) Then Return False

        ' truong hop chi lam mot lan/Day_frequency
        If (DF_IsOnce = "1") Then
            If (GetMinutes(DF_Once_Time) = GetMinutesNow()) Then
                Return True
            Else : Return False
            End If
        End If

        ' truong hop lam nhieu lan
        If (Not DF_IsOnce = "1") Then
            ' du lieu khong hop le
            If (DF_Every_Minutes = 0) Then Return False

            ' kiem tra xem thoi gian bat dau va ket thuc co thuoc khoang nay?
            If (GetMinutes(DF_Start_Time) > GetMinutesNow() Or GetMinutesNow() > GetMinutes(DF_End_Time)) Then Return False

            ' kiem tra xem DF_Every_Minutes da den luc chua?
            If ((GetMinutesNow() - GetMinutes(DF_Start_Time)) Mod DF_Every_Minutes = 0) Then
                Return True
            End If
            Return False
        End If

    End Function

    Private Function JobMonthlyCheck(ByVal Monthly_Day As Integer, ByVal Monthly_Frequency As Integer, ByVal Job_From_Date As Date, ByVal DF_IsOnce As String, ByVal DF_Once_Time As String, ByVal DF_Every_Minutes As Integer, ByVal DF_Start_Time As String, ByVal DF_End_Time As String) As Boolean
        ' du lieu chua hop le
        If (Monthly_Frequency = 0) Then Return False
        If (Monthly_Day = 0) Then Return False

        ' kiem tra da den thang Monthly_Frequency, (thang_nay - thang_dau)% Monthly_Frequency=0
        Dim months_now As Integer = Date.Now.Year * 12 + Date.Now.Month
        Dim months_from_date As Integer = Job_From_Date.Year * 12 + Job_From_Date.Month
        If (Not (months_now - months_from_date) Mod Monthly_Frequency = 0) Then Return False

        ' kiem tra xem da den ngay 
        If (Not Date.Now.Day = Monthly_Day) Then Return False

        ' truong hop chi lam mot lan/Day_frequency
        If (DF_IsOnce = "1") Then
            If (GetMinutes(DF_Once_Time) = GetMinutesNow()) Then
                Return True
            Else : Return False
            End If
        End If

        ' truong hop lam nhieu lan
        If (Not DF_IsOnce = "1") Then
            ' du lieu khong hop le
            If (DF_Every_Minutes = 0) Then Return False

            ' kiem tra xem thoi gian bat dau va ket thuc co thuoc khoang nay?
            If (GetMinutes(DF_Start_Time) > GetMinutesNow() Or GetMinutesNow() > GetMinutes(DF_End_Time)) Then Return False

            ' kiem tra xem DF_Every_Minutes da den luc chua?
            If ((GetMinutesNow() - GetMinutes(DF_Start_Time)) Mod DF_Every_Minutes = 0) Then
                Return True
            End If
            Return False
        End If
    End Function

    Private Function GetMondayDayOf(ByVal odate As Date) As Date
        Select Case odate.DayOfWeek
            Case DayOfWeek.Monday
                Return odate
            Case DayOfWeek.Tuesday
                Return odate.AddDays(-1)
            Case DayOfWeek.Wednesday
                Return odate.AddDays(-2)
            Case DayOfWeek.Thursday
                Return odate.AddDays(-3)
            Case DayOfWeek.Friday
                Return odate.AddDays(-4)
            Case DayOfWeek.Saturday
                Return odate.AddDays(-5)
            Case DayOfWeek.Sunday
                Return odate.AddDays(-6)
        End Select

    End Function

    Private Function TodayIsChose(ByVal weekly_days As String) As Boolean
        'kiem tra xem hom nay co phai thu duoc chon?
        Dim dayofweek As Integer = Date.Now.DayOfWeek
        ' vi ngay chu nhat=0, trong khi mang bat dau tu ngay thu 2 >> chu nhat=7
        If (dayofweek = 0) Then dayofweek = 7
        '7-1=6>> vi tri thu 6 la ngay chu nhat
        If (weekly_days.Chars(dayofweek - 1) = "1") Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Function GetMinutes(ByVal oTime As String) As Integer
        Dim str() As String = oTime.Split(":")
        Dim hours As Integer = Convert.ToInt32(str(0))
        Dim minutes As Integer = Convert.ToInt32(str(1))
        Return (hours * 60 + minutes)
    End Function

    Private Function GetMinutesNow() As Integer
        Dim hours As Integer = DateTime.Now.ToString("HH")
        Dim minutes As Integer = DateTime.Now.ToString("mm")
        Return (hours * 60 + minutes)
    End Function

    Private Function GetDateOrMaxFrom(ByVal oDate As Object) As Date

        If oDate.ToString.Replace("/", "").Trim = "" Then
            Return Date.MaxValue
        End If

        If oDate.ToString.Trim = "00/00/0000" Then
            Return Date.MaxValue
        End If

        Dim resultDate As Date
        resultDate = DateTime.ParseExact(oDate.ToString, "dd/MM/yyyy", System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat)
        If (IsDate(resultDate)) Then
            resultDate.AddHours(Date.Now.ToString("HH"))
            Return resultDate
        Else
            Return Date.MaxValue
        End If
    End Function

    Private Function GetDateOrMinFrom(ByVal oDate As Object) As Date
        If oDate.ToString.Replace("/", "").Trim = "" Then
            Return Date.MaxValue
        End If

        If oDate.ToString.Trim = "00/00/0000" Then
            Return Date.MaxValue
        End If

        Dim resultDate As Date
        resultDate = DateTime.ParseExact(oDate.ToString, "dd/MM/yyyy", System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat)
        If (IsDate(oDate)) Then
            resultDate.AddHours(Date.Now.ToString("HH"))
        Else
            Return Date.MinValue
        End If
    End Function

    Private Function Compare2Date(ByVal date1 As Date, ByVal date2 As Date) As Boolean
        If (date1.Year = date2.Year And date1.Month = date2.Month And date1.Day = date2.Day) Then
            Return True
        Else : Return False
        End If
    End Function

    Private Function Compare2Date2(ByVal date1 As Date, ByVal date2 As Date) As Integer
        Dim nDays As Integer = (date1.Year * 365 + date1.Month * 30 + date1.Day) - (date2.Year * 365 + date2.Month * 30 + date2.Day)
        Dim result As Integer = -2
        Select Case nDays
            Case Is > 0
                result = 1
            Case Is = 0
                result = 0
            Case Is < 0
                result = 1
        End Select
        Return result
    End Function
End Class
