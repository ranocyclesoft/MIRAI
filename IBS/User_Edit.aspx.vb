Imports System.IO
Imports ClsMaxfoss
Public Class User_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("User_Edit.Pk").ToString) Then
                                Response.Redirect("User_View.aspx")
                            End If
                            Dim PkId As String = Session("User_Edit.Pk")

                            Dim cUser As New ClsSecurity
                            cUser.Pk = PkId
                            If cUser.RetrieveUser(strErrorMessage) Then
                                txtUsername.Text = cUser.Username
                                txtfullname.Text = cUser.Fullname
                                txtEmail.Text = cUser.Email
                                hfUserGroup.Value = cUser.FkUserGroup
                                txtUserGroup.Text = cUser.NameUserGroup
                                hfBranch.Value = cUser.FkBranch
                                'txtBranch.Text = cUser.NameBranch
                                hfPosition.Value = cUser.FkPosition
                                hfEmployee.Value = cUser.FkEmp
                                txtEmployee.Text = cUser.EmpName
                                If cUser.isSysAdmin Then
                                    rdbSysAdmin.SelectedValue = "1"
                                Else
                                    rdbSysAdmin.SelectedValue = "0"
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            btnBrowseUserGroup.Attributes.Add("onclick", "javascript:return OpenPopupUserGroup('" & hfUserGroup.ClientID & "','" & txtUserGroup.ClientID & "')")
                            txtUserGroup.Attributes.Add("readonly", "readonly")

                            'btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                            'txtBranch.Attributes.Add("readonly", "readonly")

                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "','" & txtEmployee.ClientID & "', '" & hfPosition.ClientID & "','" & hfBranch.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")

                            'btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            'txtEmployee.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsSecurity
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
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
        Response.Redirect("User_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtUsername.Text) Then
                strErrorMessage += "Username Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtfullname.Text) Then
                strErrorMessage += "Full Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtEmail.Text) Then
                strErrorMessage += "Email Must Be Filled In.<br />"
            Else
                If Not EmailAddressCheck(txtEmail.Text) Then
                    strErrorMessage += "Please Filled With valid Email Format.<br />"
                End If
            End If
            If String.IsNullOrEmpty(hfBranch.Value) Then
                strErrorMessage += "Branch Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfPosition.Value) Then
                strErrorMessage += "Position Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUserGroup.Text) Then
                strErrorMessage += "User Group Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cUser As New ClsSecurity
            cUser.Pk = Session("User_Edit.Pk")
            cUser.Username = txtUsername.Text
            cUser.Fullname = txtfullname.Text
            cUser.Email = txtEmail.Text
            cUser.FkBranch = hfBranch.Value
            cUser.FkPosition = hfPosition.Value
            cUser.FkEmp = hfEmployee.Value
            cUser.FkUserGroup = hfUserGroup.Value
            If rdbSysAdmin.SelectedValue = "0" Then
                cUser.isSysAdmin = False
            Else
                cUser.isSysAdmin = True
            End If
            cUser.PICBy = Session("UserPK")
            cUser.PICDate = Date.Now
            'cUser.PICBranch = Session("BranchId")
            'cUser.PICPosition = Session("PositionId")
            If cUser.CheckUser(strErrorMessage) Then
                If cUser.Result = cUser.Pk Or cUser.Result = 0 Then
                    If cUser.EditUser(strErrorMessage) Then
                        Dim cAuditTrail As New ClsSecurity
                        cAuditTrail.Type = "Edit"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.Description = "Edit " & txtUsername.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("User_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Username Already Exist. Please Insert Different Username.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Function EmailAddressCheck(ByVal emailAddress As String) As Boolean

        Dim pattern As String = "^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$"
        Dim emailAddressMatch As Match = Regex.Match(emailAddress, pattern)
        If emailAddressMatch.Success Then
            EmailAddressCheck = True
        Else
            EmailAddressCheck = False
        End If
    End Function
End Class