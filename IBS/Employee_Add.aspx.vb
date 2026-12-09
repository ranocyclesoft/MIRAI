Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Imports System.Globalization

Public Class Employee_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim calendar As System.Globalization.Calendar = New System.Globalization.GregorianCalendar

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                '                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & ".aspx'")
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'Employee_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then


                            btnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOA.ClientID & "','" & txtCOA.ClientID & "','" & txtCOAName.ClientID & "')")
                            txtCOA.Attributes.Add("readonly", "readonly")
                            txtCOAName.Attributes.Add("readonly", "readonly")

                            btnBankEmp.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBankEmp.ClientID & "','" & txtBankNameEmp.ClientID & "')")
                            txtBankNameEmp.Attributes.Add("readonly", "readonly")


                            btnManager.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeManager('" & HfManager.ClientID & "','" & txtManagerCode.ClientID & "','" & txtManagerName.ClientID & "')")
                            txtManagerCode.Attributes.Add("readonly", "readonly")
                            txtManagerName.Attributes.Add("readonly", "readonly")

                            btnBrowseSupervisor.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeSupervisor('" & hfSupervisor.ClientID & "','" & txtSupervisorCode.ClientID & "','" & txtSupervisorName.ClientID & "')")
                            txtSupervisorCode.Attributes.Add("readonly", "readonly")
                            txtSupervisorName.Attributes.Add("readonly", "readonly")


                            txtCashLoan.Text = 0

                            txtWorkingDays.Text = Date.Now.ToString("MMM-yyyy")

                            BindddlBranch()
                            BindcmbPosition()
                            BindddlShift()
                            BindcmbDepartment()


                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            getprice()

                            'Foto
                            Dim dtPhoto As DataTable = New DataTable()
                            dtPhoto.Columns.Add("Foto", GetType(Byte()))
                            dtPhoto.Columns.Add("PhotoName")
                            ViewState("Photo") = dtPhoto


                            'Education

                            Dim dtEducation As DataTable = New DataTable()

                            dtEducation.Columns.Add("EmployeeEducationLevel")
                            dtEducation.Columns.Add("EmployeeEducationName")
                            dtEducation.Columns.Add("EmployeeEducationFaculty")
                            dtEducation.Columns.Add("EmployeeEducationMajor")
                            dtEducation.Columns.Add("EmployeeEducationLocation")
                            dtEducation.Columns.Add("EmployeeEducationYearGraduate")
                            dtEducation.Columns.Add("EmployeeEducationScore")

                            Dim drEducation As DataRow
                            drEducation = dtEducation.NewRow()
                            drEducation("EmployeeEducationLevel") = ""
                            drEducation("EmployeeEducationName") = ""
                            drEducation("EmployeeEducationFaculty") = ""
                            drEducation("EmployeeEducationMajor") = ""
                            drEducation("EmployeeEducationLocation") = ""
                            drEducation("EmployeeEducationYearGraduate") = ""
                            drEducation("EmployeeEducationScore") = ""

                            dtEducation.Rows.Add(drEducation)

                            ViewState("Education") = dtEducation

                            gvEducation.DataSource = dtEducation
                            gvEducation.DataBind()

                            gvEducation.Rows(0).Cells(8).Visible = False
                            gvEducation.Rows(0).Cells(9).Visible = False
                            If String.IsNullOrEmpty(dtEducation.Rows(0).Item(0).ToString) Then
                                dtEducation.Rows.RemoveAt(0)
                            End If

                            'Course
                            Dim dtCourse As DataTable = New DataTable()

                            dtCourse.Columns.Add("EmployeeCourseName")
                            dtCourse.Columns.Add("EmployeeCourseOrganiser")
                            dtCourse.Columns.Add("EmployeeCourseYear")
                            dtCourse.Columns.Add("EmployeeCourseLocation")
                            dtCourse.Columns.Add("EmployeeCourseCertificate")

                            Dim drCourse As DataRow
                            drCourse = dtCourse.NewRow()
                            drCourse("EmployeeCourseName") = ""
                            drCourse("EmployeeCourseOrganiser") = ""
                            drCourse("EmployeeCourseYear") = ""
                            drCourse("EmployeeCourseLocation") = ""
                            drCourse("EmployeeCourseCertificate") = ""
                            dtCourse.Rows.Add(drCourse)

                            ViewState("Course") = dtCourse

                            gvCourse.DataSource = dtCourse
                            gvCourse.DataBind()

                            gvCourse.Rows(0).Cells(6).Visible = False
                            gvCourse.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtCourse.Rows(0).Item(0).ToString) Then
                                dtCourse.Rows.RemoveAt(0)
                            End If


                            'Language
                            Dim dtLanguage As DataTable = New DataTable()
                            dtLanguage.Columns.Add("EmployeeLanguageName")
                            dtLanguage.Columns.Add("EmployeeLanguageSpokenScore")
                            dtLanguage.Columns.Add("EmployeeLanguageWrittenScore")

                            Dim drLanguage As DataRow
                            drLanguage = dtLanguage.NewRow()
                            drLanguage("EmployeeLanguageName") = ""
                            drLanguage("EmployeeLanguageSpokenScore") = ""
                            drLanguage("EmployeeLanguageWrittenScore") = ""
                            dtLanguage.Rows.Add(drLanguage)

                            ViewState("Language") = dtLanguage

                            gvLanguage.DataSource = dtLanguage
                            gvLanguage.DataBind()

                            gvLanguage.Rows(0).Cells(4).Visible = False
                            gvLanguage.Rows(0).Cells(5).Visible = False
                            If String.IsNullOrEmpty(dtLanguage.Rows(0).Item(0).ToString) Then
                                dtLanguage.Rows.RemoveAt(0)
                            End If


                            'Organization
                            Dim dtOrganization As DataTable = New DataTable()
                            dtOrganization.Columns.Add("EmployeeOrganisationName")
                            dtOrganization.Columns.Add("EmployeeOrganisationType")
                            dtOrganization.Columns.Add("EmployeeOrganisationPosition")
                            dtOrganization.Columns.Add("EmployeeOrganisationLocation")
                            dtOrganization.Columns.Add("EmployeeOrganisationPeriod")

                            Dim drOrganization As DataRow
                            drOrganization = dtOrganization.NewRow()
                            drOrganization("EmployeeOrganisationName") = ""
                            drOrganization("EmployeeOrganisationType") = ""
                            drOrganization("EmployeeOrganisationPosition") = ""
                            drOrganization("EmployeeOrganisationLocation") = ""
                            drOrganization("EmployeeOrganisationPeriod") = ""
                            dtOrganization.Rows.Add(drOrganization)

                            ViewState("Organization") = dtOrganization

                            gvOrganization.DataSource = dtOrganization
                            gvOrganization.DataBind()

                            gvOrganization.Rows(0).Cells(6).Visible = False
                            gvOrganization.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtOrganization.Rows(0).Item(0).ToString) Then
                                dtOrganization.Rows.RemoveAt(0)
                            End If


                            'Description
                            Dim dtDescription As DataTable = New DataTable()
                            dtDescription.Columns.Add("EmployeeSelfDescType")
                            dtDescription.Columns.Add("EmployeeSelfDescDescription")

                            Dim drDescription As DataRow
                            drDescription = dtDescription.NewRow()
                            drDescription("EmployeeSelfDescType") = ""
                            drDescription("EmployeeSelfDescDescription") = ""
                            dtDescription.Rows.Add(drDescription)

                            ViewState("Description") = dtDescription

                            gvDescription.DataSource = dtDescription
                            gvDescription.DataBind()

                            gvDescription.Rows(0).Cells(3).Visible = False
                            gvDescription.Rows(0).Cells(4).Visible = False
                            If String.IsNullOrEmpty(dtDescription.Rows(0).Item(0).ToString) Then
                                dtDescription.Rows.RemoveAt(0)
                            End If


                            'Family
                            Dim dtFamily As DataTable = New DataTable()
                            dtFamily.Columns.Add("EmployeeFamilyType")
                            dtFamily.Columns.Add("EmployeeFamilyName")
                            dtFamily.Columns.Add("EmployeeFamilyGender")
                            dtFamily.Columns.Add("EmployeeFamilyBirthPlace")
                            dtFamily.Columns.Add("EmployeeFamilyBirthDate")
                            dtFamily.Columns.Add("EmployeeFamilyPhone")
                            dtFamily.Columns.Add("EmployeeFamilyEducation")
                            dtFamily.Columns.Add("EmployeeFamilyOccupation")

                            Dim drFamily As DataRow
                            drFamily = dtFamily.NewRow()
                            drFamily("EmployeeFamilyType") = ""
                            drFamily("EmployeeFamilyName") = ""
                            drFamily("EmployeeFamilyGender") = ""
                            drFamily("EmployeeFamilyBirthPlace") = ""
                            drFamily("EmployeeFamilyBirthDate") = ""
                            drFamily("EmployeeFamilyPhone") = ""
                            drFamily("EmployeeFamilyEducation") = ""
                            drFamily("EmployeeFamilyOccupation") = ""
                            dtFamily.Rows.Add(drFamily)

                            ViewState("Family") = dtFamily

                            gvFamily.DataSource = dtFamily
                            gvFamily.DataBind()

                            gvFamily.Rows(0).Cells(9).Visible = False
                            gvFamily.Rows(0).Cells(10).Visible = False
                            If String.IsNullOrEmpty(dtFamily.Rows(0).Item(0).ToString) Then
                                dtFamily.Rows.RemoveAt(0)
                            End If


                            'Emergency
                            Dim dtEmergency As DataTable = New DataTable()

                            dtEmergency.Columns.Add("EmployeeEmergencyRelation")
                            dtEmergency.Columns.Add("EmployeeEmergencyName")
                            dtEmergency.Columns.Add("EmployeeEmergencyGender")
                            dtEmergency.Columns.Add("EmployeeEmergencyHomeAddress")
                            dtEmergency.Columns.Add("EmployeeEmergencyPhone")
                            dtEmergency.Columns.Add("EmployeeEmergencyWorkAddress")

                            Dim drEmergency As DataRow
                            drEmergency = dtEmergency.NewRow()
                            drEmergency("EmployeeEmergencyRelation") = ""
                            drEmergency("EmployeeEmergencyName") = ""
                            drEmergency("EmployeeEmergencyGender") = ""
                            drEmergency("EmployeeEmergencyHomeAddress") = ""
                            drEmergency("EmployeeEmergencyPhone") = ""
                            drEmergency("EmployeeEmergencyWorkAddress") = ""
                            dtEmergency.Rows.Add(drEmergency)

                            ViewState("Emergency") = dtEmergency

                            gvEmergency.DataSource = dtEmergency
                            gvEmergency.DataBind()

                            gvEmergency.Rows(0).Cells(7).Visible = False
                            gvEmergency.Rows(0).Cells(8).Visible = False
                            If String.IsNullOrEmpty(dtEmergency.Rows(0).Item(0).ToString) Then
                                dtEmergency.Rows.RemoveAt(0)
                            End If

                            'Experience
                            Dim dtExperience As DataTable = New DataTable()

                            dtExperience.Columns.Add("EmployeeExperienceCompanyNm")
                            dtExperience.Columns.Add("EmployeeExperiencePosition")
                            dtExperience.Columns.Add("EmployeeStartYear")
                            dtExperience.Columns.Add("EmployeeEndYear")
                            dtExperience.Columns.Add("EmployeeSalary")
                            dtExperience.Columns.Add("EmployeeReason")
                            dtExperience.Columns.Add("EmployeeWorkDesc")

                            Dim drExperience As DataRow
                            drExperience = dtExperience.NewRow()
                            drExperience("EmployeeExperienceCompanyNm") = ""
                            drExperience("EmployeeExperiencePosition") = ""
                            drExperience("EmployeeStartYear") = ""
                            drExperience("EmployeeEndYear") = ""
                            drExperience("EmployeeSalary") = ""
                            drExperience("EmployeeReason") = ""
                            drExperience("EmployeeWorkDesc") = ""
                            dtExperience.Rows.Add(drExperience)

                            ViewState("Experience") = dtExperience

                            gvExperience.DataSource = dtExperience
                            gvExperience.DataBind()

                            gvExperience.Rows(0).Cells(8).Visible = False
                            gvExperience.Rows(0).Cells(9).Visible = False
                            If String.IsNullOrEmpty(dtExperience.Rows(0).Item(0).ToString) Then
                                dtExperience.Rows.RemoveAt(0)
                            End If


                            'Record
                            Dim dtRecord As DataTable = New DataTable()

                            dtRecord.Columns.Add("EmployeeRecordName")
                            dtRecord.Columns.Add("EmployeeStartYear")
                            dtRecord.Columns.Add("EmployeeEndYear")
                            dtRecord.Columns.Add("EmployeeEvaluationDate")
                            dtRecord.Columns.Add("EmployeeEvaluationScore")

                            Dim drRecord As DataRow
                            drRecord = dtRecord.NewRow()
                            drRecord("EmployeeRecordName") = ""
                            drRecord("EmployeeStartYear") = ""
                            drRecord("EmployeeEndYear") = ""
                            drRecord("EmployeeEvaluationDate") = ""
                            drRecord("EmployeeEvaluationScore") = ""
                            dtRecord.Rows.Add(drRecord)

                            ViewState("Record") = dtRecord

                            gvRecord.DataSource = dtRecord
                            gvRecord.DataBind()

                            gvRecord.Rows(0).Cells(6).Visible = False
                            gvRecord.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtRecord.Rows(0).Item(0).ToString) Then
                                dtRecord.Rows.RemoveAt(0)
                            End If


                            'WarningEmp
                            Dim dtWarningEmp As DataTable = New DataTable()
                            dtWarningEmp.Columns.Add("EmployeeHWarningCode")
                            dtWarningEmp.Columns.Add("EmployeeHWarningType")
                            dtWarningEmp.Columns.Add("EmployeeHWarningDate")
                            dtWarningEmp.Columns.Add("EmployeeHWarningFoul")
                            dtWarningEmp.Columns.Add("EmployeeHWarningEffect")
                            dtWarningEmp.Columns.Add("EmployeeHWarningDescription")
                            dtWarningEmp.Columns.Add("EmployeeHWarningPrice")
                            dtWarningEmp.Columns.Add("EmployeeHWarningValue")
                            dtWarningEmp.Columns.Add("EmployeeHWarningGrandTotal")

                            Dim drWarningEmp As DataRow
                            drWarningEmp = dtWarningEmp.NewRow()
                            drWarningEmp("EmployeeHWarningCode") = ""
                            drWarningEmp("EmployeeHWarningType") = ""
                            drWarningEmp("EmployeeHWarningDate") = ""
                            drWarningEmp("EmployeeHWarningFoul") = ""
                            drWarningEmp("EmployeeHWarningEffect") = ""
                            drWarningEmp("EmployeeHWarningDescription") = ""
                            drWarningEmp("EmployeeHWarningPrice") = ""
                            drWarningEmp("EmployeeHWarningValue") = ""
                            drWarningEmp("EmployeeHWarningGrandTotal") = ""
                            dtWarningEmp.Rows.Add(drWarningEmp)

                            ViewState("WarningEmp") = dtWarningEmp

                            gvWarningEmp.DataSource = dtWarningEmp
                            gvWarningEmp.DataBind()

                            gvWarningEmp.Rows(0).Cells(10).Visible = False
                            gvWarningEmp.Rows(0).Cells(11).Visible = False
                            If String.IsNullOrEmpty(dtWarningEmp.Rows(0).Item(0).ToString) Then
                                dtWarningEmp.Rows.RemoveAt(0)
                            End If

                            'WorkingDays
                            clearGridWorkingDays()
                            GetDayPerMonth()
                            'gvWorkingDays.Rows(0).Cells(10).Visible = False
                            'gvWorkingDays.Rows(0).Cells(11).Visible = False
                            ImagePhoto.ImageUrl = "~/UploadFiles/Image/no-image.jpeg"
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Employee_View.aspx")
    End Sub
    Private Sub clearGridWorkingDays()
        Dim dtWorkingDays As DataTable = New DataTable()
        'dtWorkingDays.Columns.Add("WorkingMonth")
        dtWorkingDays.Columns.Add("DateWork1")
        dtWorkingDays.Columns.Add("DateWork2")
        dtWorkingDays.Columns.Add("DateWork3")
        dtWorkingDays.Columns.Add("DateWork4")
        dtWorkingDays.Columns.Add("DateWork5")
        dtWorkingDays.Columns.Add("DateWork6")
        dtWorkingDays.Columns.Add("DateWork7")
        dtWorkingDays.Columns.Add("DateWork8")
        dtWorkingDays.Columns.Add("DateWork9")
        dtWorkingDays.Columns.Add("DateWork10")
        dtWorkingDays.Columns.Add("DateWork11")
        dtWorkingDays.Columns.Add("DateWork12")
        dtWorkingDays.Columns.Add("DateWork13")
        dtWorkingDays.Columns.Add("DateWork14")
        dtWorkingDays.Columns.Add("DateWork15")
        dtWorkingDays.Columns.Add("DateWork16")
        dtWorkingDays.Columns.Add("DateWork17")
        dtWorkingDays.Columns.Add("DateWork18")
        dtWorkingDays.Columns.Add("DateWork19")
        dtWorkingDays.Columns.Add("DateWork20")
        dtWorkingDays.Columns.Add("DateWork21")
        dtWorkingDays.Columns.Add("DateWork22")
        dtWorkingDays.Columns.Add("DateWork23")
        dtWorkingDays.Columns.Add("DateWork24")
        dtWorkingDays.Columns.Add("DateWork25")
        dtWorkingDays.Columns.Add("DateWork26")
        dtWorkingDays.Columns.Add("DateWork27")
        dtWorkingDays.Columns.Add("DateWork28")
        dtWorkingDays.Columns.Add("DateWork29")
        dtWorkingDays.Columns.Add("DateWork30")
        dtWorkingDays.Columns.Add("DateWork31")

        Dim drWorkingDays As DataRow
        drWorkingDays = dtWorkingDays.NewRow()

        dtWorkingDays.Rows.Add(drWorkingDays)

        Dim ddate As DateTime
        Dim daysInMonth As Integer
        Dim daysLeftInMonth As Integer
        Dim todaysDate As Integer

        daysInMonth = System.DateTime.DaysInMonth(ddate.Year, ddate.Month)

        todaysDate = ddate.Day
        daysLeftInMonth = daysInMonth - todaysDate


        Dim str1 As String
        Dim dayName As String = Date.Today.DayOfWeek.ToString()
        Dim datevalue As Date

        For i = 1 To daysInMonth 'number of days into the futreure from today
            'Dim dateperdays = i.ToString + "/" + Month(txtWorkingDays.Text).ToString + "/" + Year(txtWorkingDays.Text).ToString
            'Dim expenddt As Date = Date.ParseExact(dateperdays, "d/MM/yyyy",
            'System.Globalization.DateTimeFormatInfo.InvariantInfo)
            Dim dateperdays = IIf(i.ToString.Length = 1, "0" + i.ToString, i.ToString) + "/" + IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString) + "/" + Year(txtWorkingDays.Text).ToString
            Dim expenddt As Date = DateTime.ParseExact(dateperdays.ToString(), "dd/mm/yyyy",
                                                CultureInfo.InvariantCulture)

            datevalue = expenddt

            str1 = datevalue.DayOfWeek.ToString

            If str1 <> "Saturday" And str1 <> "Sunday" Then
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "8"
            Else
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "0"
            End If



        Next
        If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
            dtWorkingDays.Rows.RemoveAt(0)
        End If

        gvWorkingDays.ShowFooter = True

        ViewState("WorkingDays") = dtWorkingDays
        gvWorkingDays.DataSource = dtWorkingDays
        gvWorkingDays.DataBind()





    End Sub

    Private Sub GetDayPerMonth()
        Dim DaysInMonth As Integer = calendar.GetDaysInMonth(Year(txtWorkingDays.Text), Month(txtWorkingDays.Text))
        Select Case DaysInMonth
            Case 30

                gvWorkingDays.Columns(30).Visible = False
            Case 28
                gvWorkingDays.Columns(28).Visible = False
                gvWorkingDays.Columns(29).Visible = False
                gvWorkingDays.Columns(30).Visible = False
            Case Else
                gvWorkingDays.Columns(28).Visible = True
                gvWorkingDays.Columns(29).Visible = True
                gvWorkingDays.Columns(30).Visible = True
        End Select
    End Sub
    Function IsValidEmailFormat(ByVal s As String) As Boolean
        Return Regex.IsMatch(s, "^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$")
    End Function
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            'NIK ITU = YYMMxxxx

            Dim cCounter As New ClsCounter

            strErrorMessage = ""

            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Employee Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCOA.Text) Then
                strErrorMessage += "COA Code  Must Be Filled In.<br />"
            End If
            If cmbPosition.SelectedValue = 0 Then
                strErrorMessage += "Position Must Be Filled In.<br />"
            End If
            If ddlBranch.SelectedValue = 0 Then
                strErrorMessage += "Plant Must Selected.<br />"
            End If
            If cmbDepartment.SelectedValue = 0 Then
                strErrorMessage += "Department Must Be Filled In.<br />"
            End If
            If ddlShift.SelectedValue = 0 Then
                strErrorMessage += "Shift Must Be Filled In.<br />"
            End If

            If Not IsValidEmailFormat(txtEmail.Text) Then
                strErrorMessage += "Email Not Valid.<br />"
            End If

            If ImagePhoto.ImageUrl.ToString = "" Then
                strErrorMessage += "Photo Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtStartDate.Text) Then
                strErrorMessage += "Work Start Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBirthPlace.Text) Then
                strErrorMessage += "Birth Place Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBirthDate.Text) Then
                strErrorMessage += "Birth Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAddressKTP.Text) Then
                strErrorMessage += "KTP Address Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAddress.Text) Then
                strErrorMessage += "Current Address Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtKTPNo.Text) Then
                strErrorMessage += "KTP No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSIMNo.Text) Then
                strErrorMessage += "SIM No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBPJSNo.Text) Then
                strErrorMessage += "BPJS No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtJamsostekNo.Text) Then
                strErrorMessage += "JHT No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfBankEmp.Value) Then
                strErrorMessage += "Bank Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBankAccountNoEmp.Text) Then
                strErrorMessage += "Bank Account No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBankAccountNameEmp.Text) Then
                strErrorMessage += "Bank Account Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMobilePhone.Text) Then
                strErrorMessage += "Mobile Phone Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtHeight.Text) Then
                strErrorMessage += "Height Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtWeight.Text) Then
                strErrorMessage += "Weight Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtWorkingDays.Text) Then
                strErrorMessage += "Month WorkingDays Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            cCounter.ModuleCounter = "Employee"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cEmployee As New clsHRD
            cEmployee.Code = strCode
            cEmployee.Name = txtName.Text
            cEmployee.Fk_MsCOAEmployee = hfCOA.Value
            cEmployee.FkPosition = cmbPosition.SelectedValue
            cEmployee.Fk_Branch = ddlBranch.SelectedValue
            cEmployee.FKDepartment = cmbDepartment.SelectedValue
            cEmployee.Fk_Shift = ddlShift.SelectedValue
            'If rdbRotation.SelectedValue = "Yes" Then
            '    cEmployee.Rotation = True
            'Else
            '    cEmployee.Rotation = False
            'End If

            cEmployee.Grade = ddlBatch.SelectedValue

            cEmployee.Email = txtEmail.Text

            If hfSupervisor.Value <> "" Then
                cEmployee.FkSupervisor = hfSupervisor.Value
            Else
                cEmployee.FkSupervisor = 0
            End If
            If HfManager.Value <> "" Then
                cEmployee.FkManager = HfManager.Value
            Else
                cEmployee.FkManager = 0
            End If


            cEmployee.Location = ddlLocation.SelectedValue
            cEmployee.DateStart = txtStartDate.Text
            cEmployee.BirthPlace = txtBirthPlace.Text
            cEmployee.BirthDate = txtBirthDate.Text
            cEmployee.TaxStatus = rdbTaxStatus.SelectedValue
            cEmployee.MaritalStatus = RdbMaritalStatusEmp.SelectedValue

            If RdbEmpStatusResign.SelectedValue = "Yes" Then
                cEmployee.EmpStatusResign = True
            Else
                cEmployee.EmpStatusResign = False
            End If

            If RdbGender.SelectedValue = "Male" Then
                cEmployee.Gender = True
            Else
                cEmployee.Gender = False
            End If

            cEmployee.EmpCashLoan = FormatNumber(txtCashLoan.Text, 0)

            If rdbEmpStatus.SelectedValue = "Contract" Then
                cEmployee.EmpStatus = True
            Else
                cEmployee.EmpStatus = False
            End If

            If RdbEmpLabourUnion.SelectedValue = "Yes" Then
                cEmployee.EmpLabourUnion = True
            Else
                cEmployee.EmpLabourUnion = False
            End If

            cEmployee.HouseStatus = RdbHouseStatus.SelectedValue
            cEmployee.Religion = cmbReligion.SelectedValue

            If rdbNationality.SelectedValue = "WNI" Then
                cEmployee.Nationality = True
            Else
                cEmployee.Nationality = False
            End If

            cEmployee.AddressKTP = txtAddressKTP.Text
            cEmployee.Address = txtAddress.Text
            cEmployee.KTPNo = txtKTPNo.Text
            cEmployee.SIMNo = txtSIMNo.Text
            cEmployee.BPJSNo = txtBPJSNo.Text
            cEmployee.JamsostekNo = txtJamsostekNo.Text
            cEmployee.NPWPNo = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text

            If hfBankEmp.Value <> "" Then
                cEmployee.FkBank = hfBankEmp.Value
            Else
                cEmployee.FkBank = 0
            End If

            cEmployee.AccountNo = txtBankAccountNoEmp.Text
            cEmployee.AccountName = txtBankAccountNameEmp.Text
            cEmployee.MobilePhone = txtMobilePhone.Text
            cEmployee.Phone = txtPhone.Text

            cEmployee.Height = txtHeight.Text
            cEmployee.Weight = txtWeight.Text
            cEmployee.Hobby = txtHobby.Text
            cEmployee.DescriptionEmp = txtDescriptionEmp.Text

            'If RdbMaritalStatus.SelectedValue = "Menikah" Then
            '    cEmployee.EmpMaritalStatusDate = txtMaritalStatusDate.Text
            'Else
            '    cEmployee.EmpMaritalStatusDate = "1-Jan-1900"
            'End If

            cEmployee.Photo = ViewState("Photo")
            'cEmployee.OrgStructure = ViewState("OrgStructure")
            'cEmployee.WorkDescription = txtWorkDescription.Text
            cEmployee.PicByEmployee = Session("UserPk")
            cEmployee.PICDate = Date.Now
            cEmployee.dtCourse = ViewState("Course")
            cEmployee.dtEducation = ViewState("Education")
            cEmployee.dtEmergency = ViewState("Emergency")
            cEmployee.dtExperience = ViewState("Experience")
            cEmployee.dtFamily = ViewState("Family")
            cEmployee.dtLanguage = ViewState("Language")
            cEmployee.dtOrganization = ViewState("Organization")
            cEmployee.dtDescription = ViewState("Description")
            cEmployee.dtRecord = ViewState("Record")
            cEmployee.dtWarningEmp = ViewState("WarningEmp")
            cEmployee.dtWorkingDays = ViewState("WorkingDays")
            Dim monthname As String = txtWorkingDays.Text.Substring(0, 3)
            Dim monthNumber As Integer = DateTime.ParseExact(monthname, "MMM", CultureInfo.CurrentCulture).Month
            cEmployee.WorkingMonth = cEmployee.WorkingMonth = monthNumber.ToString + txtWorkingDays.Text.Substring(4, 4)
            If cEmployee.CreateEmployee(strErrorMessage) Then
                'And cEmployee.CreateEmployee_Course(strErrorMessage) _
                'And cEmployee.CreateEmployee_Education(strErrorMessage) _
                'And cEmployee.CreateEmployee_Emergency(strErrorMessage) _
                'And cEmployee.CreateEmployee_Experience(strErrorMessage) _
                'And cEmployee.CreateEmployee_Family(strErrorMessage) _
                'And cEmployee.CreateEmployee_Language(strErrorMessage) _
                'And cEmployee.CreateEmployee_Organization(strErrorMessage) _
                'And cEmployee.CreateEmployee_Description(strErrorMessage) _
                'And cEmployee.CreateEmployee_Record(strErrorMessage) _
                'And cEmployee.CreateEmployee_WarningEmp(strErrorMessage) _
                'And cEmployee.CreateEmployee_Workingdays(strErrorMessage) Then


                cEmployee.CreateEmployee_Education(strErrorMessage)
                cEmployee.CreateEmployee_Course(strErrorMessage)
                cEmployee.CreateEmployee_Emergency(strErrorMessage)
                cEmployee.CreateEmployee_Experience(strErrorMessage)
                cEmployee.CreateEmployee_Family(strErrorMessage)
                cEmployee.CreateEmployee_Language(strErrorMessage)
                cEmployee.CreateEmployee_Organization(strErrorMessage)
                cEmployee.CreateEmployee_Description(strErrorMessage)
                cEmployee.CreateEmployee_Record(strErrorMessage)
                cEmployee.CreateEmployee_WarningEmp(strErrorMessage)
                cEmployee.CreateEmployee_Workingdays(strErrorMessage)

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Employee' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsHRD
                cAuditTrail.Type = "Create New"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cEmployee.Code
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Employee_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPanel1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPanel1.Click
        Panel1.Visible = True
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    Protected Sub btnPanel2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPanel2.Click
        Panel1.Visible = False
        Panel2.Visible = True
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    Protected Sub btnPanel3_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPanel3.Click
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = True
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub

    Protected Sub btnPanel4_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPanel4.Click
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = True
        Panel5.Visible = False
        Panel6.Visible = False
    End Sub
    Protected Sub btnPanel5_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPanel5.Click
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = True
        Panel6.Visible = False
    End Sub
    Protected Sub btnPanel6_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPanel16.Click
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = True


        ''Ask the calendar  
        'Dim DaysInMonth As Integer = calendar.GetDaysInMonth(2008, 1)

        'txtWorkingDays.Text = DaysInMonth.ToString()
    End Sub
    'Private Shared Function DayCountPerMonth(date As Date) As Integer
    '    If Date Is Nothing Then
    '        Throw New ArgumentNullException()
    '    End If
    '    Dim calendar = New System.Globalization.GregorianCalendar()
    '    Return calendar.GetDaysInMonth(Date.Year, Date.Month)
    'End Function
    Protected Sub btnAddEducation_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddEducation.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtEducationFaculty.Text) Then
                strErrorMessage += "Faculty Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEducationLocation.Text) Then
                strErrorMessage += "Location Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEducationGraduate.Text) Then
                strErrorMessage += "Year Gradute Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEducationName.Text) Then
                strErrorMessage += "Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEducationMajor.Text) Then
                strErrorMessage += "Major Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEducationScore.Text) Then
                strErrorMessage += "Score Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtEducation As New DataTable
            dtEducation = ViewState("Education")

            For i As Integer = 0 To dtEducation.Rows.Count - 1
                If dtEducation.Rows(i).Item("EmployeeEducationLevel").ToString = cmbEducationLevel.SelectedValue Then
                    If dtEducation.Rows(i).Item("EmployeeEducationName").ToString = txtEducationName.Text Then
                        If dtEducation.Rows(i).Item("EmployeeEducationFaculty").ToString = txtEducationFaculty.Text Then
                            If dtEducation.Rows(i).Item("EmployeeEducationMajor").ToString = txtEducationMajor.Text Then
                                If dtEducation.Rows(i).Item("EmployeeEducationLocation").ToString = txtEducationLocation.Text Then
                                    If dtEducation.Rows(i).Item("EmployeeEducationYearGraduate").ToString = txtEducationGraduate.Text Then
                                        If dtEducation.Rows(i).Item("EmployeeEducationScore").ToString = txtEducationScore.Text Then
                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If

            Next

            Dim drEducation As DataRow
            drEducation = dtEducation.NewRow()
            drEducation("EmployeeEducationLevel") = cmbEducationLevel.SelectedValue
            drEducation("EmployeeEducationName") = txtEducationName.Text
            drEducation("EmployeeEducationFaculty") = txtEducationFaculty.Text
            drEducation("EmployeeEducationMajor") = txtEducationMajor.Text
            drEducation("EmployeeEducationLocation") = txtEducationLocation.Text
            drEducation("EmployeeEducationYearGraduate") = txtEducationGraduate.Text
            drEducation("EmployeeEducationScore") = txtEducationScore.Text
            dtEducation.Rows.Add(drEducation)

            cmbEducationLevel.SelectedValue = ""
            txtEducationName.Text = ""
            txtEducationFaculty.Text = ""
            txtEducationMajor.Text = ""
            txtEducationLocation.Text = ""
            txtEducationGraduate.Text = ""
            txtEducationScore.Text = ""

            If String.IsNullOrEmpty(dtEducation.Rows(0).Item(0).ToString) Then
                dtEducation.Rows.RemoveAt(0)
            End If

            ViewState("Education") = dtEducation
            gvEducation.DataSource = dtEducation
            gvEducation.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvEducation_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvEducation.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvEducation_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvEducation.RowDeleting
        Try
            Dim dtEducation As New DataTable
            dtEducation = ViewState("Education")

            dtEducation.Rows.RemoveAt(e.RowIndex)

            If dtEducation.Rows.Count = 0 Then
                dtEducation.Rows.Add()

                ViewState("Education") = dtEducation

                gvEducation.DataSource = dtEducation
                gvEducation.DataBind()
                gvEducation.Rows(0).Cells(8).Visible = False
                gvEducation.Rows(0).Cells(9).Visible = False
            Else
                ViewState("Education") = dtEducation
                gvEducation.DataSource = dtEducation
                gvEducation.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvEducation_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvEducation.RowEditing
        Try
            gvEducation.EditIndex = e.NewEditIndex
            Dim dtEducation As New DataTable
            dtEducation = ViewState("Education")
            gvEducation.DataSource = dtEducation
            gvEducation.DataBind()

            Dim RefNo1 As Label = gvEducation.Rows(gvEducation.EditIndex).FindControl("lblEducationlevel")
            Dim RefNo2 As Label = gvEducation.Rows(gvEducation.EditIndex).FindControl("lblEducationName")
            Dim RefNo3 As Label = gvEducation.Rows(gvEducation.EditIndex).FindControl("lblEducationFaculty")
            Dim RefNo4 As Label = gvEducation.Rows(gvEducation.EditIndex).FindControl("lblEducationMajor")
            Dim RefNo5 As Label = gvEducation.Rows(gvEducation.EditIndex).FindControl("lblEducationLocation")
            Dim RefNo6 As Label = gvEducation.Rows(gvEducation.EditIndex).FindControl("lblEducationYearGraduate")
            Dim RefNo7 As Label = gvEducation.Rows(gvEducation.EditIndex).FindControl("lblEducationScore")

            If dtEducation.Rows.Count >= 1 Then
                For i As Integer = 0 To dtEducation.Rows.Count - 1
                    If (dtEducation.Rows(i).Item("EmployeeEducationLevel") = RefNo1.Text) And (dtEducation.Rows(i).Item("EmployeeEducationName") = RefNo2.Text) And (dtEducation.Rows(i).Item("EmployeeEducationFaculty") = RefNo3.Text) And (dtEducation.Rows(i).Item("EmployeeEducationMajor") = RefNo4.Text) And (dtEducation.Rows(i).Item("EmployeeEducationLocation") = RefNo5.Text) And (dtEducation.Rows(i).Item("EmployeeEducationYearGraduate") = RefNo6.Text) And (dtEducation.Rows(i).Item("EmployeeEducationScore") = RefNo7.Text) Then
                        cmbEducationLevel.SelectedValue = dtEducation.Rows(i).Item("EmployeeEducationLevel")
                        txtEducationName.Text = dtEducation.Rows(i).Item("EmployeeEducationName")
                        txtEducationFaculty.Text = dtEducation.Rows(i).Item("EmployeeEducationFaculty")
                        txtEducationMajor.Text = dtEducation.Rows(i).Item("EmployeeEducationMajor")
                        txtEducationLocation.Text = dtEducation.Rows(i).Item("EmployeeEducationLocation")
                        txtEducationGraduate.Text = dtEducation.Rows(i).Item("EmployeeEducationYearGraduate")
                        txtEducationScore.Text = dtEducation.Rows(i).Item("EmployeeEducationScore")
                        dtEducation.Rows.Remove(dtEducation.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvEducation.EditIndex = -1
            If dtEducation.Rows.Count = 0 Then
                Dim drEducation As DataRow
                drEducation = dtEducation.NewRow()

                drEducation("EmployeeEducationLevel") = ""
                drEducation("EmployeeEducationName") = ""
                drEducation("EmployeeEducationFaculty") = ""
                drEducation("EmployeeEducationMajor") = ""
                drEducation("EmployeeEducationLocation") = ""
                drEducation("EmployeeEducationYearGraduate") = 0
                drEducation("EmployeeEducationScore") = 0
                dtEducation.Rows.Add(drEducation)

                ViewState("Education") = dtEducation

                gvEducation.DataSource = dtEducation
                gvEducation.DataBind()
                gvEducation.Rows(0).Cells(8).Visible = False
                gvEducation.Rows(0).Cells(9).Visible = False
            Else
                ViewState("Education") = dtEducation
                gvEducation.DataSource = dtEducation
                gvEducation.DataBind()
                gvEducation.Rows(0).Cells(8).Visible = False
                gvEducation.Rows(0).Cells(9).Visible = False
            End If

        Catch ex As Exception
            gvEducation.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddCourse_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddCourse.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCourseField.Text) Then
                strErrorMessage += "Course Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCourseYear.Text) Then
                strErrorMessage += "Course Year Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(RdbCourseCertificate.SelectedValue) Then
                strErrorMessage += "Certificate Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCourseOrganizer.Text) Then
                strErrorMessage += "Organizer Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCourseLocation.Text) Then
                strErrorMessage += "Course Location Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtCourse As New DataTable
            dtCourse = ViewState("Course")

            For i As Integer = 0 To dtCourse.Rows.Count - 1
                If dtCourse.Rows(i).Item("EmployeeCourseName").ToString = txtCourseField.Text Then
                    If dtCourse.Rows(i).Item("EmployeeCourseOrganiser").ToString = txtCourseOrganizer.Text Then
                        If dtCourse.Rows(i).Item("EmployeeCourseYear").ToString = txtCourseYear.Text Then
                            If dtCourse.Rows(i).Item("EmployeeCourseLocation").ToString = txtCourseLocation.Text Then
                                If dtCourse.Rows(i).Item("EmployeeCourseCertificate").ToString = RdbCourseCertificate.SelectedIndex Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If

            Next

            Dim drCourse As DataRow
            drCourse = dtCourse.NewRow()
            drCourse("EmployeeCourseName") = txtCourseField.Text
            drCourse("EmployeeCourseOrganiser") = txtCourseOrganizer.Text
            drCourse("EmployeeCourseYear") = txtCourseYear.Text
            drCourse("EmployeeCourseLocation") = txtCourseLocation.Text
            drCourse("EmployeeCourseCertificate") = RdbCourseCertificate.SelectedValue
            dtCourse.Rows.Add(drCourse)

            txtCourseField.Text = ""
            txtCourseOrganizer.Text = ""
            txtCourseYear.Text = ""
            txtCourseLocation.Text = ""
            RdbCourseCertificate.SelectedValue = "No"

            If String.IsNullOrEmpty(dtCourse.Rows(0).Item(0).ToString) Then
                dtCourse.Rows.RemoveAt(0)
            End If

            ViewState("Course") = dtCourse
            gvCourse.DataSource = dtCourse
            gvCourse.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvCourse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvCourse.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvCourse_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvCourse.RowDeleting
        Try
            Dim dtCourse As New DataTable
            dtCourse = ViewState("Course")

            dtCourse.Rows.RemoveAt(e.RowIndex)

            If dtCourse.Rows.Count = 0 Then
                dtCourse.Rows.Add()

                ViewState("Course") = dtCourse

                gvCourse.DataSource = dtCourse
                gvCourse.DataBind()
                gvCourse.Rows(0).Cells(6).Visible = False
                gvCourse.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Course") = dtCourse
                gvCourse.DataSource = dtCourse
                gvCourse.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvCourse_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvCourse.RowEditing
        Try
            gvCourse.EditIndex = e.NewEditIndex
            Dim dtCourse As New DataTable
            dtCourse = ViewState("Course")
            gvCourse.DataSource = dtCourse
            gvCourse.DataBind()

            Dim RefNo1 As Label = gvCourse.Rows(gvCourse.EditIndex).FindControl("lblCourseName")
            Dim RefNo2 As Label = gvCourse.Rows(gvCourse.EditIndex).FindControl("lblCourseOrganiser")
            Dim RefNo3 As Label = gvCourse.Rows(gvCourse.EditIndex).FindControl("lblCourseYear")
            Dim RefNo4 As Label = gvCourse.Rows(gvCourse.EditIndex).FindControl("lblCourseLocation")
            Dim RefNo5 As Label = gvCourse.Rows(gvCourse.EditIndex).FindControl("lblCourseCertificate")



            If dtCourse.Rows.Count >= 1 Then
                For i As Integer = 0 To dtCourse.Rows.Count - 1
                    If (dtCourse.Rows(i).Item("EmployeeCourseName") = RefNo1.Text) And (dtCourse.Rows(i).Item("EmployeeCourseOrganiser") = RefNo2.Text) And (dtCourse.Rows(i).Item("EmployeeCourseYear") = RefNo3.Text) And (dtCourse.Rows(i).Item("EmployeeCourseLocation") = RefNo4.Text) And (dtCourse.Rows(i).Item("EmployeeCourseCertificate") = RefNo5.Text) Then
                        txtCourseField.Text = dtCourse.Rows(i).Item("EmployeeCourseName")
                        txtCourseOrganizer.Text = dtCourse.Rows(i).Item("EmployeeCourseOrganiser")
                        txtCourseYear.Text = dtCourse.Rows(i).Item("EmployeeCourseYear")
                        txtCourseLocation.Text = dtCourse.Rows(i).Item("EmployeeCourseLocation")
                        RdbCourseCertificate.Text = dtCourse.Rows(i).Item("EmployeeCourseCertificate")
                        dtCourse.Rows.Remove(dtCourse.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvCourse.EditIndex = -1
            If dtCourse.Rows.Count = 0 Then
                Dim drCourse As DataRow
                drCourse = dtCourse.NewRow()

                drCourse("EmployeeCourseName") = ""
                drCourse("EmployeeCourseOrganiser") = ""
                drCourse("EmployeeCourseYear") = 0
                drCourse("EmployeeCourseLocation") = ""
                drCourse("EmployeeCourseCertificate") = ""
                dtCourse.Rows.Add(drCourse)

                ViewState("Course") = dtCourse

                gvCourse.DataSource = dtCourse
                gvCourse.DataBind()
                gvCourse.Rows(0).Cells(6).Visible = False
                gvCourse.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Course") = dtCourse
                gvCourse.DataSource = dtCourse
                gvCourse.DataBind()
                gvCourse.Rows(0).Cells(6).Visible = False
                gvCourse.Rows(0).Cells(7).Visible = False
            End If

        Catch ex As Exception
            gvCourse.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddLanguage_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddLanguage.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtLanguageName.Text) Then
                strErrorMessage += "Language Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSpoken.Text) Then
                strErrorMessage += "Spoken Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtWritten.Text) Then
                strErrorMessage += "Written Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtLanguage As New DataTable
            dtLanguage = ViewState("Language")

            For i As Integer = 0 To dtLanguage.Rows.Count - 1
                If dtLanguage.Rows(i).Item("EmployeeLanguageName").ToString = txtLanguageName.Text Then
                    If dtLanguage.Rows(i).Item("EmployeeLanguageSpokenScore").ToString = txtSpoken.Text Then
                        If dtLanguage.Rows(i).Item("EmployeeLanguageWrittenScore").ToString = txtWritten.Text Then
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                End If
            Next

            Dim drLanguage As DataRow
            drLanguage = dtLanguage.NewRow()
            drLanguage("EmployeeLanguageName") = txtLanguageName.Text
            drLanguage("EmployeeLanguageSpokenScore") = txtSpoken.Text
            drLanguage("EmployeeLanguageWrittenScore") = txtWritten.Text
            dtLanguage.Rows.Add(drLanguage)

            txtLanguageName.Text = ""
            txtSpoken.Text = ""
            txtWritten.Text = ""

            If String.IsNullOrEmpty(dtLanguage.Rows(0).Item(0).ToString) Then
                dtLanguage.Rows.RemoveAt(0)
            End If

            ViewState("Language") = dtLanguage
            gvLanguage.DataSource = dtLanguage
            gvLanguage.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvLanguage_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvLanguage.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvLanguage_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvLanguage.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Language")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("Language") = dtHeader

                gvLanguage.DataSource = dtHeader
                gvLanguage.DataBind()
                gvLanguage.Rows(0).Cells(4).Visible = False
                gvLanguage.Rows(0).Cells(5).Visible = False
            Else
                ViewState("Language") = dtHeader
                gvLanguage.DataSource = dtHeader
                gvLanguage.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvLanguage_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvLanguage.RowEditing
        Try
            gvLanguage.EditIndex = e.NewEditIndex
            Dim dtLanguage As New DataTable
            dtLanguage = ViewState("Language")
            gvLanguage.DataSource = dtLanguage
            gvLanguage.DataBind()

            Dim RefNo1 As Label = gvLanguage.Rows(gvLanguage.EditIndex).FindControl("lblLanguageName")
            Dim RefNo2 As Label = gvLanguage.Rows(gvLanguage.EditIndex).FindControl("lblLanguageSpokenScore")
            Dim RefNo3 As Label = gvLanguage.Rows(gvLanguage.EditIndex).FindControl("lblLanguageWrittenScore")


            If dtLanguage.Rows.Count >= 1 Then
                For i As Integer = 0 To dtLanguage.Rows.Count - 1
                    If (dtLanguage.Rows(i).Item("EmployeeLanguageName") = RefNo1.Text) And (dtLanguage.Rows(i).Item("EmployeeLanguageSpokenScore") = RefNo2.Text) And (dtLanguage.Rows(i).Item("EmployeeLanguageWrittenScore") = RefNo3.Text) Then
                        txtLanguageName.Text = dtLanguage.Rows(i).Item("EmployeeLanguageName")
                        txtSpoken.Text = dtLanguage.Rows(i).Item("EmployeeLanguageSpokenScore")
                        txtWritten.Text = dtLanguage.Rows(i).Item("EmployeeLanguageWrittenScore")
                        dtLanguage.Rows.Remove(dtLanguage.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvLanguage.EditIndex = -1
            If dtLanguage.Rows.Count = 0 Then
                Dim drLanguage As DataRow
                drLanguage = dtLanguage.NewRow()

                drLanguage("EmployeeLanguageName") = ""
                drLanguage("EmployeeLanguageSpokenScore") = ""
                drLanguage("EmployeeLanguageWrittenScore") = ""
                dtLanguage.Rows.Add(drLanguage)

                ViewState("Language") = dtLanguage

                gvLanguage.DataSource = dtLanguage
                gvLanguage.DataBind()
                gvLanguage.Rows(0).Cells(4).Visible = False
                gvLanguage.Rows(0).Cells(5).Visible = False
            Else
                ViewState("Language") = dtLanguage
                gvLanguage.DataSource = dtLanguage
                gvLanguage.DataBind()
                gvLanguage.Rows(0).Cells(4).Visible = False
                gvLanguage.Rows(0).Cells(5).Visible = False
            End If

        Catch ex As Exception
            gvLanguage.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddOrganization_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddOrganization.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtOrganizationName.Text) Then
                strErrorMessage += "Organization Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOrganizationPosition.Text) Then
                strErrorMessage += "Position Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOrganizationPeriode.Text) Then
                strErrorMessage += "Period Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOrganizationType.Text) Then
                strErrorMessage += "Type Gradute Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOrganizationLocation.Text) Then
                strErrorMessage += "Location Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtOrganization As New DataTable
            dtOrganization = ViewState("Organization")

            For i As Integer = 0 To dtOrganization.Rows.Count - 1
                If dtOrganization.Rows(i).Item("EmployeeOrganisationName").ToString = txtOrganizationName.Text Then
                    If dtOrganization.Rows(i).Item("EmployeeOrganisationType").ToString = txtOrganizationType.Text Then
                        If dtOrganization.Rows(i).Item("EmployeeOrganisationPosition").ToString = txtOrganizationPosition.Text Then
                            If dtOrganization.Rows(i).Item("EmployeeOrganisationLocation").ToString = txtOrganizationLocation.Text Then
                                If dtOrganization.Rows(i).Item("EmployeeOrganisationPeriod").ToString = txtOrganizationPeriode.Text Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim drOrganization As DataRow
            drOrganization = dtOrganization.NewRow()
            drOrganization("EmployeeOrganisationName") = txtOrganizationName.Text
            drOrganization("EmployeeOrganisationType") = txtOrganizationType.Text
            drOrganization("EmployeeOrganisationPosition") = txtOrganizationPosition.Text
            drOrganization("EmployeeOrganisationLocation") = txtOrganizationLocation.Text
            drOrganization("EmployeeOrganisationPeriod") = txtOrganizationPeriode.Text
            dtOrganization.Rows.Add(drOrganization)

            txtOrganizationName.Text = ""
            txtOrganizationType.Text = ""
            txtOrganizationPosition.Text = ""
            txtOrganizationLocation.Text = ""
            txtOrganizationPeriode.Text = ""

            If String.IsNullOrEmpty(dtOrganization.Rows(0).Item(0).ToString) Then
                dtOrganization.Rows.RemoveAt(0)
            End If

            ViewState("Organization") = dtOrganization
            gvOrganization.DataSource = dtOrganization
            gvOrganization.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvOrganization_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvOrganization.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvOrganization_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvOrganization.RowDeleting
        Try
            Dim dtOrganization As New DataTable
            dtOrganization = ViewState("Organization")

            dtOrganization.Rows.RemoveAt(e.RowIndex)

            If dtOrganization.Rows.Count = 0 Then
                dtOrganization.Rows.Add()

                ViewState("Organization") = dtOrganization

                gvOrganization.DataSource = dtOrganization
                gvOrganization.DataBind()
                gvOrganization.Rows(0).Cells(6).Visible = False
                gvOrganization.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Organization") = dtOrganization
                gvOrganization.DataSource = dtOrganization
                gvOrganization.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvOrganization_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvOrganization.RowEditing
        Try
            gvOrganization.EditIndex = e.NewEditIndex
            Dim dtOrganization As New DataTable
            dtOrganization = ViewState("Organization")
            gvOrganization.DataSource = dtOrganization
            gvOrganization.DataBind()

            Dim RefNo1 As Label = gvOrganization.Rows(gvOrganization.EditIndex).FindControl("lblOrganisationName")
            Dim RefNo2 As Label = gvOrganization.Rows(gvOrganization.EditIndex).FindControl("lblOrganisationType")
            Dim RefNo3 As Label = gvOrganization.Rows(gvOrganization.EditIndex).FindControl("lblOrganisationPosition")
            Dim RefNo4 As Label = gvOrganization.Rows(gvOrganization.EditIndex).FindControl("lblOrganisationLocation")
            Dim RefNo5 As Label = gvOrganization.Rows(gvOrganization.EditIndex).FindControl("lblOrganisationPeriod")

            If dtOrganization.Rows.Count >= 1 Then
                For i As Integer = 0 To dtOrganization.Rows.Count - 1
                    If (dtOrganization.Rows(i).Item("EmployeeOrganisationName") = RefNo1.Text) And (dtOrganization.Rows(i).Item("EmployeeOrganisationType") = RefNo2.Text) And (dtOrganization.Rows(i).Item("EmployeeOrganisationPosition") = RefNo3.Text) And (dtOrganization.Rows(i).Item("EmployeeOrganisationLocation") = RefNo4.Text) And (dtOrganization.Rows(i).Item("EmployeeOrganisationPeriod") = RefNo5.Text) Then
                        txtOrganizationName.Text = dtOrganization.Rows(i).Item("EmployeeOrganisationName")
                        txtOrganizationType.Text = dtOrganization.Rows(i).Item("EmployeeOrganisationType")
                        txtOrganizationPosition.Text = dtOrganization.Rows(i).Item("EmployeeOrganisationPosition")
                        txtOrganizationLocation.Text = dtOrganization.Rows(i).Item("EmployeeOrganisationLocation")
                        txtOrganizationPeriode.Text = dtOrganization.Rows(i).Item("EmployeeOrganisationPeriod")
                        dtOrganization.Rows.Remove(dtOrganization.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvOrganization.EditIndex = -1
            If dtOrganization.Rows.Count = 0 Then
                Dim drOrganization As DataRow
                drOrganization = dtOrganization.NewRow()

                drOrganization("EmployeeOrganisationName") = ""
                drOrganization("EmployeeOrganisationType") = ""
                drOrganization("EmployeeOrganisationPosition") = ""
                drOrganization("EmployeeOrganisationLocation") = ""
                drOrganization("EmployeeOrganisationPeriod") = ""
                dtOrganization.Rows.Add(drOrganization)

                ViewState("Organization") = dtOrganization

                gvOrganization.DataSource = dtOrganization
                gvOrganization.DataBind()
                gvOrganization.Rows(0).Cells(6).Visible = False
                gvOrganization.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Organization") = dtOrganization
                gvOrganization.DataSource = dtOrganization
                gvOrganization.DataBind()
                gvOrganization.Rows(0).Cells(6).Visible = False
                gvOrganization.Rows(0).Cells(7).Visible = False
            End If

        Catch ex As Exception
            gvLanguage.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddDescription_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddDescription.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDescriptionName.Text) Then
                strErrorMessage += "Description Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtDescription As New DataTable
            dtDescription = ViewState("Description")

            For i As Integer = 0 To dtDescription.Rows.Count - 1
                If dtDescription.Rows(i).Item("EmployeeSelfDescType").ToString = rdbType.SelectedValue Then
                    If dtDescription.Rows(i).Item("EmployeeSelfDescDescription").ToString = txtDescriptionName.Text Then
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            Next

            Dim drDescription As DataRow
            drDescription = dtDescription.NewRow()
            drDescription("EmployeeSelfDescType") = rdbType.SelectedValue
            drDescription("EmployeeSelfDescDescription") = txtDescriptionName.Text
            dtDescription.Rows.Add(drDescription)

            rdbType.SelectedValue = "Good"
            txtDescriptionName.Text = ""

            If String.IsNullOrEmpty(dtDescription.Rows(0).Item(0).ToString) Then
                dtDescription.Rows.RemoveAt(0)
            End If

            ViewState("Description") = dtDescription
            gvDescription.DataSource = dtDescription
            gvDescription.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvDescription_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDescription.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDescription_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvDescription.RowDeleting
        Try
            Dim dtDescription As New DataTable
            dtDescription = ViewState("Description")

            dtDescription.Rows.RemoveAt(e.RowIndex)

            If dtDescription.Rows.Count = 0 Then
                dtDescription.Rows.Add()

                ViewState("Description") = dtDescription

                gvDescription.DataSource = dtDescription
                gvDescription.DataBind()
                gvDescription.Rows(0).Cells(3).Visible = False
                gvDescription.Rows(0).Cells(4).Visible = False
            Else
                ViewState("Description") = dtDescription
                gvDescription.DataSource = dtDescription
                gvDescription.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvDescription_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvDescription.RowEditing
        Try
            gvDescription.EditIndex = e.NewEditIndex
            Dim dtDescription As New DataTable
            dtDescription = ViewState("Description")
            gvDescription.DataSource = dtDescription
            gvDescription.DataBind()

            Dim RefNo1 As Label = gvDescription.Rows(gvDescription.EditIndex).FindControl("lblEmployeeSelfDescType")
            Dim RefNo2 As Label = gvDescription.Rows(gvDescription.EditIndex).FindControl("lblEmployeeSelfDescDescription")

            If dtDescription.Rows.Count >= 1 Then
                For i As Integer = 0 To dtDescription.Rows.Count - 1
                    If (dtDescription.Rows(i).Item("EmployeeSelfDescType") = RefNo1.Text) And (dtDescription.Rows(i).Item("EmployeeSelfDescDescription") = RefNo2.Text) Then
                        rdbType.SelectedValue = dtDescription.Rows(i).Item("EmployeeSelfDescType")
                        txtDescriptionName.Text = dtDescription.Rows(i).Item("EmployeeSelfDescDescription")
                        dtDescription.Rows.Remove(dtDescription.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvDescription.EditIndex = -1
            If dtDescription.Rows.Count = 0 Then
                Dim drDescription As DataRow
                drDescription = dtDescription.NewRow()
                drDescription("EmployeeSelfDescType") = ""
                drDescription("EmployeeSelfDescDescription") = ""
                dtDescription.Rows.Add(drDescription)

                ViewState("Description") = dtDescription

                gvDescription.DataSource = dtDescription
                gvDescription.DataBind()
                gvDescription.Rows(0).Cells(3).Visible = False
                gvDescription.Rows(0).Cells(4).Visible = False
            Else
                ViewState("Description") = dtDescription
                gvDescription.DataSource = dtDescription
                gvDescription.DataBind()
                gvDescription.Rows(0).Cells(3).Visible = False
                gvDescription.Rows(0).Cells(4).Visible = False
            End If

        Catch ex As Exception
            gvDescription.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub btnAddFamily_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddFamily.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtFamilyBirthPlace.Text) Then
                strErrorMessage += "Birth Place Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFamilyName.Text) Then
                strErrorMessage += "Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFamilyPhone.Text) Then
                strErrorMessage += "Phone No Must Be Filled In.<br />"
            End If
            If System.Text.RegularExpressions.Regex.IsMatch(txtFamilyPhone.Text, "[^0-9]") Then
                strErrorMessage += "Phone No Must Be Numeric Only.<br />"
            End If
            If String.IsNullOrEmpty(txtFamilyBirthDate.Text) Then
                strErrorMessage += "Birth Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFamilyJob.Text) Then
                strErrorMessage += "Occupation Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtFamily As New DataTable
            dtFamily = ViewState("Family")

            For i As Integer = 0 To dtFamily.Rows.Count - 1
                If dtFamily.Rows(i).Item("EmployeeFamilyType").ToString = cmbFamilyRelation.Text Then
                    If dtFamily.Rows(i).Item("EmployeeFamilyName").ToString = txtFamilyName.Text Then
                        If dtFamily.Rows(i).Item("EmployeeFamilyGender").ToString = RdbFamilyGender.SelectedValue Then
                            If dtFamily.Rows(i).Item("EmployeeFamilyBirthPlace").ToString = txtFamilyBirthPlace.Text Then
                                If dtFamily.Rows(i).Item("EmployeeFamilyBirthDate").ToString = txtFamilyBirthDate.Text Then
                                    If dtFamily.Rows(i).Item("EmployeeFamilyPhone").ToString = txtFamilyPhone.Text Then
                                        If dtFamily.Rows(i).Item("EmployeeFamilyEducation").ToString = cmbFamilyEducation.SelectedValue Then
                                            If dtFamily.Rows(i).Item("EmployeeFamilyOccupation").ToString = txtFamilyJob.Text Then
                                                Throw New Exception(strErrorMessage)
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim drFamily As DataRow
            drFamily = dtFamily.NewRow()
            drFamily("EmployeeFamilyType") = cmbFamilyRelation.SelectedValue
            drFamily("EmployeeFamilyName") = txtFamilyName.Text
            drFamily("EmployeeFamilyGender") = RdbFamilyGender.SelectedValue
            drFamily("EmployeeFamilyBirthPlace") = txtFamilyBirthPlace.Text
            drFamily("EmployeeFamilyBirthDate") = txtFamilyBirthDate.Text
            drFamily("EmployeeFamilyPhone") = txtFamilyPhone.Text
            drFamily("EmployeeFamilyEducation") = cmbFamilyEducation.SelectedValue
            drFamily("EmployeeFamilyOccupation") = txtFamilyJob.Text
            dtFamily.Rows.Add(drFamily)

            txtFamilyName.Text = ""
            txtFamilyBirthPlace.Text = ""
            txtFamilyBirthDate.Text = ""
            txtFamilyPhone.Text = ""
            cmbFamilyEducation.ClearSelection()
            txtFamilyJob.Text = ""
            RdbFamilyGender.SelectedValue = "Male"
            cmbFamilyRelation.ClearSelection()

            If String.IsNullOrEmpty(dtFamily.Rows(0).Item(0).ToString) Then
                dtFamily.Rows.RemoveAt(0)
            End If

            ViewState("Family") = dtFamily
            gvFamily.DataSource = dtFamily
            gvFamily.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvFamily_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFamily.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GvFamily_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvFamily.RowDeleting
        Try
            Dim dtFamily As New DataTable
            dtFamily = ViewState("Family")

            dtFamily.Rows.RemoveAt(e.RowIndex)

            If dtFamily.Rows.Count = 0 Then
                dtFamily.Rows.Add()

                ViewState("Family") = dtFamily

                gvFamily.DataSource = dtFamily
                gvFamily.DataBind()
                gvFamily.Rows(0).Cells(9).Visible = False
                gvFamily.Rows(0).Cells(10).Visible = False
            Else
                ViewState("Family") = dtFamily
                gvFamily.DataSource = dtFamily
                gvFamily.DataBind()
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvFamily_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvFamily.RowEditing
        Try
            gvFamily.EditIndex = e.NewEditIndex
            Dim dtFamily As New DataTable
            dtFamily = ViewState("Family")
            gvFamily.DataSource = dtFamily
            gvFamily.DataBind()


            Dim RefNo1 As Label = gvFamily.Rows(gvFamily.EditIndex).FindControl("lblFamilyType")
            Dim RefNo2 As Label = gvFamily.Rows(gvFamily.EditIndex).FindControl("lblFamilyName")
            Dim RefNo3 As Label = gvFamily.Rows(gvFamily.EditIndex).FindControl("lblFamilyPhone")
            Dim RefNo4 As Label = gvFamily.Rows(gvFamily.EditIndex).FindControl("lblFamilyGender")
            Dim RefNo5 As Label = gvFamily.Rows(gvFamily.EditIndex).FindControl("lblFamilyBirthPlace")
            Dim RefNo6 As Label = gvFamily.Rows(gvFamily.EditIndex).FindControl("lblFamilyBirthDate")
            Dim RefNo7 As Label = gvFamily.Rows(gvFamily.EditIndex).FindControl("lblFamilyEducation")
            Dim RefNo8 As Label = gvFamily.Rows(gvFamily.EditIndex).FindControl("lblFamilyOccupation")


            If dtFamily.Rows.Count >= 1 Then
                For i As Integer = 0 To dtFamily.Rows.Count - 1
                    If (dtFamily.Rows(i).Item("EmployeeFamilyType") = RefNo1.Text) And (dtFamily.Rows(i).Item("EmployeeFamilyName") = RefNo2.Text) And (dtFamily.Rows(i).Item("EmployeeFamilyPhone") = RefNo3.Text) And (dtFamily.Rows(i).Item("EmployeeFamilyGender") = RefNo4.Text) And (dtFamily.Rows(i).Item("EmployeeFamilyBirthPlace") = RefNo5.Text) And (dtFamily.Rows(i).Item("EmployeeFamilyBirthDate") = RefNo6.Text) And (dtFamily.Rows(i).Item("EmployeeFamilyEducation") = RefNo7.Text) And (dtFamily.Rows(i).Item("EmployeeFamilyOccupation") = RefNo8.Text) Then
                        cmbFamilyRelation.Text = dtFamily.Rows(i).Item("EmployeeFamilyType")
                        txtFamilyName.Text = dtFamily.Rows(i).Item("EmployeeFamilyName")
                        RdbFamilyGender.SelectedValue = dtFamily.Rows(i).Item("EmployeeFamilyGender")
                        txtFamilyBirthPlace.Text = dtFamily.Rows(i).Item("EmployeeFamilyBirthPlace")
                        txtFamilyBirthDate.Text = dtFamily.Rows(i).Item("EmployeeFamilyBirthDate")
                        txtFamilyPhone.Text = dtFamily.Rows(i).Item("EmployeeFamilyPhone")
                        cmbFamilyEducation.SelectedValue = dtFamily.Rows(i).Item("EmployeeFamilyEducation")
                        txtFamilyJob.Text = dtFamily.Rows(i).Item("EmployeeFamilyOccupation")
                        dtFamily.Rows.Remove(dtFamily.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvFamily.EditIndex = -1
            If dtFamily.Rows.Count = 0 Then
                Dim drFamily As DataRow
                drFamily = dtFamily.NewRow()

                drFamily("EmployeeFamilyType") = ""
                drFamily("EmployeeFamilyName") = ""
                drFamily("EmployeeFamilyGender") = ""
                drFamily("EmployeeFamilyBirthPlace") = ""
                drFamily("EmployeeFamilyBirthDate") = ""
                drFamily("EmployeeFamilyPhone") = ""
                drFamily("EmployeeFamilyEducation") = ""
                drFamily("EmployeeFamilyOccupation") = ""
                dtFamily.Rows.Add(drFamily)

                ViewState("Family") = dtFamily

                gvFamily.DataSource = dtFamily
                gvFamily.DataBind()
                gvFamily.Rows(0).Cells(9).Visible = False
                gvFamily.Rows(0).Cells(10).Visible = False
            Else
                ViewState("Family") = dtFamily
                gvFamily.DataSource = dtFamily
                gvFamily.DataBind()
                gvFamily.Rows(0).Cells(9).Visible = False
                gvFamily.Rows(0).Cells(10).Visible = False
            End If

        Catch ex As Exception
            gvFamily.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddEmergency_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddEmergency.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtEmergencyRelation.Text) Then
                strErrorMessage += "Relation Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmergencyPhone.Text) Then
                strErrorMessage += "Phone No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmergencyName.Text) Then
                strErrorMessage += "Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmergencyHomeAddress.Text) Then
                strErrorMessage += "Home Address  Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmergencyWorkAddress.Text) Then
                strErrorMessage += "Work Address Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtEmergency As New DataTable
            dtEmergency = ViewState("Emergency")

            For i As Integer = 0 To dtEmergency.Rows.Count - 1
                If dtEmergency.Rows(i).Item("EmployeeEmergencyRelation").ToString = txtEmergencyRelation.Text Then
                    If dtEmergency.Rows(i).Item("EmployeeEmergencyName").ToString = txtEmergencyName.Text Then
                        If dtEmergency.Rows(i).Item("EmployeeEmergencyGender").ToString = RdbEmergencyGender.SelectedValue Then
                            If dtEmergency.Rows(i).Item("EmployeeEmergencyHomeAddress").ToString = txtEmergencyHomeAddress.Text Then
                                If dtEmergency.Rows(i).Item("EmployeeEmergencyPhone").ToString = txtEmergencyPhone.Text Then
                                    If dtEmergency.Rows(i).Item("EmployeeEmergencyWorkAddress").ToString = txtEmergencyWorkAddress.Text Then
                                        Throw New Exception(strErrorMessage)
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim drEmergency As DataRow
            drEmergency = dtEmergency.NewRow()
            drEmergency("EmployeeEmergencyRelation") = txtEmergencyRelation.Text
            drEmergency("EmployeeEmergencyName") = txtEmergencyName.Text
            drEmergency("EmployeeEmergencyGender") = RdbEmergencyGender.SelectedValue
            drEmergency("EmployeeEmergencyHomeAddress") = txtEmergencyHomeAddress.Text
            drEmergency("EmployeeEmergencyPhone") = txtEmergencyPhone.Text
            drEmergency("EmployeeEmergencyWorkAddress") = txtEmergencyWorkAddress.Text

            dtEmergency.Rows.Add(drEmergency)

            txtEmergencyRelation.Text = ""
            txtEmergencyName.Text = ""
            txtEmergencyHomeAddress.Text = ""
            txtEmergencyPhone.Text = ""
            txtEmergencyWorkAddress.Text = ""
            RdbEmergencyGender.SelectedValue = "Male"

            If String.IsNullOrEmpty(dtEmergency.Rows(0).Item(0).ToString) Then
                dtEmergency.Rows.RemoveAt(0)
            End If

            ViewState("Emergency") = dtEmergency
            gvEmergency.DataSource = dtEmergency
            gvEmergency.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvEmergency_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvEmergency.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub GvEmergency_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvEmergency.RowDeleting
        Try
            Dim dtEmergency As New DataTable
            dtEmergency = ViewState("Emergency")

            dtEmergency.Rows.RemoveAt(e.RowIndex)

            If dtEmergency.Rows.Count = 0 Then
                dtEmergency.Rows.Add()

                ViewState("Emergency") = dtEmergency

                gvEmergency.DataSource = dtEmergency
                gvEmergency.DataBind()
                gvEmergency.Rows(0).Cells(7).Visible = False
                gvEmergency.Rows(0).Cells(8).Visible = False
            Else
                ViewState("Emergency") = dtEmergency
                gvEmergency.DataSource = dtEmergency
                gvEmergency.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvEmergency_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvEmergency.RowEditing
        Try
            gvEmergency.EditIndex = e.NewEditIndex
            Dim dtEmergency As New DataTable
            dtEmergency = ViewState("Emergency")
            gvEmergency.DataSource = dtEmergency
            gvEmergency.DataBind()

            Dim RefNo1 As Label = gvEmergency.Rows(gvEmergency.EditIndex).FindControl("lblEmergencyRelation")
            Dim RefNo2 As Label = gvEmergency.Rows(gvEmergency.EditIndex).FindControl("lblEmergencyName")
            Dim RefNo3 As Label = gvEmergency.Rows(gvEmergency.EditIndex).FindControl("lblEmergencyGender")
            Dim RefNo4 As Label = gvEmergency.Rows(gvEmergency.EditIndex).FindControl("lblEmergencyHomeAddress")
            Dim RefNo5 As Label = gvEmergency.Rows(gvEmergency.EditIndex).FindControl("lblEmergencyPhone")
            Dim RefNo6 As Label = gvEmergency.Rows(gvEmergency.EditIndex).FindControl("lblEmergencyWorkAddress")

            If dtEmergency.Rows.Count >= 1 Then
                For i As Integer = 0 To dtEmergency.Rows.Count - 1
                    If (dtEmergency.Rows(i).Item("EmployeeEmergencyRelation") = RefNo1.Text) And (dtEmergency.Rows(i).Item("EmployeeEmergencyName") = RefNo2.Text) And (dtEmergency.Rows(i).Item("EmployeeEmergencyGender") = RefNo3.Text) And (dtEmergency.Rows(i).Item("EmployeeEmergencyHomeAddress") = RefNo4.Text) And (dtEmergency.Rows(i).Item("EmployeeEmergencyPhone") = RefNo5.Text) And (dtEmergency.Rows(i).Item("EmployeeEmergencyWorkAddress") = RefNo6.Text) Then
                        txtEmergencyRelation.Text = dtEmergency.Rows(i).Item("EmployeeEmergencyRelation")
                        txtEmergencyName.Text = dtEmergency.Rows(i).Item("EmployeeEmergencyName")
                        RdbEmergencyGender.Text = dtEmergency.Rows(i).Item("EmployeeEmergencyGender")
                        txtEmergencyHomeAddress.Text = dtEmergency.Rows(i).Item("EmployeeEmergencyHomeAddress")
                        txtEmergencyPhone.Text = dtEmergency.Rows(i).Item("EmployeeEmergencyPhone")
                        txtEmergencyWorkAddress.Text = dtEmergency.Rows(i).Item("EmployeeEmergencyWorkAddress")
                        dtEmergency.Rows.Remove(dtEmergency.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvEmergency.EditIndex = -1
            If dtEmergency.Rows.Count = 0 Then
                Dim drEmergency As DataRow
                drEmergency = dtEmergency.NewRow()

                drEmergency("EmployeeEmergencyRelation") = ""
                drEmergency("EmployeeEmergencyName") = ""
                drEmergency("EmployeeEmergencyGender") = ""
                drEmergency("EmployeeEmergencyHomeAddress") = ""
                drEmergency("EmployeeEmergencyPhone") = ""
                drEmergency("EmployeeEmergencyWorkAddress") = ""

                dtEmergency.Rows.Add(drEmergency)

                ViewState("Emergency") = dtEmergency

                gvEmergency.DataSource = dtEmergency
                gvEmergency.DataBind()
                gvEmergency.Rows(0).Cells(7).Visible = False
                gvEmergency.Rows(0).Cells(8).Visible = False
            Else
                ViewState("Emergency") = dtEmergency
                gvEmergency.DataSource = dtEmergency
                gvEmergency.DataBind()
                gvEmergency.Rows(0).Cells(7).Visible = False
                gvEmergency.Rows(0).Cells(8).Visible = False
            End If

        Catch ex As Exception
            gvEmergency.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddExperience_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddExperience.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtExperienceName.Text) Then
                strErrorMessage += "Company Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtExperiencePosition.Text) Then
                strErrorMessage += "Position Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtExperienceStartYear.Text) Then
                strErrorMessage += "Start Year Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtExperienceEndYear.Text) Then
                strErrorMessage += "End Year Must Be Filled In.<br />"
            End If
            'If DateDiff(DateInterval.Day, Convert.ToDateTime(txtExperienceEndYear.Text.Replace("-", "/")), Convert.ToDateTime(txtExperienceStartYear.Text.Replace("-", "/"))) >= 0 Then
            '    strErrorMessage += "Need Date Not Valid.<br />"
            'End If
            If String.IsNullOrEmpty(txtExperienceSalary.Text) Then
                strErrorMessage += "Salary Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtExperienceReason.Text) Then
                strErrorMessage += "Leaving Reason Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtWorkDescription.Text) Then
                strErrorMessage += "Work Description Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtExperience As New DataTable
            dtExperience = ViewState("Experience")

            For i As Integer = 0 To dtExperience.Rows.Count - 1
                If dtExperience.Rows(i).Item("EmployeeExperienceCompanyNm").ToString = txtExperienceName.Text Then
                    If dtExperience.Rows(i).Item("EmployeeExperiencePosition").ToString = txtExperiencePosition.Text Then
                        If dtExperience.Rows(i).Item("EmployeeStartYear").ToString = txtExperienceStartYear.Text Then
                            If dtExperience.Rows(i).Item("EmployeeEndYear").ToString = txtExperienceEndYear.Text Then
                                If dtExperience.Rows(i).Item("EmployeeSalary").ToString = txtExperienceSalary.Text Then
                                    If dtExperience.Rows(i).Item("EmployeeReason").ToString = txtExperienceReason.Text Then
                                        If dtExperience.Rows(i).Item("EmployeeWorkDesc").ToString = txtWorkDescription.Text Then
                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim drExperience As DataRow
            drExperience = dtExperience.NewRow()
            drExperience("EmployeeExperienceCompanyNm") = txtExperienceName.Text
            drExperience("EmployeeExperiencePosition") = txtExperiencePosition.Text
            drExperience("EmployeeStartYear") = txtExperienceStartYear.Text
            drExperience("EmployeeEndYear") = txtExperienceEndYear.Text
            drExperience("EmployeeSalary") = txtExperienceSalary.Text
            drExperience("EmployeeReason") = txtExperienceReason.Text
            drExperience("EmployeeWorkDesc") = txtWorkDescription.Text
            dtExperience.Rows.Add(drExperience)

            txtExperienceName.Text = ""
            txtExperiencePosition.Text = ""
            txtExperienceStartYear.Text = ""
            txtExperienceEndYear.Text = ""
            txtExperienceSalary.Text = ""
            txtExperienceReason.Text = ""
            txtWorkDescription.Text = ""

            If String.IsNullOrEmpty(dtExperience.Rows(0).Item(0).ToString) Then
                dtExperience.Rows.RemoveAt(0)
            End If

            ViewState("Experience") = dtExperience
            gvExperience.DataSource = dtExperience
            gvExperience.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub gvExperience_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvExperience.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub GvExperience_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvExperience.RowDeleting
        Try
            Dim dtExperience As New DataTable
            dtExperience = ViewState("Experience")

            dtExperience.Rows.RemoveAt(e.RowIndex)

            If dtExperience.Rows.Count = 0 Then
                dtExperience.Rows.Add()

                ViewState("Experience") = dtExperience

                gvExperience.DataSource = dtExperience
                gvExperience.DataBind()
                gvExperience.Rows(0).Cells(8).Visible = False
                gvExperience.Rows(0).Cells(9).Visible = False
            Else
                ViewState("Experience") = dtExperience
                gvExperience.DataSource = dtExperience
                gvExperience.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub GvExperience_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvExperience.RowEditing
        Try
            gvExperience.EditIndex = e.NewEditIndex
            Dim dtExperience As New DataTable
            dtExperience = ViewState("Experience")
            gvExperience.DataSource = dtExperience
            gvExperience.DataBind()

            Dim RefNo1 As Label = gvExperience.Rows(gvExperience.EditIndex).FindControl("lblExperienceCompanyNm")
            Dim RefNo2 As Label = gvExperience.Rows(gvExperience.EditIndex).FindControl("lblExperiencePosition")
            Dim RefNo3 As Label = gvExperience.Rows(gvExperience.EditIndex).FindControl("lblStartYear")
            Dim RefNo4 As Label = gvExperience.Rows(gvExperience.EditIndex).FindControl("lblEndYear")
            Dim RefNo5 As Label = gvExperience.Rows(gvExperience.EditIndex).FindControl("lblSalary")
            Dim RefNo6 As Label = gvExperience.Rows(gvExperience.EditIndex).FindControl("lblReason")
            Dim RefNo7 As Label = gvExperience.Rows(gvExperience.EditIndex).FindControl("lblWorkDesc")

            If dtExperience.Rows.Count >= 1 Then
                For i As Integer = 0 To dtExperience.Rows.Count - 1
                    If (dtExperience.Rows(i).Item("EmployeeExperienceCompanyNm") = RefNo1.Text) And (dtExperience.Rows(i).Item("EmployeeExperiencePosition") = RefNo2.Text) And (dtExperience.Rows(i).Item("EmployeeStartYear") = RefNo3.Text) And (dtExperience.Rows(i).Item("EmployeeEndYear") = RefNo4.Text) And (dtExperience.Rows(i).Item("EmployeeSalary") = RefNo5.Text) And (dtExperience.Rows(i).Item("EmployeeReason") = RefNo6.Text) And (dtExperience.Rows(i).Item("EmployeeWorkDesc") = RefNo7.Text) Then
                        txtExperienceName.Text = dtExperience.Rows(i).Item("EmployeeExperienceCompanyNm")
                        txtExperiencePosition.Text = dtExperience.Rows(i).Item("EmployeeExperiencePosition")
                        txtExperienceStartYear.Text = dtExperience.Rows(i).Item("EmployeeStartYear")
                        txtExperienceEndYear.Text = dtExperience.Rows(i).Item("EmployeeEndYear")
                        txtExperienceSalary.Text = dtExperience.Rows(i).Item("EmployeeSalary")
                        txtExperienceReason.Text = dtExperience.Rows(i).Item("EmployeeReason")
                        txtWorkDescription.Text = dtExperience.Rows(i).Item("EmployeeWorkDesc")
                        dtExperience.Rows.Remove(dtExperience.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvExperience.EditIndex = -1
            If dtExperience.Rows.Count = 0 Then
                Dim drExperience As DataRow
                drExperience = dtExperience.NewRow()

                drExperience("EmployeeExperienceCompanyNm") = ""
                drExperience("EmployeeExperiencePosition") = ""
                drExperience("EmployeeStartYear") = 0
                drExperience("EmployeeEndYear") = 0
                drExperience("EmployeeSalary") = 0
                drExperience("EmployeeReason") = ""
                drExperience("EmployeeWorkDesc") = ""
                dtExperience.Rows.Add(drExperience)

                ViewState("Experience") = dtExperience

                gvExperience.DataSource = dtExperience
                gvExperience.DataBind()
                gvExperience.Rows(0).Cells(8).Visible = False
                gvExperience.Rows(0).Cells(9).Visible = False
            Else
                ViewState("Experience") = dtExperience
                gvExperience.DataSource = dtExperience
                gvExperience.DataBind()
                gvExperience.Rows(0).Cells(8).Visible = False
                gvExperience.Rows(0).Cells(9).Visible = False
            End If

        Catch ex As Exception
            gvExperience.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub


    Sub BindddlBranch()

        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mb.Pk_MsBranch, mb.BranchName FROM ms_branch AS mb WHERE mb.isActive = 1 ORDER BY mb.BranchName ASC ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        ddlBranch.Items.Clear()

        ddlBranch.DataSource = DT
        ddlBranch.DataTextField = "BranchName"
        ddlBranch.DataValueField = "Pk_MsBranch"
        ddlBranch.DataBind()
        ddlBranch.Items.Insert(0, New ListItem("...", 0))

    End Sub

    'Sub BindcmbRole()

    '    Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

    '    Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mr.PkMsRoleID, mr.RolesName FROM MsRole AS mr  WHERE mr.isActive = 1 ORDER BY mr.RolesName ASC ", ConnectionString)

    '    Dim DT As New DataTable

    '    SDA.Fill(DT)

    '    cmbRole.Items.Clear()

    '    cmbRole.DataSource = DT
    '    cmbRole.DataTextField = "RolesName"
    '    cmbRole.DataValueField = "PkMsRoleID"
    '    cmbRole.DataBind()
    '    cmbRole.Items.Insert(0, New ListItem("...", 0))

    'End Sub

    'Sub BindcmbTeam()

    '    Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

    '    Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mt.PkMsTeamID, mt.TeamName FROM MsTeam AS mt WHERE mt.isActive = 1 ORDER BY mt.TeamName ASC ", ConnectionString)

    '    Dim DT As New DataTable

    '    SDA.Fill(DT)

    '    cmbTeam.Items.Clear()

    '    cmbTeam.DataSource = DT
    '    cmbTeam.DataTextField = "TeamName"
    '    cmbTeam.DataValueField = "PkMsTeamID"
    '    cmbTeam.DataBind()
    '    cmbTeam.Items.Insert(0, New ListItem("...", 0))

    'End Sub

    Sub BindcmbDepartment()

        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT md.PkDepartment, md.DepartmentName FROM Ms_Department AS md WHERE md.isActive = 1 ORDER BY md.DepartmentName ASC ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        cmbDepartment.Items.Clear()

        cmbDepartment.DataSource = DT
        cmbDepartment.DataTextField = "DepartmentName"
        cmbDepartment.DataValueField = "PkDepartment"
        cmbDepartment.DataBind()
        cmbDepartment.Items.Insert(0, New ListItem("...", 0))

    End Sub

    Sub BindcmbPosition()

        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mp.Pk_MsPosition, mp.PositionName FROM Ms_Position AS mp WHERE mp.isActive = 1 ORDER BY mp.PositionName ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        cmbPosition.Items.Clear()

        cmbPosition.DataSource = DT
        cmbPosition.DataTextField = "PositionName"
        cmbPosition.DataValueField = "Pk_MsPosition"
        cmbPosition.DataBind()
        cmbPosition.Items.Insert(0, New ListItem("...", 0))

    End Sub
    Sub BindddlShift()

        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mp.Pk_MsWorkShift, mp.ShiftName FROM Ms_WorkShift AS mp WHERE mp.isActive = 1 ORDER BY mp.ShiftCode ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        ddlShift.Items.Clear()

        ddlShift.DataSource = DT
        ddlShift.DataTextField = "ShiftName"
        ddlShift.DataValueField = "Pk_MsWorkShift"
        ddlShift.DataBind()
        ddlShift.Items.Insert(0, New ListItem("...", 0))

    End Sub


    'Protected Sub cmbDepartment_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbDepartment.SelectedIndexChanged
    '    If cmbDepartment.SelectedValue = 0 Then
    '        cmbPosition.Items.Clear()
    '        cmbPosition.Items.Insert(0, New ListItem("...", 0))

    '        txtLevel.Text = ""
    '    Else
    '        BindcmbPosition()
    '        getLevel()
    '    End If
    'End Sub

    'Public Sub getLocation()
    '    Try
    '        Dim cEmployee As New MsEmployee
    '        Dim dsLocation As New DataSet
    '        If cEmployee.GetLocation(dsLocation, strErrorMessage) Then
    '            If dsLocation.Tables(0).Rows.Count > 0 Then
    '                cmbLocation.DataSource = dsLocation.Tables(0)
    '                cmbLocation.DataTextField = "Location"
    '                cmbLocation.DataValueField = "Location"
    '                cmbLocation.DataBind()
    '                cmbLocation.SelectedIndex = 0
    '            Else
    '                Throw New Exception("No Registered Location. Contact Us Cyclesoft Team")
    '            End If
    '        Else
    '            Throw New Exception(strErrorMessage)
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Public Sub getLevel()
    '    Try
    '        If cmbPosition.SelectedValue <> 0 Then
    '            Dim cPosition As New MsPosition
    '            cPosition.Pk = cmbPosition.SelectedValue
    '            If cPosition.CheckLevel(strErrorMessage) Then
    '                txtLevel.Text = cPosition.Level
    '            Else
    '                Throw New Exception("No Level. Please Edit Position First.")
    '            End If
    '        Else
    '            txtLevel.Text = ""
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    Protected Sub cmbPosition_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbPosition.SelectedIndexChanged
        ' getLevel()
    End Sub

    Protected Sub btnUpload_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpload.Click

        If FUNewDocument.HasFile Then
            Try
                Dim allowdFile As String() = {".JPG", ".JPEG", ".PNG"}
                Dim FileExt As String = System.IO.Path.GetExtension(FUNewDocument.PostedFile.FileName).ToUpper
                'Check whether selected file is valid extension or not
                Dim isValidFile As Boolean = allowdFile.Contains(FileExt)

                If Not isValidFile Then
                    strErrorMessage += "File Must Be JPG, PNG, OR JPEG.<br />"
                Else
                    Dim FileSize As Integer = FUNewDocument.PostedFile.ContentLength
                    If FileSize <= 10000 * 1024 Then ' Max 10 MB

                        'Dim bytes As Byte() = DirectCast(FUNewDocument.FileBytes, Byte())
                        'Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                        'ImagePhoto.ImageUrl = Convert.ToString("data:image/png;base64,") & base64String

                        Dim dtSource As DataTable = New DataTable()
                        dtSource = ViewState("Photo")
                        dtSource.Rows.Clear()
                        txtSupervisorName.Enabled = False
                        Dim dr As DataRow
                        dr = dtSource.NewRow()
                        'dr("Foto") = FUNewDocument.FileBytes
                        dr("PhotoName") = FUNewDocument.FileName

                        dtSource.Rows.Add(dr)
                        ViewState("Photo") = dtSource

                        'Read the uploaded File as Byte Array from FileUpload control.
                        Dim fs As Stream = FUNewDocument.PostedFile.InputStream
                        Dim br As New BinaryReader(fs)
                        Dim bytess As Byte() = br.ReadBytes(Convert.ToInt32(fs.Length))

                        'Save the Byte Array as File.
                        Dim filePath As String = "~/UploadFiles/Image/" + Path.GetFileName(FUNewDocument.FileName)
                        File.WriteAllBytes(Server.MapPath(filePath), bytess)

                        'Display the Image File.
                        ImagePhoto.ImageUrl = filePath

                    Else
                        strErrorMessage += "Attachment file size should not be greater then 2 MB!. <br />"
                    End If
                End If
                txtSupervisorName.Enabled = False
                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            Catch ex As Exception
                Me.cvErrorMessage.IsValid = False
                Me.cvErrorMessage.ErrorMessage = ex.Message
            End Try
        End If
    End Sub

    'Protected Sub btnUploadOrgStructure_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUploadOrgStructure.Click

    'End Sub

    Protected Sub btnAddRecord_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddRecord.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRecordName.Text) Then
                strErrorMessage += "Record Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRecordStartDate.Text) Then
                strErrorMessage += "Start Year Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRecordEndDate.Text) Then
                strErrorMessage += "End Year Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRecordEvaluationDate.Text) Then
                strErrorMessage += "Evaluation Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRecordPresentationScore.Text) Then
                strErrorMessage += "Evaluation Score  Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim dtRecord As New DataTable
            dtRecord = ViewState("Record")

            For i As Integer = 0 To dtRecord.Rows.Count - 1
                If dtRecord.Rows(i).Item("EmployeeRecordName").ToString = txtRecordName.Text Then
                    If dtRecord.Rows(i).Item("EmployeeStartYear").ToString = txtRecordStartDate.Text Then
                        If dtRecord.Rows(i).Item("EmployeeEndYear").ToString = txtRecordEndDate.Text Then
                            If dtRecord.Rows(i).Item("EmployeeEvaluationDate").ToString = txtRecordEvaluationDate.Text Then
                                If dtRecord.Rows(i).Item("EmployeeEvaluationScore").ToString = txtRecordPresentationScore.Text Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If

            Next

            Dim drRecord As DataRow
            drRecord = dtRecord.NewRow()
            drRecord("EmployeeRecordName") = txtRecordName.Text
            drRecord("EmployeeStartYear") = txtRecordStartDate.Text
            drRecord("EmployeeEndYear") = txtRecordEndDate.Text
            drRecord("EmployeeEvaluationDate") = txtRecordEvaluationDate.Text
            drRecord("EmployeeEvaluationScore") = txtRecordPresentationScore.Text
            dtRecord.Rows.Add(drRecord)

            txtRecordStartDate.Text = ""
            txtRecordEndDate.Text = ""
            txtRecordEvaluationDate.Text = ""
            txtRecordPresentationScore.Text = ""
            txtRecordName.Text = ""

            If String.IsNullOrEmpty(dtRecord.Rows(0).Item(0).ToString) Then
                dtRecord.Rows.RemoveAt(0)
            End If

            ViewState("Record") = dtRecord
            gvRecord.DataSource = dtRecord
            gvRecord.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub gvRecord_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvRecord.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvRecord_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvRecord.RowDeleting
        Try
            Dim dtRecord As New DataTable
            dtRecord = ViewState("Record")

            dtRecord.Rows.RemoveAt(e.RowIndex)

            If dtRecord.Rows.Count = 0 Then
                dtRecord.Rows.Add()

                ViewState("Record") = dtRecord

                gvRecord.DataSource = dtRecord
                gvRecord.DataBind()
                gvRecord.Rows(0).Cells(6).Visible = False
                gvRecord.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Record") = dtRecord
                gvRecord.DataSource = dtRecord
                gvRecord.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvRecord_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvRecord.RowEditing
        Try
            gvRecord.EditIndex = e.NewEditIndex
            Dim dtRecord As New DataTable
            dtRecord = ViewState("Record")
            gvRecord.DataSource = dtRecord
            gvRecord.DataBind()

            Dim RefNo1 As Label = gvRecord.Rows(gvRecord.EditIndex).FindControl("lblEmployeeRecordName")
            Dim RefNo2 As Label = gvRecord.Rows(gvRecord.EditIndex).FindControl("lblEmployeeStartYear")
            Dim RefNo3 As Label = gvRecord.Rows(gvRecord.EditIndex).FindControl("lblEmployeeEndYear")
            Dim RefNo4 As Label = gvRecord.Rows(gvRecord.EditIndex).FindControl("lblEvaluationDate")
            Dim RefNo5 As Label = gvRecord.Rows(gvRecord.EditIndex).FindControl("lblEvaluationScore")

            If dtRecord.Rows.Count >= 1 Then
                For i As Integer = 0 To dtRecord.Rows.Count - 1
                    If (dtRecord.Rows(i).Item("EmployeeRecordName") = RefNo1.Text) And (dtRecord.Rows(i).Item("EmployeeStartYear") = RefNo2.Text) And (dtRecord.Rows(i).Item("EmployeeEndYear") = RefNo3.Text) And (dtRecord.Rows(i).Item("EmployeeEvaluationDate") = RefNo4.Text) And (dtRecord.Rows(i).Item("EmployeeEvaluationScore") = RefNo5.Text) Then
                        txtRecordName.Text = dtRecord.Rows(i).Item("EmployeeRecordName")
                        txtRecordStartDate.Text = dtRecord.Rows(i).Item("EmployeeStartYear")
                        txtRecordEndDate.Text = dtRecord.Rows(i).Item("EmployeeEndYear")
                        txtRecordEvaluationDate.Text = dtRecord.Rows(i).Item("EmployeeEvaluationDate")
                        txtRecordPresentationScore.Text = dtRecord.Rows(i).Item("EmployeeEvaluationScore")
                        dtRecord.Rows.Remove(dtRecord.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvRecord.EditIndex = -1
            If dtRecord.Rows.Count = 0 Then
                Dim drRecord As DataRow
                drRecord = dtRecord.NewRow()

                drRecord("EmployeeRecordName") = ""
                drRecord("EmployeeStartYear") = 0
                drRecord("EmployeeEndYear") = 0
                drRecord("EmployeeEvaluationDate") = ""
                drRecord("EmployeeEvaluationScore") = 0
                dtRecord.Rows.Add(drRecord)

                ViewState("Record") = dtRecord

                gvRecord.DataSource = dtRecord
                gvRecord.DataBind()
                gvRecord.Rows(0).Cells(6).Visible = False
                gvRecord.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Record") = dtRecord
                gvRecord.DataSource = dtRecord
                gvRecord.DataBind()
                gvRecord.Rows(0).Cells(6).Visible = False
                gvRecord.Rows(0).Cells(7).Visible = False
            End If

        Catch ex As Exception
            gvRecord.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub LnkDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim row As GridViewRow = DirectCast(DirectCast(sender, Control).Parent.Parent, GridViewRow)
            Dim rowIndex As Int16 = row.DataItemIndex
            Dim myByteList As Byte() = DirectCast(ViewState("Experience").Rows(rowIndex).Item("ExperienceOrgStructureByte"), Byte())

            Response.AddHeader("content-disposition", "attachment;filename=" & _
                               ViewState("Experience").Rows(rowIndex).Item("ExperienceOrgStructureName"))
            Response.Charset = ""
            Me.EnableViewState = False
            Response.ContentType = ""
            Response.BinaryWrite(myByteList)
            Response.End()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub RdbMaritalStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles RdbMaritalStatus.SelectedIndexChanged
    '    If RdbMaritalStatus.SelectedValue = "Menikah" Then
    '        trMaritalStatusDate.Visible = True
    '    Else
    '        trMaritalStatusDate.Visible = False
    '    End If
    'End Sub

    'Private Sub cmbEducationLevel_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbEducationLevel.TextChanged
    '    If cmbEducationLevel.Text = "SMA/SMK" Then
    '        txtEducationFaculty.Visible = False
    '    Else
    '        txtEducationFaculty.Visible = True
    '    End If
    'End Sub

    'Protected Sub cmbEducationLevel_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbEducationLevel.SelectedIndexChanged
    '    If cmbEducationLevel.SelectedItem.Text = "SMA/SMK" Then
    '        Faculty.Visible = False
    '        FacultyTextBox.Visible = False
    '    Else
    '        Faculty.Visible = True
    '        FacultyTextBox.Visible = True
    '    End If
    'End Sub



    Protected Sub btnAddWarning_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddWarning.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(cmbWarningType.SelectedValue) Then
                strErrorMessage += "Warning Type Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtWarningDate.Text) Then
                strErrorMessage += "Warning Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(TxtWarningFoul.Text) Then
                strErrorMessage += "Warning Foul Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(TxtWarningEffect.Text) Then
                strErrorMessage += "Warning Effect Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If



            Dim strCode As String
            cCounter.ModuleCounter = "Employee Warning"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            'Dim ctemp As New clsHRD
            'If ctemp.CreateEmployee_WarningEmpTemp(strErrorMessage) Then


            'End If

            Dim dtWarningEmp As New DataTable
            dtWarningEmp = ViewState("WarningEmp")

            For i As Integer = 0 To dtWarningEmp.Rows.Count - 1
                If dtWarningEmp.Rows(i).Item("EmployeeHWarningCode").ToString = strCode Then
                    If dtWarningEmp.Rows(i).Item("EmployeeHWarningType").ToString = cmbWarningType.SelectedValue Then
                        If dtWarningEmp.Rows(i).Item("EmployeeHWarningDate").ToString = txtWarningDate.Text Then
                            If dtWarningEmp.Rows(i).Item("EmployeeHWarningFoul").ToString = TxtWarningFoul.Text Then
                                If dtWarningEmp.Rows(i).Item("EmployeeHWarningEffect").ToString = TxtWarningEffect.Text Then
                                    If dtWarningEmp.Rows(i).Item("EmployeeHWarningDescription").ToString = txtDescriptionWarning.Text Then
                                        If dtWarningEmp.Rows(i).Item("EmployeeHWarningPrice").ToString = txtWarningPrice.Text Then
                                            If dtWarningEmp.Rows(i).Item("EmployeeHWarningValue").ToString = txtWarningValue.Text Then
                                                If dtWarningEmp.Rows(i).Item("EmployeeHWarningGrandTotal").ToString = lblTotal.Text Then
                                                    Throw New Exception(strErrorMessage)
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If


            Next

            Dim drWarningEmp As DataRow
            drWarningEmp = dtWarningEmp.NewRow()
            drWarningEmp("EmployeeHWarningCode") = strCode
            drWarningEmp("EmployeeHWarningType") = cmbWarningType.SelectedValue
            drWarningEmp("EmployeeHWarningDate") = txtWarningDate.Text
            drWarningEmp("EmployeeHWarningFoul") = TxtWarningFoul.Text
            drWarningEmp("EmployeeHWarningEffect") = TxtWarningEffect.Text
            drWarningEmp("EmployeeHWarningDescription") = txtDescriptionWarning.Text
            drWarningEmp("EmployeeHWarningPrice") = txtWarningPrice.Text
            drWarningEmp("EmployeeHWarningValue") = txtWarningValue.Text
            drWarningEmp("EmployeeHWarningGrandTotal") = lblTotal.Text
            dtWarningEmp.Rows.Add(drWarningEmp)

            lblWarningCode.Text = "[Auto Generate By System]"
            cmbWarningType.ClearSelection()
            txtWarningDate.Text = ""
            TxtWarningFoul.Text = ""
            TxtWarningEffect.Text = ""
            txtDescriptionWarning.Text = ""
            txtWarningPrice.Text = ""
            txtWarningValue.Text = ""
            lblTotal.Text = 0

            If String.IsNullOrEmpty(dtWarningEmp.Rows(0).Item(0).ToString) Then
                dtWarningEmp.Rows.RemoveAt(0)
            End If

            ViewState("WarningEmp") = dtWarningEmp
            gvWarningEmp.DataSource = dtWarningEmp
            gvWarningEmp.DataBind()

            btnAddWarning.Visible = False

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub gvWarningEmp_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvWarningEmp.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvWarningEmp_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvWarningEmp.RowDeleting
        Try
            Dim dtWarningEmp As New DataTable
            dtWarningEmp = ViewState("WarningEmp")

            dtWarningEmp.Rows.RemoveAt(e.RowIndex)

            If dtWarningEmp.Rows.Count = 0 Then
                dtWarningEmp.Rows.Add()

                ViewState("WarningEmp") = dtWarningEmp

                gvWarningEmp.DataSource = dtWarningEmp
                gvWarningEmp.DataBind()
                gvWarningEmp.Rows(0).Cells(10).Visible = False
                gvWarningEmp.Rows(0).Cells(11).Visible = False
            Else
                ViewState("WarningEmp") = dtWarningEmp
                gvWarningEmp.DataSource = dtWarningEmp
                gvWarningEmp.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWarningEmp_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvWarningEmp.RowEditing
        Try

            btnAddWarning.Visible = True

            gvWarningEmp.EditIndex = e.NewEditIndex
            Dim dtWarningEmp As New DataTable
            dtWarningEmp = ViewState("WarningEmp")
            gvWarningEmp.DataSource = dtWarningEmp
            gvWarningEmp.DataBind()

            Dim RefNo1 As Label = gvWarningEmp.Rows(gvWarningEmp.EditIndex).FindControl("lblHWarningType")
            Dim RefNo2 As Label = gvWarningEmp.Rows(gvWarningEmp.EditIndex).FindControl("lblHWarningDate")
            Dim RefNo3 As Label = gvWarningEmp.Rows(gvWarningEmp.EditIndex).FindControl("lblHWarningFoul")
            Dim RefNo4 As Label = gvWarningEmp.Rows(gvWarningEmp.EditIndex).FindControl("lblHWarningEffect")
            Dim RefNo5 As Label = gvWarningEmp.Rows(gvWarningEmp.EditIndex).FindControl("lblHWarningDescription")
            Dim RefNo6 As Label = gvWarningEmp.Rows(gvWarningEmp.EditIndex).FindControl("lblHWarningPrice")
            Dim RefNo7 As Label = gvWarningEmp.Rows(gvWarningEmp.EditIndex).FindControl("lblHWarningValue")
            Dim RefNo8 As Label = gvWarningEmp.Rows(gvWarningEmp.EditIndex).FindControl("lblHWarningGrandTotal")

            If dtWarningEmp.Rows.Count >= 1 Then
                For i As Integer = 0 To dtWarningEmp.Rows.Count - 1
                    If (dtWarningEmp.Rows(i).Item("EmployeeHWarningType") = RefNo1.Text) And (dtWarningEmp.Rows(i).Item("EmployeeHWarningDate") = RefNo2.Text) And (dtWarningEmp.Rows(i).Item("EmployeeHWarningFoul") = RefNo3.Text) And (dtWarningEmp.Rows(i).Item("EmployeeHWarningEffect") = RefNo4.Text) And (dtWarningEmp.Rows(i).Item("EmployeeHWarningDescription") = RefNo5.Text) And (dtWarningEmp.Rows(i).Item("EmployeeHWarningPrice") = RefNo6.Text) And (dtWarningEmp.Rows(i).Item("EmployeeHWarningValue") = RefNo7.Text) And (dtWarningEmp.Rows(i).Item("EmployeeHWarningGrandTotal") = RefNo8.Text) Then
                        'txtWarningCode.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningCode")
                        cmbWarningType.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningType")
                        txtWarningDate.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningDate")
                        TxtWarningFoul.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningFoul")
                        TxtWarningEffect.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningEffect")
                        txtDescriptionWarning.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningDescription")
                        txtWarningPrice.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningPrice")
                        txtWarningValue.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningValue")
                        lblTotal.Text = dtWarningEmp.Rows(i).Item("EmployeeHWarningGrandTotal")
                        dtWarningEmp.Rows.Remove(dtWarningEmp.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvWarningEmp.EditIndex = -1
            If dtWarningEmp.Rows.Count = 0 Then
                Dim drWarningEmp As DataRow
                drWarningEmp = dtWarningEmp.NewRow()

                'drWarningEmp("EmployeeHWarningCode") = ""
                drWarningEmp("EmployeeHWarningType") = ""
                drWarningEmp("EmployeeHWarningDate") = ""
                drWarningEmp("EmployeeHWarningFoul") = ""
                drWarningEmp("EmployeeHWarningEffect") = ""
                drWarningEmp("EmployeeHWarningDescription") = ""
                drWarningEmp("EmployeeHWarningPrice") = 0
                drWarningEmp("EmployeeHWarningValue") = 0
                drWarningEmp("EmployeeHWarningGrandTotal") = 0

                dtWarningEmp.Rows.Add(drWarningEmp)

                ViewState("WarningEmp") = dtWarningEmp

                gvWarningEmp.DataSource = dtWarningEmp
                gvWarningEmp.DataBind()
                gvWarningEmp.Rows(0).Cells(10).Visible = False
                gvWarningEmp.Rows(0).Cells(11).Visible = False
            Else
                ViewState("WarningEmp") = dtWarningEmp
                gvWarningEmp.DataSource = dtWarningEmp
                gvWarningEmp.DataBind()
                gvWarningEmp.Rows(0).Cells(10).Visible = False
                gvWarningEmp.Rows(0).Cells(11).Visible = False
            End If

        Catch ex As Exception
            gvWarningEmp.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub



    Sub getprice()

        Try

            Dim bool_Price As Boolean
            Dim bool_Value As Boolean
            Dim bool_GrandTotal As Boolean

            Dim d_Price As Double = 0
            Dim d_Value As Double = 0
            Dim d_GrandTotal As Double = 0


            Double.TryParse(txtWarningPrice.Text, bool_Price)
            Double.TryParse(txtWarningValue.Text, bool_Value)
            Double.TryParse(lblTotal.Text, bool_GrandTotal)

            If bool_Price Then
                d_Price = Double.Parse(txtWarningPrice.Text)
                txtWarningPrice.Text = FormatNumber(txtWarningPrice.Text, 0)
            Else
                txtWarningPrice.Text = FormatNumber(0, 0)
            End If

            If bool_Value Then
                d_Value = Double.Parse(txtWarningValue.Text)
                txtWarningValue.Text = FormatNumber(txtWarningValue.Text, 0)
            Else
                txtWarningValue.Text = FormatNumber(0, 0)
            End If

            If bool_GrandTotal Then
                d_GrandTotal = Double.Parse(lblTotal.Text)
                lblTotal.Text = FormatNumber(lblTotal.Text, 0)
            Else
                lblTotal.Text = FormatNumber(0, 0)
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Sub gettotalprice()

        Try

            Dim bool_Price As Boolean
            Dim bool_Value As Boolean
            Dim bool_GrandTotal As Boolean

            Dim d_Price As Double = 0
            Dim d_Value As Double = 0
            Dim d_GrandTotal As Double = 0


            Double.TryParse(txtWarningPrice.Text, bool_Price)
            Double.TryParse(txtWarningValue.Text, bool_Value)
            Double.TryParse(lblTotal.Text, bool_GrandTotal)

            If bool_Price Then
                d_Price = Double.Parse(txtWarningPrice.Text)
                txtWarningPrice.Text = FormatNumber(txtWarningPrice.Text, 0)
            Else
                txtWarningPrice.Text = FormatNumber(0, 0)
            End If

            If bool_Value Then
                d_Value = Double.Parse(txtWarningValue.Text)
                txtWarningValue.Text = FormatNumber(txtWarningValue.Text, 0)
            Else
                txtWarningValue.Text = FormatNumber(0, 0)
            End If

            If bool_GrandTotal Then
                d_GrandTotal = Double.Parse(lblTotal.Text)
                lblTotal.Text = FormatNumber(lblTotal.Text, 0)
            Else
                lblTotal.Text = FormatNumber(0, 0)
            End If



            'lblTotal.Text = CDec(txtWarningPrice.Text) / CDec(txtWarningValue.Text)

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Protected Sub txtWarningPrice_TextChanged(sender As Object, e As EventArgs) Handles txtWarningPrice.TextChanged
        Try

            Dim bool_Price As Boolean

            Dim d_Price As Double = 0


            Double.TryParse(txtWarningPrice.Text, bool_Price)


            If bool_Price Then
                d_Price = Double.Parse(txtWarningPrice.Text)
                txtWarningPrice.Text = FormatNumber(txtWarningPrice.Text, 0)
            Else
                txtWarningPrice.Text = ""
            End If

            gettotalprice()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtWarningValue_TextChanged(sender As Object, e As EventArgs) Handles txtWarningValue.TextChanged
        Try

            Dim bool_Value As Boolean

            Dim d_Value As Double = 0


            Double.TryParse(txtWarningValue.Text, bool_Value)


            If bool_Value Then
                d_Value = Double.Parse(txtWarningValue.Text)
                txtWarningValue.Text = FormatNumber(txtWarningValue.Text, 0)
            Else
                txtWarningValue.Text = ""
            End If

            gettotalprice()
            lblTotal.Text = CDec(txtWarningPrice.Text) / CDec(txtWarningValue.Text)

            lblTotal.Text = FormatNumber(lblTotal.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub txtCashLoan_TextChanged(sender As Object, e As EventArgs) Handles txtCashLoan.TextChanged
        txtCashLoan.Text = FormatNumber(txtCashLoan.Text, 2)
    End Sub

    Protected Sub txtExperienceSalary_TextChanged(sender As Object, e As EventArgs) Handles txtExperienceSalary.TextChanged
        txtExperienceSalary.Text = FormatNumber(txtExperienceSalary.Text, 2)
    End Sub

    Protected Sub txtSupervisorCode_TextChanged(sender As Object, e As EventArgs) Handles txtSupervisorCode.TextChanged
        Dim cEmployee As New clsHRD
        cEmployee.PkEmployee = hfSupervisor.Value
        If cEmployee.RetrieveEmployeeByPkPosition(strErrorMessage) Then
            txtSupervisorName.Text = cEmployee.Name
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Protected Sub txtManagerCode_TextChanged(sender As Object, e As EventArgs) Handles txtManagerCode.TextChanged
        Dim cEmployee As New clsHRD
        cEmployee.PkEmployee = HfManager.Value
        If cEmployee.RetrieveEmployeeByPkPosition(strErrorMessage) Then
            txtManagerName.Text = cEmployee.Name
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub txtBankNameEmp_TextChanged(sender As Object, e As EventArgs) Handles txtBankNameEmp.TextChanged
        Dim cBank As New clsFinCon
        cBank.PKMsBank = hfBankEmp.Value
        If cBank.RetrieveBankByPk(strErrorMessage) Then
            txtBankNameEmp.Text = cBank.BankName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub txtCOA_TextChanged(sender As Object, e As EventArgs) Handles txtCOA.TextChanged
        Dim dsdata As New DataSet
        Dim cCOA As New clsFinCon
        cCOA.Pk_MsCOA = hfCOA.Value
        If cCOA.RetrieveCOAViewXLS(dsdata, strErrorMessage) Then
            txtCOAName.Text = cCOA.COAName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub gvWorkingDays_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvWorkingDays.EditIndex = e.NewEditIndex
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        clearGridWorkingDays()
    End Sub

    Protected Sub gvWorkingDays_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName.Equals("AddNew") Then
            Dim txtDateWork1 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork1"), TextBox)
            Dim txtDateWork2 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork2"), TextBox)
            Dim txtDateWork3 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork3"), TextBox)
            Dim txtDateWork4 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork4"), TextBox)
            Dim txtDateWork5 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork5"), TextBox)
            Dim txtDateWork6 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork6"), TextBox)
            Dim txtDateWork7 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork7"), TextBox)
            Dim txtDateWork8 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork8"), TextBox)
            Dim txtDateWork9 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork9"), TextBox)
            Dim txtDateWork10 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork10"), TextBox)
            Dim txtDateWork11 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork11"), TextBox)
            Dim txtDateWork12 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork12"), TextBox)
            Dim txtDateWork13 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork13"), TextBox)
            Dim txtDateWork14 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork14"), TextBox)
            Dim txtDateWork15 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork15"), TextBox)
            Dim txtDateWork16 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork16"), TextBox)
            Dim txtDateWork17 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork17"), TextBox)
            Dim txtDateWork18 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork18"), TextBox)
            Dim txtDateWork19 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork19"), TextBox)
            Dim txtDateWork20 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork20"), TextBox)
            Dim txtDateWork21 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork21"), TextBox)
            Dim txtDateWork22 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork22"), TextBox)
            Dim txtDateWork23 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork23"), TextBox)
            Dim txtDateWork24 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork24"), TextBox)
            Dim txtDateWork25 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork25"), TextBox)
            Dim txtDateWork26 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork26"), TextBox)
            Dim txtDateWork27 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork27"), TextBox)
            Dim txtDateWork28 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork28"), TextBox)
            Dim txtDateWork29 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork29"), TextBox)
            Dim txtDateWork30 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork30"), TextBox)
            Dim txtDateWork31 As TextBox = DirectCast(gvWorkingDays.FooterRow.FindControl("txtpDateWork31"), TextBox)

            Dim dtWorkingDays As New DataTable
            dtWorkingDays = ViewState("WorkingDays")


            Dim drWorkingDays As DataRow
            drWorkingDays = dtWorkingDays.NewRow()
            drWorkingDays("DateWork1") = txtDateWork1.Text
            drWorkingDays("DateWork2") = txtDateWork2.Text
            drWorkingDays("DateWork3") = txtDateWork3.Text
            drWorkingDays("DateWork4") = txtDateWork4.Text
            drWorkingDays("DateWork5") = txtDateWork5.Text
            drWorkingDays("DateWork6") = txtDateWork6.Text
            drWorkingDays("DateWork7") = txtDateWork7.Text
            drWorkingDays("DateWork8") = txtDateWork8.Text
            drWorkingDays("DateWork9") = txtDateWork9.Text
            drWorkingDays("DateWork10") = txtDateWork10.Text
            drWorkingDays("DateWork11") = txtDateWork11.Text
            drWorkingDays("DateWork12") = txtDateWork12.Text
            drWorkingDays("DateWork13") = txtDateWork13.Text
            drWorkingDays("DateWork14") = txtDateWork14.Text
            drWorkingDays("DateWork15") = txtDateWork15.Text
            drWorkingDays("DateWork16") = txtDateWork16.Text
            drWorkingDays("DateWork17") = txtDateWork17.Text
            drWorkingDays("DateWork18") = txtDateWork18.Text
            drWorkingDays("DateWork19") = txtDateWork19.Text
            drWorkingDays("DateWork20") = txtDateWork20.Text
            drWorkingDays("DateWork21") = txtDateWork21.Text
            drWorkingDays("DateWork22") = txtDateWork22.Text
            drWorkingDays("DateWork23") = txtDateWork23.Text
            drWorkingDays("DateWork24") = txtDateWork24.Text
            drWorkingDays("DateWork25") = txtDateWork25.Text
            drWorkingDays("DateWork26") = txtDateWork26.Text
            drWorkingDays("DateWork27") = txtDateWork27.Text
            drWorkingDays("DateWork28") = txtDateWork28.Text
            drWorkingDays("DateWork29") = txtDateWork29.Text
            drWorkingDays("DateWork30") = txtDateWork30.Text
            drWorkingDays("DateWork31") = txtDateWork31.Text
            dtWorkingDays.Rows.Add(drWorkingDays)

            If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
                dtWorkingDays.Rows.RemoveAt(0)
            End If

            gvWorkingDays.ShowFooter = False

            ViewState("WorkingDays") = dtWorkingDays
            gvWorkingDays.DataSource = dtWorkingDays
            gvWorkingDays.DataBind()
        End If
    End Sub

    Protected Sub gvWorkingDays_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim txtDateWork1 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork1"), TextBox)
        Dim txtDateWork2 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork2"), TextBox)
        Dim txtDateWork3 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork3"), TextBox)
        Dim txtDateWork4 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork4"), TextBox)
        Dim txtDateWork5 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork5"), TextBox)
        Dim txtDateWork6 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork6"), TextBox)
        Dim txtDateWork7 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork7"), TextBox)
        Dim txtDateWork8 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork8"), TextBox)
        Dim txtDateWork9 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork9"), TextBox)
        Dim txtDateWork10 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork10"), TextBox)
        Dim txtDateWork11 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork11"), TextBox)
        Dim txtDateWork12 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork12"), TextBox)
        Dim txtDateWork13 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork13"), TextBox)
        Dim txtDateWork14 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork14"), TextBox)
        Dim txtDateWork15 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork15"), TextBox)
        Dim txtDateWork16 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork16"), TextBox)
        Dim txtDateWork17 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork17"), TextBox)
        Dim txtDateWork18 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork18"), TextBox)
        Dim txtDateWork19 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork19"), TextBox)
        Dim txtDateWork20 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork20"), TextBox)
        Dim txtDateWork21 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork21"), TextBox)
        Dim txtDateWork22 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork22"), TextBox)
        Dim txtDateWork23 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork23"), TextBox)
        Dim txtDateWork24 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork24"), TextBox)
        Dim txtDateWork25 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork25"), TextBox)
        Dim txtDateWork26 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork26"), TextBox)
        Dim txtDateWork27 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork27"), TextBox)
        Dim txtDateWork28 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork28"), TextBox)
        Dim txtDateWork29 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork29"), TextBox)
        Dim txtDateWork30 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork30"), TextBox)
        Dim txtDateWork31 As TextBox = DirectCast(gvWorkingDays.Rows(e.RowIndex).FindControl("txtDateWork31"), TextBox)




        'Dim dtWorkingDays As New DataTable
        Dim dtWorkingDays As DataTable = New DataTable()
        dtWorkingDays.Columns.Add("DateWork1")
        dtWorkingDays.Columns.Add("DateWork2")
        dtWorkingDays.Columns.Add("DateWork3")
        dtWorkingDays.Columns.Add("DateWork4")
        dtWorkingDays.Columns.Add("DateWork5")
        dtWorkingDays.Columns.Add("DateWork6")
        dtWorkingDays.Columns.Add("DateWork7")
        dtWorkingDays.Columns.Add("DateWork8")
        dtWorkingDays.Columns.Add("DateWork9")
        dtWorkingDays.Columns.Add("DateWork10")
        dtWorkingDays.Columns.Add("DateWork11")
        dtWorkingDays.Columns.Add("DateWork12")
        dtWorkingDays.Columns.Add("DateWork13")
        dtWorkingDays.Columns.Add("DateWork14")
        dtWorkingDays.Columns.Add("DateWork15")
        dtWorkingDays.Columns.Add("DateWork16")
        dtWorkingDays.Columns.Add("DateWork17")
        dtWorkingDays.Columns.Add("DateWork18")
        dtWorkingDays.Columns.Add("DateWork19")
        dtWorkingDays.Columns.Add("DateWork20")
        dtWorkingDays.Columns.Add("DateWork21")
        dtWorkingDays.Columns.Add("DateWork22")
        dtWorkingDays.Columns.Add("DateWork23")
        dtWorkingDays.Columns.Add("DateWork24")
        dtWorkingDays.Columns.Add("DateWork25")
        dtWorkingDays.Columns.Add("DateWork26")
        dtWorkingDays.Columns.Add("DateWork27")
        dtWorkingDays.Columns.Add("DateWork28")
        dtWorkingDays.Columns.Add("DateWork29")
        dtWorkingDays.Columns.Add("DateWork30")
        dtWorkingDays.Columns.Add("DateWork31")

        Dim drWorkingDays As DataRow
        drWorkingDays = dtWorkingDays.NewRow()
        drWorkingDays("DateWork1") = txtDateWork1.Text
        drWorkingDays("DateWork2") = txtDateWork2.Text
        drWorkingDays("DateWork3") = txtDateWork3.Text
        drWorkingDays("DateWork4") = txtDateWork4.Text
        drWorkingDays("DateWork5") = txtDateWork5.Text
        drWorkingDays("DateWork6") = txtDateWork6.Text
        drWorkingDays("DateWork7") = txtDateWork7.Text
        drWorkingDays("DateWork8") = txtDateWork8.Text
        drWorkingDays("DateWork9") = txtDateWork9.Text
        drWorkingDays("DateWork10") = txtDateWork10.Text
        drWorkingDays("DateWork11") = txtDateWork11.Text
        drWorkingDays("DateWork12") = txtDateWork12.Text
        drWorkingDays("DateWork13") = txtDateWork13.Text
        drWorkingDays("DateWork14") = txtDateWork14.Text
        drWorkingDays("DateWork15") = txtDateWork15.Text
        drWorkingDays("DateWork16") = txtDateWork16.Text
        drWorkingDays("DateWork17") = txtDateWork17.Text
        drWorkingDays("DateWork18") = txtDateWork18.Text
        drWorkingDays("DateWork19") = txtDateWork19.Text
        drWorkingDays("DateWork20") = txtDateWork20.Text
        drWorkingDays("DateWork21") = txtDateWork21.Text
        drWorkingDays("DateWork22") = txtDateWork22.Text
        drWorkingDays("DateWork23") = txtDateWork23.Text
        drWorkingDays("DateWork24") = txtDateWork24.Text
        drWorkingDays("DateWork25") = txtDateWork25.Text
        drWorkingDays("DateWork26") = txtDateWork26.Text
        drWorkingDays("DateWork27") = txtDateWork27.Text
        drWorkingDays("DateWork28") = txtDateWork28.Text
        drWorkingDays("DateWork29") = txtDateWork29.Text
        drWorkingDays("DateWork30") = txtDateWork30.Text
        drWorkingDays("DateWork31") = txtDateWork31.Text
        dtWorkingDays.Rows.Add(drWorkingDays)

        If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
            dtWorkingDays.Rows.RemoveAt(0)
        End If
        gvWorkingDays.EditIndex = -1
        ViewState("WorkingDays") = dtWorkingDays
        gvWorkingDays.DataSource = dtWorkingDays
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gvWorkingDays.EditIndex = -1
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvWorkingDays.PageIndex = e.NewPageIndex
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()

    End Sub

    Private Sub gvWorkingDays_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvWorkingDays.RowDataBound
    End Sub

    Protected Sub txtWorkingDays_TextChanged(sender As Object, e As EventArgs)
        txtWorkingDays.Enabled = True
        'txtWorkingDays.Text = txtWorkingDays.Text.ToString("MMM-yyyy")

        Dim ddatex As Date
        Dim ddate As DateTime
        Dim daysInMonth As Integer
        Dim daysLeftInMonth As Integer
        Dim todaysDate As Integer
        ddate = txtWorkingDays.Text
        daysInMonth = System.DateTime.DaysInMonth(Year(txtWorkingDays.Text), IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString))

        todaysDate = ddatex.Day
        daysLeftInMonth = daysInMonth - todaysDate
        Dim str1 As String
        Dim dayName As String = ddate.Today.DayOfWeek.ToString()
        Dim datevalue As Date

        Dim dtWorkingDays As DataTable = New DataTable()
        'dtWorkingDays.Columns.Add("WorkingMonth")
        dtWorkingDays.Columns.Add("DateWork1")
        dtWorkingDays.Columns.Add("DateWork2")
        dtWorkingDays.Columns.Add("DateWork3")
        dtWorkingDays.Columns.Add("DateWork4")
        dtWorkingDays.Columns.Add("DateWork5")
        dtWorkingDays.Columns.Add("DateWork6")
        dtWorkingDays.Columns.Add("DateWork7")
        dtWorkingDays.Columns.Add("DateWork8")
        dtWorkingDays.Columns.Add("DateWork9")
        dtWorkingDays.Columns.Add("DateWork10")
        dtWorkingDays.Columns.Add("DateWork11")
        dtWorkingDays.Columns.Add("DateWork12")
        dtWorkingDays.Columns.Add("DateWork13")
        dtWorkingDays.Columns.Add("DateWork14")
        dtWorkingDays.Columns.Add("DateWork15")
        dtWorkingDays.Columns.Add("DateWork16")
        dtWorkingDays.Columns.Add("DateWork17")
        dtWorkingDays.Columns.Add("DateWork18")
        dtWorkingDays.Columns.Add("DateWork19")
        dtWorkingDays.Columns.Add("DateWork20")
        dtWorkingDays.Columns.Add("DateWork21")
        dtWorkingDays.Columns.Add("DateWork22")
        dtWorkingDays.Columns.Add("DateWork23")
        dtWorkingDays.Columns.Add("DateWork24")
        dtWorkingDays.Columns.Add("DateWork25")
        dtWorkingDays.Columns.Add("DateWork26")
        dtWorkingDays.Columns.Add("DateWork27")
        dtWorkingDays.Columns.Add("DateWork28")
        dtWorkingDays.Columns.Add("DateWork29")
        dtWorkingDays.Columns.Add("DateWork30")
        dtWorkingDays.Columns.Add("DateWork31")

        Dim drWorkingDays As DataRow
        drWorkingDays = dtWorkingDays.NewRow()

        dtWorkingDays.Rows.Add(drWorkingDays)



        For i = 1 To daysInMonth 'number of days into the futreure from today
            Dim dateperdays = IIf(i.ToString.Length = 1, "0" + i.ToString, i.ToString) + "/" + IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString) + "/" + Year(txtWorkingDays.Text).ToString
            Dim expenddt As Date = DateTime.ParseExact(dateperdays.ToString(), "dd/mm/yyyy",
                                                CultureInfo.InvariantCulture)


            datevalue = expenddt

            str1 = datevalue.DayOfWeek.ToString

            If str1 <> "Saturday" And str1 <> "Sunday" Then
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "8"
            Else
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "0"
            End If

        Next
        gvWorkingDays.ShowFooter = True

        GetDayPerMonth()

        ViewState("WorkingDays") = dtWorkingDays
        gvWorkingDays.DataSource = dtWorkingDays
        gvWorkingDays.DataBind()


        If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
            dtWorkingDays.Rows.RemoveAt(0)
        End If
    End Sub
End Class


