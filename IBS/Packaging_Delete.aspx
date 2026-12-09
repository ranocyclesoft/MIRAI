<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Packaging_Delete.aspx.vb" Inherits="IBS.Packaging_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Packaging - Delete</h2>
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

                <td width="150px"><b>Packaging Code</b></td>
                <td>
                            <asp:Label ID="lblPackagingCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>     
            
              <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Packaging Name</b></td>
                <td style="height: 30px">
                      <asp:Label ID="lblPackagingName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>        
                    </td>       
            </tr>
              
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Packaging Type</b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPackagingType" runat="server" />
                            <asp:Label ID="lblPackagingType" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label> 
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Material Consumption</b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtMaterialLength" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtMaterialWidth" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtMaterialHeight" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;<asp:Label ID="LblUomMaterialConsumption" runat="server"> </asp:Label>
                </td>
            </tr>            
            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Packaging Weight</b></td>
                <td style="height: 30px"> <asp:Label ID="lblPackagingWeight" Width="130px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label> 
                    &nbsp;<asp:Label ID="lblUomPackagingWeight" runat="server"> </asp:Label>
                </td>
            </tr>           
            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Color</b></td>
                <td style="height: 30px">
                         <asp:HiddenField ID="hfPackagingColor" runat="server" />
                      <asp:Label ID="lblPackagingColor" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>     
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Quantity</b></td>
                <td style="height: 30px">
                    <asp:Label ID="lblQuantity" Width="75px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label> 
                    &nbsp;<asp:Label ID="LblUomQuantity" runat="server"> </asp:Label>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Shipping Dimension</b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtShippingLength" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtShippingWidth" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtShippingHeight" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox> 
                    &nbsp;<asp:Label ID="LblUomShippingDimension" runat="server" > </asp:Label>        
                </td>
                </tr>
            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Total Weight</b></td>
                <td style="height: 30px">
                     <asp:Label ID="lblTotalWeight" Width="100px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label> 
                    &nbsp;<asp:Label ID="lblUomTotalWeight" runat="server" > </asp:Label>
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
            </tr>
  
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
