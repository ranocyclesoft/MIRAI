<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetManagement_Edit.aspx.vb" Inherits="IBS.AssetManagement_Edit" %>
<%@Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
     function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>


    <h2>Finance & Accouting - Asset Management - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
       <tr style="height:30px;vertical-align:middle;">

                <td style="width: 185px"><b>FA Code</b></td>
                <td>
                            <asp:Label ID="lblAssetRegistrationCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

                  <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Asset Name</b></td>
                <td>
                    <asp:Label ID="lblAssetRegistrationName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>             
            </tr>

              <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 250px;"><b>Receive Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

            <tr style="height:30px;vertical-align:middle ">
        <td style="width: 185px">
                                <b>Plant</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfBranch" runat="server" />
                                 <asp:Label ID="lblBranch" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                            </td>
        </tr>


             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>User<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtuser" Width="150px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
                
            </tr>

             <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 185px">
                                <b>Status</b>
                            </td>
                             <td><asp:Label ID="lblStatus" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
                
                            </tr>

             <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 185px">
                                <b>Modified Status <font color="#FF0000" size="2">*</font></b>
                            </td>
                             <td><asp:TextBox ID="txtModifiedStatus" Width="150px"  runat="server" CssClass="Txt"></asp:TextBox></td>
                
                            </tr>

               <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Price</b></td>
                <td><asp:Label ID="lblPrice" Width="75px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
           </td>
                     </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Durability</b></td>
                <td> <asp:Label ID="lblDurability" Width="75px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>&nbsp;Days</td>
            </tr>

           

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="650px"  runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
           
            
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

