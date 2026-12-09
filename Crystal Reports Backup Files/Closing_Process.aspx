<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Closing_Process.aspx.vb" Inherits="IBS.Closing_Process" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  
    
    <script type="text/javascript">
        
        function onCalendarShown2() {

            var cal = $find("calendar2");
            //Setting the default mode to year
            cal._switchMode("years", true);

            //Iterate every year Item and attach click event to it
            if (cal._yearsBody) {
                for (var i = 0; i < cal._yearsBody.rows.length; i++) {
                    var row = cal._yearsBody.rows[i];
                    for (var j = 0; j < row.cells.length; j++) {
                        Sys.UI.DomEvent.addHandler(row.cells[j].firstChild, "click", call);
                    }
                }
            }
        }

        function onCalendarHidden2() {
            var cal = $find("calendar2");
            //Iterate every month Item and remove click event from it
            if (cal._yearsBody) {
                for (var i = 0; i < cal._yearsBody.rows.length; i++) {
                    var row = cal._yearsBody.rows[i];
                    for (var j = 0; j < row.cells.length; j++) {
                        Sys.UI.DomEvent.removeHandler(row.cells[j].firstChild, "click", call);
                    }
                }
            }
        }

        function call(eventElement) {
            var target = eventElement.target;
            switch (target.mode) {
                case "year":
                    var cal = $find("calendar2");
                    cal._visibleDate = target.date;
                    cal.set_selectedDate(target.date);
                    cal._switchMonth(target.date);
                    cal._blur.post(true);
                    cal.raiseDateSelectionChanged();
                    break;
            }
        }
    </script>

    <h2>Finance & Accounting - Closing - Process</h2>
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
            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="height: 30px; width: 75px;">
                            <b>Period</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="height: 30px">
                            <asp:TextBox ID="txtStarttime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                             <ajaxToolkit:CalendarExtender ID="CalendarExtender1" BehaviorID="calendar2" runat="server"
            Enabled="True" Format="yyyy" TargetControlID="txtStarttime" OnClientShown="onCalendarShown2"
            OnClientHidden="onCalendarHidden2">
        </ajaxToolkit:CalendarExtender>
                        </td>
                    </tr>
        </table>
    </fieldset>
    
    <br />
    <asp:Button ID="btnProcess" runat="server" Text="Process" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

