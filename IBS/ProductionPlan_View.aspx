<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProductionPlan_View.aspx.vb" Inherits="IBS.ProductionPlan_View" MaintainScrollPositionOnPostback="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style type="text/css">
        .grid-date-field {
            display: inline-flex;
            align-items: center;
            gap: 4px;
            min-width: 124px;
            white-space: nowrap;
            vertical-align: middle;
        }

        .grid-date-field .Txt {
            box-sizing: border-box;
            width: 100px !important;
            height: 25px;
            margin: 0;
        }

        .grid-date-button {
            box-sizing: border-box;
            width: 20px;
            height: 20px;
            padding: 2px;
            border: 1px solid #b9c3cf;
            border-radius: 3px;
            background-color: #f7f9fb;
            cursor: pointer;
            flex: 0 0 20px;
        }

        .grid-date-button:hover {
            border-color: #7f9db9;
            background-color: #eaf2f8;
        }
    </style>

    <script type="text/javascript"> 
        $(document).ready(function () {
            callCSSCombobox();

            initPlanClocks();

            /* setDatePicker(); */
            bindDatePicker();

            /* For qty-input on changed */
            $(document).on("change", ".qty-input", function () {
                var currentRow = $(this).closest("tr");
                if (!validPlanRowClocks(currentRow)) return;
                var currentValue = $(this).val();
                var _process = currentRow.find('select[id$="ddlProcessAdd"]')[0];
                var qty = currentValue;
                var cav = currentRow.find('input[id$="txtCavAdd"]')[0];
                var ct = planCtInput(currentRow);
                var _sDate = currentRow.find('.grid-startdate')[0];
                var _sTime = currentRow.find('.grid-starttime')[0];
                var _fDate = currentRow.find('.grid-finishDate')[0];
                var _fTime = currentRow.find('.grid-finishtime')[0];
                var _tTime = currentRow.find('.grid-totaltime')[0];
                var _qty = "";
                var _cav = "";
                var _ct = "";

                if (qty !== undefined) {
                    _qty = qty;
                }
                if (cav !== undefined) {
                    _cav = cav.value;
                }
                if (ct !== undefined) {
                    _ct = ct.value;
                }
                // AJAX Call
                $.ajax({
                    type: "POST",
                    url: "ProductionPlan_View.aspx/PlanServerFunction",
                    data: JSON.stringify({ process: _process.value, qty: _qty, cav: _cav, ct: _ct, sDate: _sDate.value, sTime: _sTime.value, fDate: _fDate.value, fTime: _fTime.value, tTime: _tTime.value }), // Parameters matching VB.NET function arguments
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        // response.d holds the return value from VB.NET
                        const datas = response.d.split("|");
                        if (datas.length !== 5) return;
                        _fDate.value = datas[2];
                        _fTime.value = datas[3];
                        normalizePlanClock(_fTime, true);
                        _tTime.value = datas[4];
                    },
                    error: function (xhr, status, error) {
                        console.error(error);
                    }
                });

            });

            /* For startTime on changed */
            $(document).on("change", ".grid-starttime", function () {

                var currentRow = $(this).closest("tr");
                if (!validPlanRowClocks(currentRow)) return;
                var currentValue = $(this).val();
                var _process = currentRow.find('select[id$="ddlProcessAdd"]')[0];
                var qty = currentRow.find('.qty-input')[0];
                var cav = currentRow.find('input[id$="txtCavAdd"]')[0];
                var ct = planCtInput(currentRow);
                var _sDate = currentRow.find('.grid-startdate')[0];
                var _sTime = currentValue;
                var _fDate = currentRow.find('.grid-finishDate')[0];
                var _fTime = currentRow.find('.grid-finishtime')[0];
                var _tTime = currentRow.find('.grid-totaltime')[0];
                var _qty = "";
                var _cav = "";
                var _ct = "";

                if (qty !== undefined) {
                    _qty = qty.value;
                }
                if (cav !== undefined) {
                    _cav = cav.value;
                }
                if (ct !== undefined) {
                    _ct = ct.value;
                }
                // AJAX Call
                $.ajax({
                    type: "POST",
                    url: "ProductionPlan_View.aspx/PlanServerFunction",
                    data: JSON.stringify({ process: _process.value, qty: _qty, cav: _cav, ct: _ct, sDate: _sDate.value, sTime: _sTime, fDate: _fDate.value, fTime: _fTime.value, tTime: _tTime.value }), // Parameters matching VB.NET function arguments
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) { 
                        // response.d holds the return value from VB.NET
                        const datas = response.d.split("|");
                        if (datas.length !== 5) return;
                        _fDate.value = datas[2];
                        _fTime.value = datas[3];
                        normalizePlanClock(_fTime, true);
                        _tTime.value = datas[4];
                    },
                    error: function (xhr, status, error) {
                        console.error(error);
                    }
                });

            });

            /* For FinishDate on changed */
            $(document).on("change", ".grid-finishDate", function () {

                var currentRow = $(this).closest("tr");
                if (!validPlanRowClocks(currentRow)) return;
                var currentValue = $(this).val();
                var _process = currentRow.find('select[id$="ddlProcessAdd"]')[0];
                var qty = currentRow.find('.qty-input')[0];
                var cav = currentRow.find('input[id$="txtCavAdd"]')[0];
                var ct = planCtInput(currentRow);
                var _sDate = currentRow.find('.grid-startdate')[0];
                var _sTime = currentRow.find('.grid-starttime')[0];
                var _fDate = this;
                var _fTime = currentRow.find('.grid-finishtime')[0];
                var _tTime = currentRow.find('.grid-totaltime')[0];
                var _qty = "";
                var _cav = "";
                var _ct = "";
                if (qty !== undefined) {
                    _qty = qty.value;
                }
                if (cav !== undefined) {
                    _cav = cav.value;
                }
                if (ct !== undefined) {
                    _ct = ct.value;
                }
                // AJAX Call
                $.ajax({
                    type: "POST",
                    url: "ProductionPlan_View.aspx/PlanServerFunction",
                    data: JSON.stringify({ process: _process.value, qty: _qty, cav: _cav, ct: _ct, sDate: _sDate.value, sTime: _sTime.value, fDate: _fDate.value, fTime: _fTime.value, tTime: _tTime.value }), // Parameters matching VB.NET function arguments
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        // response.d holds the return value from VB.NET
                        const datas = response.d.split("|");
                        if (datas.length !== 5) return;
                        _fDate.value = datas[2];
                        _fTime.value = datas[3];
                        normalizePlanClock(_fTime, true);
                        _tTime.value = datas[4];
                    },
                    error: function (xhr, status, error) {
                        console.error(error);
                    }
                });

            });
             
            /* For FinishTime on changed */
            $(document).on("change", ".grid-finishtime", function () {

                var currentRow = $(this).closest("tr");
                if (!validPlanRowClocks(currentRow)) return;
                var currentValue = $(this).val();
                var _process = currentRow.find('select[id$="ddlProcessAdd"]')[0];
                var qty = currentRow.find('.qty-input')[0];
                var cav = currentRow.find('input[id$="txtCavAdd"]')[0];
                var ct = planCtInput(currentRow);
                var _sDate = currentRow.find('.grid-startdate')[0];
                var _sTime = currentRow.find('.grid-starttime')[0];
                var _fDate = currentRow.find('.grid-finishDate')[0];
                var _fTime = currentValue;
                var _tTime = currentRow.find('.grid-totaltime')[0];
                var _qty = "";
                var _cav = "";
                var _ct = ""; 
                if (qty !== undefined) {
                    _qty = qty.value;
                }
                if (cav !== undefined) {
                    _cav = cav.value;
                }
                if (ct !== undefined) {
                    _ct = ct.value;
                } 
                // AJAX Call
                $.ajax({
                    type: "POST",
                    url: "ProductionPlan_View.aspx/PlanServerFunction",
                    data: JSON.stringify({ process: _process.value, qty: _qty, cav: _cav, ct: _ct, sDate: _sDate.value, sTime: _sTime.value, fDate: _fDate.value, fTime: _fTime, tTime: 0 }), // Parameters matching VB.NET function arguments
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        // response.d holds the return value from VB.NET
                        const datas = response.d.split("|");
                        if (datas.length !== 5) return;
                        _tTime.value = datas[4];
                    },
                    error: function (xhr, status, error) {
                        console.error(error);
                    }
                });

            });
             
            /* For TotalTime on changed */
            $(document).on("change", ".grid-totaltime", function () {

                var currentRow = $(this).closest("tr");
                if (!validPlanRowClocks(currentRow)) return;
                var currentValue = $(this).val();
                var _process = currentRow.find('select[id$="ddlProcessAdd"]')[0];
                var qty = currentRow.find('.qty-input')[0];
                var cav = currentRow.find('input[id$="txtCavAdd"]')[0];
                var ct = planCtInput(currentRow);
                var _sDate = currentRow.find('.grid-startdate')[0];
                var _sTime = currentRow.find('.grid-starttime')[0];
                var _fDate = currentRow.find('.grid-finishDate')[0];
                var _fTime = currentRow.find('.grid-finishtime')[0];
                var _tTime = currentValue;
                var _qty = "";
                var _cav = "";
                var _ct = "";

                if (qty !== undefined) {
                    _qty = qty.value;
                }
                if (cav !== undefined) {
                    _cav = cav.value;
                }
                if (ct !== undefined) {
                    _ct = ct.value;
                }
                // AJAX Call
                $.ajax({
                    type: "POST",
                    url: "ProductionPlan_View.aspx/PlanServerTotalTime",
                    data: JSON.stringify({ sDate: _sDate.value, sTime: _sTime.value, fDate: _fDate.value, fTime: _fTime.value, tTime: _tTime }), // Parameters matching VB.NET function arguments
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        // response.d holds the return value from VB.NET
                        const datas = response.d.split("|");
                        if (datas.length !== 2) return;
                        _fDate.value = datas[0];
                        _fTime.value = datas[1];
                        normalizePlanClock(_fTime, true);
                    },
                    error: function (xhr, status, error) {
                        console.error(error);
                    }
                });

            });
        });


        function planCtInput(row) {
            return row.find('input.plan-ct:visible')[0] || row.find('input.plan-ct')[0] || row.find('input.plan-ct-bound')[0];
        }

        // Clock time, not elapsed Total Time. Keep unrecognised input intact.
        function planClock(value) {
            var clock = value.trim();
            if (!clock) return "";
            var match = /^(\d{1,2}):(\d{1,2})(?::(\d{1,2})(?:\.\d{1,7})?)?\s*(AM|PM)?$/i.exec(clock);
            if (!match) return null;
            var hour = +match[1], minute = +match[2], second = +(match[3] || 0);
            if (minute > 59 || second > 59 || hour > 23) return null;
            if (match[4]) {
                if (hour < 1 || hour > 12) return null;
                hour = hour % 12 + (match[4].toUpperCase() === "PM" ? 12 : 0);
            }
            return ("0" + hour).slice(-2) + ":" + ("0" + minute).slice(-2) + ":" + ("0" + second).slice(-2);
        }

        function validPlanDate(year, month, day) {
            var date = new Date(0);
            date.setUTCFullYear(year, month - 1, day);
            return year > 0 && date.getUTCFullYear() === year && date.getUTCMonth() === month - 1 && date.getUTCDate() === day;
        }

        function normalizePlanClock(input, fromServer) {
            var raw = input.value.trim();
            // Some code-behind paths assign Date.Now instead of a time-only string.
            if (fromServer) {
                var stamp = /^(\d{1,4})([\/-])(\d{1,2})\2(\d{1,4})[ T](.+)$/.exec(raw);
                if (stamp) {
                    var yearFirst = stamp[1].length === 4;
                    var year = +(yearFirst ? stamp[1] : stamp[4]);
                    var a = +(yearFirst ? stamp[3] : stamp[1]);
                    var b = +(yearFirst ? stamp[4] : stamp[3]);
                    if (!validPlanDate(year, a, b) && (yearFirst || !validPlanDate(year, b, a))) return false;
                    raw = stamp[5];
                }
            }
            var clock = planClock(raw);
            if (clock === null) return false;
            input.value = clock;
            return true;
        }

        function initPlanClocks() {
            $("#<%=gvData.ClientID %> input.plan-clock").each(function () {
                if (this.value === this.defaultValue) normalizePlanClock(this, true);
            });
        }

        function callCSSCombobox() {
            var grid = document.getElementById('<%=gvData.ClientID %>');
            if (grid && $.fn.select2) {
                $(grid).find('select.select2').not('.select2-hidden-accessible').select2();
            }
        }

        function validPlanRowClocks(row) {
            var valid = true;
            row.find('.grid-starttime, .grid-finishtime').each(function () {
                if (!normalizePlanClock(this, false)) valid = false;
            });
            return valid;
        }

        function KeyPressText(id_row, text, button) {
            document.getElementById(text).value = id_row;
            document.getElementById(button).click();

        }
        function setDatePicker() {
            $(".datepicker").datepicker({
                format: "dd-MM-yyyy",
                todayHighlight: true,
                autoclose: true
            }).attr("readonly", "readonly").css({ "cursor": "pointer", "background": "white" });
        }

        function test() {
            __doPostBack('', 'DateParam');
        }

        function textChanged(e) {

            // Check if the pressed key is 'Enter'
            if (e.key === 'Enter' || e.keyCode === 13 || e.key === 'Tab') {
                __doPostBack('1', 'test');
            }
        }

        var prm = Sys.WebForms.PageRequestManager.getInstance();

        // Dispose only widgets whose UpdatePanel content is about to be replaced.
        prm.add_pageLoading(function (sender, args) {
            var grid = document.getElementById('<%=gvData.ClientID %>');
            if (!grid || !$.fn.select2) return;
            var panels = args.get_panelsUpdating().concat(args.get_panelsDeleting());
            $.each(panels, function (_, panel) {
                $(grid).find('select.select2-hidden-accessible').filter(function () {
                    return $.contains(panel, this);
                }).select2('destroy');
            });
        });

        prm.add_endRequest(function () {
            initPlanClocks();
            callCSSCombobox();
            bindDatePicker();
        });

        function bindDatePicker() {
            $("#<%=gvData.ClientID %> .datepicker").focusin(function () {
                $(this).datepicker({
                    format: 'dd-M-yyyy',
                    todayHighlight: true,
                    autoclose: true,
                    changeMonth: true,
                    changeYear: true,
                    yearRange: '1950:2013',
                    yearRange: '1950:2050'
                }).attr("readonly", "readonly").css({ "cursor": "pointer", "background": "white" });
            });
        }

        function warningLimitTime() {
            swal.fire({
                title: 'Warning!',
                icon: 'warning',
                text: 'Qty can not zero',
                type: 'warning',

            });
        }
        function warningalert() {
            swal.fire({
                title: 'Warning!',
                icon: 'warning',
                text: 'Qty can not zero',
                type: 'warning',

            });
        }
        function successalert(msg) {
            swal.fire({
                title: 'Succes',
                icon: 'success',
                text: msg,
                type: 'success',

            });
        }
        function erroralert(msg) {
            swal.fire({
                title: 'Error!',
                icon: 'error',
                text: msg,
                type: 'error',

            });
        }
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode
            return !(charCode > 31 && (charCode < 48 || charCode > 57));
        }
    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <h2>Production Plan</h2>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" ForeColor="red" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" ForeColor="red" />

            <fieldset>
                <legend>Search Criteria</legend>
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="200px" valign="bottom"><b>Start Date</b></td>
                        <td width="200px" valign="bottom"><b>End Date</b></td>
                        <td width="200px" valign="bottom"><b>Machine</b></td>
                        <td width="200px" valign="bottom"><b>Sales Order</b></td>
                        <td width="200px" valign="bottom"><b>Limit Date</b></td>
                        <td width="100px" valign="bottom"><b>Limit Time</b></td>
                        <td width="200px" valign="bottom"><b>Testing Date</b></td>
                        <td width="100px" valign="bottom"><b>Testing Time</b></td>
                        <td>&nbsp;</td>
                    </tr>

                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="200px" valign="top">
                            <asp:TextBox ID="txtStartDateSearch" MaxLength="10" CssClass="Txt" placeholder="YYYY-MM-DD" runat="server"></asp:TextBox>
                            <asp:Image ID="imgStartDateSearch" ImageUrl="~/Images/Calendar_scheduleHS.png" AlternateText="Pilih tanggal" ToolTip="Pilih tanggal (opsional)" Style="cursor: pointer; vertical-align: middle;" runat="server" />
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="yyyy-MM-dd" runat="server" TargetControlID="txtStartDateSearch" PopupButtonID="imgStartDateSearch" />
                        </td>
                        <td width="200px" valign="top">
                            <asp:TextBox ID="txtEndDateSearch" MaxLength="10" CssClass="Txt" placeholder="YYYY-MM-DD" runat="server"></asp:TextBox>
                            <asp:Image ID="imgEndDateSearch" ImageUrl="~/Images/Calendar_scheduleHS.png" AlternateText="Pilih tanggal" ToolTip="Pilih tanggal (opsional)" Style="cursor: pointer; vertical-align: middle;" runat="server" />
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="yyyy-MM-dd" runat="server" TargetControlID="txtEndDateSearch" PopupButtonID="imgEndDateSearch" />
                        </td>
                        <td width="200px" valign="top">
                            <asp:TextBox ID="txtMachineCode" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                        </td>
                        <td width="200px" valign="top">
                            <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                        </td>
                        <td width="100px" valign="top">
                            <asp:TextBox ID="txtLimitDate" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="dd-MMM-yyyy" runat="server" TargetControlID="txtLimitDate" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtLimitTime" MaxLength="1" CssClass="Txt text-center" runat="server" Width="50" onkeypress="return isNumberKey(event);">4</asp:TextBox>
                        </td>
                        <td width="100px" valign="top">
                            <asp:TextBox ID="txtTestingDate" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="dd-MMM-yyyy" runat="server" TargetControlID="txtTestingDate" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtTestingTime" MaxLength="1" CssClass="Txt text-center" runat="server" Width="50" onkeypress="return isNumberKey(event);">4</asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>&nbsp;</td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td colspan="4">
                            <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="btnAddRow" CssClass="Btn" runat="server" Text="Add" OnClick="btnAddRow_Click" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="btnAddRowGroup" CssClass="Btn" runat="server" Text="Add Group" OnClick="btnAddRowGroup_Click" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="btnDelete" CssClass="Btn" runat="server" Text="Delete"
                                    CausesValidation="false" UseSubmitBehavior="false" OnClick="btnDelete_Click" />
                            &nbsp;&nbsp;&nbsp;&nbsp; 
                        </td>

                    </tr>
                </table>
            </fieldset>
            <asp:UpdatePanel ID="updatePanelgv" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <br />
                    <fieldset>

                        <legend>List Of Data</legend>

                        <div style="width: 100%; overflow-x: scroll;">
                            <asp:GridView runat="server" ID="gvData" AutoGenerateColumns="False" DataKeyNames="RowNumber" EmptyDataText="No Data Available"
                                HorizontalAlign="Center" Width="100%" ShowFooter="true" ShowHeaderWhenEmpty="True" OnRowCommand="gvData_RowCommand">
                                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                <AlternatingRowStyle CssClass="GvRowAlternate" />
                                <Columns>
                                    <asp:TemplateField HeaderText="No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblNo" Text='<%# Container.DataItemIndex + 1%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PkTrProductionPlan" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblPkTrProductionPlanId" Text='<%#Bind("Pk_TrProductionPlan")%>' Visible="False"></asp:Label>
                                            <asp:Label runat="server" ID="lblWO" Text='<%#Bind("WorkOrderCode")%>' Visible="False"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ProductionCode" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblProductionPlanCode" Text='<%#Bind("ProductionPlanCode")%>' Visible="False"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Proc">
                                        <ItemTemplate>
                                            <asp:DropDownList runat="server" ID="ddlProcessAdd" CssClass="select2" Style="width: 100%;" ClientIDMode="AutoID" AutoPostBack="True" OnSelectedIndexChanged="ddlProcessAdd_OnSelectedIndexChanged">
                                                <asp:ListItem Value="">Select</asp:ListItem>
                                                <asp:ListItem Value="P1">P1</asp:ListItem>
                                                <asp:ListItem Value="P2">P2</asp:ListItem>
                                                <asp:ListItem Value="P3">P3</asp:ListItem>
                                                <asp:ListItem Value="P4">P4</asp:ListItem>
                                                <asp:ListItem Value="P5">P5</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Label runat="server" ID="lblProcess" Text='<%#Bind("ProductionPlanProcess") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="No. Sales Order">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtSalesOrderNoAdd" CssClass="Txt" Style="width: 120px;" Text='<%#Bind("SalesOrderCode") %>' ClientIDMode="Static"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfPkSOId" />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnSalesOrderNoAdd" CommandName="SOCodeAdd" OnClick="btnSalesOrderNoAdd_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:Label runat="server" ID="lblSalesOrderNo" Text='<%#Bind("SalesOrderCode") %>' Visible="false"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="No. WO">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtWO" CssClass="Txt" Text='<%#Bind("WorkOrderCode") %>' Style="width: 120px;" ClientIDMode="Static"></asp:TextBox>
                                            <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfWO" Value='<%#Bind("WorkOrderCode") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Customer">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtCustomerAdd" Text='<%#Bind("Customer") %>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static">
                                                        </asp:TextBox>
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfCustomerAddCode" />
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:Label runat="server" ID="lblCustomer" Text='<%#Bind("Customer") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Product Name">
                                        <ItemTemplate>
                                            <asp:DropDownList runat="server" ID="ddlProduct" CssClass="select2" Style="width: 200px;" ClientIDMode="AutoID" AutoPostBack="True" OnSelectedIndexChanged="ddlProduct_OnSelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:Label runat="server" ID="lblProduct" Visible="false" CssClass="text-center"></asp:Label>
                                            <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfItemParentCode" Value='<%#Bind("ItemCode") %>' /> 
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Stock WH">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblItemStockWH" Text='<%#Bind("StockWH") %>' Visible="false" CssClass="text-center"></asp:Label>
                                            <asp:Label runat="server" ID="lblStockWh" Text='<%#Bind("StockWH") %>' Visible="false" CssClass="text-center" Style="width: 95px;" ClientIDMode="Static"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Stock WP">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblItemStockWP" Text='<%#Bind("StockWP") %>' Visible="false" CssClass="text-center"></asp:Label>
                                            <asp:Label runat="server" ID="lblStockWP" Text='<%#Bind("StockWP") %>' Visible="false" CssClass="text-center" Style="width: 95px;" ClientIDMode="Static"></asp:Label>
                                            </td>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Qty SO">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblItemStockSO" Text='<%#Bind("StockSO") %>' Visible="false" CssClass="text-center"></asp:Label>
                                            <asp:Label runat="server" ID="lblStockSO" Text='<%#Bind("StockSO") %>' Visible="false" CssClass="text-center" Style="width: 95px;" ClientIDMode="Static"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Code">
                                        <ItemTemplate>

                                            <asp:DropDownList runat="server" ID="ddlMaterial" CssClass="select2" Style="width: 100%;" ClientIDMode="AutoID">
                                            </asp:DropDownList> 
                                        </ItemTemplate>
                                    </asp:TemplateField> 

                                    <asp:TemplateField HeaderText="Grade">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblGradeAdd" Text='<%#Bind("Grade") %>' CssClass="lbl text-center"></asp:Label>
                                            <asp:Label runat="server" ID="lblGrade" Text='<%#Bind("Grade") %>' Visible="False"></asp:Label>
                                            <asp:Label runat="server" ID="lblGradeEdit" Text='<%#Bind("Grade") %>' Style="width: 95px;" Visible="False"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="QTY WO">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtQtyAdd" CssClass="Txt text-right qty-input" Text='<%#Bind("Quantity") %>' Style="width: 50px;" Visible="false" onkeypress="return isNumberKey(event);" ClientIDMode="Static"></asp:TextBox>
                                            <asp:Label runat="server" ID="lblQty" Text='<%#Bind("Quantity") %>' Visible="false"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtQtyEdit" Text='<%#Bind("Quantity") %>' Visible="false" OnTextChanged="txtQtyEdit_TextChanged" AutoPostBack="true" CssClass="Txt" Style="width: 50px;" ClientIDMode="Static"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Unit">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtUnitAdd" Text='<%#Bind("Unit") %>' CssClass="Txt text-center" Visible="false" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnUnitAdd" ClientIDMode="Static" Visible="False" />
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:Label runat="server" ID="lblUnit" Text='<%#Bind("Unit") %>' Visible="false"></asp:Label>
                                            <table runat="server" id="tblUnit" visible="false">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtUnitEdit" Text='<%# Bind("Unit")%>' CssClass="Txt" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnUnitEdit" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Male">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtMaleAdd" Text='<%# Bind("ToolingMale")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingIdMale" Value='<%# Bind("Fk_MsMaleTooling")%>' />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnMaleAdd" ClientIDMode="Static" CommandName="Male Tooling" CommandArgument='<%# Container.DataItemIndex%>' />
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:Label runat="server" ID="lblMale" Text='<%# Bind("ToolingMale")%>' Visible="false"></asp:Label>
                                            <table runat="server" id="tblToolingMale" visible="false">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtMaleEdit" Text='<%# Bind("ToolingMale")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" Value='<%# Bind("ToolingMale")%>' ID="hfToolingIdMaleEdit" />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnMaleEdit" ClientIDMode="Static" CommandName="MaleToolingEdit" CommandArgument='<%# Container.DataItemIndex %>' />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Female">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtFemaleAdd" Text='<%# Bind("ToolingFemale")%>' CssClass="Txt" Style="width: 95px;"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingIdFemale" Value='<%# Bind("Fk_MsFemaleTooling")%>' />
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="HiddenField1" />
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfLengthTooling" />
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfWidthTooling" />
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfHeigthTooling" />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnFemaleAdd" ClientIDMode="Static" CommandArgument='<%# Container.DataItemIndex%>' CommandName="Female Tooling" />
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:Label runat="server" ID="lblFemale" Text='<%# Bind("ToolingFemale")%>' Visible="false"></asp:Label>
                                            <table runat="server" id="tblToolingFemale" visible="false">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtFemaleEdit" Text='<%# Bind("ToolingFemale")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingIdFemaleEdit" />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnFemaleEdit" ClientIDMode="Static" CommandName="FemaleToolingEdit" CommandArgument='<%# Container.DataItemIndex %>' />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Chamber">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtSChamberAdd" Text='<%# Bind("ChamberCode")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ID="hfChamberId" ClientIDMode="Static" Value='<%# Bind("Fk_MsSteamChamber")%>' />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnSChamberAdd" CommandName="ChamberAdd" CommandArgument='<%# Container.DataItemIndex%>' ClientIDMode="Static" />
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:Label runat="server" ID="lblSChamber" Text='<%# Bind("ChamberCode")%>' Visible="false"></asp:Label>
                                            <table runat="server" id="tblSChamber" visible="false">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtSChamberEdit" Text='<%# Bind("ChamberCode")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ID="hfChamberIdEdit" ClientIDMode="Static" />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnSChamberEdit" CommandName="ChamberEdit" ClientIDMode="Static" CommandArgument='<%# Container.DataItemIndex %>' />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="MC">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtMcAdd" Text='<%#Bind("MC") %>' CssClass="Txt text-center" Style="width: 75px;"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfMCId" />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnMCAdd" CommandName="MCAdd" ClientIDMode="Static" CommandArgument='<%# Container.DataItemIndex%>' />
                                                    </td>
                                                </tr>
                                            </table>
                                            <asp:Label runat="server" ID="lblMc" Text='<%#Bind("MC") %>' Visible="false"></asp:Label>
                                            <table runat="server" id="tblMC" visible="false">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox runat="server" ID="txtMcEdit" Text='<%# Bind("MC")%>' CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                                        <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfMCIdEdit" />
                                                    </td>
                                                    <td>
                                                        <asp:Button runat="server" Text="..." ID="btnMCEdit" CommandName="MCEdit" ClientIDMode="Static" Visible="false" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CAV">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtCavAdd" CssClass="Txt text-center" Text='<%#Bind("Cavity") %>' OnTextChanged="txtCavAdd_TextChanged" AutoPostBack="true" onkeypress="return isNumberKey(event);" Style="width: 50px;" ClientIDMode="Static"></asp:TextBox>
                                            <asp:Label runat="server" ID="lblCav" Text='<%#Bind("Cavity") %>' Visible="False"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtCavEdit" Visible="false" Text='<%#Bind("Cavity") %>' CssClass="Txt" Style="width: 50px;" ClientIDMode="Static"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CT">
                                        <ItemTemplate>
                                            <input type="hidden" class="plan-ct-bound" value='<%# System.Web.HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("CycleTime"))) %>' />
                                            <asp:TextBox runat="server" ID="txtCtAdd" CssClass="Txt text-center plan-ct" Text='<%#Bind("CycleTime") %>' Visible="false" OnTextChanged="txtCtAdd_TextChanged" onkeypress="return isNumberKey(event);" AutoPostBack="true" Style="width: 50px;"></asp:TextBox>
                                            <asp:Label runat="server" ID="lblCt" Text='<%#Bind("CycleTime") %>' Visible="false"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtCtEdit" Text='<%#Bind("CycleTime") %>' CssClass="Txt plan-ct" Style="width: 50px;" Visible="false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Start Date">
                                        <ItemTemplate>
                                            <span class="grid-date-field">
                                                <asp:TextBox runat="server" ID="txtStartDateAdd" CssClass="Txt text-center grid-startdate" Text='<%#System.String.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:yyyy-MM-dd}", Eval("ProdPlanStartDateTime")) %>' TextMode="SingleLine" MaxLength="10" placeholder="YYYY-MM-DD"></asp:TextBox>
                                                <asp:Image ID="imgGridStartDate" ImageUrl="~/Images/Calendar_scheduleHS.png" AlternateText="Pilih tanggal" ToolTip="Pilih tanggal (opsional)" CssClass="grid-date-button" runat="server" />
                                                <ajaxToolkit:CalendarExtender ID="calGridStartDate" runat="server" TargetControlID="txtStartDateAdd" PopupButtonID="imgGridStartDate" Format="yyyy-MM-dd" />
                                            </span>
                                            <asp:Label runat="server" ID="lblProdPlanStartDateTime" Text='<%#Bind("ProdPlanStartDateTime") %>' Visible="false"></asp:Label>
                                            <asp:Label runat="server" ID="lblStartDate" Text='<%#Bind("StartDate") %>' Visible="false"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtStartDateEdit" Visible="false" Text='<%#Bind("StartDate") %>' CssClass="Txt" Style="width: 100px;" ClientIDMode="Static" OnTextChanged="txtStartDateEdit_OnTextChanged"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Start Time">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtStartTimeAdd" Text='<%#Bind("StartTime") %>' placeholder="HH:mm:ss" CssClass="Txt plan-clock text-right grid-starttime" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                            <asp:Label runat="server" ID="lblStartTime" Text='<%#Bind("StartTime") %>' Visible="false"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtStartTimeEdit" Text='<%# Bind("StartTime")  %>' onchange="normalizePlanClock(this, false);" Visible="false" placeholder="HH:mm:ss" CssClass="Txt plan-clock" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Finish Date">
                                        <ItemTemplate>
                                            <span class="grid-date-field">
                                                <asp:TextBox runat="server" ID="txtFinishDateAdd" Text='<%#System.String.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:yyyy-MM-dd}", Eval("ProdPlanFinishDateTime")) %>' CssClass="Txt text-center grid-finishDate" TextMode="SingleLine" MaxLength="10" placeholder="YYYY-MM-DD"></asp:TextBox>
                                                <asp:Image ID="imgGridFinishDate" ImageUrl="~/Images/Calendar_scheduleHS.png" AlternateText="Pilih tanggal" ToolTip="Pilih tanggal (opsional)" CssClass="grid-date-button" runat="server" />
                                                <ajaxToolkit:CalendarExtender ID="calGridFinishDate" runat="server" TargetControlID="txtFinishDateAdd" PopupButtonID="imgGridFinishDate" Format="yyyy-MM-dd" />
                                            </span>
                                            <asp:Label runat="server" ID="lblProdPlanFinishDateTime" Text='<%#Bind("ProdPlanFinishDateTime") %>' Visible="false"></asp:Label>
                                            <asp:Label runat="server" ID="lblFinishDate" Text='<%#Bind("FinishDate") %>' Visible="false"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtFinishDateEdit" Text='<%#Bind("FinishDate") %>' Visible="false" CssClass="Txt" Style="width: 100px;" ClientIDMode="Static"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Finish Time">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtFinishTimeAdd" Text='<%#Bind("FinishTime") %>' placeholder="HH:mm:ss" CssClass="Txt plan-clock text-right grid-finishtime" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                            <asp:Label runat="server" ID="lblFinishTime" Text='<%#Bind("FinishTime") %>' Visible="false"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtFinishTimeEdit" Text='<%#Bind("FinishTime") %>' onchange="if (!normalizePlanClock(this, false)) return false;" Visible="false" OnTextChanged="txtFinishTimeEdit_TextChanged" AutoPostBack="true" placeholder="HH:mm:ss" CssClass="Txt plan-clock" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Time">
                                        <ItemTemplate>
                                            <asp:UpdatePanel ID="UpdatePanelTotalTime" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:TextBox runat="server" ID="txtTotalTimeAdd" Text='<%#Bind("TotalTime") %>' CssClass="Txt text-right grid-totaltime" Style="width: 75px;"></asp:TextBox>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="txtTotalTimeAdd" EventName="TextChanged" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                            <asp:Label runat="server" ID="lblTotalTime" Text='<%#Bind("TotalTime") %>' Visible="false"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtTotalTimeEdit" Text='<%#Bind("TotalTime") %>' Visible="false" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Delivery Date">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtDeliveryDateAdd" CssClass="Txt text-center" Text='<%#Bind("DeliveryDate") %>' Style="width: 100px;" ClientIDMode="Static"></asp:TextBox>
                                            <asp:Label runat="server" ID="lblDeliveryDate" Text='<%#Bind("DeliveryDate") %>' Visible="False"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtDeliveryDateEdit" Text='<%#Bind("DeliveryDate") %>' Visible="False" CssClass="Txt" Style="width: 100px;" ClientIDMode="Static"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Remark">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtRemarkAdd" Class="form-control" Text='<%#Bind("Remarks") %>' Style="width: 150px;" ClientIDMode="Static"></asp:TextBox>
                                            <asp:Label runat="server" ID="lblRemark" Text='<%#Bind("Remarks") %>' Visible="False"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtRemarkEdit" Text='<%#Bind("Remarks") %>' Visible="False" CssClass="TxtRemarks" ClientIDMode="Static"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Del" ItemStyle-CssClass="template-checkbox">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td align="center">
                                                        <asp:CheckBox runat="server" ID="chkproses" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>

                                        <FooterStyle HorizontalAlign="Center"></FooterStyle>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:TextBox ID="txtIndexRow" runat="server" Style="visibility: hidden;"></asp:TextBox>
                        </div>
                        <br />

                        <table>
                            <tr align="right">

                                <td style="height: 32px">
                                    <asp:Button ID="btnCheckConflicted" CssClass="Btn" runat="server" Text="Check Conflicted" OnClick="btnCheckConflicted_Click" />
                                </td>
                                <td>&nbsp;&nbsp;&nbsp;</td>
                                <td style="height: 32px">
                                    <asp:Button ID="btnOptimize" CssClass="Btn" Text="Optimize" runat="server" OnClick="btnOptimize_Click" />
                                </td>
                                <td>&nbsp;&nbsp;&nbsp;</td> 
                                <td style="height: 32px">
                                    <asp:Button ID="btnSave" CssClass="Btn" Text="Save" runat="server" OnClick="btnSave_Click" />
                                </td>

                            </tr>
                        </table>
                    </fieldset>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- POPUP PAGE -->

            <!-- List Popup SalesOrderCode -->
            <asp:UpdatePanel ID="updPnlSOCode" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <ajaxToolkit:ModalPopupExtender ID="mpeSOCode" runat="server" TargetControlID="btnMainFormHidden" CancelControlID="divClose"
                        PopupControlID="Panel_Main_Form" PopupDragHandleControlID="Panel_Main_Form" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

                    <asp:Button ID="btnMainFormHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
                    <asp:Panel ID="Panel_Main_Form" Width="1200px" runat="server" Style="display: none;">
                        <div class="popup_Container">
                            <div class="popup_Titlebar" id="PopupHeader6">
                                <div class="TitlebarLeft">
                                    Sales Order
                                </div>
                                <div class="TitlebarRight" id="divClose" runat="server">
                                </div>
                            </div>
                            <div class="popup_Body">
                                <asp:ValidationSummary ID="soCodeValSummary" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                                <asp:CustomValidator ID="soCodeCustomVal" runat="server" Display="None" />
                                <br />
                                <table width="100%">
                                    <tr>
                                        <td>Search Criteria</td>
                                        <td class="style1">
                                            <asp:DropDownList ID="ddlSearchBy" runat="server" CssClass="comboBox" AutoPostBack="True" OnSelectedIndexChanged="ddlSearchBy_OnSelectedIndexChanged">
                                                <asp:ListItem Value="">- All -</asp:ListItem>
                                                <asp:ListItem Value="1">Sales Order Code</asp:ListItem>
                                                <asp:ListItem Value="2">Customer Name</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSearchBy" runat="server" CssClass="Txt"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearchSOCode" runat="server" CssClass="Btn" Text="Search" />
                                        </td>
                                    </tr>
                                </table>
                                <div style="overflow: auto;">
                                    <asp:GridView ID="gvSOCodePPIC" runat="server" Width="100%"
                                        DataKeyNames="PK_TrSalesOrderDetail,SalesOrderCode" AllowSorting="True"
                                        AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                        EmptyDataText="No Data Available">
                                        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                        <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                        <AlternatingRowStyle CssClass="GvRowAlternate" />
                                        <PagerStyle CssClass="GvPager" />
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="SalesOrderCode"
                                                SortExpression="SalesOrderCode" HeaderText="SO Code">
                                                <ItemStyle CssClass="GvItem"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustCode"
                                                SortExpression="CustCode" HeaderText="Customer Code">
                                                <ItemStyle CssClass="GvItem"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustName"
                                                SortExpression="CustName" HeaderText="Customer Name">
                                                <ItemStyle CssClass="GvItem"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                                SelectText="Select" ControlStyle-Width="35px">
                                                <ControlStyle Width="35px"></ControlStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </asp:CommandField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="popup_Buttons">
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- List Popup Add -- End -->

            <!-- List Popup SOItem -->
            <asp:UpdatePanel ID="updPnlSOItem" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <ajaxToolkit:ModalPopupExtender ID="mpeSOItem" runat="server" TargetControlID="btnItemHidden" CancelControlID="divItemClose"
                        PopupControlID="PanelItemForm" PopupDragHandleControlID="PanelItemForm" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

                    <asp:Button ID="btnItemHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
                    <asp:Panel ID="PanelItemForm" Width="500px" runat="server" Style="display: none;">
                        <div class="popup_Container">
                            <div class="popup_Titlebar" id="PopupHeader1">
                                <div class="TitlebarLeft">
                                    Product Item
                                </div>
                                <div class="TitlebarRight" id="divItemClose" runat="server">
                                </div>
                            </div>
                            <div class="popup_Body">
                                <asp:ValidationSummary ID="ValidationSummary2" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                                <asp:CustomValidator ID="CustomValidator3" runat="server" Display="None" />
                                <br />
                                <table width="100%">
                                    <tr>
                                        <td>Search Criteria</td>
                                        <td>
                                            <asp:TextBox ID="txtSearchByItem" runat="server" CssClass="Txt"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearchItem" runat="server" CssClass="Btn" Text="Search" />
                                        </td>
                                    </tr>
                                </table>
                                <div style="overflow: auto;">
                                    <asp:GridView ID="gvItem" runat="server" Width="100%"
                                        DataKeyNames="PK_TrSalesOrderDetail,SalesOrderCode" AllowSorting="True"
                                        AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                        EmptyDataText="No Data Available">
                                        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                        <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                        <AlternatingRowStyle CssClass="GvRowAlternate" />
                                        <PagerStyle CssClass="GvPager" />
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentCode"
                                                SortExpression="ItemParentCode" HeaderText="Product Code">
                                                <ItemStyle CssClass="GvItem"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentName"
                                                SortExpression="ItemParentName" HeaderText="Product Name">
                                                <ItemStyle CssClass="GvItem"></ItemStyle>
                                            </asp:BoundField>

                                            <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                                SelectText="Select" ControlStyle-Width="35px">
                                                <ControlStyle Width="35px"></ControlStyle>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </asp:CommandField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="popup_Buttons">
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- List Popup Add -- End -->

            <!-- List Popup Chamber -->
            <asp:UpdatePanel ID="updChamber" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <ajaxToolkit:ModalPopupExtender ID="mpeChamber" runat="server" TargetControlID="btnChamberHidden" CancelControlID="divChamberClose"
                        PopupControlID="pnlChamberForm" PopupDragHandleControlID="pnlChamberForm" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

                    <asp:Button ID="btnChamberHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
                    <asp:Panel ID="pnlChamberForm" Width="900px" runat="server" Style="display: none;">
                        <div class="popup_Container">
                            <div class="popup_Titlebar" id="PopupHeader2">
                                <div class="TitlebarLeft">
                                    Select Chamber
                                </div>
                                <div class="TitlebarRight" id="divChamberClose" runat="server">
                                </div>
                            </div>
                            <div class="popup_Body">
                                <asp:ValidationSummary ID="ValidationSummary1" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                                <asp:CustomValidator ID="CustomValidator1" runat="server" Display="None" />
                                <br />
                                <table width="100%">
                                    <tr>
                                        <td>Search Criteria</td>
                                        <td class="style1">
                                            <asp:DropDownList ID="ddlSearchChamberBy" runat="server" CssClass="comboBox">
                                                <asp:ListItem Value="0">- All -</asp:ListItem>
                                                <asp:ListItem Value="1">Chamber Code</asp:ListItem>
                                                <asp:ListItem Value="2">Chamber Name</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtChamberCriteria" runat="server" CssClass="Txt"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearchChamber" runat="server" CssClass="Btn" Text="Search" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:HiddenField runat="server" ID="HfChamberSource" />
                                <div style="overflow: auto;">
                                    <asp:GridView ID="grvChamber" runat="server" Width="100%"
                                        DataKeyNames="Pk_MsChamber,ChamberCode,ChamberName" AllowSorting="True"
                                        AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                        EmptyDataText="No Data Available">
                                        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                        <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                        <AlternatingRowStyle CssClass="GvRowAlternate" />
                                        <PagerStyle CssClass="GvPager" />
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="pk_MsChamber"
                                                SortExpression="pk_MsChamber" HeaderText="pkMsChamber">
                                                <ItemStyle CssClass="GvItem"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ChamberCode"
                                                SortExpression="ChamberCode" HeaderText="Chamber Code">
                                                <ItemStyle CssClass="GvItem"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ChamberName"
                                                SortExpression="ChamberName" HeaderText="Chamber Name">
                                                <ItemStyle CssClass="GvItem"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                                SelectText="Select" ControlStyle-Width="35px">
                                                <ControlStyle Width="35px"></ControlStyle>

                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </asp:CommandField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="popup_Buttons">
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- List Popup Chamber -- End -->

            <!-- List Popup Machine Code -->
            <asp:UpdatePanel ID="updPanelMachineCode" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <ajaxToolkit:ModalPopupExtender ID="mpeMachineCode" runat="server" TargetControlID="btnMCHidden" CancelControlID="divMCClose" PopupControlID="pnlMCForm" PopupDragHandleControlID="pnlMCForm" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

                    <asp:Button ID="btnMCHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
                    <asp:Panel ID="pnlMCForm" Width="900px" runat="server" Style="display: none;">
                        <div class="popup_Container">
                            <div class="popup_Titlebar" id="PopupHeader">
                                <div class="TitlebarLeft">
                                    Select Machine
                                </div>
                                <div class="TitlebarRight" id="divMCClose" runat="server">
                                </div>
                            </div>
                            <div class="popup_Body">
                                <asp:ValidationSummary ID="ValidationMC" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                                <asp:CustomValidator ID="CustomValidationMC" runat="server" Display="None" />
                                <br />
                                <table width="100%">
                                    <tr>
                                        <td>Search Criteria</td>
                                        <td class="style1">
                                            <asp:DropDownList ID="ddlSearchMCCriteria" runat="server" CssClass="comboBox">
                                                <asp:ListItem Value="0">- All -</asp:ListItem>
                                                <asp:ListItem Value="1">Machine Code</asp:ListItem>
                                                <asp:ListItem Value="2">Machine Name</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtMCCriteria" runat="server" CssClass="Txt"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearchMC" runat="server" CssClass="Btn" Text="Search" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grvMachine" runat="server" Width="100%"
                                    DataKeyNames="Pk_MsMachineChamber,MachineCode,MachineName" AllowSorting="True"
                                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                    EmptyDataText="No Data Available">
                                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                                    <PagerStyle CssClass="GvPager" />
                                    <Columns>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineCode"
                                            SortExpression="MachineCode" HeaderText="Machine Code">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineName"
                                            SortExpression="MachineName" HeaderText="Machine Name">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                            SelectText="Select" ControlStyle-Width="35px">
                                            <ControlStyle Width="35px"></ControlStyle>

                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:CommandField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="popup_Buttons">
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- List Popup Machine Code -- End -->

            <!-- List Popup Tooling Male/Female -->
            <asp:UpdatePanel ID="updTooling" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <ajaxToolkit:ModalPopupExtender ID="mpeTooling" runat="server" TargetControlID="btnToolingHidden" CancelControlID="divToolingClose" PopupControlID="pnlToolingForm" PopupDragHandleControlID="pnlToolingForm"
                        Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

                    <asp:Button ID="btnToolingHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
                    <asp:Panel ID="pnlToolingForm" Width="900px" runat="server" Style="display: none;">
                        <div class="popup_Container">
                            <div class="popup_Titlebar" id="PopupHeader3">
                                <div class="TitlebarLeft">
                                    Select
                                    <asp:Literal runat="server" ID="ltrlToolingMode"></asp:Literal>
                                </div>
                                <div class="TitlebarRight" id="divToolingClose" runat="server">
                                </div>
                            </div>
                            <div class="popup_Body">
                                <asp:ValidationSummary ID="toolingValSummary" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                                <asp:CustomValidator ID="CustomValidator2" runat="server" Display="None" />
                                <br />
                                <table width="100%">
                                    <tr>
                                        <td>Search Criteria</td>
                                        <td class="style1">
                                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="comboBox">
                                                <asp:ListItem Value="0">- All -</asp:ListItem>
                                                <asp:ListItem Value="1">Tooling Code</asp:ListItem>
                                                <asp:ListItem Value="2">Tooling Name</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="TextBox1" runat="server" CssClass="Txt"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="Button2" runat="server" CssClass="Btn" Text="Search" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:HiddenField runat="server" ID="HfToolingMode" />
                                <asp:GridView ID="grvTooling" runat="server" Width="100%"
                                    DataKeyNames="Pk_MsToolingHeader,ToolingCode,ToolingName" AllowSorting="True"
                                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                    EmptyDataText="No Data Available">
                                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                                    <PagerStyle CssClass="GvPager" />
                                    <Columns>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Pk_MsToolingHeader"
                                            SortExpression="Pk_MsToolingHeader" HeaderText="Tooling ID">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingCode"
                                            SortExpression="ToolingCode" HeaderText="Tooling Code">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingName"
                                            SortExpression="ToolingName" HeaderText="Tooling Name">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DimensionLength"
                                            SortExpression="DimensionLength" HeaderText="Dimension Length">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DimensionWidth"
                                            SortExpression="DimensionWidth" HeaderText="Dimension Width">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DimensionHeight"
                                            SortExpression="DimensionHeight" HeaderText="Dimension Height">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                            SelectText="Select" ControlStyle-Width="35px">
                                            <ControlStyle Width="35px"></ControlStyle>

                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:CommandField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- List Popup Tooling Male/Female -- End -->

            <!-- List Popup Conflicted -->
            <asp:UpdatePanel ID="updPnlConflicted" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <ajaxToolkit:ModalPopupExtender ID="mpeConflicted" runat="server" TargetControlID="btnConflictedHidden" CancelControlID="divConflictedClose" PopupControlID="pnlConflictedForm" PopupDragHandleControlID="pnlConflictedForm"
                        Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

                    <asp:Button ID="btnConflictedHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
                    <asp:Panel ID="pnlConflictedForm" Width="900px" runat="server" Style="display: none;">
                        <div class="popup_Container">
                            <div class="popup_Titlebar" id="PopupHeader4">
                                <div class="TitlebarLeft">
                                    Conflicted Process
                                </div>
                                <div class="TitlebarRight" id="divConflictedClose" runat="server">
                                </div>
                            </div>
                            <div class="popup_Body">
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <asp:Label runat="server" ID="lblMessage"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grvConflicted" runat="server" Width="100%"
                                    DataKeyNames="Pk_TrProductionPlan" AllowSorting="True"
                                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                    EmptyDataText="No Data Available" PageSize="10" OnSorting="grvConflicted_OnSorting" OnPageIndexChanging="grvConflicted_OnPageIndexChanging">
                                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                                    <PagerStyle CssClass="GvPager" />
                                    <Columns>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ProductionPlanProcess"
                                            SortExpression="ProductionPlanProcess" HeaderText="Production Plan Process">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>

                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="SalesOrderCode"
                                            SortExpression="SalesOrderCode" HeaderText="Sales Order Code">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>

                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustName"
                                            SortExpression="CustName" HeaderText="Customer Name">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>

                                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineCode"
                                            SortExpression="MachineCode" HeaderText="Machine Code">
                                            <ItemStyle CssClass="GvItem"></ItemStyle>
                                        </asp:BoundField>

                                        <asp:TemplateField HeaderText="Start Date">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStartDate" Text='<%# Bind("StartDate")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Start Time">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStartTime" Text='<%# Bind("StartTime")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Finish Date">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblFinishDate" Text='<%# Bind("FinishDate")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Finish Time">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblFinishTime" Text='<%# Bind("FinishTime")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="popup_Buttons">
                                <asp:Button runat="server" ID="btnClose" Text="Close" CssClass="Btn" OnClick="btnClose_OnClick" />
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- List Popup TConflicted -- End -->

            <!-- List Popup Material -->
            <asp:UpdatePanel ID="UpdPanelMaterial" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <ajaxToolkit:ModalPopupExtender ID="mpeMaterial" runat="server" TargetControlID="btnMaterialHidden" CancelControlID="divMaterialClose" PopupControlID="pnlMaterialForm" PopupDragHandleControlID="pnlMaterialForm"
                        Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

                    <asp:Button ID="btnMaterialHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
                    <asp:Panel ID="pnlMaterialForm" Width="900px" runat="server" Style="display: none;">
                        <div class="popup_Container">
                            <div class="popup_Titlebar" id="PopupHeader5">
                                <div class="TitlebarLeft">
                                    Select Material
                                </div>
                                <div class="TitlebarRight" id="divMaterialClose" runat="server">
                                </div>
                            </div>
                            <div class="popup_Body">
                                <asp:ValidationSummary ID="ValidationMaterial" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                                <asp:CustomValidator ID="CustomValidatormaterial" runat="server" Display="None" />
                                <br />
                                <table width="100%">
                                    <tr>
                                        <td>Search Criteria</td>
                                        <td class="style1">
                                            <asp:DropDownList ID="ddlSearchMaterialBy" runat="server" CssClass="comboBox">
                                                <asp:ListItem Value="0">- All -</asp:ListItem>
                                                <asp:ListItem Value="1">Material Code</asp:ListItem>
                                                <asp:ListItem Value="2">Material Name</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtMaterialCriteria" runat="server" CssClass="Txt"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearchMaterial" runat="server" CssClass="Btn" Text="Search" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grvMaterial" runat="server" Width="100%"
                                    DataKeyNames="Pk_MsMaterial,MaterialCode,MaterialName" AllowSorting="True"
                                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                    EmptyDataText="No Data Available">
                                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                                    <PagerStyle CssClass="GvPager" />
                                    <Columns>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                                            DataField="MaterialCode" SortExpression="MaterialCode"
                                            HeaderText="Material Code">
                                            <ItemStyle CssClass="GvItem" Width="150px" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                                            DataField="MaterialName" SortExpression="MaterialName"
                                            HeaderText="Material Name">
                                            <ItemStyle CssClass="GvItem" Width="150px" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                                            DataField="Grade" SortExpression="Grade"
                                            HeaderText="Grade">
                                            <ItemStyle CssClass="GvItem" Width="150px" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                                            DataField="Price" SortExpression="Price"
                                            HeaderText="Price">
                                            <ItemStyle CssClass="GvItem" Width="150px" />
                                        </asp:BoundField>
                                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                            SelectText="Select" ControlStyle-Width="35px">
                                            <ControlStyle Width="35px"></ControlStyle>

                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:CommandField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- List Popup Material -- End -->

            <!-- POPUP PAGE -->
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnCheckConflicted" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
