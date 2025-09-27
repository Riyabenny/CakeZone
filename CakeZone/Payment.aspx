<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="CakeZone.Payment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
            margin-top: 670px;
        }
        .auto-style2 {
            width: 689px;
        }
        .auto-style3 {
            width: 684px;
            height: 385px;
        }
        .auto-style6 {
            width: 598px;
        }
        .auto-style8 {
            height: 32px;
        }
        .auto-style9 {
            width: 463px;
            height: 32px;
        }
        .auto-style10 {
            width: 647px;
        }
        .auto-style14 {
            width: 647px;
            height: 31px;
        }
        .auto-style15 {
            height: 31px;
            width: 463px;
        }
                
        .auto-style19 {
            height: 385px;
        }
        .auto-style20 {
            width: 1593px;

        }
        .payment-panel {
            border: 2px solid #ccc;
            background-color: #f9f9f9;
            padding: 20px;
            width: 600px;
            margin-top: 20px;
            border-radius: 10px;
        }
    .auto-style21 {
        height: 31px;
        width: 469px;
    }
    .auto-style22 {
        height: 32px;
        width: 469px;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">Payment Done Here</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">Do Not Refresh or close...!</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="Button1" runat="server" Text="Enter Payment Details" OnClick="Button1_Click" />
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="auto-style19"></td>
            <td class="auto-style3" colspan="3">
                <asp:Panel ID="PanelDetails" runat="server" Visible="False" CssClass="payment-panel">
                    <table class="w-100">
                        <tr class="auto-style2">
                            <td colspan="3">
                                &nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td colspan="3">&nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td colspan="3">
                                <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Medium" Text="Please Enter Your Bank Details:"></asp:Label>
                            </td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style21">&nbsp;</td>
                            <td class="auto-style18">&nbsp;</td>
                            <td class="auto-style10">&nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style21">
                                <asp:Label ID="Label3" runat="server" Text="Bank Name:"></asp:Label>
                            </td>
                            <td class="auto-style18">
                                <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
                            </td>
                            <td class="auto-style10">
                                &nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style21">
                                <asp:Label ID="Label4" runat="server" Text="Account Number:"></asp:Label>
                            </td>
                            <td class="auto-style15">
                                <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
                            </td>
                            <td class="auto-style14">
                                &nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style21">
                                <asp:Label ID="Label5" runat="server" Text="Account Balance:"></asp:Label>
                            </td>
                            <td class="auto-style18">
                                <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
                            </td>
                            <td class="auto-style10">
                                &nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style22">
                                <asp:Label ID="Label6" runat="server" Text="Account Type :"></asp:Label>
                            </td>
                            <td class="auto-style9">
                                <asp:DropDownList ID="DropDownList1" runat="server">
                                    <asp:ListItem>Current</asp:ListItem>
                                    <asp:ListItem>Savings</asp:ListItem>
                                    <asp:ListItem>Deposite</asp:ListItem>
                                    <asp:ListItem>Salary</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td class="auto-style8">
                                &nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style21">&nbsp;</td>
                            <td class="auto-style15"></td>
                            <td class="auto-style15"></td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style21">&nbsp;</td>
                            <td class="auto-style15">&nbsp;</td>
                            <td class="auto-style15">&nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style21"></td>
                            <td class="auto-style18">
                                <asp:Button ID="insertbankdetails" runat="server" OnClick="insertbankdetails_Click" Text="Insert" />
                                &nbsp;&nbsp;
                                <asp:Label ID="Label7" runat="server" Text="Label" Visible="False"></asp:Label>
                            </td>
                            <td class="auto-style10">&nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style22"></td>
                            <td class="auto-style18">&nbsp;</td>
                            <td class="auto-style6">&nbsp;</td>
                        </tr>
                        <tr class="auto-style2">
                            <td class="auto-style22">&nbsp;</td>
                            <td class="auto-style18">&nbsp;</td>
                            <td class="auto-style6">&nbsp;</td>
                        </tr>
                    </table>
                </asp:Panel>
        <tr>
            <td>&nbsp;</td>
            <td class="auto-style20">
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">
            <asp:Button ID="Button4" runat="server" CssClass="auto-style2" Font-Bold="True" Font-Size="Medium" ForeColor="#000099" Text="Proceed to Pay" BackColor="#009933" Width="250px" OnClick="Button4_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="Label8" runat="server" Text="Label" Visible="False"></asp:Label>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>

</asp:Content>
