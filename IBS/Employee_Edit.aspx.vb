Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Imports System.Globalization

Public Class Employee_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim calendar As System.Globalization.Calendar = New System.Globalization.GregorianCalendar

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then


                            'btnWorkStart.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtStartDate.ClientID & "'), 'dd-mmm-yyyy')")
                            'txtStartDate.Attributes.Add("readonly", "readonly")

                            'btnBirthDate.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtBirthDate.ClientID & "'), 'dd-mmm-yyyy')")
                            'txtBirthDate.Attributes.Add("readonly", "readonly")

                            'btnFamilyBirthdate.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtFamilyBirthDate.ClientID & "'), 'dd-mmm-yyyy')")
                            'txtFamilyBirthDate.Attributes.Add("readonly", "readonly")

                            btnBankEmp.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBankEmp.ClientID & "','" & txtBankNameEmp.ClientID & "')")
                            txtBankNameEmp.Attributes.Add("readonly", "readonly")

                            btnManager.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeManager('" & HfManager.ClientID & "','" & txtManagerCode.ClientID & "','" & txtManagerName.ClientID & "')")
                            txtManagerCode.Attributes.Add("readonly", "readonly")
                            txtManagerName.Attributes.Add("readonly", "readonly")

                            btnBrowseSupervisor.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeSupervisor('" & hfSupervisor.ClientID & "','" & txtSupervisorCode.ClientID & "','" & txtSupervisorName.ClientID & "')")
                            txtSupervisorCode.Attributes.Add("readonly", "readonly")
                            txtSupervisorName.Attributes.Add("readonly", "readonly")
                            lbljudul.Text = "Edit"



                            If String.IsNullOrEmpty(Session("EmployeeEdit.Pk").ToString) Then
                                Response.Redirect("Employee_View.aspx")
                            End If
                            Dim PkId As String = Session("EmployeeEdit.Pk")


                            BindddlBranch()
                            BindcmbPosition()
                            BindddlShift()
                            BindcmbDepartment()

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
                                hfSupervisor.Value = cEmployee.FkSupervisor
                                txtSupervisorCode.Text = cEmployee.SupervisorCode
                                txtSupervisorName.Text = cEmployee.SupervisorName
                                HfManager.Value = cEmployee.FkManager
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

                                txtCashLoan.Text = cEmployee.EmpCashLoan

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
                                'txtNoNPWP.Text = IIf(cEmployee.NPWPNo.Length > 2, cEmployee.NPWPNo.ToString.Substring(0, 2), "")
                                'txtNoNPWP1.Text = IIf(cEmployee.NPWPNo.Length > 7, cEmployee.NPWPNo.ToString.Substring(3, 3), "")
                                'txtNoNPWP2.Text = IIf(cEmployee.NPWPNo.Length > 10, cEmployee.NPWPNo.ToString.Substring(7, 3), "")
                                'txtNoNPWP3.Text = IIf(cEmployee.NPWPNo.Length > 13, cEmployee.NPWPNo.ToString.Substring(11, 1), "")
                                'txtNoNPWP4.Text = IIf(cEmployee.NPWPNo.Length > 17, cEmployee.NPWPNo.ToString.Substring(13, 3), "")
                                'txtNoNPWP5.Text = IIf(cEmployee.NPWPNo.Length > 21, cEmployee.NPWPNo.ToString.Substring(17, 3), "")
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

                                'Dim bytes As Byte() = DirectCast(cEmployee.Photo.Rows(0).Item("foto"), Byte())
                                'Dim base64String As String = Convert.ToBase64String(bytes, 0, bytes.Length) ' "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" 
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
                                        gvCourse.Rows(0).Cells(6).Visible = False
                                        gvCourse.Rows(0).Cells(7).Visible = False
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
                                        gvEducation.Rows(0).Cells(8).Visible = False
                                        gvEducation.Rows(0).Cells(9).Visible = False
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
                                        gvEmergency.DataSource = dtEmergency
                                        gvEmergency.DataBind()
                                        gvEmergency.Rows(0).Cells(7).Visible = False
                                        gvEmergency.Rows(0).Cells(8).Visible = False
                                    Else
                                        gvEmergency.DataSource = dtEmergency
                                        gvEmergency.DataBind()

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
                                        gvExperience.DataSource = dtExperience
                                        gvExperience.DataBind()
                                        gvExperience.Rows(0).Cells(8).Visible = False
                                        gvExperience.Rows(0).Cells(9).Visible = False
                                    Else
                                        gvExperience.DataSource = dtExperience
                                        gvExperience.DataBind()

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
                                        gvFamily.DataSource = dtFamily
                                        gvFamily.DataBind()
                                        gvFamily.Rows(0).Cells(9).Visible = False
                                        gvFamily.Rows(0).Cells(10).Visible = False
                                    Else
                                        gvFamily.DataSource = dtFamily
                                        gvFamily.DataBind()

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
                                        gvLanguage.Rows(0).Cells(4).Visible = False
                                        gvLanguage.Rows(0).Cells(5).Visible = False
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
                                        gvOrganization.Rows(0).Cells(6).Visible = False
                                        gvOrganization.Rows(0).Cells(7).Visible = False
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
                                        gvDescription.Rows(0).Cells(3).Visible = False
                                        gvDescription.Rows(0).Cells(4).Visible = False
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
                                        gvWarningEmp.Rows(0).Cells(10).Visible = False
                                        gvWarningEmp.Rows(0).Cells(11).Visible = False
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
                                        gvRecord.Rows(0).Cells(6).Visible = False
                                        gvRecord.Rows(0).Cells(7).Visible = False
                                    Else
                                        gvRecord.DataSource = dtWorkRecord
                                        gvRecord.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsWorkingDays As New DataSet
                                If cEmployee.RetrieveEmployeeDetailWorkingDays(dsWorkingDays, Date.Now.ToString("MMyyyy"), strErrorMessage) Then
                                    ViewState("WorkingDays") = ""
                                    Dim dtWorkingDays As DataTable = dsWorkingDays.Tables(0)
                                    ViewState("WorkingDays") = dtWorkingDays
                                    If dtWorkingDays.Rows.Count = 0 Then
                                        clearGridWorkingDays()
                                    Else
                                        Dim fullMonthName As String
                                        Dim monthnumber As String = dtWorkingDays.Rows(0).Item(0).ToString.Substring(0, 2)
                                        Dim column As Int16 = 0
                                        gvWorkingDays.ShowFooter = False
                                        For Each col As DataControlField In gvWorkingDays.Columns
                                            If col.HeaderText = "" And column = 32 Then
                                                col.Visible = False
                                            End If
                                            column = Convert.ToInt16(IIf(String.IsNullOrEmpty(col.HeaderText), "0", col.HeaderText)) + 1
                                        Next

                                        fullMonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthnumber).Substring(0, 3)
                                        txtWorkingDays.Text = fullMonthName + "-" + dtWorkingDays.Rows(0).Item(0).ToString.Substring(2, 4)

                                        gvWorkingDays.DataSource = dtWorkingDays
                                        gvWorkingDays.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If



                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            'BindddlBranch()
                            'BindcmbPosition()
                            'BindddlShift()
                            'BindcmbLocation()
                            getprice()
                            gettotalprice()


                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_Edit.aspx"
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
    Function IsValidEmailFormat(ByVal s As String) As Boolean
        Return Regex.IsMatch(s, "^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$")
    End Function
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Employee_View.aspx")
    End Sub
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

            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("EmpCourse")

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
                    If FileSize <= 10000 * 1024 Then 'Max 10 MB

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


    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnUpdate.Click
        Try
            'NIK ITU = YYMMxxxx
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Employee Name Must Be Filled In.<br />"
            End If

            If cmbPosition.SelectedValue = 0 Then
                strErrorMessage += "Position Must Be Filled In.<br />"
            End If
            If ddlBranch.SelectedValue = 0 Then
                strErrorMessage += "Branch Must Be Filled In.<br />"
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
                strErrorMessage += "Bank Name Address Must Be Filled In.<br />"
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


            Dim cEmployee As New clsHRD
            cEmployee.PkEmployee = Session("EmployeeEdit.Pk")
            cEmployee.Name = txtName.Text
            cEmployee.Fk_MsCOAEmployee = hfCOA.Value
            cEmployee.FkPosition = cmbPosition.SelectedValue
            cEmployee.Fk_Branch = ddlBranch.SelectedValue
            cEmployee.FKDepartment = cmbDepartment.SelectedValue
            cEmployee.Fk_Shift = ddlShift.SelectedValue
            cEmployee.Grade = ddlBatch.Text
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
            cEmployee.WorkingMonth = monthNumber.ToString() + txtWorkingDays.Text.Substring(4, 4)
            'cEmployee.dtMutation = ViewState("EmpMutation")
            If cEmployee.EditEmployee(strErrorMessage) Then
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

                'And cEmployee.CreateEmployee_Record(strErrorMessage) 
                Dim cAuditTrail As New clsHRD
                cAuditTrail.Type = "Edit"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_Edit.aspx"
                cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cEmployee.Code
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

    Protected Sub gvWorkingDays_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvWorkingDays.PageIndex = e.NewPageIndex
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gvWorkingDays.EditIndex = -1
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()
    End Sub

    Protected Sub gvWorkingDays_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvWorkingDays.EditIndex = e.NewEditIndex
        gvWorkingDays.DataSource = ViewState("WorkingDays")
        gvWorkingDays.DataBind()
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

            Dim column As Int16 = 0
            gvWorkingDays.ShowFooter = False
            For Each col As DataControlField In gvWorkingDays.Columns
                If col.HeaderText = "" And column = 32 Then
                    col.Visible = False
                End If
                column = Convert.ToInt16(IIf(String.IsNullOrEmpty(col.HeaderText), "0", col.HeaderText)) + 1
            Next

            ViewState("WorkingDays") = dtWorkingDays
            gvWorkingDays.DataSource = dtWorkingDays
            gvWorkingDays.DataBind()
        End If
    End Sub
    Private Sub clearGridWorkingDays()
        txtWorkingDays.Enabled = True
        txtWorkingDays.Text = Date.Now.ToString("MMM-yyyy")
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
            Dim dateperdays = IIf(i.ToString.Length = 1, "0" + i.ToString, i.ToString) + "/" + IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString) + "/" + Year(txtWorkingDays.Text).ToString
            Dim expenddt As Date = DateTime.ParseExact(dateperdays.ToString(), "dd/mm/yyyy",
                                                CultureInfo.InvariantCulture)
            'Dim dateperdays = IIf(i.ToString.Length = 1, "0" + i.ToString, i.ToString) + "/" + IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString) + "/" + Year(txtWorkingDays.Text).ToString
            'Dim expenddt As Date = Date.ParseExact(dateperdays, "dd/MM/yyyy",
            'System.Globalization.DateTimeFormatInfo.InvariantInfo)

            datevalue = expenddt

            str1 = datevalue.DayOfWeek.ToString

            If str1 <> "Saturday" And str1 <> "Sunday" Then
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "8"
            Else
                dtWorkingDays.Rows(0)("DateWork" + i.ToString) = "0"
            End If

        Next
        gvWorkingDays.ShowFooter = True

        ViewState("WorkingDays") = dtWorkingDays
        gvWorkingDays.DataSource = dtWorkingDays
        gvWorkingDays.DataBind()

        If String.IsNullOrEmpty(dtWorkingDays.Rows(0).Item(0).ToString) Then
            dtWorkingDays.Rows.RemoveAt(0)
        End If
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

    Protected Sub txtWorkingDays_TextChanged(sender As Object, e As EventArgs)
        txtWorkingDays.Enabled = True
        'txtWorkingDays.Text = txtWorkingDays.Text.ToString("MMM-yyyy")


        Dim ddate As DateTime
        Dim daysInMonth As Integer
        Dim daysLeftInMonth As Integer
        Dim todaysDate As Integer
        ddate = txtWorkingDays.Text
        daysInMonth = System.DateTime.DaysInMonth(Year(txtWorkingDays.Text), IIf(Month(txtWorkingDays.Text).ToString.Length = 1, "0" + Month(txtWorkingDays.Text).ToString, Month(txtWorkingDays.Text).ToString))

        todaysDate = ddate.Day
        daysLeftInMonth = daysInMonth - todaysDate
        Dim str1 As String
        Dim dayName As String = Date.Today.DayOfWeek.ToString()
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

    'Protected Sub Generate(ByVal sender As Object, ByVal e As EventArgs)
    '    Dim publicHolidays = {New DateTime(2019, 1, 1), New DateTime(2019, 1, 26), New DateTime(2019, 3, 4), New DateTime(2019, 4, 6), New DateTime(2019, 4, 19), New DateTime(2019, 5, 1)}
    '    Dim start As DateTime = New DateTime(2019, 1, 1)
    '    For Each item In publicHolidays
    '        If item <> start AndAlso item.DayOfWeek <> DayOfWeek.Saturday AndAlso item.DayOfWeek <> DayOfWeek.Sunday Then
    '        End If
    '    Next
    'End Sub
End Class