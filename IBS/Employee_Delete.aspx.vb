Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class Employee_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lbljudul.Text = "Delete"


                            'btnWorkStart.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtStartDate.ClientID & "'), 'dd-mmm-yyyy')")
                            'txtStartDate.Attributes.Add("readonly", "readonly")

                            'btnBirthDate.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtBirthDate.ClientID & "'), 'dd-mmm-yyyy')")
                            'txtBirthDate.Attributes.Add("readonly", "readonly")

                            'btnFamilyBirthdate.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtFamilyBirthDate.ClientID & "'), 'dd-mmm-yyyy')")
                            'txtFamilyBirthDate.Attributes.Add("readonly", "readonly")


                            If String.IsNullOrEmpty(Session("EmployeeDelete.Pk").ToString) Then
                                Response.Redirect("Employee_View.aspx")
                            End If
                            Dim PkId As String = Session("EmployeeDelete.Pk")


                            BindddlBranch()
                            BindcmbPosition()
                            BindddlShift()
                            BindddlDepartment()
                            'disable()

                            Dim dtSource As DataTable = New DataTable()
                            dtSource = New DataTable()
                            dtSource.Columns.Add("Foto", GetType(Byte()))
                            dtSource.Columns.Add("PhotoName")
                            ViewState("Photo") = dtSource



                            Dim cEmployee As New clsHRD
                            cEmployee.PkEmployee = PkId
                            cEmployee.Photo = ViewState("Photo")
                            If cEmployee.RetrieveEmployeeByPK(strErrorMessage) Then
                                lblEmployeeCode.Text = cEmployee.Code
                                txtName.Text = cEmployee.Name
                                hfCOA.Value = cEmployee.Fk_MsCOAEmployee
                                txtCOA.Text = cEmployee.COACodeEmployee
                                txtCOAName.Text = cEmployee.COANameEmployee
                                cmbPosition.SelectedValue = cEmployee.FkPosition
                                cmbPosition.SelectedValue = cEmployee.PositionEmployee
                                ddlBranch.SelectedValue = cEmployee.Fk_Branch
                                ddlBranch.SelectedValue = cEmployee.BranchEmployee
                                cmbDepartment.SelectedValue = cEmployee.FKDepartment
                                cmbDepartment.SelectedValue = cEmployee.DepartmentEmployee
                                ddlShift.SelectedValue = cEmployee.Fk_Shift
                                ddlShift.SelectedValue = cEmployee.ShiftEmployee
                                ddlBatch.Text = cEmployee.Grade
                                txtEmail.Text = cEmployee.Email
                                txtSupervisorCode.Text = cEmployee.SupervisorCode
                                txtSupervisorName.Text = cEmployee.SupervisorName
                                txtManagerCode.Text = cEmployee.ManagerCode
                                txtManagerName.Text = cEmployee.ManagerName
                                ddlLocation.SelectedValue = cEmployee.Location
                                txtStartDate.Text = cEmployee.DateStart.ToString("dd-MMM-yyyy")
                                txtBirthPlace.Text = cEmployee.BirthPlace
                                txtBirthDate.Text = cEmployee.BirthDate.ToString("dd-MMM-yyyy")
                                rdbTaxStatus.SelectedValue = cEmployee.TaxStatus
                                RdbMaritalStatusEmp.SelectedValue = cEmployee.MaritalStatus
                                If cEmployee.EmpStatusResign = True Then
                                    RdbEmpStatusResign.SelectedValue = "Yes"
                                Else
                                    RdbEmpStatusResign.SelectedValue = "No"
                                End If
                                txtBankNameEmp.Text = cEmployee.BankName
                                If cEmployee.Gender = True Then
                                    RdbGender.SelectedValue = "Male"
                                Else
                                    RdbGender.SelectedValue = "Female"
                                End If
                                txtCashLoan.Text = FormatNumber(cEmployee.EmpCashLoan, 0)
                                If cEmployee.EmpStatus = True Then
                                    rdbEmpStatus.SelectedValue = "Contract"
                                Else
                                    rdbEmpStatus.SelectedValue = "Permanent"
                                End If
                                If cEmployee.EmpLabourUnion = True Then
                                    RdbEmpLabourUnion.SelectedValue = "Yes"
                                Else
                                    RdbEmpLabourUnion.SelectedValue = "No"
                                End If
                                RdbHouseStatus.SelectedValue = cEmployee.HouseStatus
                                cmbReligion.SelectedValue = cEmployee.Religion
                                If cEmployee.Nationality = True Then
                                    rdbNationality.SelectedValue = "WNI"
                                Else
                                    rdbNationality.SelectedValue = "WNA"
                                End If
                                txtAddressKTP.Text = cEmployee.AddressKTP
                                txtAddress.Text = cEmployee.Address
                                txtKTPNo.Text = cEmployee.KTPNo
                                txtSIMNo.Text = cEmployee.SIMNo
                                txtBPJSNo.Text = cEmployee.BPJSNo
                                txtJamsostekNo.Text = cEmployee.JamsostekNo
                                If cEmployee.NPWPNo.Length >= 2 Then
                                    txtNoNPWP.Text = cEmployee.NPWPNo.ToString.Substring(0, 2)
                                Else
                                    txtNoNPWP.Text = ""
                                End If
                                If cEmployee.NPWPNo.Length >= 6 Then
                                    txtNoNPWP1.Text = cEmployee.NPWPNo.ToString.Substring(3, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If cEmployee.NPWPNo.Length >= 10 Then
                                    txtNoNPWP2.Text = cEmployee.NPWPNo.ToString.Substring(3, 3)
                                Else
                                    txtNoNPWP2.Text = ""
                                End If
                                If cEmployee.NPWPNo.Length >= 13 Then
                                    txtNoNPWP3.Text = cEmployee.NPWPNo.ToString.Substring(3, 3)
                                Else
                                    txtNoNPWP3.Text = ""
                                End If
                                If cEmployee.NPWPNo.Length >= 16 Then
                                    txtNoNPWP4.Text = cEmployee.NPWPNo.ToString.Substring(3, 3)
                                Else
                                    txtNoNPWP4.Text = ""
                                End If
                                If cEmployee.NPWPNo.Length >= 20 Then
                                    txtNoNPWP5.Text = cEmployee.NPWPNo.ToString.Substring(3, 3)
                                Else
                                    txtNoNPWP5.Text = ""
                                End If
                                'txtNoNPWP.Text = cEmployee.NPWPNo.ToString.Substring(0, 2)
                                'txtNoNPWP1.Text = cEmployee.NPWPNo.ToString.Substring(3, 3)
                                'txtNoNPWP2.Text = cEmployee.NPWPNo.ToString.Substring(7, 3)
                                'txtNoNPWP3.Text = cEmployee.NPWPNo.ToString.Substring(11, 1)
                                'txtNoNPWP4.Text = cEmployee.NPWPNo.ToString.Substring(13, 3)
                                'txtNoNPWP5.Text = cEmployee.NPWPNo.ToString.Substring(17, 3)
                                hfBankEmp.Value = cEmployee.FkBank
                                txtBankNameEmp.Text = cEmployee.BankName
                                txtBankAccountNoEmp.Text = cEmployee.AccountNo
                                txtBankAccountNameEmp.Text = cEmployee.AccountName
                                txtMobilePhone.Text = cEmployee.MobilePhone
                                txtPhone.Text = cEmployee.Phone
                                txtHeight.Text = cEmployee.Height
                                txtWeight.Text = cEmployee.Weight
                                txtHobby.Text = cEmployee.Hobby
                                txtDescriptionEmp.Text = cEmployee.DescriptionEmp

                                ViewState("Photo") = cEmployee.Photo

                                'Save the Byte Array as File.
                                Dim filePath As String = "~/UploadFiles/Image/" + Path.GetFileName(cEmployee.Photo.Rows(0).Item("PhotoName"))

                                'Display the Image File.
                                ImagePhoto.ImageUrl = filePath

                                'Dim bytes As Byte() = DirectCast(ViewState("Photo").Rows(0).Item("foto"), Byte())
                                'Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                                'ImagePhoto.ImageUrl = Convert.ToString("data:image/png;base64,") & base64String



                                Dim dsCourse As New DataSet
                                If cEmployee.RetrieveEmployeeDetailCourse(dsCourse, strErrorMessage) Then
                                    ViewState("Course") = ""
                                    Dim dtCourse As DataTable = dsCourse.Tables(0)
                                    ViewState("Course") = dtCourse
                                    If dtCourse.Rows.Count = 0 Then
                                        dtCourse.Rows.Add()
                                        gvCourse.DataSource = dtCourse
                                        gvCourse.DataBind()

                                    Else
                                        gvCourse.DataSource = dtCourse
                                        gvCourse.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsEducation As New DataSet
                                If cEmployee.RetrieveEmployeeDetailEducation(dsEducation, strErrorMessage) Then
                                    ViewState("Education") = ""
                                    Dim dtEducation As DataTable = dsEducation.Tables(0)
                                    ViewState("Education") = dtEducation
                                    If dtEducation.Rows.Count = 0 Then
                                        dtEducation.Rows.Add()
                                        gvEducation.DataSource = dtEducation
                                        gvEducation.DataBind()

                                    Else
                                        gvEducation.DataSource = dtEducation
                                        gvEducation.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsEmergency As New DataSet
                                If cEmployee.RetrieveEmployeeDetailEmergency(dsEmergency, strErrorMessage) Then
                                    ViewState("Emergency") = ""
                                    Dim dtEmergency As DataTable = dsEmergency.Tables(0)
                                    ViewState("Emergency") = dtEmergency
                                    If dtEmergency.Rows.Count = 0 Then
                                        dtEmergency.Rows.Add()
                                        GvEmergency.DataSource = dtEmergency
                                        GvEmergency.DataBind()

                                    Else
                                        GvEmergency.DataSource = dtEmergency
                                        GvEmergency.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If



                                Dim dsExperience As New DataSet
                                If cEmployee.RetrieveEmployeeDetailExperience(dsExperience, strErrorMessage) Then
                                    ViewState("Experience") = ""
                                    Dim dtExperience As DataTable = dsExperience.Tables(0)
                                    ViewState("Experience") = dtExperience
                                    If dtExperience.Rows.Count = 0 Then
                                        dtExperience.Rows.Add()
                                        GvExperience.DataSource = dtExperience
                                        GvExperience.DataBind()

                                    Else
                                        GvExperience.DataSource = dtExperience
                                        GvExperience.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsFamily As New DataSet
                                If cEmployee.RetrieveEmployeeDetailFamily(dsFamily, strErrorMessage) Then
                                    ViewState("Family") = ""
                                    Dim dtFamily As DataTable = dsFamily.Tables(0)
                                    ViewState("Family") = dtFamily
                                    If dtFamily.Rows.Count = 0 Then
                                        dtFamily.Rows.Add()
                                        GvFamily.DataSource = dtFamily
                                        GvFamily.DataBind()

                                    Else
                                        GvFamily.DataSource = dtFamily
                                        GvFamily.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If



                                Dim dsLanguage As New DataSet
                                If cEmployee.RetrieveEmployeeDetailLanguage(dsLanguage, strErrorMessage) Then
                                    ViewState("Language") = ""
                                    Dim dtLanguage As DataTable = dsLanguage.Tables(0)
                                    ViewState("Language") = dtLanguage
                                    If dtLanguage.Rows.Count = 0 Then
                                        dtLanguage.Rows.Add()
                                        gvLanguage.DataSource = dtLanguage
                                        gvLanguage.DataBind()

                                    Else
                                        gvLanguage.DataSource = dtLanguage
                                        gvLanguage.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                                Dim dsOrganization As New DataSet
                                If cEmployee.RetrieveEmployeeDetailOrganization(dsOrganization, strErrorMessage) Then
                                    ViewState("Organization") = ""
                                    Dim dtOrganization As DataTable = dsOrganization.Tables(0)
                                    ViewState("Organization") = dtOrganization
                                    If dtOrganization.Rows.Count = 0 Then
                                        dtOrganization.Rows.Add()
                                        gvOrganization.DataSource = dtOrganization
                                        gvOrganization.DataBind()

                                    Else
                                        gvOrganization.DataSource = dtOrganization
                                        gvOrganization.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsDescription As New DataSet
                                If cEmployee.RetrieveEmployeeDetailSelfDesc(dsDescription, strErrorMessage) Then
                                    ViewState("Description") = ""
                                    Dim dtDescription As DataTable = dsDescription.Tables(0)
                                    ViewState("Description") = dtDescription
                                    If dtDescription.Rows.Count = 0 Then
                                        dtDescription.Rows.Add()
                                        gvDescription.DataSource = dtDescription
                                        gvDescription.DataBind()

                                    Else
                                        gvDescription.DataSource = dtDescription
                                        gvDescription.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsWarning As New DataSet
                                If cEmployee.RetrieveEmployeeDetailWarning(dsWarning, strErrorMessage) Then
                                    ViewState("WarningEmp") = ""
                                    Dim dtWarning As DataTable = dsWarning.Tables(0)
                                    ViewState("WarningEmp") = dtWarning
                                    If dtWarning.Rows.Count = 0 Then
                                        dtWarning.Rows.Add()
                                        gvWarningEmp.DataSource = dtWarning
                                        gvWarningEmp.DataBind()

                                    Else
                                        gvWarningEmp.DataSource = dtWarning
                                        gvWarningEmp.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                                Dim dsWorkRecord As New DataSet
                                If cEmployee.RetrieveEmployeeDetailWorkRecord(dsWorkRecord, strErrorMessage) Then
                                    ViewState("Record") = ""
                                    Dim dtWorkRecord As DataTable = dsWorkRecord.Tables(0)
                                    ViewState("Record") = dtWorkRecord
                                    If dtWorkRecord.Rows.Count = 0 Then
                                        dtWorkRecord.Rows.Add()
                                        gvRecord.DataSource = dtWorkRecord
                                        gvRecord.DataBind()

                                    Else
                                        gvRecord.DataSource = dtWorkRecord
                                        gvRecord.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsMutation As New DataSet
                                If cEmployee.RetrieveEmployeeDetailMutation(dsMutation, strErrorMessage) Then
                                    ViewState("Mutation") = ""
                                    Dim dtMutation As DataTable = dsMutation.Tables(0)
                                    ViewState("Mutation") = dtMutation
                                    If dtMutation.Rows.Count = 0 Then
                                        'dtWorkRecord.Rows.Add()
                                        gvMutation.DataSource = dtMutation
                                        gvMutation.DataBind()

                                    Else
                                        gvMutation.DataSource = dtMutation
                                        gvMutation.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If



                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_Delete.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'startViewState()
                            'txtSupervisorName.Enabled = True
                            'getLocation()

                            'If cmbEducationLevel.SelectedItem.Text = "SMA/SMK" Then
                            '    Faculty.Visible = False
                            '    FacultyTextBox.Visible = False
                            'Else
                            '    Faculty.Visible = True
                            '    FacultyTextBox.Visible = True
                            'End If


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
    Sub BindddlDepartment()

        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mp.PkDepartment, mp.DepartmentName FROM Ms_Department AS mp WHERE mp.isActive = 1 ORDER BY mp.DepartmentName ", ConnectionString)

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
    Protected Sub btnPanel6_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnPanel6.Click
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = True
    End Sub


    Protected Sub btnAddEducation_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddEducation.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(cmbEducationLevel.SelectedValue) Then
                strErrorMessage += "Level Must Be Filled In.<br />"
            End If
            If cmbEducationLevel.SelectedValue <> "SMA/SMK" Then
                If String.IsNullOrEmpty(txtEducationFaculty.Text) Then
                    strErrorMessage += "Faculty Must Be Filled In.<br />"
                End If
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

            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpEducation")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("EmployeeEducationLevel") = cmbEducationLevel.SelectedValue
            dr("EmployeeEducationName") = txtEducationName.Text
            dr("EmployeeEducationFaculty") = txtEducationFaculty.Text
            dr("EmployeeEducationMajor") = txtEducationMajor.Text
            dr("EmployeeEducationLocation") = txtEducationLocation.Text
            dr("EmployeeEducationYearGraduate") = txtEducationGraduate.Text
            dr("EmployeeEducationScore") = txtEducationScore.Text

            cmbEducationLevel.ClearSelection()
            txtEducationName.Text = ""
            txtEducationFaculty.Text = ""
            txtEducationMajor.Text = ""
            txtEducationLocation.Text = ""
            txtEducationGraduate.Text = ""
            txtEducationScore.Text = ""


            dtSource.Rows.Add(dr)
            ViewState("EmpEducation") = dtSource
            gvEducation.DataSource = dtSource
            gvEducation.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvEducation_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvEducation.RowDeleting
        Try
            gvEducation.SelectedIndex = e.RowIndex
            If Not ViewState("EmpEducation") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("EmpEducation")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("EmployeeEducationLevel") = gvEducation.Rows(e.RowIndex).Cells(0).Text And _
                            dt.Rows(i).Item("EmployeeEducationName") = gvEducation.Rows(e.RowIndex).Cells(1).Text And _
                            dt.Rows(i).Item("EmployeeEducationYearGraduate") = gvEducation.Rows(e.RowIndex).Cells(5).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If
                    Next
                End If
                ViewState("EmpEducation") = dt
                gvEducation.DataSource = dt
                gvEducation.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddCourse_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddCourse.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCourseField.Text) Then
                strErrorMessage += "Field Must Be Filled In.<br />"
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
            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpCourse")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("EmployeeCourseName") = txtCourseField.Text
            dr("EmployeeCourseOrganiser") = txtCourseOrganizer.Text
            dr("EmployeeCourseYear") = txtCourseYear.Text
            dr("EmployeeCourseLocation") = txtCourseLocation.Text

            If RdbCourseCertificate.SelectedValue = "Yes" Then
                dr("EmployeeCourseCertificate") = True
            Else
                dr("EmployeeCourseCertificate") = False
            End If

            txtCourseField.Text = ""
            txtCourseOrganizer.Text = ""
            txtCourseYear.Text = ""
            txtCourseLocation.Text = ""
            RdbCourseCertificate.ClearSelection()


            dtSource.Rows.Add(dr)
            ViewState("EmpCourse") = dtSource
            gvCourse.DataSource = dtSource
            gvCourse.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvCourse_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvCourse.RowDeleting
        Try
            gvCourse.SelectedIndex = e.RowIndex
            If Not ViewState("EmpCourse") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("EmpCourse")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("EmployeeCourseName") = gvCourse.Rows(e.RowIndex).Cells(0).Text And _
                            dt.Rows(i).Item("EmployeeCourseOrganiser") = gvCourse.Rows(e.RowIndex).Cells(1).Text And _
                            dt.Rows(i).Item("EmployeeCourseYear") = gvCourse.Rows(e.RowIndex).Cells(2).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If
                    Next
                End If
                ViewState("EmpCourse") = dt
                gvCourse.DataSource = dt
                gvCourse.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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
            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpLanguage")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("EmployeeLanguageName") = txtLanguageName.Text
            dr("EmployeeLanguageSpokenScore") = txtSpoken.Text
            dr("EmployeeLanguageWrittenScore") = txtWritten.Text

            txtLanguageName.Text = ""
            txtSpoken.Text = ""
            txtWritten.Text = ""

            dtSource.Rows.Add(dr)
            ViewState("EmpLanguage") = dtSource
            gvLanguage.DataSource = dtSource
            gvLanguage.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvLanguage_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvLanguage.RowDeleting
        Try
            gvLanguage.SelectedIndex = e.RowIndex
            If Not ViewState("EmpLanguage") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("EmpLanguage")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("EmployeeLanguageName") = gvLanguage.Rows(e.RowIndex).Cells(0).Text And _
                            dt.Rows(i).Item("EmployeeLanguageSpokenScore") = gvLanguage.Rows(e.RowIndex).Cells(1).Text And _
                            dt.Rows(i).Item("EmployeeLanguageWrittenScore") = gvLanguage.Rows(e.RowIndex).Cells(2).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If
                    Next
                End If
                ViewState("EmpLanguage") = dt
                gvLanguage.DataSource = dt
                gvLanguage.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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

            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpOrganization")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("EmployeeOrganisationName") = txtOrganizationName.Text
            dr("EmployeeOrganisationType") = txtOrganizationType.Text
            dr("EmployeeOrganisationPosition") = txtOrganizationPosition.Text
            dr("EmployeeOrganisationLocation") = txtOrganizationLocation.Text
            dr("EmployeeOrganisationPeriod") = txtOrganizationPeriode.Text

            txtOrganizationName.Text = ""
            txtOrganizationType.Text = ""
            txtOrganizationPosition.Text = ""
            txtOrganizationLocation.Text = ""
            txtOrganizationPeriode.Text = ""

            dtSource.Rows.Add(dr)
            ViewState("EmpOrganization") = dtSource
            gvOrganization.DataSource = dtSource
            gvOrganization.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvOrganization_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvOrganization.RowDeleting
        Try
            gvOrganization.SelectedIndex = e.RowIndex
            If Not ViewState("EmpOrganization") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("EmpOrganization")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("EmployeeOrganisationName") = gvOrganization.Rows(e.RowIndex).Cells(0).Text And _
                            dt.Rows(i).Item("EmployeeOrganisationPosition") = gvOrganization.Rows(e.RowIndex).Cells(2).Text And _
                            dt.Rows(i).Item("EmployeeOrganisationPeriod") = gvOrganization.Rows(e.RowIndex).Cells(4).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If
                    Next
                End If
                ViewState("EmpOrganization") = dt
                gvOrganization.DataSource = dt
                gvOrganization.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub





    Protected Sub btnAddFamily_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddFamily.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(cmbFamilyRelation.SelectedValue) Then
                strErrorMessage += "Relation Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(RdbFamilyGender.SelectedValue) Then
                strErrorMessage += "Gender Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFamilyBirthPlace.Text) Then
                strErrorMessage += "Birth Place Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(cmbFamilyEducation.SelectedValue) Then
                strErrorMessage += "Education Must Be Filled In.<br />"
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
            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpFamily")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("EmployeeFamilyType") = cmbFamilyRelation.SelectedValue
            dr("EmployeeFamilyName") = txtFamilyName.Text
            dr("EmployeeFamilyGender") = RdbFamilyGender.SelectedValue
            dr("EmployeeFamilyBirthPlace") = txtFamilyBirthPlace.Text
            dr("EmployeeFamilyBirthDate") = txtFamilyBirthDate.Text
            dr("EmployeeFamilyPhone") = txtFamilyPhone.Text
            dr("EmployeeFamilyEducation") = cmbFamilyEducation.SelectedValue
            dr("EmployeeFamilyOccupation") = txtFamilyJob.Text

            txtFamilyName.Text = ""
            txtFamilyBirthPlace.Text = ""
            txtFamilyBirthDate.Text = ""
            txtFamilyPhone.Text = ""
            cmbFamilyEducation.ClearSelection()
            txtFamilyJob.Text = ""
            RdbFamilyGender.ClearSelection()
            cmbFamilyRelation.ClearSelection()

            dtSource.Rows.Add(dr)
            ViewState("EmpFamily") = dtSource
            GvFamily.DataSource = dtSource
            GvFamily.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GvFamily_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GvFamily.RowDeleting
        Try
            GvFamily.SelectedIndex = e.RowIndex
            If Not ViewState("EmpFamily") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("EmpFamily")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("EmployeeFamilyType") = GvFamily.Rows(e.RowIndex).Cells(0).Text And _
                            dt.Rows(i).Item("EmployeeFamilyName") = GvFamily.Rows(e.RowIndex).Cells(1).Text And _
                            dt.Rows(i).Item("EmployeeFamilyBirthDate") = GvFamily.Rows(e.RowIndex).Cells(4).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If
                    Next
                End If
                ViewState("EmpFamily") = dt
                GvFamily.DataSource = dt
                GvFamily.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddEmergency_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddEmergency.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtEmergencyRelation.Text) Then
                strErrorMessage += "Relation Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(RdbEmergencyGender.SelectedValue) Then
                strErrorMessage += "Gender Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmergencyPhone.Text) Then
                strErrorMessage += "Phone No Must Be Filled In.<br />"
            End If
            If System.Text.RegularExpressions.Regex.IsMatch(txtEmergencyPhone.Text, "[^0-9]") Then
                strErrorMessage += "Phone No Must Be Numeric Only.<br />"
            End If
            If String.IsNullOrEmpty(txtEmergencyName.Text) Then
                strErrorMessage += "Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmergencyWorkPlace.Text) Then
                strErrorMessage += "Work Place Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmergencyAddress.Text) Then
                strErrorMessage += "Address Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpEmergency")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("EmployeeEmergencyRelation") = txtEmergencyRelation.Text
            dr("EmployeeEmergencyName") = txtEmergencyName.Text
            dr("EmployeeEmergencyGender") = RdbEmergencyGender.Text
            dr("EmployeeEmergencyWorkPlace") = txtEmergencyWorkPlace.Text
            dr("EmployeeEmergencyPhone") = txtEmergencyPhone.Text
            dr("EmployeeEmergencyAddress") = txtEmergencyAddress.Text

            txtEmergencyRelation.Text = ""
            txtEmergencyName.Text = ""
            txtEmergencyWorkPlace.Text = ""
            txtEmergencyPhone.Text = ""
            txtEmergencyAddress.Text = ""
            RdbEmergencyGender.ClearSelection()

            dtSource.Rows.Add(dr)
            ViewState("EmpEmergency") = dtSource
            GvEmergency.DataSource = dtSource
            GvEmergency.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub GvEmergency_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GvEmergency.RowDeleting
        Try
            GvEmergency.SelectedIndex = e.RowIndex
            If Not ViewState("EmpEmergency") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("EmpEmergency")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("EmployeeEmergencyRelation") = GvEmergency.Rows(e.RowIndex).Cells(0).Text And _
                            dt.Rows(i).Item("EmployeeEmergencyName") = GvEmergency.Rows(e.RowIndex).Cells(1).Text And _
                            dt.Rows(i).Item("EmployeeEmergencyPhone") = GvEmergency.Rows(e.RowIndex).Cells(4).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If
                    Next
                End If
                ViewState("EmpEmergency") = dt
                GvEmergency.DataSource = dt
                GvEmergency.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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

            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpExperience")


            'If FuOrgStructure.HasFile Then
            '    Try
            '        Dim allowdFile As String() = {".JPG", ".JPEG", ".PNG"}
            '        Dim FileExt As String = System.IO.Path.GetExtension(FuOrgStructure.PostedFile.FileName).ToUpper
            '        'Check whether selected file is valid extension or not
            '        Dim isValidFile As Boolean = allowdFile.Contains(FileExt)
            '        If Not isValidFile Then
            '            strErrorMessage += "File Must Be JPG, PNG, OR JPEG.<br />"
            '        Else
            '            Dim FileSize As Integer = FuOrgStructure.PostedFile.ContentLength
            '            If FileSize <= 2097152 Then

            '                Dim bytes As Byte() = DirectCast(FuOrgStructure.FileBytes, Byte())
            '                Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
            '                'ImageOrgStructure.ImageUrl = Convert.ToString("data:image/png;base64,") & base64String

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("EmployeeExperienceCompanyNm") = txtExperienceName.Text
            dr("EmployeeExperiencePosition") = txtExperiencePosition.Text
            dr("EmployeeStartYear") = txtExperienceStartYear.Text
            dr("EmployeeEndYear") = txtExperienceEndYear.Text
            dr("EmployeeSalary") = txtExperienceSalary.Text
            dr("EmployeeReason") = txtExperienceReason.Text
            dr("EmployeeWorkDesc") = txtWorkDescription.Text
            'dr("ExperienceOrgStructureByte") = FuOrgStructure.FileBytes
            'dr("ExperienceOrgStructureName") = FuOrgStructure.FileName

            txtExperienceName.Text = ""
            txtExperiencePosition.Text = ""
            txtExperienceStartYear.Text = ""
            txtExperienceEndYear.Text = ""
            txtExperienceSalary.Text = ""
            txtExperienceReason.Text = ""
            txtWorkDescription.Text = ""

            dtSource.Rows.Add(dr)
            ViewState("EmpExperience") = dtSource
            GvExperience.DataSource = dtSource
            GvExperience.DataBind()

            '            Else
            'strErrorMessage += "Attachment file size should not be greater then 2 MB!. <br />"
            '            End If
            '        End If


        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Protected Sub GvExperience_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles GvExperience.RowDeleting
        Try
            GvExperience.SelectedIndex = e.RowIndex
            If Not ViewState("EmpExperience") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("EmpExperience")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("EmployeeExperienceCompanyNm") = GvExperience.Rows(e.RowIndex).Cells(0).Text And _
                            dt.Rows(i).Item("EmployeeExperiencePosition") = GvExperience.Rows(e.RowIndex).Cells(1).Text And _
                            dt.Rows(i).Item("EmployeeSalary") = GvExperience.Rows(e.RowIndex).Cells(4).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If
                    Next
                End If
                ViewState("EmpExperience") = dt
                GvExperience.DataSource = dt
                GvExperience.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



    'Protected Sub btnAddWarning_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddWarning.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(cmbWarningType.SelectedValue) Then
    '            strErrorMessage += "Warning Type Must Be Filled In.<br />"
    '        End If
    '        If String.IsNullOrEmpty(txtWarningDate.Text) Then
    '            strErrorMessage += "Warning Date Must Be Filled In.<br />"
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If
    '        Dim dtSource As DataTable = New DataTable()
    '        dtSource = ViewState("EmpWarning")

    '        Dim dr As DataRow
    '        dr = dtSource.NewRow()
    '        dr("RegistrationNo") = lblRegistrationNo.Text
    '        dr("EmployeeHWarningCode") = txtWarningCode.Text
    '        dr("EmployeeHWarningType") = cmbWarningType.SelectedValue
    '        If txtWarningDate.Text <> "" Then
    '            dr("EmployeeHWarningDate") = txtWarningDate.Text
    '        Else
    '            dr("EmployeeHWarningDate") = "1900-01-01"
    '        End If

    '        dr("EmployeeHWarningDescription") = txtDescriptionWarning.Text

    '        dr("EmployeeHWarningPrice") = txtWarningPrice.Text
    '        dr("EmployeeHWarningValue") = txtWarningValue.Text
    '        dr("EmployeeHWarningGrandTotal") = lblTotal.Text

    '        txtWarningCode.Text = ""
    '        cmbWarningType.ClearSelection()
    '        txtWarningDate.Text = ""
    '        txtWarningFoul.Text = ""
    '        txtWarningEffect.Text = ""
    '        txtDescriptionWarning.Text = ""
    '        txtWarningPrice.Text = ""
    '        txtWarningValue.Text = ""
    '        lblTotal.Text = ""


    '        dtSource.Rows.Add(dr)
    '        ViewState("EmpWarning") = dtSource
    '        gvWarningEmp.DataSource = dtSource
    '        gvWarningEmp.DataBind()
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvWarningEmp_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvWarningEmp.RowDeleting
    '    Try
    '        gvWarningEmp.SelectedIndex = e.RowIndex
    '        If Not ViewState("EmpWarning") Is Nothing Then
    '            Dim dt As DataTable = New DataTable()
    '            dt = ViewState("EmpWarning")
    '            If dt.Rows.Count >= 1 Then
    '                For i As Integer = 0 To dt.Rows.Count - 1
    '                    If (dt.Rows(i).Item("RegistrationNo") = gvWarningEmp.Rows(e.RowIndex).Cells(0).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningCode") = gvWarningEmp.Rows(e.RowIndex).Cells(1).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningType") = gvWarningEmp.Rows(e.RowIndex).Cells(2).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningDate") = gvWarningEmp.Rows(e.RowIndex).Cells(3).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningFoul") = gvWarningEmp.Rows(e.RowIndex).Cells(4).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningEffect") = gvWarningEmp.Rows(e.RowIndex).Cells(5).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningDescription") = gvWarningEmp.Rows(e.RowIndex).Cells(6).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningPrice") = gvWarningEmp.Rows(e.RowIndex).Cells(7).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningValue") = gvWarningEmp.Rows(e.RowIndex).Cells(8).Text And
    '                        dt.Rows(i).Item("EmployeeHWarningGrandTotal") = gvWarningEmp.Rows(e.RowIndex).Cells(9).Text) Then
    '                        dt.Rows.Remove(dt.Rows(i))
    '                        Exit For
    '                    End If
    '                Next
    '            End If
    '            ViewState("EmpWarning") = dt
    '            gvWarningEmp.DataSource = dt
    '            gvWarningEmp.DataBind()
    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub


    Protected Sub btnAddRecord_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddRecord.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRecordName.Text) Then
                strErrorMessage += "Record Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRecordStartDate.Text) Then
                strErrorMessage += "Start Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRecordEndDate.Text) Then
                strErrorMessage += "End Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRecordEvaluationDate.Text) Then
                strErrorMessage += "Presentation Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRecordPresentationScore.Text) Then
                strErrorMessage += "Presentation Score Place Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpWorkRecord")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("EmployeeRecordName") = txtRecordName.Text
            dr("EmployeeStartYear") = txtRecordStartDate.Text

            dr("EmployeeEndYear") = txtRecordEndDate.Text


            If txtRecordEvaluationDate.Text <> "" Then
                dr("EmployeeEvaluationDate") = txtRecordEvaluationDate.Text
            Else
                dr("EmployeeEvaluationDate") = "1900-01-01"
            End If

            dr("EmployeeEvaluationScore") = txtRecordPresentationScore.Text

            txtRecordStartDate.Text = ""
            txtRecordEndDate.Text = ""
            txtRecordEvaluationDate.Text = ""
            txtRecordPresentationScore.Text = ""
            txtRecordName.Text = ""

            dtSource.Rows.Add(dr)
            ViewState("EmpWorkRecord") = dtSource
            gvRecord.DataSource = dtSource
            gvRecord.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvRecord_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvRecord.RowDeleting
        Try
            gvRecord.SelectedIndex = e.RowIndex
            If Not ViewState("EmpWorkRecord") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("EmpWorkRecord")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("EmployeeRecordName") = gvRecord.Rows(e.RowIndex).Cells(0).Text And _
                            dt.Rows(i).Item("EmployeeStartYear") = gvRecord.Rows(e.RowIndex).Cells(1).Text And _
                            dt.Rows(i).Item("EmployeeEndYear") = gvRecord.Rows(e.RowIndex).Cells(2).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If
                    Next
                End If
                ViewState("EmpWorkRecord") = dt
                gvRecord.DataSource = dt
                gvRecord.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    ''Protected Sub btnAddMutation_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddMutation.Click
    ''    Try
    ''        strErrorMessage = ""

    ''        If String.IsNullOrEmpty(txtEmployeeNameMutation.Text) Then
    ''            strErrorMessage += "Employee Name Must Be Filled In.<br />"
    ''        End If
    ''        If String.IsNullOrEmpty(txtStartDateMutation.Text) Then
    ''            strErrorMessage += "Start Date Mutation Must Be Filled In.<br />"
    ''        End If
    ''        If String.IsNullOrEmpty(hfPosition.Value) Then
    ''            strErrorMessage += "Position Must Be Filled In.<br />"
    ''        End If
    ''        If String.IsNullOrEmpty(hfPositionMutation.Value) Then
    ''            strErrorMessage += "Position Mutation Must Be Filled In.<br />"
    ''        End If

    ''        If Not String.IsNullOrEmpty(strErrorMessage) Then
    ''            Throw New Exception(strErrorMessage)
    ''        End If

    ''        Dim dtSource As DataTable = New DataTable()
    ''        dtSource = ViewState("EmpMutation")

    ''        Dim dr As DataRow
    ''        dr = dtSource.NewRow()
    ''        dr("EmployeeNameMutation") = txtEmployeeNameMutation.Text
    ''        dr("EmployeeStartDateMutation") = txtStartDateMutation.Text
    ''        dr("Fk_MsPosition") = hfPosition.Value
    ''        dr("PositionName") = txtPosition.Text
    ''        dr("PositionMutation") = hfPositionMutation.Value
    ''        dr("PositionMutationName") = txtPositionMutation.Text
    ''        dr("DescriptionMutation") = txtDescriptionMutation.Text


    ''        txtEmployeeNameMutation.Text = ""
    ''        txtStartDateMutation.Text = ""
    ''        hfPosition.Value = ""
    ''        txtPosition.Text = ""
    ''        hfPositionMutation.Value = ""
    ''        txtPositionMutation.Text = ""
    ''        txtDescriptionMutation.Text = ""

    ''        dtSource.Rows.Add(dr)
    ''        ViewState("EmpMutation") = dtSource
    ''        gvMutation.DataSource = dtSource
    ''        gvMutation.DataBind()
    ''    Catch ex As Exception
    ''        cvErrorMessage.IsValid = False
    ''        cvErrorMessage.ErrorMessage = ex.Message
    ''    End Try
    ''End Sub

    ''Protected Sub gvMutation_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvMutation.RowDeleting
    ''    Try
    ''        gvMutation.SelectedIndex = e.RowIndex
    ''        If Not ViewState("EmpMutation") Is Nothing Then
    ''            Dim dt As DataTable = New DataTable()
    ''            dt = ViewState("EmpMutation")
    ''            If dt.Rows.Count >= 1 Then
    ''                For i As Integer = 0 To dt.Rows.Count - 1
    ''                    If (dt.Rows(i).Item("EmployeeNameMutation") = gvMutation.Rows(e.RowIndex).Cells(0).Text And
    ''                        dt.Rows(i).Item("EmployeeStartDateMutation") = gvMutation.Rows(e.RowIndex).Cells(1).Text And
    ''                        dt.Rows(i).Item("Fk_MsPosition") = gvMutation.Rows(e.RowIndex).Cells(2).Text And
    ''                        dt.Rows(i).Item("PositionName") = gvMutation.Rows(e.RowIndex).Cells(3).Text And
    ''                        dt.Rows(i).Item("PositionMutation") = gvMutation.Rows(e.RowIndex).Cells(4).Text And
    ''                        dt.Rows(i).Item("PositionMutationName") = gvMutation.Rows(e.RowIndex).Cells(5).Text And
    ''                        dt.Rows(i).Item("DescriptionMutation") = gvMutation.Rows(e.RowIndex).Cells(6).Text) Then
    ''                        dt.Rows.Remove(dt.Rows(i))
    ''                        Exit For
    ''                    End If
    ''                Next
    ''            End If
    ''            ViewState("EmpMutation") = dt
    ''            gvMutation.DataSource = dt
    ''            gvMutation.DataBind()
    ''        End If
    ''    Catch ex As Exception
    ''        cvErrorMessage.IsValid = False
    ''        cvErrorMessage.ErrorMessage = ex.Message
    ''    End Try
    ''End Sub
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
                    If FileSize <= 2097152 Then

                        Dim bytes As Byte() = DirectCast(FUNewDocument.FileBytes, Byte())
                        Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                        ImagePhoto.ImageUrl = Convert.ToString("data:image/png;base64,") & base64String

                        Dim dtSource As DataTable = New DataTable()
                        dtSource = ViewState("Photo")
                        dtSource.Rows.Clear()
                        txtSupervisorName.Enabled = False
                        Dim dr As DataRow
                        dr = dtSource.NewRow()
                        dr("Foto") = FUNewDocument.FileBytes
                        dr("PhotoName") = FUNewDocument.FileName

                        dtSource.Rows.Add(dr)
                        ViewState("Photo") = dtSource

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

    Sub disable()
        lblEmployeeCode.Enabled = False
        txtName.Enabled = False
        cmbPosition.Enabled = False
        ddlBranch.Enabled = False
        ddlShift.Enabled = False
        ddlBatch.Enabled = False
        txtSupervisorCode.Enabled = False

        txtManagerCode.Enabled = False


        txtBirthPlace.Enabled = False
        rdbTaxStatus.Enabled = False
        RdbMaritalStatusEmp.Enabled = False
        RdbEmpStatusResign.Enabled = False
        RdbGender.Enabled = False
        txtCashLoan.Enabled = False
        rdbEmpStatus.Enabled = False
        RdbEmpLabourUnion.Enabled = False
        RdbHouseStatus.Enabled = False
        cmbReligion.Enabled = False
        txtAddressKTP.Enabled = False
        txtKTPNo.Enabled = False
        txtBPJSNo.Enabled = False
        txtNoNPWP.Enabled = False
        txtBankAccountNoEmp.Enabled = False
        txtMobilePhone.Enabled = False
        txtHeight.Enabled = False
        txtHobby.Enabled = False
        btnUpload.Enabled = False
        txtStartDate.Enabled = False
        txtBirthDate.Enabled = False
        rdbNationality.Enabled = False
        txtAddress.Enabled = False
        txtSIMNo.Enabled = False
        txtJamsostekNo.Enabled = False
        txtBankNameEmp.Enabled = False

        txtBankAccountNameEmp.Enabled = False
        txtPhone.Enabled = False
        txtWeight.Enabled = False
        txtDescriptionEmp.Enabled = False
        cmbEducationLevel.Enabled = False
        txtEducationFaculty.Enabled = False
        txtEducationLocation.Enabled = False
        txtEducationGraduate.Enabled = False
        txtEducationName.Enabled = False
        txtEducationMajor.Enabled = False
        txtEducationScore.Enabled = False
        btnAddEducation.Visible = False
        gvEducation.Enabled = False
        txtCourseField.Enabled = False
        txtCourseLocation.Enabled = False
        txtCourseOrganizer.Enabled = False
        txtCourseYear.Enabled = False
        RdbCourseCertificate.Enabled = False
        btnAddCourse.Visible = False
        gvCourse.Enabled = False
        txtLanguageName.Enabled = False
        txtSpoken.Enabled = False
        txtWritten.Enabled = False
        btnAddLanguage.Visible = False
        gvLanguage.Enabled = False
        txtOrganizationName.Enabled = False
        txtOrganizationPosition.Enabled = False
        txtOrganizationPeriode.Enabled = False
        txtOrganizationType.Enabled = False
        txtOrganizationLocation.Enabled = False
        btnAddOrganization.Visible = False
        gvOrganization.Enabled = False
        txtDescriptionName.Enabled = False
        BtnBadDescription.Visible = False
        btnGoodDescription.Visible = False
        GvDescription.Enabled = False

        cmbFamilyRelation.Enabled = False
        RdbFamilyGender.Enabled = False
        txtFamilyBirthPlace.Enabled = False
        cmbFamilyEducation.Enabled = False
        txtFamilyName.Enabled = False
        txtFamilyPhone.Enabled = False
        txtFamilyBirthDate.Enabled = False
        txtFamilyJob.Enabled = False
        btnAddFamily.Visible = False
        GvFamily.Enabled = False
        txtEmergencyName.Enabled = False
        RdbEmergencyGender.Enabled = False
        txtEmergencyPhone.Enabled = False
        txtEmergencyRelation.Enabled = False
        txtEmergencyWorkPlace.Enabled = False
        txtEmergencyAddress.Enabled = False
        btnAddEmergency.Visible = False
        GvEmergency.Enabled = False
        txtExperienceName.Enabled = False
        txtExperienceStartYear.Enabled = False
        txtExperienceSalary.Enabled = False
        txtExperiencePosition.Enabled = False
        txtExperienceEndYear.Enabled = False
        txtExperienceReason.Enabled = False
        txtWorkDescription.Enabled = False
        btnAddExperience.Visible = False
        GvExperience.Enabled = False
        txtRecordName.Enabled = False
        txtRecordStartDate.Enabled = False
        txtRecordEvaluationDate.Enabled = False
        txtRecordEndDate.Enabled = False
        txtRecordPresentationScore.Enabled = False
        btnAddRecord.Visible = False
        gvRecord.Enabled = False
        ''cmbWarningType.Enabled = False
        ''txtWarningDate.Enabled = False
        ''txtDescriptionWarning.Enabled = False
        ''btnAddWarning.Visible = False
        gvWarningEmp.Enabled = False



    End Sub


    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnDelete.Click
        Try
            Dim cemployee As New clsHRD
            cemployee.PkEmployee = Session("EmployeeDelete.Pk")
            cemployee.PicByEmployee = Session("UserPK")
            cemployee.PICDate = Date.Now

            If cemployee.RemoveEmployee(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_Delete.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cemployee.Code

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
End Class